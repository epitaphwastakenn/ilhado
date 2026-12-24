using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        static float AlongOf(MoleWreck wreck, CaveProp prop)
        {
            const BindingFlags secret = BindingFlags.Instance | BindingFlags.NonPublic;
            foreach (object hit in (IEnumerable)typeof(MoleWreck).GetField("ahead", secret).GetValue(wreck))
            {
                if (hit.GetType().GetField("prop").GetValue(hit) == prop) return (float)hit.GetType().GetField("along").GetValue(hit);
            }
            return 0f;
        }

        static float AgeAt(float tip)
        {
            float age = MolePlan.warning;
            var still = default(MoleData);
            while (age < 60f && MolePlan.Phase(still, 40f, age).tip + 0.35f < tip) age += 0.02f;
            return age;
        }

        static int Specks() => Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude).Sum(system => system.particleCount);

        static IEnumerator Shatter(DrillCase item, string name, System.Action<int> most, LootCrate crate = null)
        {
            long print = Print(item.cave);
            MoleData mole = drill.ServerLaunch(player.OwnerClientId, item.cave, item.floor, item.route);
            MolePath path = drill.PathOf(mole);
            var wreck = new MoleWreck(mole, path);
            List<CaveProp> planned = PlannedProps(wreck);
            CaveProp star = planned.Where(prop => prop.kind == CavePropKind.Wood).OrderByDescending(prop => prop.bounds.size.magnitude).FirstOrDefault() ?? planned.FirstOrDefault(prop => prop.kind != CavePropKind.Pebble) ?? Game.terrain.CavePropsOf(item.cave)[0];
            float reached = AlongOf(wreck, star);
            Bounds frame = star.bounds;
            if (crate != null)
            {
                frame = crate.GetComponentInChildren<Collider>().bounds;
                for (reached = 0f; reached < path.run && Mathf.Sqrt(frame.SqrDistance(path.At(reached))) > MoleRig.radius * mole.scale; reached += 0.2f) { }
            }
            float hit = AgeAt(reached);
            Skip(mole.seed, 13f);
            mole.time = drill.clock - 13f;
            Vector3 focus = frame.center;
            focus.y = Mathf.Min(focus.y, frame.min.y + 1.5f);
            float along = Mathf.Clamp(reached, 0f, path.run);
            Vector3 way = (path.At(along + 1f) - path.At(along)).normalized;
            Vector3 eye = CaveEye(new MoleSite { cave = item.cave }, focus + way * 2f, way, 9f);
            Vector3 gate = item.cave.mouths.OrderBy(mouth => Vector3.Distance(mouth.position, path.end)).First().position;
            Vector3 outward = item.cave.mouths.Where(mouth => mouth.position == gate).Select(mouth => new Vector3(mouth.outward.x, 0f, mouth.outward.y)).First();
            Vector3 porch = gate + outward * 15f + Vector3.Cross(Vector3.up, outward) * 5f;
            porch.y = Mathf.Max(Game.terrain.SurfaceHeight(porch.x, porch.z) + 1.8f, gate.y + 1.2f);
            float end = MolePlan.BlastAt(path.run);
            pilot.Note($"{name}: {item.cave.name}, enfeite {frame.size:0.0} quebra aos {hit:0.0} s, explosão aos {end:0.0} s, {planned.Count} enfeites no caminho");
            yield return Descend(eye - Vector3.up * 1.6f);
            yield return Face(focus);
            var stamps = new List<(float time, char kind)> { (15f, 'e') };
            foreach (float after in new[] { -0.6f, -0.1f, 0.06f, 0.2f, 0.45f, 0.9f, 1.8f }) stamps.Add((hit + after, 'e'));
            foreach (float after in new[] { 0.36f, 0.6f, 1f, 1.7f, 3f, 5.5f }) stamps.Add((end + after, 'v'));
            stamps.Add((end + 14f, 'e'));
            stamps.Sort((first, second) => first.time.CompareTo(second.time));
            int peak = 0;
            foreach ((float time, char kind) in stamps)
            {
                while (drill.clock - mole.time < time) yield return null;
                yield return new WaitForEndOfFrame();
                string stamp = Mathf.RoundToInt(time * 100f).ToString("0000");
                if (kind == 'v') Snap(name + "_boca_" + stamp, porch, gate + Vector3.up * 2f, 70f);
                else Snap(name + "_" + stamp, eye, focus, 74f);
                if (time > hit) peak = Mathf.Max(peak, Specks());
            }
            Develop();
            most(peak);
            MoleShow show = ShowOfSeed(mole.seed);
            Check(show.wreckage.pieces.All(Gone) && show.wreckage.brokenCount >= planned.Count, $"{name}: {show.wreckage.brokenCount} enfeites quebrados, {planned.Count} no caminho");
            if (crate != null) Check(show.wreckage.crateCount > 0 && crate.GetComponentsInChildren<Collider>(true).All(solid => !solid.enabled), $"{name}: caixa no caminho some com colisor");
            Skip(mole.seed, 2000f);
            yield return new WaitForSeconds(5f);
            Check(Print(item.cave) == print && Game.terrain.CavePropsOf(item.cave).All(prop => !prop.isBroken) && (crate == null || crate.GetComponentInChildren<Collider>().enabled), $"{name}: tudo volta igual");
            yield return new WaitForEndOfFrame();
            Snap(name + "_volta", eye, focus, 74f);
            Develop();
        }

        static IEnumerator MoleReviewPhotos()
        {
            SetClock(false, 0.4f);
            List<DrillCase> cases = DrillCases();
            foreach (DrillCase item in cases) pilot.Note($"alvo em {item.cave.name}: {item.arches} arcos, {item.camp} peças de acampamento, {item.stones} pedras e cristais no caminho");
            int full = 0;
            int thin = 0;
            yield return Shatter(cases[0], "a", count => full = count);
            DrillCase camp = cases.Skip(1).OrderByDescending(item => item.camp).ThenByDescending(item => item.stones).First();
            yield return Shatter(camp, "b", count => { });
            int saved = GraphicsOptions.effects.value;
            GraphicsOptions.effects.Set(0);
            pilot.Note($"efeitos em {GraphicsOptions.effectScale:0.00}");
            yield return Shatter(cases[0], "c", count => thin = count);
            GraphicsOptions.effects.Set(saved);
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>(FindObjectsInactive.Exclude))
            {
                Vector3 spot = crate.transform.position + Vector3.up * 0.3f;
                if (!Game.terrain.IsInsideCave(spot + Vector3.up) || drill.Survey(spot, spot, out Vector3 floor, out CaveLayout cave, out MoleRoute route) != null) continue;
                yield return Shatter(new DrillCase { cave = cave, floor = floor, route = route }, "d", count => { }, crate);
                break;
            }
            Check(thin < full * 0.75f, $"efeitos reduzidos: {full} partículas viram {thin}");
        }
    }
}
