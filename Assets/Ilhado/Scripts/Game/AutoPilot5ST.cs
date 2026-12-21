using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5ST
    {
        struct Stand
        {
            public LootCrate crate;
            public Vector3 feet;
            public float distance;
            public bool inside;
        }

        const int solidMask = Layers.worldMask | Layers.defaultMask | (1 << Layers.pane);
        static readonly RaycastHit[] lineHits = new RaycastHit[32];
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("stSight", (pilot, player, t) => Begin(pilot, t, () => Sight(pilot, player)));
            AutoPilot.RegisterMode("stLook", (pilot, player, t) => Begin(pilot, t, () => Look(pilot, player)));
            AutoPilot.RegisterMode("stGallery", (pilot, player, t) => Begin(pilot, t, () => Gallery(pilot, player)));
        }

        public static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 1f && Game.world != null && pilot.Once("stBegin")) pilot.StartCoroutine(routine());
        }

        public static void Check(AutoPilot pilot, string label, bool ok, string detail = null)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + label + (string.IsNullOrEmpty(detail) ? string.Empty : ": " + detail));
        }

        public static void Finish(AutoPilot pilot)
        {
            pilot.Note($"TOTAL ST: {passed} OK, {failed} FALHA");
            pilot.Leave();
        }

        public static void FreezeEnemies()
        {
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) enemy.enabled = false;
        }

        static IEnumerator Sight(AutoPilot pilot, PlayerAgent player)
        {
            if (player.vitals != null) player.vitals.godMode = true;
            yield return new WaitForSecondsRealtime(1.5f);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSecondsRealtime(0.5f);
            Physics.SyncTransforms();
            var crates = new List<LootCrate>(Object.FindObjectsByType<LootCrate>());
            crates.RemoveAll(crate => !crate.IsSpawned);
            var stands = new List<Stand>();
            int unreachable = 0;
            foreach (LootCrate crate in crates)
            {
                if (Plan(crate, stands)) continue;
                unreachable++;
                pilot.Note("sem lugar de pé para alcançar " + Describe(crate));
            }
            var styles = new SortedDictionary<string, int>();
            foreach (LootCrate crate in crates) styles[crate.style.ToString()] = styles.TryGetValue(crate.style.ToString(), out int count) ? count + 1 : 1;
            pilot.Note("MODELOS " + string.Join(" ", styles));
            int open = 0;
            int openWrong = 0;
            int behind = 0;
            int behindWrong = 0;
            foreach (Stand stand in stands)
            {
                FreezeEnemies();
                player.ServerTeleport(stand.feet + Vector3.up * 0.03f, Yaw(stand.crate.transform.position - stand.feet));
                yield return new WaitForSecondsRealtime(0.22f);
                bool seen = false;
                for (int i = 0; i < 3; i++)
                {
                    Aim(player, BoxOf(stand.crate).center + Vector3.up * ((i - 1) * 0.12f));
                    yield return null;
                    yield return null;
                    yield return new WaitForSecondsRealtime(0.06f);
                    seen |= ReferenceEquals(player.interactor.current, stand.crate) && player.interactor.canInteract;
                }
                stand.crate.RequestOpenRpc();
                yield return new WaitForSecondsRealtime(0.05f);
                bool served = stand.crate.IsViewer(player.OwnerClientId);
                if (served) stand.crate.RequestCloseRpc();
                Game.ui.CloseAll();
                yield return null;
                bool ok = seen == stand.inside && served == stand.inside;
                if (stand.inside)
                {
                    open++;
                    if (!ok) openWrong++;
                }
                else
                {
                    behind++;
                    if (!ok) behindWrong++;
                }
                if (!ok)
                {
                    Vector3 eye = player.eyePosition;
                    bool visible = ContainerSight.TryFindVisible(eye, stand.crate, out Vector3 point);
                    pilot.Note($"   olho={eye:0.00} previsto={stand.feet + Vector3.up * 1.6f:0.00} ponto={(visible ? point.ToString("0.00") : "nenhum")} ida={Free(eye, point, stand.crate.transform)} volta={Free(point, eye, stand.crate.transform)}");
                    pilot.DroneShot("erro_" + behindWrong + "_" + openWrong + "_olho", eye, point, 80f, 300f);
                    pilot.DroneShot("erro_" + behindWrong + "_" + openWrong + "_alto", eye + (eye - point).normalized * 1.2f + Vector3.up * 0.8f, point, 80f, 300f);
                }
                if (!ok) pilot.Note($"{(stand.inside ? "DEVIA ABRIR" : "ATRAVES DA PAREDE")} {Describe(stand.crate)} a {stand.distance:0.0} m de {stand.feet:0.0}: aviso={seen} servidor={served}");
            }
            Check(pilot, "caixas com lugar para abrir", unreachable == 0, $"{crates.Count - unreachable}/{crates.Count}");
            Check(pilot, "abre de dentro do cômodo", openWrong == 0, $"{open - openWrong}/{open}");
            Check(pilot, "não abre do outro lado da parede", behindWrong == 0, $"{behind - behindWrong}/{behind}");
            Finish(pilot);
        }

        public static IEnumerator VisitCrates(AutoPilot pilot, PlayerAgent guest, List<LootCrate> crates)
        {
            var stands = new List<Stand>();
            foreach (LootCrate crate in crates) Plan(crate, stands);
            int inside = 0;
            int insideOk = 0;
            int behind = 0;
            int behindOk = 0;
            for (int i = 0; i < stands.Count && (inside < 6 || behind < 6); i++)
            {
                Stand stand = stands[i];
                if (stand.inside ? inside >= 6 : behind >= 6) continue;
                FreezeEnemies();
                guest.ServerTeleport(stand.feet + Vector3.up * 0.03f, Yaw(stand.crate.transform.position - stand.feet));
                yield return new WaitForSecondsRealtime(1.6f);
                bool served = stand.crate.IsViewer(guest.OwnerClientId);
                if (stand.inside)
                {
                    inside++;
                    if (served) insideOk++;
                }
                else
                {
                    behind++;
                    if (!served) behindOk++;
                    else pilot.Note("   " + Describe(stand.crate) + " " + Explain(guest, stand.crate) + $" planejado={stand.feet:0.00}");
                }
            }
            Check(pilot, "cliente abre caixas de dentro do cômodo", insideOk == inside && inside > 0, $"{insideOk}/{inside}");
            Check(pilot, "cliente não abre caixas através da parede", behindOk == behind && behind > 0, $"{behindOk}/{behind}");
        }

        static IEnumerator Gallery(AutoPilot pilot, PlayerAgent player)
        {
            if (player.vitals != null) player.vitals.godMode = true;
            Vector3 origin = Game.pois.RandomSpawnPoint() + Vector3.up * 45f;
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, -0.1f, 0f), new Vector3(70f, 0.2f, 14f), Swatch.FloorTile);
            kit.Box(new Vector3(0f, 2f, -1.2f), new Vector3(70f, 4f, 0.2f), Swatch.PlasterCream);
            var stage = new GameObject("Vitrine");
            stage.transform.position = origin;
            stage.AddComponent<MeshFilter>().sharedMesh = kit.ToMesh("Vitrine");
            stage.AddComponent<MeshRenderer>().sharedMaterial = Game.pois.material;
            var shown = new List<GameObject>();
            foreach (GameObject prefab in Game.pois.cratePrefabs) shown.Add(prefab);
            foreach (BuildPiece piece in Game.data.buildCatalog.pieces)
            {
                if (piece.prefab != null && piece.prefab.GetComponent<StorageBox>() != null) shown.Add(piece.prefab);
            }
            GameObject chestPrefab = Object.FindAnyObjectByType<BossDirector>().chestPrefab;
            foreach (bool open in new[] { false, true })
            {
                GameObject chest = Object.Instantiate(chestPrefab, origin + new Vector3(open ? 34f : 30.5f, 0f, 1f), Quaternion.identity);
                if (open) chest.GetComponent<BossChest>().lid.localRotation = Quaternion.Euler(-110f, 0f, 0f);
                if (open) chest.GetComponent<BossChest>().enabled = false;
            }
            var visuals = new List<ContainerVisual>();
            for (int i = 0; i < shown.Count; i++)
            {
                bool crate = shown[i].GetComponent<LootCrate>() != null;
                GameObject instance = Object.Instantiate(shown[i], origin + new Vector3(-30f + i * 2.8f, 0f, 0f), Quaternion.Euler(0f, crate ? 180f : 0f, 0f));
                visuals.Add(instance.GetComponent<ContainerVisual>());
            }
            yield return new WaitForSecondsRealtime(1f);
            for (int step = 0; step < 3; step++)
            {
                foreach (ContainerVisual visual in visuals) visual.Show(step > 0, step < 2, false);
                yield return new WaitForSecondsRealtime(1.6f);
                for (int i = 0; i < visuals.Count; i++)
                {
                    float height = visuals[i].GetComponent<ContainerBase>().sightBox.size.y;
                    Vector3 center = visuals[i].transform.position + new Vector3(0f, height * 0.5f, 0.15f);
                    float reach = 1.5f + height * 0.55f;
                    pilot.DroneShot($"g{i:00}_{step}_{shown[i].name}", center + new Vector3(reach * 0.62f, 0.45f + height * 0.25f, reach * 0.9f), center, 52f, 300f);
                }
            }
            for (int i = 0; i < 2; i++) pilot.DroneShot("g90_" + i + "_chefe", origin + new Vector3(i * 3.5f + 32.2f, 2.1f, 4.2f), origin + new Vector3(i * 3.5f + 30.5f, 0.7f, 1f), 52f, 300f);
            foreach (ContainerVisual visual in visuals)
            {
                int triangles = 0;
                foreach (MeshFilter filter in visual.GetComponentsInChildren<MeshFilter>(true)) triangles += (int)filter.sharedMesh.GetIndexCount(0) / 3;
                pilot.Note($"{visual.name} partes={visual.movers.Length} triangulos={triangles} altura={visual.GetComponent<ContainerBase>().sightBox.size.y:0.00}");
            }
            Finish(pilot);
        }

        static IEnumerator Look(AutoPilot pilot, PlayerAgent player)
        {
            if (player.vitals != null) player.vitals.godMode = true;
            yield return new WaitForSecondsRealtime(1.5f);
            var crates = new List<LootCrate>(Object.FindObjectsByType<LootCrate>());
            crates.RemoveAll(crate => !crate.IsSpawned);
            crates.Sort((a, b) => string.CompareOrdinal(a.name + a.tableId, b.name + b.tableId));
            for (int i = 0; i < crates.Count; i++)
            {
                LootCrate crate = crates[i];
                Bounds box = BoxOf(crate);
                pilot.Note($"{i:00} {Describe(crate)} altura={box.size.y:0.00}");
                player.ServerTeleport(crate.transform.position - crate.transform.forward * 1.6f + Vector3.up * 0.1f, 0f);
                yield return new WaitForSecondsRealtime(0.5f);
                Vector3 eye = box.center - crate.transform.forward * 2.1f + crate.transform.right * 0.75f + Vector3.up * 0.85f;
                pilot.DroneShot($"c{i:00}_a_fechada", eye, box.center, 60f, 300f);
                crate.ServerOpen(player);
                yield return new WaitForSecondsRealtime(0.7f);
                pilot.DroneShot($"c{i:00}_b_aberta", eye, box.center, 60f, 300f);
            }
            Finish(pilot);
        }

        public static string Explain(PlayerAgent player, ContainerBase container)
        {
            bool eye = ContainerSight.TryFindVisible(player.eyePosition, container, out Vector3 fromEye);
            bool standing = ContainerSight.TryFindVisible(player.transform.position + Vector3.up * 1.6f, container, out Vector3 fromStanding);
            return $"recipiente={container.transform.position:0.00} jogador={player.transform.position:0.00} olho={player.eyePosition:0.00} vê={eye} {fromEye:0.00} em pé={standing} {fromStanding:0.00} aberto={container.IsViewer(player.OwnerClientId)}";
        }

        static string Describe(LootCrate crate)
        {
            PoiInfo place = Game.pois.Nearest(crate.transform.position);
            return $"{crate.name.Replace("(Clone)", string.Empty)} em {place.name} {crate.transform.position:0.0} [{crate.tableId}]";
        }

        static Bounds BoxOf(LootCrate crate)
        {
            foreach (BoxCollider box in crate.GetComponentsInChildren<BoxCollider>())
            {
                if (!box.isTrigger) return box.bounds;
            }
            return new Bounds(crate.transform.position + Vector3.up * 0.25f, Vector3.one * 0.5f);
        }

        static bool Plan(LootCrate crate, List<Stand> stands)
        {
            Vector3 origin = crate.transform.position;
            Bounds box = BoxOf(crate);
            bool found = false;
            var near = new Stand { distance = 100f };
            var behind = new List<Stand>();
            for (int turn = 0; turn < 32; turn++)
            {
                Vector3 direction = Quaternion.Euler(0f, turn * 11.25f, 0f) * Vector3.forward;
                for (float distance = 0.75f; distance < 2.3f; distance += 0.2f)
                {
                    Vector3 point = origin + direction * distance;
                    if (!Floor(point, origin.y, out Vector3 feet)) continue;
                    Vector3 eye = feet + Vector3.up * 1.6f;
                    float reach = Vector3.Distance(eye, box.ClosestPoint(eye));
                    if (Open(eye, box.center + Vector3.up * (box.extents.y * 0.6f), crate.transform))
                    {
                        if (Mathf.Abs(distance - 1.2f) >= near.distance) continue;
                        near = new Stand { crate = crate, feet = feet, inside = true, distance = Mathf.Abs(distance - 1.2f) };
                        found = true;
                    }
                    else if (reach < 2.4f && Hidden(eye, box, crate.transform)) behind.Add(new Stand { crate = crate, feet = feet, distance = reach });
                }
            }
            if (found) stands.Add(near);
            behind.Sort((a, b) => a.distance.CompareTo(b.distance));
            int added = 0;
            var used = new List<Vector3>();
            foreach (Stand stand in behind)
            {
                if (added >= 3) break;
                if (used.Exists(other => (other - stand.feet).sqrMagnitude < 0.8f)) continue;
                used.Add(stand.feet);
                stands.Add(stand);
                added++;
            }
            return found;
        }

        public static bool TryStand(LootCrate crate, out Vector3 feet)
        {
            var stands = new List<Stand>();
            bool found = Plan(crate, stands);
            feet = found ? stands[0].feet : crate.transform.position;
            return found;
        }

        static bool Floor(Vector3 point, float level, out Vector3 feet)
        {
            feet = point;
            Vector3 from = new Vector3(point.x, level + 0.75f, point.z);
            if (!Physics.Raycast(from, Vector3.down, out RaycastHit hit, 2.4f, solidMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.85f) return false;
            feet = hit.point;
            return !Physics.CheckCapsule(feet + Vector3.up * 0.42f, feet + Vector3.up * 1.6f, 0.34f, solidMask, QueryTriggerInteraction.Ignore);
        }

        static bool Hidden(Vector3 eye, Bounds box, Transform self)
        {
            for (int i = 0; i < 27; i++)
            {
                var step = new Vector3(i % 3 - 1, i / 3 % 3 - 1, i / 9 - 1);
                if (Open(eye, box.center + Vector3.Scale(box.extents, step), self)) return false;
            }
            return true;
        }

        static bool Open(Vector3 from, Vector3 to, Transform self) => Free(from, to, self) && Free(to, from, self);

        static bool Free(Vector3 from, Vector3 to, Transform self)
        {
            Vector3 delta = to - from;
            int count = Physics.RaycastNonAlloc(from, delta.normalized, lineHits, delta.magnitude, solidMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (!lineHits[i].collider.transform.IsChildOf(self)) return false;
            }
            return true;
        }

        public static float Yaw(Vector3 direction) => Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        public static void Aim(PlayerAgent player, Vector3 target)
        {
            Ray ray = player.cameraRig.AimRay();
            Vector3 wanted = target - player.cameraRig.eyePosition;
            float pitchNow = Mathf.Asin(Mathf.Clamp(ray.direction.y, -1f, 1f)) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(wanted.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            player.motor.AddRecoil(pitch - pitchNow, Mathf.DeltaAngle(Yaw(ray.direction), Yaw(wanted)));
        }
    }
}
