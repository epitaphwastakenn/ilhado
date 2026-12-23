using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6LUZ
    {
        static readonly Dictionary<string, StructurePiece> decor = new Dictionary<string, StructurePiece>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterDecor()
        {
            decor.Clear();
            Mode("decorCasa", DecorHouse);
            Mode("decorFotos", DecorPictures);
            Mode("decorVitrine", DecorShowroom);
            Mode("decorRede", DecorShared);
            AutoPilot.ShareMode("decorRede");
        }

        static Vector3 DecorSite()
        {
            foreach (Vector2 center in Game.terrain.buildingSites)
            {
                Vector3 position = Ground(new Vector3(center.x, 0f, center.y));
                if (!Game.pois.IsSafeZone(position) && !ChallengeAltar.Near(position, ChallengeAltar.keepOut + 9f)) return position;
            }
            return AutoPilot4G.TestSite();
        }

        static StructurePiece Put(string id, Vector3 from, Vector3 target, float yaw = 0f, string key = null)
        {
            BuildingSystem building = Game.building;
            BuildPiece piece = Game.data.buildCatalog.Find(id);
            if (piece == null)
            {
                Check(false, $"peça fora do catálogo: {id}");
                return null;
            }
            Physics.SyncTransforms();
            string reason = "sem encaixe";
            Vector3 position = Vector3.zero;
            Quaternion rotation = Quaternion.identity;
            bool fits = building.TrySnap(piece, new Ray(from, (target - from).normalized), yaw, out position, out rotation) && building.ValidatePlacement(piece, position, rotation, player, false, out reason);
            if (!fits)
            {
                Check(false, $"colocar {id} em {target:0.0}: {reason}");
                return null;
            }
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            int before = building.count;
            if (!building.ServerBuild(piece, position, rotation, player, out reason) || building.count == before)
            {
                Check(false, $"colocar {id}: {reason}");
                return null;
            }
            StructurePiece made = building.structures[building.count - 1];
            decor[key ?? id] = made;
            return made;
        }

        static IEnumerator DecorRooms(Vector3 site)
        {
            string tier = Game.world.mapIndex.Value == 1 ? "pedra" : Game.world.mapIndex.Value == 2 ? "metal" : "madeira";
            Box(site, 4, 2, tier, false);
            Raise(tier == "pedra" ? "porta_madeira" : "porta_" + tier, site + new Vector3(-4.5f, 0f, -3f), 0f);
            Raise("batente_" + tier, site + new Vector3(0f, 0f, -1.5f), 90f);
            Raise("parede_" + tier, site + new Vector3(0f, 0f, 1.5f), 90f);
            yield return new WaitForSeconds(0.3f);
            Game.resources.ServerClearUnderStructures();
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node == null || Vector2.Distance(new Vector2(node.transform.position.x, node.transform.position.z), new Vector2(site.x, site.z)) > 17f || Game.resources.IsDepleted(node.nodeId)) continue;
                Game.resources.depletedNodes.Add(node.nodeId);
            }
            yield return new WaitForSeconds(0.5f);
            yield return Settle(site + new Vector3(-3f, 0.05f, 0f), site + new Vector3(-3f, 1f, 2.4f));
            Vector3 room = site + new Vector3(-3f, 1.75f, -0.2f);
            Put("sofa", room, site + new Vector3(-3f, 0f, 2.3f));
            Put("tapete_grande", room, site + new Vector3(-3f, 0f, 1.25f));
            Put("mesa_centro", site + new Vector3(-3f, 1.75f, -0.8f), site + new Vector3(-3f, 0f, 1f));
            Put("poltrona", site + new Vector3(-3f, 1.75f, 0.7f), site + new Vector3(-5.2f, 0f, 0.7f));
            Put("luminaria_pe", room, site + new Vector3(-5.35f, 0f, 2.3f));
            Put("quadro_grande", room, site + new Vector3(-3f, 1.75f, 2.9f));
            Put("estante_livros", site + new Vector3(-3.2f, 1.75f, -0.9f), site + new Vector3(-5.6f, 0f, -0.9f));
            Put("trofeu_cervo", site + new Vector3(-3f, 1.75f, 0.7f), site + new Vector3(-5.9f, 1.95f, 0.7f));
            Put("planta_vaso", room, site + new Vector3(-0.65f, 0f, 2.35f));
            Put("relogio_parede", site + new Vector3(-3f, 1.75f, 1.2f), site + new Vector3(-0.1f, 1.8f, 1.2f));
            Put("cortina", site + new Vector3(-1.6f, 1.75f, 0f), site + new Vector3(-1.5f, 1.6f, -2.9f));
            Put("mesa_redonda", site + new Vector3(-1.7f, 1.75f, 0.2f), site + new Vector3(-1.7f, 0f, -1.55f));
            Put("cadeira_madeira", site + new Vector3(-0.75f, 1.75f, -0.5f), site + new Vector3(-0.75f, 0f, -1.55f), -90f, "cadeira_a");
            Put("cadeira_madeira", site + new Vector3(-2.65f, 1.75f, -0.5f), site + new Vector3(-2.65f, 0f, -1.55f), 90f, "cadeira_b");
            Put("vaso_flores", site + new Vector3(-1.7f, 1.75f, 0.2f), site + new Vector3(-1.7f, 0.76f, -1.55f));
            Put("lustre", room, site + new Vector3(-3f, 3.2f, 0.4f));
            yield return Settle(site + new Vector3(2.4f, 0.05f, 0.6f), site + new Vector3(2.4f, 1f, 2.4f));
            Vector3 kitchen = site + new Vector3(2.4f, 1.75f, 0.6f);
            Put("geladeira", site + new Vector3(0.62f, 1.75f, 0.6f), site + new Vector3(0.62f, 0f, 2.4f));
            Put("balcao_cozinha", site + new Vector3(1.5f, 1.75f, 0.6f), site + new Vector3(1.52f, 0f, 2.45f));
            Put("pia_cozinha", site + new Vector3(2.45f, 1.75f, 0.6f), site + new Vector3(2.48f, 0f, 2.45f));
            Put("fogao", site + new Vector3(3.3f, 1.75f, 0.6f), site + new Vector3(3.34f, 0f, 2.45f));
            Put("prateleira_parede", kitchen, site + new Vector3(1.6f, 1.75f, 2.9f));
            Put("vaso_flores", kitchen + Vector3.up * 0.3f, site + new Vector3(1.8f, 1.77f, 2.72f), 0f, "vaso_prateleira");
            Put("guarda_louca", site + new Vector3(3.4f, 1.75f, 1.3f), site + new Vector3(5.6f, 0f, 1.3f));
            Put("mesa_madeira", site + new Vector3(2.4f, 1.75f, 1.5f), site + new Vector3(2.4f, 0f, -0.35f));
            Put("banco_madeira", site + new Vector3(2.4f, 1.75f, -2.6f), site + new Vector3(2.4f, 0f, -1.1f));
            Put("tapete_redondo", site + new Vector3(4.6f, 1.75f, 0.9f), site + new Vector3(4.65f, 0f, -0.6f));
            yield return Settle(site + new Vector3(4f, 0.05f, -1.5f), site + new Vector3(5f, 1f, -2f));
            Put("cadeira_madeira", site + new Vector3(2.05f, 1.75f, 1.4f), site + new Vector3(2.05f, 0f, 0.22f), 180f, "cadeira_c");
            Put("cadeira_madeira", site + new Vector3(2.75f, 1.75f, 1.4f), site + new Vector3(2.75f, 0f, 0.22f), 180f, "cadeira_d");
            Put("escrivaninha", site + new Vector3(4.2f, 1.75f, -0.9f), site + new Vector3(4.6f, 0f, -2.45f));
            Put("banqueta", site + new Vector3(4.2f, 1.75f, 0.6f), site + new Vector3(4.65f, 0f, -1.75f));
            Put("criado_mudo", site + new Vector3(4f, 1.75f, -0.4f), site + new Vector3(5.6f, 0f, -0.35f));
            Put("abajur", site + new Vector3(4.6f, 1.75f, -0.4f), site + new Vector3(5.62f, 0.58f, -0.38f));
            Put("quadro_pequeno", site + new Vector3(4f, 1.75f, -0.4f), site + new Vector3(5.9f, 1.75f, -0.4f));
            Put("cortina", site + new Vector3(1.5f, 1.75f, -1.5f), site + new Vector3(1.5f, 1.6f, -2.9f), 0f, "cortina_b");
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator DecorViews(Vector3 site, string period)
        {
            Vector3 up = Vector3.up * 0.05f;
            yield return Picture(period + "_sala", site + new Vector3(-0.7f, 0f, 0.3f) + up, site + new Vector3(-3.7f, 1.05f, 2f));
            yield return Picture(period + "_canto", site + new Vector3(-0.7f, 0f, 1.6f) + up, site + new Vector3(-5.5f, 1.2f, -0.2f));
            yield return Picture(period + "_mesinha", site + new Vector3(-4.6f, 0f, 0.1f) + up, site + new Vector3(-1.2f, 1.1f, -1.9f));
            yield return Picture(period + "_relogio", site + new Vector3(-2.4f, 0f, 0.3f) + up, site + new Vector3(-0.2f, 1.5f, 1.4f));
            yield return Picture(period + "_cozinha", site + new Vector3(4.4f, 0f, 0.2f) + up, site + new Vector3(1.7f, 1.1f, 2.6f));
            yield return Picture(period + "_jantar", site + new Vector3(0.6f, 0f, 1.4f) + up, site + new Vector3(4f, 0.9f, -0.6f));
            yield return Picture(period + "_escritorio", site + new Vector3(3.3f, 0f, 0.4f) + up, site + new Vector3(5.3f, 0.95f, -1.8f));
            yield return Picture(period + "_fora", Ground(site + new Vector3(1.5f, 0f, -8f)) + up, site + new Vector3(0f, 1.4f, -3f));
        }

        static IEnumerator DecorPictures()
        {
            AutoPilot5ST.FreezeEnemies();
            Vector3 site = DecorSite();
            site.y = Level(site, 8f) + 0.14f;
            yield return Night(false);
            yield return DecorRooms(site);
            yield return DecorViews(site, "dia");
            yield return DecorPoses(site);
            yield return Night(true);
            yield return DecorViews(site, "noite");
        }

        static Vector3 OpenField(float reach)
        {
            Vector3 best = DecorSite();
            float least = float.MaxValue;
            float limit = Game.terrain.islandRadius * 0.85f;
            for (float ring = 40f; ring < limit; ring += 22f)
            {
                for (int i = 0; i < 24; i++)
                {
                    Vector3 point = Ground(Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * ring);
                    if (point.y < Game.terrain.seaLevel + 1.5f || Game.pois != null && (Game.pois.IsSafeZone(point) || System.Linq.Enumerable.Any(Game.pois.pois, poi => Vector3.ProjectOnPlane(poi.position - point, Vector3.up).magnitude < poi.radius + reach + 16f))) continue;
                    float slope = 0f;
                    for (int k = 0; k < 8; k++) slope = Mathf.Max(slope, Mathf.Abs(Ground(point + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * reach).y - point.y));
                    int crowd = 0;
                    foreach (ResourceNode node in Game.terrain.resourceNodes) if (node != null && Vector3.ProjectOnPlane(node.transform.position - point, Vector3.up).magnitude < reach + 5f) crowd++;
                    if (Physics.CheckSphere(point + Vector3.up * (reach * 0.8f + slope + 1f), reach * 0.8f, Layers.groundMask, QueryTriggerInteraction.Ignore)) crowd += 8;
                    float score = slope + crowd * 3f;
                    if (score >= least) continue;
                    least = score;
                    best = point;
                }
            }
            pilot.Note($"clareira {best:0} nota {least:0.0}");
            return best;
        }

        static IEnumerator DecorShowroom()
        {
            AutoPilot5ST.FreezeEnemies();
            Vector3 site = OpenField(11f);
            site.y = Level(site, 7f) + 0.14f;
            yield return Night(false);
            yield return DecorRooms(site);
            StructurePiece power = Raise("gerador", Ground(site + new Vector3(8.4f, 0f, 1.4f)), 90f);
            ((Generator)power.device).ServerSet(42f, true);
            StructurePiece sentry = Raise("sentinela", Ground(site + new Vector3(7.6f, 0f, -3.4f)), 160f);
            Load(sentry, "metralhadora", 1);
            Load(sentry, Game.items.Find("metralhadora").weapon.ammoItem.id, 60);
            for (int i = 0; i < 4; i++) Raise("arame_farpado", Ground(site + new Vector3(2.2f + i * 3f, 0f, -7.4f)), 0f);
            player.motor.Teleport(site + new Vector3(0f, 0f, 9f), 0f);
            yield return new WaitForSeconds(2f);
            foreach (bool night in new[] { false, true })
            {
                SetClock(night, night ? 0.05f : 0.72f);
                yield return new WaitForSeconds(night ? 5f : 3f);
                string period = night ? "v_noite" : "v_dia";
                pilot.DroneShot(period + "_sala", site + new Vector3(-0.5f, 2.15f, -1.1f), site + new Vector3(-3.6f, 1.05f, 1.9f), 70f, 900f);
                pilot.DroneShot(period + "_sala2", site + new Vector3(-0.4f, 2.1f, 2.4f), site + new Vector3(-4.2f, 0.95f, -0.2f), 70f, 900f);
                pilot.DroneShot(period + "_cozinha", site + new Vector3(5.3f, 2.2f, -1.6f), site + new Vector3(2f, 0.95f, 1.6f), 70f, 900f);
                pilot.DroneShot(period + "_jantar", site + new Vector3(0.5f, 2.1f, -2.2f), site + new Vector3(3.8f, 0.9f, 1f), 70f, 900f);
                pilot.DroneShot(period + "_fora", site + new Vector3(13.5f, 4.4f, -12.5f), site + new Vector3(2.6f, 1.1f, -1.6f), 48f, 900f);
                pilot.DroneShot(period + "_sentinela", site + new Vector3(9.6f, 1.9f, -8.6f), site + new Vector3(6.4f, 1.1f, -2.4f), 52f, 900f);
                yield return null;
            }
        }

        static IEnumerator DecorPoses(Vector3 site)
        {
            foreach ((string key, Vector3 feet, Vector3 eyeAt) in new[]
            {
                ("sofa", new Vector3(-3.95f, 0.05f, 1.2f), new Vector3(-1.9f, 1.4f, 0.3f)),
                ("poltrona", new Vector3(-4.2f, 0.05f, 0.3f), new Vector3(-3.7f, 1.25f, 1.6f)),
                ("cadeira_a", new Vector3(-0.6f, 0.05f, -0.7f), new Vector3(-0.5f, 1.4f, 0.3f))
            })
            {
                yield return Settle(site + feet, decor[key].center);
                player.seat.AskSit(decor[key].furniture);
                yield return new WaitForSeconds(1.2f);
                ShowBody();
                if (player.seat.isSitting) Take("pose_" + key, site + eyeAt, player.seat.EyePoint() - Vector3.up * 0.45f, 52f);
                player.seat.ServerRise();
                yield return new WaitForSeconds(0.6f);
            }
            decor["cortina"].furniture.gathered.Value = true;
            yield return new WaitForSeconds(0.5f);
            Take("cortina_aberta", site + new Vector3(-1.9f, 1.6f, -1.2f), decor["cortina"].transform.position - Vector3.up * 0.6f, 60f);
            Take("cortina_fechada", site + new Vector3(1.9f, 1.6f, -1.2f), decor["cortina_b"].transform.position - Vector3.up * 0.6f, 60f);
            StructurePiece fridge = decor["geladeira"];
            yield return Settle(site + new Vector3(0.9f, 0.05f, 1.1f), fridge.center);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.4f);
            Take("geladeira_aberta", site + new Vector3(2f, 1.6f, 0.6f), fridge.center, 50f);
            Take("lustre_baixo", site + new Vector3(-2.2f, 1.5f, -0.6f), decor["lustre"].transform.position + Vector3.down * 0.6f, 55f);
            Take("emenda", site + new Vector3(1.4f, 1.6f, 0.4f), site + new Vector3(0.1f, 1.7f, 0.18f), 30f);
            if (Game.ui != null) Game.ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator DecorHouse()
        {
            AutoPilot5ST.FreezeEnemies();
            Vector3 site = DecorSite();
            site.y = Level(site, 8f) + 0.14f;
            yield return Night(false);
            yield return DecorRooms(site);
            int kinds = 0;
            int wanted = 0;
            var placed = new HashSet<string>();
            foreach (StructurePiece piece in decor.Values) if (piece != null) placed.Add(piece.pieceId);
            foreach (BuildPiece piece in Game.data.buildCatalog.pieces)
            {
                if (piece.group != BuildGroup.Decoration) continue;
                wanted++;
                if (placed.Contains(piece.id)) kinds++;
                else pilot.Note("não colocada: " + piece.id);
                if (CraftingGuide.RecipeFor(piece.item) < 0) Check(false, "sem receita: " + piece.id);
            }
            Check(kinds == wanted && wanted == 29, $"peças de decoração colocadas pelas regras do jogador: {kinds} de {wanted}");
            yield return DecorSit(site);
            yield return DecorUse(site);
            yield return DecorReload(site);
            yield return DecorFall(site);
            yield return DecorMenus();
        }

        static void ShowBody()
        {
            if (player.model == null) return;
            player.model.SetFirstPersonMode(false);
            player.model.SetHeadless(false);
        }

        static IEnumerator SitOn(string key, Vector3 feet, Vector3 look)
        {
            yield return Settle(feet, look);
            string prompt = player.interactor.currentPrompt;
            if (string.IsNullOrEmpty(prompt)) pilot.Note(Sight(look));
            pilot.Shot("antes_" + key);
            yield return null;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.9f);
            bool seated = player.seat.isSitting && decor[key] != null && Vector3.Distance(player.seat.posture.anchor.position, decor[key].transform.position) < 1.2f;
            Check(seated, $"sentar em {key}: aviso=\"{prompt}\" sentado={player.seat.isSitting}");
        }

        static IEnumerator Settle(Vector3 feet, Vector3 target)
        {
            GameInput.ClearSimulation();
            player.motor.Teleport(feet, AutoPilot5ST.Yaw(target - feet));
            yield return new WaitForSeconds(0.45f);
            for (int i = 0; i < 40; i++)
            {
                Ray ray = player.AimRay();
                if (Vector3.Angle(ray.direction, target - ray.origin) < 1.2f) break;
                AutoPilot5ST.Aim(player, target);
                yield return null;
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Picture(string name, Vector3 feet, Vector3 target)
        {
            yield return Settle(feet, target);
            pilot.Shot(name);
            yield return null;
        }

        static void AdoptPanels()
        {
            Camera screen = Game.pixels != null ? Game.pixels.screenCamera : null;
            if (screen == null || screen.targetTexture == null) return;
            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = screen;
                canvas.planeDistance = 5f;
            }
        }

        static string Sight(Vector3 look)
        {
            Ray ray = player.AimRay();
            RaycastHit[] seen = Physics.RaycastAll(ray, 4f, Layers.interactMask, QueryTriggerInteraction.Collide);
            System.Array.Sort(seen, (a, b) => a.distance.CompareTo(b.distance));
            var text = new System.Text.StringBuilder("sem aviso: pés ").Append(player.transform.position.ToString("0.00")).Append(" olhando ").Append(Vector3.Angle(ray.direction, look - ray.origin).ToString("0")).Append(" graus fora; ocupado=").Append(player.seat.isBusy).Append(" vê");
            foreach (RaycastHit hit in seen) text.Append(' ').Append(hit.collider.name).Append('@').Append(hit.distance.ToString("0.0"));
            return text.ToString();
        }

        static IEnumerator StandUp(string key, bool walk)
        {
            if (walk) GameInput.simulatedMove = Vector2.up;
            else GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.35f);
            GameInput.simulatedMove = Vector2.zero;
            yield return new WaitForSeconds(0.7f);
            Vector3 feet = player.transform.position;
            float floor = decor[key].transform.position.y;
            bool free = !Physics.CheckCapsule(feet + Vector3.up * 0.4f, feet + Vector3.up * 1.4f, 0.24f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            Check(!player.seat.isChaired && player.motor.isGrounded && Mathf.Abs(feet.y - floor) < 0.25f && free, $"levantar de {key} ({(walk ? "andando" : "E")}): no chão={player.motor.isGrounded} altura={feet.y - floor:0.00} livre={free}");
        }

        static IEnumerator DecorSit(Vector3 site)
        {
            Vector3 up = Vector3.up * 0.05f;
            yield return SitOn("sofa", site + new Vector3(-3.95f, 0f, 1.2f) + up, site + new Vector3(-3.4f, 0.45f, 2.3f));
            pilot.Shot("sentado_primeira");
            yield return null;
            Vector3 head = player.seat.isSitting ? player.seat.EyePoint() : player.eyePosition;
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("sentado_terceira");
            yield return null;
            ShowBody();
            Take("sentado_sofa", site + new Vector3(-1.9f, 1.5f, 0f), head - Vector3.up * 0.45f, 52f);
            Take("sentado_sofa_lado", site + new Vector3(-5f, 1.1f, 1.35f), head - Vector3.up * 0.5f, 52f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.3f);
            yield return StandUp("sofa", false);
            foreach ((string key, Vector3 feet, Vector3 look, Vector3 eyeAt) in new[]
            {
                ("poltrona", new Vector3(-4.2f, 0f, 0.3f), new Vector3(-5.2f, 0.45f, 0.7f), new Vector3(-4.5f, 1.35f, 1.7f)),
                ("cadeira_a", new Vector3(-0.6f, 0f, -0.7f), new Vector3(-0.75f, 0.47f, -1.55f), new Vector3(-0.35f, 1.4f, -0.2f)),
                ("banco_madeira", new Vector3(2.4f, 0f, -2.1f), new Vector3(2.7f, 0.45f, -1.1f), new Vector3(4.2f, 1.3f, -2.2f)),
                ("banqueta", new Vector3(3.9f, 0f, -1.4f), new Vector3(4.65f, 0.48f, -1.75f), new Vector3(3.4f, 1.2f, -0.4f))
            })
            {
                yield return SitOn(key, site + feet + up, site + look);
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(0.6f);
                ShowBody();
                if (player.seat.isSitting) Take("sentado_" + key, site + eyeAt, player.seat.EyePoint() - Vector3.up * 0.5f, 52f);
                player.cameraRig.SetThirdPerson(false);
                yield return new WaitForSeconds(0.3f);
                yield return StandUp(key, key == "poltrona");
            }
            Furniture bench = decor["banco_madeira"].furniture;
            int place = bench.FreeSeat(site + new Vector3(1.5f, 1.6f, -3.9f));
            bool outside = bench.IsWalledOff(place, site + new Vector3(1.5f, 0f, -3.9f));
            bool within = bench.IsWalledOff(place, site + new Vector3(1.5f, 0f, -2.3f));
            Check(outside && !within, $"banco visto pela janela: de fora bloqueado={outside}, de dentro bloqueado={within}");
            yield return SitOn("cadeira_b", site + new Vector3(-3.4f, 0f, -0.9f) + up, site + new Vector3(-2.65f, 0.47f, -1.55f));
            decor["cadeira_b"].ServerDestroy(false);
            yield return new WaitForSeconds(1.2f);
            Check(!player.seat.isChaired && !player.seat.isSitting && player.motor.isGrounded, $"cadeira quebrada solta quem estava sentado: sentado={player.seat.isSitting} no chão={player.motor.isGrounded}");
        }

        static IEnumerator DecorUse(Vector3 site)
        {
            Vector3 up = Vector3.up * 0.05f;
            StructurePiece curtain = decor["cortina"];
            Vector3 off = curtain.transform.position - site;
            Check(Mathf.Abs(off.x + 1.5f) < 0.02f && Mathf.Abs(off.y - 2.22f) < 0.02f && Mathf.Abs(off.z + 2.84f) < 0.03f, $"cortina encaixada na janela: {off:0.00}");
            yield return Settle(site + new Vector3(-3f, 0f, -0.9f) + up, site + new Vector3(-1.75f, 1.55f, -2.76f));
            string prompt = player.interactor.currentPrompt;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.6f);
            Check(curtain.furniture.gathered.Value && curtain.furniture.gatheredParts.activeSelf && !curtain.furniture.drawnParts.activeSelf, $"abrir a cortina com E: aviso=\"{prompt}\"");
            yield return Hold("martelo");
            foreach (string key in new[] { "sofa", "quadro_grande", "geladeira" })
            {
                StructurePiece piece = decor[key];
                Vector3 feet = piece.transform.position + piece.transform.forward * 1.9f;
                feet.y = site.y + 0.05f;
                yield return Settle(feet, piece.center);
                byte before = piece.furniture.variant.Value;
                AdoptPanels();
                yield return new WaitForSeconds(0.3f);
                pilot.Shot("martelo_" + key);
                yield return null;
                GameInput.simulatedAim = true;
                yield return new WaitForSeconds(0.3f);
                GameInput.simulatedAim = false;
                yield return new WaitForSeconds(0.9f);
                Check(piece.furniture.variant.Value == before + 1, $"martelo troca {key}: {before} -> {piece.furniture.variant.Value}");
            }
            player.inventory.RequestSelectRpc(0);
            yield return new WaitForSeconds(0.5f);
            StructurePiece fridge = decor["geladeira"];
            fridge.storage.ServerAdd(new ItemStack(Game.items.IndexOf("agua"), 2));
            yield return Settle(site + new Vector3(0.9f, 0f, 1.1f) + up, fridge.center);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.2f);
            Check(fridge.storage.inUse.Value && ContainerBase.current == fridge.storage, "geladeira abre com E");
            Take("geladeira_aberta", site + new Vector3(1.9f, 1.6f, 0.4f), fridge.center, 50f);
            if (Game.ui != null) Game.ui.CloseAll();
            yield return new WaitForSeconds(0.6f);
            yield return Settle(site + new Vector3(3.3f, 0f, 1.2f) + up, decor["fogao"].center + Vector3.up * 0.3f);
            Check(CraftingStation.IsReachable(CraftingStationKind.Campfire, player, 0f) && player.interactor.currentPrompt == "[E] Cozinhar no fogão", $"fogão cozinha: aviso=\"{player.interactor.currentPrompt}\"");
            Furniture clock = decor["relogio_parede"].furniture;
            SetClock(false, 0.75f);
            yield return new WaitForSeconds(0.5f);
            float hour = Mathf.Repeat(clock.hourHand.localEulerAngles.z, 360f);
            float minute = Mathf.Repeat(clock.minuteHand.localEulerAngles.z, 360f);
            Check(clock.timeText != null && clock.timeText.StartsWith("15:0") && Mathf.Abs(hour - 90f) < 4f && minute < 40f, $"relógio marca {clock.timeText}: ponteiro das horas {hour:0} graus, minutos {minute:0}");
            yield return Picture("relogio", site + new Vector3(-1.5f, 0f, 1.2f) + up, clock.transform.position);
        }

        static IEnumerator DecorReload(Vector3 site)
        {
            var saves = new List<StructureSave>();
            foreach (StructureSave save in Game.building.CaptureStructures())
            {
                BuildPiece piece = Game.data.buildCatalog.Find(save.pieceId);
                if (piece != null && piece.group == BuildGroup.Decoration) saves.Add(JsonUtility.FromJson<StructureSave>(JsonUtility.ToJson(save)));
            }
            foreach (StructurePiece piece in decor.Values) if (piece != null && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            decor.Clear();
            yield return new WaitForSeconds(0.5f);
            Game.building.RestoreStructures(saves);
            yield return new WaitForSeconds(18f);
            int back = 0;
            foreach (StructurePiece piece in Game.building.structures)
            {
                BuildPiece definition = piece.definition;
                if (definition == null || definition.group != BuildGroup.Decoration) continue;
                back++;
                if (!decor.ContainsKey(piece.pieceId)) decor[piece.pieceId] = piece;
            }
            StructurePiece sofa = decor.TryGetValue("sofa", out StructurePiece found) ? found : null;
            bool open = false;
            foreach (StructurePiece piece in Game.building.structures) if (piece.furniture != null && piece.furniture.opens && piece.furniture.gathered.Value) open = true;
            Check(back == saves.Count, $"salvar e carregar: {back} de {saves.Count} peças continuam no lugar depois de 18 s");
            Check(sofa != null && sofa.furniture.variant.Value == 1 && open && decor.ContainsKey("geladeira") && !decor["geladeira"].storage.isEmpty, "cor, cortina aberta e conteúdo da geladeira voltam do save");
        }

        static IEnumerator DecorFall(Vector3 site)
        {
            StructurePiece painting = decor["trofeu_cervo"];
            StructurePiece holder = null;
            foreach (RaycastHit hit in Physics.RaycastAll(painting.transform.position + painting.transform.forward * 0.1f, -painting.transform.forward, 0.4f, Layers.structureMask, QueryTriggerInteraction.Ignore))
            {
                StructurePiece owner = hit.collider.GetComponentInParent<StructurePiece>();
                if (owner != null && owner.kind == PieceKind.Wall) holder = owner;
            }
            string held = holder != null ? holder.pieceId : "nada";
            if (holder != null && holder != painting) holder.ServerDestroy(false);
            float began = Time.time;
            while (Time.time - began < 9f && painting != null && painting.isAlive) yield return null;
            Check(holder != null && holder != painting && (painting == null || !painting.isAlive), $"sem a parede o troféu cai: preso em {held}, caiu em {Time.time - began:0.0} s, apoio={(painting != null ? Game.building.HasSupport(painting) : false)}");
            StructurePiece table = decor["mesa_centro"];
            ushort item = Game.items.IndexOf("mesa_centro");
            int had = player.inventory.model.Count(item);
            yield return Settle(site + new Vector3(-3f, 0.05f, -0.3f), table.center);
            bool taken = Game.building.ServerDemolish(table, player, out string reason);
            yield return new WaitForSeconds(0.4f);
            Check(taken && player.inventory.model.Count(item) == had + 1, $"recolher a mesa devolve o item: {reason}");
        }

        static IEnumerator DecorMenus()
        {
            if (Game.ui == null || Game.ui.headless) yield break;
            foreach (string id in new[] { "sofa", "abajur", "quadro_grande", "tapete_grande" }) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("madeira"), 60));
            yield return new WaitForSeconds(0.5f);
            Game.ui.OpenBuildMenu();
            yield return new WaitForSeconds(0.4f);
            Game.ui.buildMenu.SelectTab(4);
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("menu_decoracao");
            yield return new WaitForSeconds(0.4f);
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.5f);
            Game.ui.OpenRecipe(Game.items.Find("poltrona"));
            yield return new WaitForSeconds(1f);
            pilot.Shot("receita_poltrona");
            yield return new WaitForSeconds(0.4f);
            CraftingScreen crafting = Object.FindAnyObjectByType<CraftingScreen>();
            if (crafting != null)
            {
                crafting.PickCategory((int)CraftingCategory.Decoration);
                yield return new WaitForSeconds(0.6f);
                pilot.Shot("fabricar_decoracao");
                yield return new WaitForSeconds(0.4f);
            }
            Game.ui.CloseAll();
        }

        static IEnumerator DecorShared()
        {
            if (!Game.isHost)
            {
                yield return DecorGuest();
                yield break;
            }
            Vector3 site = DecorSite();
            site.y = Level(site, 6f) + 0.14f;
            Box(site, 3, 1, "madeira", false);
            yield return new WaitForSeconds(0.5f);
            decor["sofa"] = Raise("sofa", site + new Vector3(1f, 0f, 0.9f), 180f);
            decor["cortina"] = Raise("cortina", site + new Vector3(0f, 2.22f, -1.34f), 0f);
            decor["sofa"].furniture.variant.Value = 3;
            yield return Settle(site + new Vector3(1.4f, 0.05f, -0.4f), decor["sofa"].center);
            player.seat.AskSit(decor["sofa"].furniture);
            yield return new WaitForSeconds(1f);
            Check(player.seat.isSitting, "anfitrião senta antes de o convidado entrar");
            float begin = Time.time;
            PlayerAgent guest = null;
            while (Time.time - begin < 90f && guest == null)
            {
                foreach (PlayerAgent agent in Game.players) if (agent != player && agent.IsSpawned) guest = agent;
                yield return null;
            }
            if (guest == null)
            {
                Check(false, "convidado não entrou");
                yield break;
            }
            guest.vitals.godMode = true;
            while (guest != null && !guest.isIdentified) yield return null;
            yield return new WaitForSeconds(1f);
            StructurePiece fridge = Game.building.ServerSpawnFor(Game.data.buildCatalog.Find("geladeira"), site + new Vector3(-3.6f, 0f, 0.9f), Quaternion.Euler(0f, 180f, 0f), guest);
            fridge.storage.ServerAdd(new ItemStack(Game.items.IndexOf("agua"), 2));
            foreach (string id in new[] { "cadeira_madeira", "martelo" }) guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            bool sat = false;
            bool stood = false;
            Vector3 hips = Vector3.zero;
            for (float left = 100f; left > 0f && !(sat && stood && decor["cortina"].furniture.gathered.Value); left -= Time.deltaTime)
            {
                if (guest == null) break;
                if (!sat && !guest.seat.isBusy && Vector3.Distance(guest.transform.position, site + new Vector3(0.6f, 0f, -0.5f)) > 1.2f && Mathf.Repeat(left, 3f) < Time.deltaTime) guest.ServerTeleport(site + new Vector3(0.6f, 0.05f, -0.5f), 20f);
                if (guest.seat.isSitting && !sat)
                {
                    yield return new WaitForSeconds(1.5f);
                    sat = guest.seat.isSitting;
                    hips = guest.transform.position + Vector3.up * PlayerSeat.hipDrop;
                    Check(sat && Vector3.Distance(hips, guest.seat.posture.anchor.position) < 0.05f, $"anfitrião vê o convidado sentado: distância {Vector3.Distance(hips, guest.seat.posture.anchor.position):0.00}");
                }
                if (sat && !guest.seat.isChaired) stood = true;
                yield return null;
            }
            Check(sat && stood, $"convidado sentou={sat} e levantou={stood}");
            Check(decor["cortina"].furniture.gathered.Value, "convidado abriu a cortina");
            StructurePiece chair = null;
            bool opened = false;
            for (float left = 45f; left > 0f && !(chair != null && chair.furniture.variant.Value == 1 && opened) && guest != null; left -= Time.deltaTime)
            {
                foreach (StructurePiece piece in Game.building.structures) if (piece.pieceId == "cadeira_madeira") chair = piece;
                opened |= fridge.storage.inUse.Value;
                yield return null;
            }
            Check(chair != null && chair.ownerDisplayName == (guest != null ? guest.displayName : "") && chair.furniture.variant.Value == 1, $"cadeira do convidado no anfitrião: dono={(chair != null ? chair.ownerDisplayName : "nenhum")} cor={(chair != null ? chair.furniture.variant.Value : -1)}");
            Check(opened, "anfitrião vê a geladeira do convidado aberta");
            yield return new WaitForSeconds(6f);
        }

        static IEnumerator DecorGuest()
        {
            Furniture sofa = null;
            Furniture curtain = null;
            while (sofa == null || curtain == null)
            {
                foreach (StructurePiece piece in Game.building.structures)
                {
                    if (piece.pieceId == "sofa") sofa = piece.furniture;
                    if (piece.pieceId == "cortina") curtain = piece.furniture;
                }
                yield return new WaitForSeconds(0.3f);
            }
            while (Vector3.Distance(player.transform.position, sofa.transform.position) > 3f) yield return new WaitForSeconds(0.2f);
            yield return new WaitForSeconds(1.5f);
            MeshFilter cloth = sofa.skins[0].filter;
            Check(sofa.variant.Value == 3 && cloth.sharedMesh == sofa.skins[0].meshes[3], $"quem entra depois vê a cor certa: {sofa.variant.Value}");
            PlayerAgent seated = null;
            foreach (PlayerAgent agent in Game.players) if (agent != player && agent.seat != null && agent.seat.isSitting) seated = agent;
            float drift = seated != null ? Vector3.Distance(seated.transform.position + Vector3.up * PlayerSeat.hipDrop, seated.seat.posture.anchor.position) : -1f;
            Check(seated != null && drift < 0.05f, $"quem entra depois vê o anfitrião sentado: distância {drift:0.00}");
            player.seat.AskSit(sofa);
            yield return new WaitForSeconds(2.5f);
            Check(player.seat.isSitting, "convidado se vê sentado");
            GameInput.SimulatePress(GameButton.Jump);
            yield return new WaitForSeconds(1.2f);
            Check(!player.seat.isChaired && player.motor.isGrounded, $"convidado levantou: no chão={player.motor.isGrounded}");
            curtain.AskOpening();
            yield return new WaitForSeconds(1f);
            Check(curtain.gathered.Value, "cortina aberta para o convidado");
            Vector3 site = sofa.transform.position - new Vector3(1f, 0f, 0.9f);
            Vector3 feet = site + new Vector3(-1.6f, 0.05f, 0.2f);
            ushort chairItem = Game.items.IndexOf("cadeira_madeira");
            yield return Hold("cadeira_madeira");
            yield return Settle(feet, site + new Vector3(-2.4f, 0f, -0.5f));
            bool placed = player.buildTool.PlaceCurrent();
            yield return new WaitForSeconds(1.5f);
            StructurePiece chair = null;
            StructurePiece fridge = null;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.pieceId == "cadeira_madeira") chair = piece;
                if (piece.pieceId == "geladeira") fridge = piece;
            }
            Check(placed && chair != null && player.inventory.model.Count(chairItem) == 0, $"convidado coloca a cadeira: pediu={placed} existe={chair != null} sobrou={player.inventory.model.Count(chairItem)}");
            if (chair != null)
            {
                yield return Hold("martelo");
                yield return Settle(feet, chair.center);
                GameInput.simulatedAim = true;
                yield return new WaitForSeconds(0.3f);
                GameInput.simulatedAim = false;
                yield return new WaitForSeconds(1f);
                Check(chair.furniture.variant.Value == 1, $"convidado troca a cor com o martelo: {chair.furniture.variant.Value}");
            }
            if (fridge != null)
            {
                player.inventory.RequestSelectRpc(0);
                yield return Settle(site + new Vector3(-3.6f, 0.05f, -0.7f), fridge.center);
                string prompt = player.interactor.currentPrompt;
                GameInput.SimulatePress(GameButton.Interact);
                yield return new WaitForSeconds(1.5f);
                Check(ContainerBase.current == fridge.storage, $"convidado abre a geladeira: aviso=\"{prompt}\"");
                if (Game.ui != null) Game.ui.CloseAll();
            }
            yield return new WaitForSeconds(6f);
        }
    }
}
