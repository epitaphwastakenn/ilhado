using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterMoleLooks()
        {
            Mode("brVitrine", MoleShowcase);
            Mode("brRombo", MoleGate);
            Mode("brEstouro", MoleBoom);
            Mode("brTudo", MoleWhole);
        }

        sealed class DrillSite
        {
            public CaveLayout cave;
            public Vector3 center;
            public Vector3 gate;
        }

        static DrillSite DrillSiteOf(bool tight)
        {
            TerrainGenerator terrain = Game.terrain;
            CaveLayout cave = terrain.caves[int.Parse(Option("-cvCave", "0")) % terrain.caves.Count];
            var site = new DrillSite { cave = cave };
            CaveTunnel tunnel = cave.tunnels[cave.mouths[0].tunnel];
            float widest = 0f;
            foreach (CaveChamber chamber in cave.chambers)
            {
                float room = Mathf.Min(chamber.radiusX, chamber.radiusZ);
                if (room <= widest) continue;
                widest = room;
                site.center = chamber.center;
            }
            if (tight)
            {
                foreach (Vector3 point in tunnel.points)
                {
                    if (cave.Depth(point.x, point.z) < 15f) site.center = point;
                }
            }
            site.center.y = terrain.GetHeight(site.center.x, site.center.z);
            float best = float.MaxValue;
            foreach (CaveMouth mouth in cave.mouths)
            {
                float distance = Vector3.Distance(mouth.position, site.center);
                if (distance >= best) continue;
                best = distance;
                site.gate = mouth.position;
            }
            return site;
        }

        static IEnumerator Lower(Vector3 spot)
        {
            player.motor.Teleport(spot + Vector3.up * 0.3f, 0f);
            yield return new WaitForSeconds(0.6f);
        }

        static Vector3 DrillEye(Vector3 focus, Vector3 wish, float reach)
        {
            Vector3 best = focus + Vector3.up;
            float most = -1f;
            for (int i = 0; i < 40; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 9f, 0f) * Vector3.forward;
                for (float r = 3f; r <= reach; r += 1f)
                {
                    Vector3 spot = focus + way * r;
                    spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 1.7f;
                    if (!Game.terrain.IsInsideCave(spot) || !Game.terrain.IsInsideCave(spot + way * 0.7f)) break;
                    if (Physics.Linecast(spot, focus, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    float value = r + Vector3.Dot(way, wish) * 5f;
                    if (value <= most) continue;
                    most = value;
                    best = spot;
                }
            }
            return best;
        }

        static void Straighten(MoleRig rig, Vector3 tip, Vector3 way)
        {
            Quaternion turn = Quaternion.LookRotation(way);
            rig.transform.SetPositionAndRotation(tip, turn);
            float size = rig.transform.lossyScale.x;
            foreach (MoleSegment segment in rig.segments) segment.root.SetPositionAndRotation(tip - way * ((segment.front + segment.back) * 0.5f * size), turn);
        }

        static Vector3 Around(Vector3 focus, Vector3 way, float reach, float high)
        {
            if (Physics.SphereCast(focus, 0.35f, way, out RaycastHit hit, reach, Layers.worldMask, QueryTriggerInteraction.Ignore)) reach = Mathf.Max(1.2f, hit.distance - 0.2f);
            Vector3 spot = focus + way * reach;
            spot.y = Mathf.Max(Game.terrain.GetHeight(spot.x, spot.z) + 0.6f, focus.y + high);
            return spot;
        }

        static IEnumerator MoleShowcase()
        {
            MoleLibrary library = MoleLibrary.instance;
            Check(library != null && library.machine != null, "biblioteca pronta");
            if (library == null) yield break;
            SetClock(false, 0.4f);
            DrillSite site = DrillSiteOf(false);
            yield return Lower(site.gate);
            yield return new WaitForSeconds(1.5f);
            Vector3 way = Vector3.forward;
            float longest = 0f;
            for (int i = 0; i < 24; i++)
            {
                Vector3 look = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward;
                float reach = Physics.Raycast(site.center + Vector3.up * 2f, look, out RaycastHit hit, 30f, Layers.worldMask) ? hit.distance : 30f;
                float behind = Physics.Raycast(site.center + Vector3.up * 2f, -look, out hit, 30f, Layers.worldMask) ? hit.distance : 30f;
                if (Mathf.Min(reach, 9f) + Mathf.Min(behind, 9f) * 1.1f <= longest) continue;
                longest = Mathf.Min(reach, 9f) + Mathf.Min(behind, 9f) * 1.1f;
                way = look;
            }
            Vector3 tip = site.center + way * 3.4f + Vector3.up * (MoleRig.radius - 0.05f);
            yield return Lower(site.center - way * 9f);
            MoleRig rig = Pools.Spawn(library.machine, tip, Quaternion.LookRotation(way));
            rig.Begin(7, 0f);
            Vector3 right = Vector3.Cross(Vector3.up, way);
            (string name, MoleState state, float heat, float speed, float health, float seconds)[] looks = { ("2_avanco", MoleState.Grind, 0.25f, 2.3f, 1f, 4.2f), ("3_ferida", MoleState.Grind, 0.25f, 2.3f, 0.2f, 1.2f), ("5_carga", MoleState.Overload, 1f, 0f, 1f, 2.9f), ("6_morta", MoleState.Dead, 0f, 0f, 0f, 5f) };
            foreach (var look in looks)
            {
                float start = Time.time;
                while (Time.time - start < look.seconds)
                {
                    Straighten(rig, tip, way);
                    rig.Pose(look.state, Time.time - start, look.heat, look.speed, look.health, Time.deltaTime);
                    yield return null;
                }
                Vector3 body = tip - way * 4.4f;
                Vector3 head = tip - way * 1.2f;
                if (HasFlag("-brCompleta")) Snap(look.name + "_a_frente", Around(head, (way + right * 0.35f).normalized, 7f, -0.3f), head, 66f);
                if (HasFlag("-brCompleta") || look.state == MoleState.Overload) Snap(look.name + "_b_lado", Around(body, right, 8f, 0.4f), body + way, 74f);
                Snap(look.name + "_c_quina", Around(head, (way * 0.6f + right).normalized, 6f, 0.7f), head - way * 1.6f, 70f);
                if (look.state != MoleState.Breach) Snap(look.name + "_d_atras", Around(tip - way * 9.6f, (right * 0.6f - way).normalized, 5f, 0.8f), body, 70f);
                Snap(look.name + "_e_perto", Around(head, (way * 0.9f - right * 0.5f).normalized, 3.6f, 0.2f), head, 60f);
            }
            Develop();
            Pools.Despawn(rig.gameObject);
            yield return null;
            int shown = 0;
            foreach (GameObject[] list in new[] { library.scrap, library.rubble })
            {
                foreach (GameObject prefab in list)
                {
                    Vector3 spot = site.center + right * (shown % 4 * 2.3f - 3.45f) - way * (shown / 4 * 2.3f - 1.6f);
                    spot.y = Game.terrain.GetHeight(spot.x, spot.z);
                    Pools.Spawn(prefab, spot, Quaternion.Euler(0f, shown * 40f, 0f));
                    shown++;
                }
            }
            Vector3 mark = site.center + way * 3.4f;
            mark.y = Game.terrain.GetHeight(mark.x, mark.z);
            GameObject scorch = Pools.Spawn(library.scorch, mark, Quaternion.identity);
            scorch.transform.localScale = Vector3.one * 3.4f;
            yield return new WaitForSeconds(0.6f);
            Snap("7_restos", Around(site.center + Vector3.up * 1.4f, (way + right * 0.2f).normalized, 7f, 1.6f), site.center, 74f);
            Snap("7_restos_b", Around(site.center + Vector3.up * 1.4f, (right - way * 0.3f).normalized, 6f, 1.2f), site.center, 74f);
            Develop();
            Check(true, "vitrine fotografada");
        }

        static IEnumerator MoleLaunched(System.Action<MoleData, MolePath, DrillSite> then)
        {
            SetClock(false, 0.4f);
            DrillSite site = DrillSiteOf(HasFlag("-cvTunel"));
            yield return Lower(site.gate);
            yield return new WaitForSeconds(1.2f);
            if (!MoleScout.Find(site.cave, site.center, site.gate, out MoleRoute route))
            {
                Check(false, "sem caminho até o alvo");
                yield break;
            }
            MoleData mole = MoleSystem.instance.ServerLaunch(player.OwnerClientId, site.cave, site.center, route);
            then(mole, MoleSystem.instance.PathOf(mole), site);
        }

        static IEnumerator Sequence(MoleData mole, float start, float[] times, System.Action<string, float> shoot)
        {
            foreach (float time in times)
            {
                while (MoleSystem.instance.clock - mole.time < start + time) yield return null;
                yield return new WaitForEndOfFrame();
                shoot(Mathf.RoundToInt((time + 10f) * 100f).ToString("0000"), time);
            }
            Develop();
        }

        static IEnumerator MoleGate()
        {
            MoleData mole = default;
            MolePath path = null;
            DrillSite site = null;
            yield return MoleLaunched((data, road, place) => { mole = data; path = road; site = place; });
            if (path == null) yield break;
            Vector3 wall = path.start;
            Vector3 right = Vector3.Cross(Vector3.up, path.direction);
            Vector3 front = Around(wall + path.direction * 1.2f, (path.direction + right * 0.3f).normalized, 7.5f, -0.2f);
            Vector3 slant = Around(wall + path.direction * 1.2f, (path.direction * 0.7f - right).normalized, 6f, 0.3f);
            yield return Lower(site.center + right * 2f);
            yield return Sequence(mole, MolePlan.warning, new[] { -3f, -2f, -1f, -0.4f, -0.05f, 0.04f, 0.1f, 0.18f, 0.3f, 0.5f, 0.8f, 1.2f, 1.7f, 2.4f, 3.2f, 4.2f, 5.4f }, (stamp, time) =>
            {
                Snap("a_" + stamp, front, wall + path.direction * Mathf.Clamp(time * 1.2f, 0f, 3f), 72f);
                Snap("b_" + stamp, slant, wall + path.direction * Mathf.Clamp(time * 1.2f, 0f, 3f), 72f);
            });
            Check(true, "rombo fotografado");
        }

        static IEnumerator MoleBoom()
        {
            MoleData mole = default;
            MolePath path = null;
            DrillSite site = null;
            yield return MoleLaunched((data, road, place) => { mole = data; path = road; site = place; });
            if (path == null) yield break;
            Vector3 near = path.end + Vector3.up * 0.4f;
            Vector3 back = DrillEye(near, (site.gate - near).normalized, 17f);
            Vector3 side = DrillEye(near, Vector3.Cross(Vector3.up, path.direction), 11f);
            yield return Lower(back - Vector3.up * 1.6f);
            yield return Sequence(mole, MolePlan.BlastAt(path.run), new[] { -3.4f, -2.4f, -1.4f, -0.5f, -0.06f, 0.03f, 0.08f, 0.15f, 0.25f, 0.4f, 0.6f, 0.9f, 1.3f, 1.9f, 2.8f, 4.2f, 6.5f, 10f, 15f }, (stamp, time) =>
            {
                Snap("a_" + stamp, back, near, 74f);
                Snap("b_" + stamp, side, near, 74f);
                pilot.Shot("j_" + stamp);
            });
            Check(true, "explosão fotografada");
        }

        static IEnumerator MoleWhole()
        {
            if (!HasFlag("-brSemVitrine")) yield return MoleShowcase();
            MoleData mole = default;
            MolePath path = null;
            DrillSite site = null;
            yield return MoleLaunched((data, road, place) => { mole = data; path = road; site = place; });
            if (path == null) yield break;
            Vector3 wall = path.start;
            Vector3 right = Vector3.Cross(Vector3.up, path.direction);
            Vector3 front = Around(wall + path.direction * 1.2f, (path.direction + right * 0.3f).normalized, 7.5f, -0.2f);
            Vector3 slant = Around(wall + path.direction * 1.2f, (path.direction * 0.7f - right).normalized, 6f, 0.3f);
            Vector3 near = path.end + Vector3.up * 0.4f;
            Vector3 back = DrillEye(near, (site.gate - near).normalized, 17f);
            Vector3 side = DrillEye(near, right, 11f);
            Vector3 outward = Vector3.forward;
            foreach (CaveMouth mouth in site.cave.mouths) if (mouth.position == site.gate) outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            Vector3 porch = site.gate + outward * 15f + Vector3.Cross(Vector3.up, outward) * 5f;
            porch.y = Mathf.Max(Game.terrain.SurfaceHeight(porch.x, porch.z) + 1.8f, site.gate.y + 1.2f);
            yield return Lower(back - Vector3.up * 1.6f);
            MoleMarker marker = Pools.Spawn(MoleLibrary.instance.marker, path.end, Quaternion.identity);
            Vector3 ground = path.end;
            ground.y = Game.terrain.GetHeight(ground.x, ground.z);
            marker.ring.position = ground + Vector3.up * 0.06f;
            marker.ring.localScale = Vector3.one * (MoleRig.radius * mole.scale);
            marker.entry.SetPositionAndRotation(path.start + path.direction * 0.25f, Quaternion.LookRotation(path.direction));
            marker.entry.localScale = Vector3.one * mole.scale;
            for (int i = 0; i < marker.dashes.Length; i++)
            {
                float along = (i + 0.4f) * 1.25f;
                marker.dashes[i].gameObject.SetActive(along < path.run - 0.4f);
                if (along < path.run - 0.4f) marker.dashes[i].SetPositionAndRotation(path.At(along) - Vector3.up * (MoleRig.radius * mole.scale - 0.1f), Quaternion.LookRotation(path.At(along + 0.4f) - path.At(along)));
            }
            marker.Paint(new Color(1f, 0.5f, 0.12f, 1f));
            yield return null;
            Snap("0_guia_a", back, Vector3.Lerp(ground, wall, 0.4f), 74f);
            Snap("0_guia_b", front, wall, 78f);
            Snap("0_guia_c", side, ground, 74f);
            Pools.Despawn(marker.gameObject);
            pilot.Note($"{site.cave.name}: percurso {path.run:0.0} m, tamanho {mole.scale:0.00}");
            yield return Sequence(mole, MolePlan.warning, new[] { -2.6f, -1.2f, -0.2f, 0.05f, 0.16f, 0.35f, 0.7f, 1.3f, 2.3f, 3.4f }, (stamp, time) =>
            {
                Vector3 look = wall + path.direction * Mathf.Clamp(time * 1.3f, 0f, 3.4f);
                Snap("r_a_" + stamp, front, look, 72f);
                Snap("r_b_" + stamp, slant, look, 72f);
            });
            float ready = MolePlan.OverloadAt(path.run) - MolePlan.warning;
            if (ready > 4.6f)
            {
                yield return Sequence(mole, MolePlan.warning, new[] { ready * 0.72f, ready * 0.9f }, (stamp, time) =>
                {
                    Vector3 head = path.At(MolePlan.Phase(mole, path.run, MolePlan.warning + time).tip - 2f);
                    Snap("s_a_" + stamp, back, head, 74f);
                    Snap("s_b_" + stamp, side, head, 74f);
                });
            }
            yield return Sequence(mole, MolePlan.BlastAt(path.run), new[] { -2.2f, -0.5f, 0.04f, 0.1f, 0.2f, 0.36f, 0.6f, 1f, 1.7f, 3f, 5.5f, 9f }, (stamp, time) =>
            {
                Snap("t_a_" + stamp, back, near, 74f);
                Snap("t_b_" + stamp, side, near, 74f);
                if (time > 0.3f) Snap("v_boca_" + stamp, porch, site.gate + Vector3.up * 2f, 70f);
            });
            Snap("u_rombo", front, wall, 72f);
            Snap("u_chao", side, near - Vector3.up * 1.4f, 80f);
            Develop();
            Check(true, "sequ�ncia inteira fotografada");
        }
    }
}
