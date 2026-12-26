using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class MoleShow
    {
        const float nearWarning = 45f;
        const float rutSpacing = 2f;

        static readonly string[] compass = { "norte", "nordeste", "leste", "sudeste", "sul", "sudoeste", "oeste", "noroeste" };
        static readonly Color dangerColor = new Color(1f, 0.2f, 0.08f, 1f);
        static readonly RaycastHit[] hits = new RaycastHit[16];

        public MoleData mole;
        public bool seen;
        public MoleRig rig;
        public MoleBreach breach;
        public MoleBlast blast;
        public MoleBody body;

        readonly MolePath path;
        readonly List<Transform> remains = new List<Transform>();
        readonly List<Vector3> homes = new List<Vector3>();
        MoleSound voice;
        GroundCircle circle;
        MoleWreck wreck;
        int warnings;
        int ruts;
        float nextDust;
        float shown;
        bool scattered;
        bool blasted;
        bool shaken;
        int jets;

        public MolePath route => path;
        public MoleWreck wreckage => wreck;
        public MolePhase phase { get; private set; }

        public MoleShow(MoleData data, MolePath road)
        {
            mole = data;
            path = road;
        }

        public void Step(float age, float deltaTime, bool visible)
        {
            MoleLibrary library = MoleLibrary.instance;
            if (library == null) return;
            phase = MolePlan.Phase(mole, path.run, age);
            float end = MolePlan.EndOf(mole, path.run);
            Drive(library, age, deltaTime);
            wreck ??= new MoleWreck(mole, path);
            wreck.Step(phase, mole, visible);
            if (!visible) return;
            Vector3 head = path.At(phase.tip);
            Tremble(age, end, head);
            Tear(library, age, end);
            Dust(library, age, head);
            Track(library);
            Circle(age, end);
            Burst(library, age, end);
            Scatter(library, age, end);
            Speak(library, age, head);
            Announce(age, end);
            Count(age, end);
        }

        void Drive(MoleLibrary library, float age, float deltaTime)
        {
            bool wanted = age >= MolePlan.warning - MolePlan.showLead && phase.state < MoleState.Gone;
            if (!wanted || library.machine == null)
            {
                if (rig != null) Pools.Despawn(rig.gameObject);
                if (body != null) body.exposed = false;
                rig = null;
                body = null;
                return;
            }
            if (rig == null)
            {
                rig = Pools.Spawn(library.machine, path.At(phase.tip), Quaternion.LookRotation(path.direction));
                rig.transform.localScale = Vector3.one * mole.scale;
                rig.Begin(mole.seed, age);
                if (!rig.TryGetComponent(out body))
                {
                    body = rig.gameObject.AddComponent<MoleBody>();
                    foreach (Collider part in rig.GetComponentsInChildren<Collider>(true)) ShotFx.Tag(part, ShotSurface.Metal);
                }
                body.seed = mole.seed;
                body.caller = mole.caller;
                body.head = rig.segments.Length > 0 ? rig.segments[0].root : rig.transform;
                body.middle = rig.segments.Length > 1 ? rig.segments[1].root : rig.transform;
            }
            body.exposed = phase.state > MoleState.Bore && mole.stopped <= 0f;
            float shake = phase.state == MoleState.Overload ? 0.02f + 0.07f * phase.age / MolePlan.overload : phase.state == MoleState.Dead ? 0.05f * Mathf.Exp(-phase.age * 1.6f) : phase.state == MoleState.Breach ? 0.07f : 0.035f;
            float sag = phase.state == MoleState.Dead ? 1f - Mathf.Exp(-phase.age * 2.2f) : 0f;
            body.velocity = path.direction * phase.speed;
            for (int i = 0; i < rig.segments.Length; i++)
            {
                MoleSegment segment = rig.segments[i];
                float front = phase.tip - segment.front * mole.scale;
                float back = phase.tip - segment.back * mole.scale;
                bool near = front > (age >= MolePlan.warning ? -Mathf.Min(mole.rock, MoleBreach.tunnelDepth) : -2.4f);
                if (segment.root.gameObject.activeSelf != near) segment.root.gameObject.SetActive(near);
                if (!near) continue;
                path.Pose(front, back, out Vector3 position, out Quaternion rotation);
                float time = age * 23f + i * 7.3f;
                position += new Vector3(Mathf.PerlinNoise(time, 1.7f) - 0.5f, (Mathf.PerlinNoise(time, 9.1f) - 0.5f) * 0.8f - sag * 0.06f, Mathf.PerlinNoise(time, 4.3f) - 0.5f) * shake;
                rotation *= Quaternion.Euler(sag * (i == 0 ? 3.5f : 0f), 0f, (Mathf.PerlinNoise(time * 0.6f, 6.6f) - 0.5f) * shake * 40f + sag * (i % 2 == 0 ? 2.5f : -3f));
                segment.root.SetPositionAndRotation(position, rotation);
            }
            rig.Pose(phase.state, phase.age, phase.heat, phase.speed, mole.health01, deltaTime);
        }

        void Tremble(float age, float end, Vector3 head)
        {
            float coming = Mathf.Clamp01(age / MolePlan.warning);
            float strength = 0f;
            switch (phase.state)
            {
                case MoleState.Bore: strength = 0.16f + 0.5f * coming * coming; break;
                case MoleState.Breach: strength = 1f; break;
                case MoleState.Grind: strength = 0.62f; break;
                case MoleState.Overload: strength = 0.55f + 0.45f * phase.age / MolePlan.overload; break;
                case MoleState.Dead: strength = 0.6f * Mathf.Exp(-phase.age * 0.9f); break;
                case MoleState.Gone: strength = Mathf.Exp(-phase.age * 1.1f) * (mole.stopped > 0f ? 0.4f : 1.1f); break;
            }
            MoleTremor.Add(head, strength);
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null) return;
            float felt = MoleTremor.At(local.transform.position);
            float uneven = 0.75f + 0.25f * Mathf.PerlinNoise(age * 1.9f, 3.1f);
            if (felt > 0.01f) local.cameraRig.ShakeAtLeast(Mathf.Min(0.6f, felt * 0.62f * uneven));
            if (!shaken && age >= MolePlan.warning && mole.stopped <= 0f)
            {
                shaken = true;
                if (age < MolePlan.warning + 1f) local.cameraRig.AddShake(0.85f * Near(local, head, 60f));
            }
        }

        static float Near(PlayerAgent local, Vector3 spot, float reach)
        {
            float near = 1f - Mathf.Clamp01(Vector3.Distance(local.transform.position, spot) / reach);
            return near * near;
        }

        void Tear(MoleLibrary library, float age, float end)
        {
            bool reached = mole.stopped <= 0f || mole.stopped > MolePlan.warning;
            if (age < MolePlan.warning - MolePlan.crackLead || !reached) return;
            if (breach == null && library.breach != null)
            {
                breach = Pools.Spawn(library.breach, path.start, Quaternion.LookRotation(path.direction));
                breach.transform.localScale = Vector3.one * mole.scale;
                Seat(breach);
                if (breach.opening != null)
                {
                    Vector3 size = library.breach.opening.transform.localScale;
                    size.z *= Mathf.Clamp01((mole.rock - 0.4f) / (MoleBreach.tunnelDepth * mole.scale));
                    breach.opening.transform.localScale = size;
                }
            }
            float open = age - MolePlan.warning;
            if (breach != null)
            {
                breach.Crack(Mathf.Clamp01(1f + open / MolePlan.crackLead));
                if (open >= 0f) breach.Open(open > 1.5f);
                if (age >= end + 0.35f) breach.Collapse(age > end + 3f);
            }
            if (open >= 0f && breach != null) MoleHoles.Add(path.start, path.direction, MoleRig.radius * mole.scale * 1.08f * Mathf.Clamp01(0.35f + open * 6f), 2.6f);
        }

        void Seat(MoleBreach target)
        {
            Vector3 axis = path.direction;
            for (int i = 0; i < target.rim.Length; i++)
            {
                Transform rock = target.rim[i];
                if (rock == null) continue;
                Vector3 local = target.transform.InverseTransformPoint(rock.position);
                local.z = 0f;
                Vector3 flat = target.transform.TransformPoint(local);
                Vector3 from = flat + axis * 2.6f;
                if (Physics.Raycast(from, -axis, out RaycastHit hit, 5f, Layers.worldMask, QueryTriggerInteraction.Ignore)) flat = hit.point;
                rock.position = flat;
            }
        }

        void Dust(MoleLibrary library, float age, Vector3 head)
        {
            if (phase.state >= MoleState.Dead && phase.age > 2.5f || Time.time < nextDust) return;
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null || local.cameraRig.worldCamera == null) return;
            Transform eye = local.cameraRig.worldCamera.transform;
            float felt = MoleTremor.At(eye.position);
            nextDust = Time.time + Mathf.Lerp(0.75f, 0.11f, felt);
            if (felt < 0.03f || Game.terrain == null) return;
            if (!Game.terrain.IsInsideCave(eye.position))
            {
                Crumble(library, eye.position, felt);
                return;
            }
            Vector3 ahead = eye.forward;
            ahead.y = 0f;
            Vector2 ring = Random.insideUnitCircle * 7f;
            Vector3 spot = eye.position + ahead.normalized * 4.5f + new Vector3(ring.x, 0f, ring.y);
            if (Physics.Linecast(eye.position, spot, out RaycastHit wall, Layers.groundMask, QueryTriggerInteraction.Ignore)) spot = Vector3.Lerp(eye.position, wall.point, 0.8f);
            Shed(library, spot, felt);
        }

        void Crumble(MoleLibrary library, Vector3 eye, float felt)
        {
            const float sight = 45f;
            int index = Game.terrain.CaveIndexAt(mole.target + Vector3.up * 1.3f);
            if (index < 0) return;
            List<CaveMouth> mouths = Game.terrain.caves[index].mouths;
            CaveMouth mouth = mouths[Random.Range(0, mouths.Count)];
            if ((mouth.position - eye).sqrMagnitude > sight * sight) return;
            var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            var side = new Vector3(-outward.z, 0f, outward.x);
            Shed(library, mouth.position + Vector3.up * 1.6f - outward * Random.Range(0f, 2.5f) + side * Random.Range(-0.8f, 0.8f) * mouth.halfWidth, Mathf.Max(felt, 0.3f));
        }

        void Shed(MoleLibrary library, Vector3 spot, float felt)
        {
            if (!Physics.Raycast(spot, Vector3.up, out RaycastHit roof, 13f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return;
            GameObject prefab = library.dustHeavy != null && Random.value < felt * 0.8f - 0.1f ? library.dustHeavy : library.dustLight;
            if (prefab != null) Pools.DespawnAfter(Pools.Spawn(prefab, roof.point - Vector3.up * 0.04f, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f)), 5f);
            if (Random.value < 0.5f) Sfx.PlayAt(SfxId.MoleCrumble, roof.point, 0.4f + felt * 0.6f, Random.Range(0.92f, 1.08f));
        }

        void Track(MoleLibrary library)
        {
            if (library.rut == null || phase.state == MoleState.Bore) return;
            float reached = Mathf.Min(phase.tip - 3.4f * mole.scale, path.run);
            while (ruts * rutSpacing + 1f < reached)
            {
                Vector3 spot = path.At(ruts * rutSpacing + 1f);
                Vector3 next = path.At(ruts * rutSpacing + 1.6f);
                ruts++;
                if (!Floor(spot, out RaycastHit ground)) continue;
                Vector3 way = Vector3.ProjectOnPlane(next - spot, ground.normal);
                GameObject mark = Pools.Spawn(library.rut, ground.point + ground.normal * 0.02f, Quaternion.LookRotation(way, ground.normal));
                mark.transform.localScale = library.rut.transform.localScale * mole.scale;
                Keep(mark.transform);
            }
        }

        void Circle(float age, float end)
        {
            FireLibrary fire = FireLibrary.instance;
            bool wanted = age > MolePlan.warning && age < end && mole.stopped <= 0f && fire != null && fire.strikeCircle != null;
            if (!wanted)
            {
                if (circle != null) Pools.Despawn(circle.gameObject);
                circle = null;
                return;
            }
            if (circle == null) circle = Pools.Spawn(fire.strikeCircle, mole.target, Quaternion.identity).GetComponent<GroundCircle>();
            circle.Place(mole.target, MolePlan.blastRadius, true);
            circle.Warn(dangerColor, age - MolePlan.warning, end - MolePlan.warning, 0f);
        }

        static bool Floor(Vector3 spot, out RaycastHit ground)
        {
            int count = Physics.RaycastNonAlloc(spot + Vector3.up * 0.2f, Vector3.down, hits, 7f, Layers.worldMask, QueryTriggerInteraction.Ignore);
            ground = default;
            float best = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance >= best || hits[i].collider.GetComponentInParent<ResourceNode>() != null) continue;
                best = hits[i].distance;
                ground = hits[i];
            }
            return best < float.MaxValue;
        }

        void Keep(Transform piece)
        {
            remains.Add(piece);
            homes.Add(piece.position);
        }

        void Burst(MoleLibrary library, float age, float end)
        {
            float after = age - end;
            if (after < 0f) return;
            bool weak = mole.stopped > 0f;
            Vector3 core = path.At(Mathf.Max(0.5f, phase.tip - 1.6f * mole.scale));
            if (!blasted)
            {
                blasted = true;
                if (after < 3f && library.blast != null)
                {
                    Vector3 floor = Floor(core, out RaycastHit ground) ? ground.point : core - Vector3.up * MoleRig.radius * mole.scale;
                    blast = Pools.Spawn(library.blast, floor, Quaternion.identity);
                    blast.transform.localScale = Vector3.one * (weak ? 0.45f : 1f);
                    Vector3 way = path.end - path.At(path.run - 1f);
                    way.y = 0f;
                    blast.Begin(way.sqrMagnitude > 0.001f ? way.normalized : path.direction, Room(core));
                }
                PlayerAgent local = Game.localPlayer;
                if (after < 1f && local != null && local.cameraRig != null) Shove(local, core, weak);
            }
            Exhale(library, core, after, weak);
            if (blast == null) return;
            blast.Pose(after);
            if (after < blast.duration) return;
            Pools.Despawn(blast.gameObject);
            blast = null;
        }

        void Exhale(MoleLibrary library, Vector3 core, float after, bool weak)
        {
            const float airSpeed = 70f;
            if (weak || library.mouthJet == null || after > 3f || Game.terrain == null) return;
            int index = Game.terrain.CaveIndexAt(core);
            if (index < 0) return;
            CaveLayout cave = Game.terrain.caves[index];
            for (int i = 0; i < cave.mouths.Count; i++)
            {
                CaveMouth mouth = cave.mouths[i];
                float distance = Vector3.Distance(mouth.position, core);
                if ((jets & 1 << i) != 0 || distance > 110f || after < distance / airSpeed) continue;
                jets |= 1 << i;
                var outward = new Vector3(mouth.outward.x, 0.06f, mouth.outward.y);
                GameObject jet = Pools.Spawn(library.mouthJet, mouth.position + Vector3.up * (mouth.height * 0.45f), Quaternion.LookRotation(outward));
                jet.transform.localScale = library.mouthJet.transform.localScale * (mouth.halfWidth / 3f * Mathf.Lerp(1.15f, 0.6f, distance / 110f));
                Pools.DespawnAfter(jet, 9f);
            }
        }

        static float Room(Vector3 core)
        {
            TerrainGenerator terrain = Game.terrain;
            int index = terrain.CaveIndexAt(core);
            if (index < 0) return terrain.hasCeiling ? 11f : 4f;
            return Mathf.Clamp(-MoleScout.FieldOf(terrain.caves[index]).Gap(core.x, core.z) + 1f, 3f, 14f);
        }

        void Shove(PlayerAgent local, Vector3 core, bool weak)
        {
            Vector3 offset = local.transform.position + Vector3.up - core;
            float distance = offset.magnitude;
            local.cameraRig.AddShake(Mathf.Lerp(weak ? 0.5f : 1f, 0.12f, Mathf.Clamp01(distance / 80f)));
            if (weak || !local.isAlive || local.motor == null || distance > 24f || distance < 0.2f) return;
            if (MoleSound.Rock(core, local.transform.position + Vector3.up) > 1.5f) return;
            Vector3 away = new Vector3(offset.x, 0f, offset.z).normalized;
            away.y = 0.3f;
            local.motor.AddImpulse(away.normalized * Mathf.Lerp(13f, 3f, distance / 24f));
        }

        void Scatter(MoleLibrary library, float age, float end)
        {
            float after = age - end;
            if (after < 0.12f) return;
            if (!scattered)
            {
                scattered = true;
                bool weak = mole.stopped > 0f;
                Vector3 core = path.At(Mathf.Max(0.5f, phase.tip - 1.6f * mole.scale));
                var dice = new System.Random(mole.seed);
                if (library.scorch != null && Floor(core, out RaycastHit ground))
                {
                    GameObject mark = Pools.Spawn(library.scorch, ground.point + ground.normal * 0.03f, Quaternion.FromToRotation(Vector3.up, ground.normal) * Quaternion.Euler(0f, dice.Next(360), 0f));
                    mark.transform.localScale = library.scorch.transform.localScale * (weak ? 2.6f : 5.4f);
                    Keep(mark.transform);
                }
                Litter(library.scrap, core, weak ? 5 : 7, weak ? 2.6f : 6.5f, dice);
                Litter(library.rubble, core, weak ? 2 : 6, weak ? 3.5f : 7.5f, dice);
                Litter(library.rubble, path.At(1.2f), 5, 2.6f, dice);
            }
            float sink = Mathf.Clamp01((after - MolePlan.remains + MolePlan.sinking) / MolePlan.sinking);
            if (sink <= 0f) return;
            for (int i = 0; i < remains.Count; i++)
            {
                if (remains[i] != null) remains[i].position = homes[i] + Vector3.down * (sink * sink * 1.8f);
            }
            if (breach != null && breach.plug != null) breach.plug.transform.localPosition = Vector3.back * (sink * 2.4f);
        }

        void Litter(GameObject[] choices, Vector3 around, int count, float spread, System.Random dice)
        {
            if (choices == null || choices.Length == 0) return;
            for (int i = 0; i < count; i++)
            {
                GameObject prefab = choices[dice.Next(choices.Length)];
                float angle = (i + (float)dice.NextDouble() * 0.7f) * 360f / count;
                float reach = spread * Mathf.Sqrt(0.12f + 0.88f * (float)dice.NextDouble());
                int turn = dice.Next(360);
                float size = 0.8f + 0.45f * (float)dice.NextDouble();
                Vector3 way = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                Vector3 spot = around + way * reach;
                for (int k = 0; k < 6 && !Game.terrain.IsInsideCave(spot); k++) spot = Vector3.Lerp(spot, around, 0.3f);
                if (prefab == null || !Floor(spot, out RaycastHit ground) || ground.normal.y < 0.6f) continue;
                Quaternion lean = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, ground.normal), 0.8f);
                GameObject piece = Pools.Spawn(prefab, ground.point - Vector3.up * 0.04f, lean * Quaternion.Euler(0f, turn, 0f));
                piece.transform.localScale = prefab.transform.localScale * size;
                Keep(piece.transform);
            }
        }

        public void Crushed(Vector3 point, bool metal, int count)
        {
            MoleLibrary library = MoleLibrary.instance;
            if (voice != null) voice.Crushed();
            if (library == null || library.crush == null) return;
            Vector3 way = path.At(phase.tip + 0.5f) - path.At(phase.tip - 0.5f);
            Pools.DespawnAfter(Pools.Spawn(library.crush, point, Quaternion.LookRotation(way.sqrMagnitude > 0.001f ? way : path.direction)), 3f);
        }

        public void Hurt(Vector3 point, Vector3 direction, float amount)
        {
            if (rig != null) rig.Hurt(point, -direction, amount);
            Sfx.PlayAt(SfxId.MoleClang, point, 0.8f, Random.Range(0.94f, 1.06f));
        }

        void Speak(MoleLibrary library, float age, Vector3 head)
        {
            float after = age - MolePlan.EndOf(mole, path.run);
            if (after > 9f)
            {
                if (voice != null) Object.Destroy(voice.gameObject);
                voice = null;
                return;
            }
            if (voice == null) voice = MoleSound.Create(library);
            voice.Pose(phase, head, age, path.run, mole);
        }

        void Announce(float age, float end)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || !local.isAlive) return;
            float distance = Vector3.Distance(local.transform.position, mole.target);
            bool own = local.OwnerClientId == mole.caller;
            if (warnings == 0)
            {
                warnings = 1;
                if (age > 6f) return;
                if (own) GameEvents.Notify("Toupeira a caminho: chega em 20 segundos. Não fique na frente dela!", UiTheme.accent);
                else if (distance < nearWarning + 15f) GameEvents.Notify("O chão está tremendo. Tem algo cavando na sua direção!", UiTheme.bad);
            }
            if (warnings == 1 && age > 9f)
            {
                warnings = 2;
                if (own || age > MolePlan.warning || distance > nearWarning) return;
                Vector3 offset = mole.breach - local.transform.position;
                int slot = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg, 360f) / 45f) % 8;
                GameEvents.Notify("UMA TOUPEIRA vai arrombar a parede ao " + compass[slot] + "! Saia de perto ou atire nela!", UiTheme.bad);
            }
        }

        void Count(float age, float end)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || !local.isAlive || age > end || mole.stopped > 0f) return;
            float distance = Vector3.Distance(local.transform.position, mole.target);
            if (distance > nearWarning) return;
            bool danger = distance < MolePlan.blastRadius + 3f;
            if (age < MolePlan.warning) MoleAim.Countdown(distance, danger, Mathf.CeilToInt(MolePlan.warning - age), -1, -1);
            else MoleAim.Countdown(distance, danger, -1, Mathf.CeilToInt(end - age), Mathf.CeilToInt(mole.health01 * 100f));
        }

        public void Drop()
        {
            if (rig != null) Pools.Despawn(rig.gameObject);
            if (breach != null) Pools.Despawn(breach.gameObject);
            if (blast != null) Pools.Despawn(blast.gameObject);
            if (voice != null) Object.Destroy(voice.gameObject);
            if (circle != null) Pools.Despawn(circle.gameObject);
            for (int i = 0; i < remains.Count; i++)
            {
                if (remains[i] != null) Pools.Despawn(remains[i].gameObject);
            }
            remains.Clear();
            homes.Clear();
            wreck?.Restore();
            wreck = null;
            rig = null;
            breach = null;
            blast = null;
            voice = null;
            circle = null;
        }
    }
}
