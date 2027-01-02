using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot87DOM
    {
        static bool started;
        static int passed;
        static int failed;
        static Vector3 floor;
        static bool house;
        static Material plaster;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            started = false;
            passed = failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("domFotos", (pilot, player, t) => Drive(pilot, player, t, Photos));
            AutoPilot.RegisterMode("domFilme", (pilot, player, t) => Drive(pilot, player, t, Film));
            AutoPilot.RegisterMode("domProva", (pilot, player, t) => Drive(pilot, player, t, Prove));
            AutoPilot.RegisterMode("domRede", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? Host : Guest));
            AutoPilot.ShareMode("domRede");
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> routine)
        {
            if (t < 2f || started) return;
            started = true;
            pilot.Once("timeout");
            pilot.StartCoroutine(routine(pilot, player));
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void End(AutoPilot pilot)
        {
            pilot.Note("DOM total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static bool Flag(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static void Slab(Vector3 center, Vector3 size, Color color)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "ProvaDom";
            block.layer = Layers.world;
            block.transform.position = floor + center;
            block.transform.localScale = size;
            if (plaster == null) plaster = new Material(Game.localPlayer.GetComponentInChildren<CharacterModel>(true).heldMaterial) { mainTexture = null };
            var own = new Material(plaster);
            own.SetColor("_BaseColor", color);
            block.GetComponent<Renderer>().sharedMaterial = own;
        }

        static void Arena()
        {
            house = Flag("-domCasa") && PieceHooks.TryFind(MafiaRules.bossHook, out _);
            if (house)
            {
                PieceHooks.TryFind(MafiaRules.bossHook, out PieceHooks.Hook hook);
                floor = hook.position;
                return;
            }
            Vector3 spot = Game.pois.bossArena;
            float top = 0f;
            for (int x = -4; x <= 4; x++) for (int z = -3; z <= 5; z++) top = Mathf.Max(top, Game.terrain.GetHeight(spot.x + x * 4f, spot.z + z * 4f));
            floor = new Vector3(spot.x, top + 0.8f, spot.z);
            Color wood = new Color(0.36f, 0.22f, 0.14f);
            Color wall = new Color(0.45f, 0.13f, 0.16f);
            Slab(new Vector3(0f, -0.25f, 3f), new Vector3(24f, 0.5f, 28f), wood);
            Slab(new Vector3(0f, 1.6f, -2.2f), new Vector3(12f, 3.2f, 0.3f), wall);
            Slab(new Vector3(-6f, 1.6f, 2.8f), new Vector3(0.3f, 3.2f, 10f), wall);
            Slab(new Vector3(6f, 1.6f, -0.2f), new Vector3(0.3f, 3.2f, 4f), wall);
            Slab(new Vector3(6f, 1.6f, 5.7f), new Vector3(0.3f, 3.2f, 5.2f), wall);
            Slab(new Vector3(-3.4f, 1.6f, 8f), new Vector3(5.2f, 3.2f, 0.3f), wall);
            Slab(new Vector3(3.4f, 1.6f, 8f), new Vector3(5.2f, 3.2f, 0.3f), wall);
            Slab(new Vector3(-4.4f, 0.45f, 5.6f), new Vector3(1.4f, 0.9f, 0.7f), wood);
            Slab(new Vector3(4.2f, 0.45f, 4.8f), new Vector3(0.8f, 0.9f, 1.6f), wood);
            Slab(new Vector3(2.5f, 0.4f, 12f), new Vector3(2f, 0.8f, 1f), wood);
            Slab(new Vector3(9f, 0.4f, 6f), new Vector3(1f, 0.8f, 2f), wood);
            Physics.SyncTransforms();
        }

        static Vector3 At(float x, float z)
        {
            if (!house) return floor + new Vector3(x, 0.1f, z);
            PieceHooks.TryFind(MafiaRules.bossHook, out PieceHooks.Hook hook);
            return hook.position + Quaternion.Euler(0f, hook.yaw, 0f) * new Vector3(x, 0.1f, z);
        }

        static float Yaw()
        {
            if (!house) return 0f;
            PieceHooks.TryFind(MafiaRules.bossHook, out PieceHooks.Hook hook);
            return hook.yaw;
        }

        static void Put(PlayerAgent player, float x, float z)
        {
            Vector3 point = At(x, z);
            Vector3 way = floor - point;
            player.ServerTeleport(point, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
        }

        static void Noon(float part)
        {
            WorldState world = Game.world;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - part * world.dayLength.Value;
        }

        static IEnumerator Place(System.Action<EnemyBehaviourDom> found)
        {
            Enemy enemy = Game.bosses.domBody != null && Game.bosses.domBody.isAlive ? Game.bosses.domBody : Game.bosses.ServerPlaceDom(At(0f, 0f), Yaw());
            yield return new WaitForSeconds(1.2f);
            found(enemy != null ? enemy.special as EnemyBehaviourDom : null);
        }

        static IEnumerator Until(System.Func<bool> done, float seconds, PlayerAgent player = null)
        {
            for (float t = 0f; t < seconds && !done(); t += Time.deltaTime)
            {
                if (player != null && player.vitals != null && player.vitals.health.Value < 60f) player.vitals.health.Value = 100f;
                yield return null;
            }
        }

        static void Portrait(AutoPilot pilot, EnemyBehaviourDom dom, string name, float angle, float height, float away, float target, float view = 34f)
        {
            Vector3 center = dom.transform.position + Vector3.up * target;
            Vector3 way = Quaternion.Euler(0f, dom.transform.eulerAngles.y + angle, 0f) * Vector3.forward;
            pilot.DroneShot(name, center + way * away + Vector3.up * height, center, view, 600f);
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            Arena();
            Noon(Flag("-noite") ? 1.4f : 0.45f);
            player.vitals.godMode = true;
            Put(player, 0f, house ? 5f : 6.6f);
            yield return new WaitForSeconds(4f);
            EnemyBehaviourDom dom = null;
            yield return Place(found => dom = found);
            if (dom == null)
            {
                Check(pilot, false, "sem prefab do Dom nesta build");
                End(pilot);
                yield break;
            }
            dom.wantedRefuge = "dom_sacada";
            dom.ServerSit(At(0f, 0f), Yaw());
            yield return new WaitForSeconds(0.9f);
            Portrait(pilot, dom, "01_sentado", 28f, 0.75f, 3.9f, 1f);
            Portrait(pilot, dom, "02_rosto", 12f, 0.02f, 1.25f, 1.42f);
            Portrait(pilot, dom, "03_lado", 88f, 0.4f, 3.6f, 0.9f);
            yield return Until(() => dom.phase.Value == EnemyBehaviourDom.talking, 5f);
            yield return new WaitForSeconds(0.8f);
            Portrait(pilot, dom, "04_fala", -20f, 0.2f, 2.3f, 1.2f);
            dom.Wake(player);
            yield return Until(() => dom.tableDown, 4f);
            yield return new WaitForSeconds(0.12f);
            Portrait(pilot, dom, "05_mesa_vira", 40f, 1f, 5f, 0.9f, 40f);
            yield return new WaitForSeconds(0.9f);
            Portrait(pilot, dom, "06_em_pe", 24f, 0.3f, 3.2f, 1f);
            Portrait(pilot, dom, "07_costas", 200f, 0.6f, 3.2f, 1f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.aiming, 0.5f, "08_revolver", 40f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.reloading, 0.4f, "09_recarrega", 10f);
            dom.self.health.Value = dom.self.healthMax.Value * 0.69f;
            dom.self.ApplyDamage(new DamageInfo(dom.self.healthMax.Value * 0.02f, dom.self.center, Vector3.forward, DamageSource.Fall));
            yield return Shoot(pilot, dom, EnemyBehaviourDom.whistling, 0.6f, "10_assobio", 25f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.sweepAim, 0.6f, "11_tambor", 45f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.sweeping, 0.5f, "12_rajada", 60f);
            dom.self.health.Value = dom.self.healthMax.Value * 0.35f;
            dom.self.ApplyDamage(new DamageInfo(dom.self.healthMax.Value * 0.02f, dom.self.center, Vector3.forward, DamageSource.Fall));
            yield return Shoot(pilot, dom, EnemyBehaviourDom.smoking, 1.2f, "13_fumaca", 30f, 6f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.fleeing, 0.7f, "14_foge", 60f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.drawing, 0.35f, "15_casaco", 40f);
            player.ServerTeleport(dom.transform.position + dom.transform.forward * 2f + Vector3.up * 0.1f, dom.transform.eulerAngles.y + 180f);
            yield return new WaitForSeconds(1f);
            Portrait(pilot, dom, "15b_sacada", 35f, 0.7f, 4.4f, 1f, 50f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.slashWind, 0.35f, "16_espada_arma", 30f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.slashing, 0.05f, "17_espada", 40f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.lungeWind, 0.5f, "18_estocada_arma", 60f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.lunging, 0.12f, "19_estocada", 80f);
            yield return Shoot(pilot, dom, EnemyBehaviourDom.tired, 0.6f, "20_cansado", 20f);
            Portrait(pilot, dom, "21_rosto_fase3", 15f, 0f, 1.2f, 1.62f);
            pilot.Shot("22_tela");
            yield return new WaitForSeconds(0.5f);
            dom.self.ServerKill();
            yield return new WaitForSeconds(2.2f);
            Portrait(pilot, dom, "23_queda", 60f, 1.6f, 3.6f, 0.5f);
            Check(pilot, true, "fotos feitas");
            End(pilot);
        }

        static IEnumerator Shoot(AutoPilot pilot, EnemyBehaviourDom dom, byte phase, float after, string name, float angle, float away = 3.6f)
        {
            yield return Until(() => dom.phase.Value == phase, 26f);
            if (dom.phase.Value != phase)
            {
                pilot.Note("sem a fase " + phase + " para " + name);
                yield break;
            }
            yield return new WaitForSeconds(after);
            Portrait(pilot, dom, name, angle, 0.45f, away, 1f, 40f);
        }

        static IEnumerator Film(AutoPilot pilot, PlayerAgent player)
        {
            Arena();
            Noon(0.45f);
            player.vitals.godMode = true;
            Put(player, 0f, 6.4f);
            yield return new WaitForSeconds(4f);
            EnemyBehaviourDom dom = null;
            yield return Place(found => dom = found);
            if (dom == null) yield break;
            AutoPilotFilme film = AutoPilotFilme.Begin(pilot, "dom", 30, true, 1600, 900);
            yield return film.Ready();
            for (float t = 0f; t < 34f; t += Time.deltaTime)
            {
                Vector3 way = dom.transform.position + Vector3.up * 1.2f - player.eyePosition;
                player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Asin(way.normalized.y) * Mathf.Rad2Deg);
                if (t > 14f && dom.stage.Value == 1) Bite(dom, 0.67f);
                if (t > 24f && dom.stage.Value == 2) Bite(dom, 0.33f);
                yield return null;
            }
            film.End();
            yield return new WaitForSeconds(1f);
            End(pilot);
        }

        static void Bite(EnemyBehaviourDom dom, float share)
        {
            dom.self.health.Value = dom.self.healthMax.Value * (share + 0.02f);
            dom.self.ApplyDamage(new DamageInfo(dom.self.healthMax.Value * 0.2f, dom.self.center, Vector3.forward, DamageSource.Fall));
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            Arena();
            Noon(0.4f);
            Put(player, 0f, house ? 5f : 6.6f);
            yield return new WaitForSeconds(4f);
            EnemyBehaviourDom dom = null;
            yield return Place(found => dom = found);
            Check(pilot, dom != null, "Dom nasce no gancho");
            if (dom == null)
            {
                End(pilot);
                yield break;
            }
            Check(pilot, dom.showsTable && !dom.tableDown, "mesa e poltrona no lugar");
            yield return Until(() => dom.phase.Value == EnemyBehaviourDom.talking, 4f, player);
            Check(pilot, dom.phase.Value == EnemyBehaviourDom.talking && !dom.isFighting, "educado antes de brigar");
            yield return Until(() => dom.tableDown, 8f, player);
            Check(pilot, dom.tableDown && dom.isFighting, "sem disfarce ele vira a mesa");
            float before = player.vitals.health.Value;
            float lowest = before;
            for (float t = 0f; t < 12f; t += Time.deltaTime)
            {
                lowest = Mathf.Min(lowest, player.vitals.health.Value);
                if (player.vitals.health.Value < 40f) player.vitals.health.Value = 100f;
                yield return null;
            }
            Check(pilot, lowest < before - 5f, $"revolver acerta quem fica parado (menor vida {lowest:0})");
            Bite(dom, 0.67f);
            Check(pilot, dom.stage.Value == 2 && dom.self.health01 > 0.6f, $"fase 2 com {dom.self.health01:0.00} da vida, sem pular");
            yield return Until(() => dom.helperCount >= 2, 12f, player);
            Check(pilot, dom.helperCount >= 2, "dois capangas chegam: " + dom.helperCount);
            yield return Until(() => dom.phase.Value == EnemyBehaviourDom.sweeping, 20f, player);
            Check(pilot, dom.phase.Value == EnemyBehaviourDom.sweeping, "varre a sala com o tambor");
            var seen = new HashSet<byte>();
            float still = 0f;
            float longest = 0f;
            int stuckBefore = dom.unstuckCount;
            for (float t = 0f; t < 45f; t += Time.deltaTime)
            {
                seen.Add(dom.phase.Value);
                if (Mathf.Repeat(t, 9f) < Time.deltaTime) Put(player, new[] { 0f, 4.5f, -4.5f, 2f, 0f }[(int)(t / 9f) % 5], new[] { 6.5f, 3f, 3.4f, 10.5f, 5f }[(int)(t / 9f) % 5]);
                if (player.vitals.health.Value < 60f) player.vitals.health.Value = 100f;
                still = dom.phase.Value == EnemyBehaviourDom.ready && dom.self.planarSpeed < 0.2f ? still + Time.deltaTime : 0f;
                longest = Mathf.Max(longest, still);
                yield return null;
            }
            Check(pilot, longest < 6f, $"anda pelas salas: maior parada {longest:0.0} s, sumiu {dom.unstuckCount - stuckBefore} vez(es) por travar, fases vistas {seen.Count}");
            Vector3 from = dom.transform.position;
            Bite(dom, 0.33f);
            Check(pilot, dom.stage.Value == 3, "fase 3");
            yield return Until(() => dom.phase.Value == EnemyBehaviourDom.fleeing, 8f, player);
            bool ran = dom.phase.Value == EnemyBehaviourDom.fleeing;
            yield return Until(() => dom.coatOff, 22f, player);
            Check(pilot, ran && dom.coatOff && Vector3.Distance(from, dom.transform.position) > 3f, $"foge {Vector3.Distance(from, dom.transform.position):0.0} m e larga o casaco");
            seen.Clear();
            for (float t = 0f; t < 40f; t += Time.deltaTime)
            {
                seen.Add(dom.phase.Value);
                if (Mathf.Repeat(t, 8f) < Time.deltaTime) player.ServerTeleport(dom.transform.position + dom.transform.forward * 2.4f + Vector3.up * 0.1f, 0f);
                if (player.vitals.health.Value < 60f) player.vitals.health.Value = 100f;
                yield return null;
            }
            Check(pilot, seen.Contains(EnemyBehaviourDom.slashing), "corta com a bengala-espada");
            Check(pilot, seen.Contains(EnemyBehaviourDom.lunging) || seen.Contains(EnemyBehaviourDom.firing), "estocada ou escopeta");
            Check(pilot, seen.Contains(EnemyBehaviourDom.tired), "cansa e abre a guarda");
            int day = Game.world.day.Value;
            dom.self.ServerKill();
            yield return new WaitForSeconds(1.5f);
            int key = 0;
            int coins = 0;
            foreach (BossChest chest in Object.FindObjectsByType<BossChest>())
            {
                InventorySave saved = chest.ServerCapture();
                string text = JsonUtility.ToJson(saved);
                if (text.Contains(MafiaRules.vaultKeyId)) key++;
                if (text.Contains("coin")) coins++;
            }
            Check(pilot, key == 1 && coins >= 1, $"bau com chave ({key}) e moedas ({coins})");
            Check(pilot, Game.bosses.domReturnDay == day + 3 && dom.helperCount == 0, "volta em tres dias, capangas dispensados");
            string state = Game.bosses.CaptureState();
            Game.bosses.RestoreState(state);
            Check(pilot, Game.bosses.domReturnDay == day + 3, "o save guarda o dia da volta");
            End(pilot);
        }

        static string Describe(EnemyBehaviourDom dom) => $"fase={dom.stage.Value} mesa={dom.tableDown} casaco={!dom.coatOff} mao={dom.hold.Value} vida={dom.self.health01:0.00} lugar={dom.transform.position:F1} mesaEm={dom.tableTransform.position:F1}";

        static IEnumerator Host(AutoPilot pilot, PlayerAgent player)
        {
            Arena();
            Put(player, 0f, 6.6f);
            yield return new WaitForSeconds(3f);
            EnemyBehaviourDom dom = null;
            yield return Place(found => dom = found);
            Check(pilot, dom != null, "Dom na rede");
            if (dom == null)
            {
                End(pilot);
                yield break;
            }
            dom.Wake(player);
            yield return Until(() => dom.tableDown, 4f, player);
            yield return new WaitForSeconds(1.5f);
            Bite(dom, 0.67f);
            float limit = Time.time + 90f;
            while (Game.players.Count < 2 && Time.time < limit)
            {
                if (player.vitals.health.Value < 60f) player.vitals.health.Value = 100f;
                yield return null;
            }
            Check(pilot, Game.players.Count >= 2, "convidado entrou no meio da luta");
            yield return Until(() => false, 6f, player);
            foreach (PlayerAgent other in Game.players) if (other != player) other.ServerTeleport(At(1.5f, 6.4f), 180f);
            for (int i = 0; i < 4; i++)
            {
                pilot.Note("REDE dono " + Describe(dom));
                yield return Until(() => false, 3f, player);
            }
            Bite(dom, 0.33f);
            yield return Until(() => dom.coatOff, 25f, player);
            yield return Until(() => false, 6f, player);
            pilot.Note("REDE dono " + Describe(dom));
            dom.self.ServerKill();
            yield return new WaitForSeconds(8f);
            End(pilot);
        }

        static IEnumerator Guest(AutoPilot pilot, PlayerAgent player)
        {
            Arena();
            float limit = Time.time + 40f;
            while (EnemyBehaviourDom.current == null && Time.time < limit) yield return null;
            EnemyBehaviourDom dom = EnemyBehaviourDom.current;
            Check(pilot, dom != null, "convidado ve o Dom");
            if (dom == null)
            {
                End(pilot);
                yield break;
            }
            yield return new WaitForSeconds(2f);
            Check(pilot, dom.tableDown && dom.shownFlip > 0.95f && dom.showsTable, "quem entra depois ve a mesa virada");
            Check(pilot, dom.stage.Value == 2 && dom.hold.Value == 2, "e a metralhadora na mao, fase " + dom.stage.Value);
            for (int i = 0; i < 4; i++)
            {
                pilot.Note("REDE convidado " + Describe(dom));
                yield return new WaitForSeconds(3f);
            }
            yield return Until(() => dom == null || dom.coatOff, 40f);
            Check(pilot, dom != null && dom.coatOff && dom.coat != null, "convidado ve a fase 3");
            yield return new WaitForSeconds(2f);
            Check(pilot, dom != null && !dom.coat.gameObject.activeSelf, "o casaco sumiu tambem no convidado");
            yield return Until(() => dom == null || !dom.self.isAlive, 25f);
            Check(pilot, dom == null || !dom.self.isAlive, "convidado ve a queda");
            End(pilot);
        }
    }
}
