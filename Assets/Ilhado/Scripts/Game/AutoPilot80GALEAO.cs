using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80GALEAO
    {
        static float strongest;
        static int blows;

        public static void Register()
        {
            AutoPilot.RegisterMode("galeao80", (pilot, player, t) =>
            {
                if (t < 4f || !pilot.Once("galeao80")) return;
                pilot.Once("timeout");
                pilot.StartCoroutine(Run(pilot, player));
            });
            AutoPilot.RegisterMode("galeao80Rede", (pilot, player, t) =>
            {
                if (t < 3f || !pilot.Once("galeao80Rede")) return;
                pilot.Once("timeout");
                pilot.StartCoroutine(Game.isHost ? NetHost(pilot, player) : NetGuest(pilot, player));
            });
            AutoPilot.ShareMode("galeao80Rede");
        }

        static IEnumerator NetHost(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            float limit = Time.time + 60f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            PlayerAgent guest = null;
            foreach (PlayerAgent one in Game.players) if (one != player) guest = one;
            if (guest == null)
            {
                pilot.Note("FALHA convidado não chegou");
                pilot.Leave();
                yield break;
            }
            yield return new WaitForSeconds(3f);
            Vector3 arena = Game.pois.bossArena;
            Stand(player, arena + new Vector3(-110f, 0f, 40f), arena);
            float settled = 0f;
            limit = Time.time + 120f;
            float again = 0f;
            while (settled < 4f && Time.time < limit)
            {
                Vector3 post = arena + new Vector3(0f, 0f, 14f);
                bool near = BossBase.PlanarDistance(guest.transform.position, post) < 4f && guest.isAlive;
                settled = near ? settled + Time.deltaTime : 0f;
                if (!near && Time.time > again)
                {
                    again = Time.time + 3f;
                    Stand(guest, post, arena);
                }
                yield return null;
            }
            pilot.Note($"{(settled >= 4f ? "OK" : "FALHA")} convidado chegou à arena");
            foreach (string move in new[] { "bordada", "ancora", "abordagem", "redemoinho" })
            {
                Stand(guest, arena + new Vector3(0f, 0f, move == "ancora" ? 24f : 14f), arena);
                yield return new WaitForSeconds(0.6f);
                GaleaoMaldito boss = Summon(arena);
                if (boss == null) continue;
                boss.drill = "nada";
                if (move == "redemoinho") boss.ServerSetHealth01(0.45f);
                while (boss.isIntro) yield return null;
                boss.drill = move;
                float lowest = guest.vitals.health.Value;
                float highest = 0f;
                Vector3 from = guest.transform.position;
                float moved = 0f;
                float end = Time.time + (move == "redemoinho" ? 24f : 15f);
                float before = guest.vitals.health.Value;
                while (Time.time < end && boss.isAlive)
                {
                    yield return null;
                    float now = guest.vitals.health.Value;
                    if (now < before - 0.5f) highest = Mathf.Max(highest, before - now);
                    lowest = Mathf.Min(lowest, now);
                    before = now;
                    moved = Mathf.Max(moved, BossBase.PlanarDistance(from, guest.transform.position));
                    if (now < 60f)
                    {
                        guest.vitals.ServerHeal(1000f);
                        before = guest.vitals.health.Value;
                    }
                }
                pilot.Note($"{(highest > 3f ? "OK" : "FALHA")} {move}: convidado parado levou até {highest:0} por golpe e foi arrastado {moved:0.0} m");
                boss.ServerVanish();
                yield return new WaitForSeconds(1f);
            }
            DebugCheats.Give(guest, "reliquia_galeao_maldito", 1);
            yield return new WaitForSeconds(4f);
            Vector3 spot = Floor(arena + new Vector3(0f, 0f, 24f), 0.3f);
            Stand(guest, spot, spot + Vector3.forward * 9f);
            Enemy prey = Game.enemies.ServerSpawn("brutamonte", Floor(spot + Vector3.forward * 9f, 0f), 30f);
            yield return new WaitForSeconds(1f);
            for (int i = 0; i < WeaponController.cannonEvery && prey != null; i++)
            {
                DamageSystem.Apply(prey, new DamageInfo(20f, prey.transform.position + Vector3.up, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, guest.OwnerClientId, 0));
                yield return new WaitForSeconds(0.12f);
            }
            float health = prey != null ? prey.health.Value : 0f;
            yield return new WaitForSeconds(2f);
            float hurt = prey != null ? health - prey.health.Value : 0f;
            pilot.Note($"{(guest.stats.Has(StatId.GhostCannon) && guest.weapon.ghostCannonShots == 1 && hurt >= 59f ? "OK" : "FALHA")} relíquia do convidado: canhão {guest.stats.Get(StatId.GhostCannon):0}, disparos {guest.weapon.ghostCannonShots}, dano {hurt:0}");
            yield return new WaitForSeconds(4f);
            pilot.Leave();
        }

        static IEnumerator NetGuest(AutoPilot pilot, PlayerAgent player)
        {
            var states = new SortedSet<byte>();
            var marks = new Dictionary<BossTelegraphShape, int>();
            BossFx.telegraphShown += data =>
            {
                marks.TryGetValue(data.shape, out int known);
                marks[data.shape] = known + 1;
            };
            int undertows = 0;
            BossFx.shockwaveShown += (center, max, speed) => undertows += speed < 0f ? 1 : 0;
            GameEvents.localDamaged += info =>
            {
                strongest = Mathf.Max(strongest, info.amount);
                blows++;
            };
            float farthest = 0f;
            bool dressed = false;
            bool counted = false;
            float started = Time.time;
            while (Time.time - started < 260f && Unity.Netcode.NetworkManager.Singleton != null && Unity.Netcode.NetworkManager.Singleton.IsListening)
            {
                yield return null;
                for (int i = 0; i < BossBase.all.Count; i++)
                {
                    if (!(BossBase.all[i] is GaleaoMaldito boss)) continue;
                    states.Add(boss.animState.Value);
                    if (boss.anchor != null && boss.anchor.gameObject.activeSelf) farthest = Mathf.Max(farthest, BossBase.PlanarDistance(boss.anchor.transform.position, boss.transform.position));
                }
                if (!dressed && player != null && player.inventory != null && player.inventory.ServerCount(Game.items.IndexOf("reliquia_galeao_maldito")) > 0)
                {
                    dressed = true;
                    pilot.EquipAll(player);
                }
                if (!counted && player != null && player.stats != null && player.stats.Has(StatId.GhostCannon))
                {
                    counted = true;
                    pilot.Note("OK relíquia equipada no convidado");
                    started = Time.time - 248f;
                }
            }
            string shapes = string.Empty;
            foreach (KeyValuePair<BossTelegraphShape, int> pair in marks) shapes += pair.Key + "=" + pair.Value + " ";
            pilot.Note($"{(states.Count >= 10 && farthest > 14f && undertows >= 4 && blows > 3 ? "OK" : "FALHA")} convidado viu estados [{string.Join(",", states)}], avisos {shapes}, âncora até {farthest:0} m, ondas para dentro {undertows}, golpes sentidos {blows}, maior {strongest:0}");
            pilot.Leave();
        }

        static string Arg(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static bool Has(string key) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), key) >= 0;

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            GameEvents.localDamaged += info =>
            {
                strongest = Mathf.Max(strongest, info.amount);
                blows++;
            };
            if (Has("-galeaoEscuro")) Game.world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - Game.world.dayLength.Value - 0.25f * Game.world.nightLength.Value;
            player.vitals.godMode = true;
            var scenes = new HashSet<string>(Arg("-cena", "chegada,navega,bordada,ancora,abordagem,redemoinho,morte").Split(','));
            if (scenes.Contains("chegada")) yield return Arrival(pilot, player);
            if (scenes.Contains("navega")) yield return Sail(pilot, player);
            if (scenes.Contains("bordada")) yield return Attack(pilot, player, "bordada", 0f, 26, 0.24f);
            if (scenes.Contains("ancora")) yield return Attack(pilot, player, "ancora", 0f, 30, 0.24f);
            if (scenes.Contains("abordagem")) yield return Attack(pilot, player, "abordagem", 0f, 24, 0.24f);
            if (scenes.Contains("redemoinho")) yield return Attack(pilot, player, "redemoinho", 0.45f, 46, 0.42f);
            if (scenes.Contains("morte")) yield return Death(pilot, player);
            if (scenes.Contains("reliquia")) yield return Relic(pilot, player);
            if (scenes.Contains("arrebenta")) yield return Snap(pilot, player);
            if (scenes.Contains("marcha")) yield return March(pilot, player);
            pilot.Note($"maior golpe={strongest:0.0} golpes={blows}");
            pilot.Note("OK galeao80");
            pilot.Leave();
        }

        static Vector3 Floor(Vector3 point, float up)
        {
            point.y = BossWorld.SurfaceHeight(new Vector3(point.x, BossWorld.TerrainHeight(point), point.z), 1.6f) + up;
            return point;
        }

        static void Stand(PlayerAgent player, Vector3 spot, Vector3 look)
        {
            Vector3 place = Floor(spot, 0.3f);
            Vector3 way = look - place;
            player.ServerTeleport(place, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
        }

        static GaleaoMaldito Summon(Vector3 place) => Game.bosses.ServerSpawnDebug("galeao_maldito", place) as GaleaoMaldito;

        static void Frame(AutoPilot pilot, GaleaoMaldito boss, string name, float angle, float distance, float eyeHeight, float focusHeight, float view = 52f)
        {
            Vector3 focus = boss.transform.position + Vector3.up * focusHeight;
            Vector3 eye = boss.transform.position + Quaternion.Euler(0f, angle, 0f) * boss.transform.forward * distance;
            eye.y = Mathf.Max(BossWorld.TerrainHeight(eye) + 1.2f, boss.transform.position.y + eyeHeight);
            pilot.DroneShot(name, Clear(eye, focus), focus, view, 900f);
        }

        static Vector3 Clear(Vector3 eye, Vector3 focus)
        {
            Vector3 way = eye - focus;
            for (int i = 0; i < 26; i++)
            {
                int side = (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2);
                Vector3 spot = focus + Quaternion.Euler(0f, side * 13f, 0f) * way + Vector3.up * (i / 6 * 2.2f);
                spot.y = Mathf.Max(spot.y, BossWorld.TerrainHeight(spot) + 1.2f);
                if (Crowded(spot) || Physics.Linecast(spot, Vector3.Lerp(focus, spot, 0.3f), Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                return spot;
            }
            eye.y = Mathf.Max(eye.y, BossWorld.TerrainHeight(eye) + 14f);
            return eye;
        }

        static bool Crowded(Vector3 spot)
        {
            Collider[] near = Physics.OverlapSphere(spot, 6f, Layers.worldMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < near.Length; i++)
            {
                BossSurface kind = BossWorld.Classify(near[i]);
                if (kind == BossSurface.Tree || kind == BossSurface.Rock) return true;
            }
            return false;
        }

        static void FrameFrom(AutoPilot pilot, string name, Vector3 eye, Vector3 focus, float view)
        {
            pilot.DroneShot(name, Clear(eye, focus), focus, view, 900f);
        }

        static IEnumerator Arrival(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 arena = Game.pois.bossArena;
            Stand(player, arena + new Vector3(18f, 0f, 24f), arena);
            yield return new WaitForSeconds(0.6f);
            GaleaoMaldito boss = Summon(arena);
            if (boss == null)
            {
                pilot.Note("FALHA galeão não surgiu");
                yield break;
            }
            Vector3 eye = arena + boss.transform.forward * 26f + boss.transform.right * 22f + Vector3.up * 5f;
            for (int i = 0; i < 20; i++)
            {
                FrameFrom(pilot, $"chegada_{i:00}", eye, arena + Vector3.up * 7.5f, 55f);
                yield return new WaitForSeconds(0.3f);
            }
            boss.StopAllCoroutines();
            yield return new WaitForSeconds(1f);
            Frame(pilot, boss, "retrato_0", 32f, 34f, 3f, 8.5f);
            Frame(pilot, boss, "retrato_1", 90f, 36f, 4f, 8.5f);
            Frame(pilot, boss, "retrato_2", 150f, 34f, 9f, 8f);
            Frame(pilot, boss, "retrato_3", 212f, 32f, 5f, 8f);
            Frame(pilot, boss, "retrato_4", 8f, 24f, 1.7f, 9f, 60f);
            Frame(pilot, boss, "retrato_5", 60f, 26f, 22f, 5f);
            boss.ServerVanish();
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Ready(AutoPilot pilot, PlayerAgent player, System.Action<GaleaoMaldito> give, float distance, float life)
        {
            Vector3 arena = Game.pois.bossArena;
            Vector3 way = Quaternion.Euler(0f, 40f, 0f) * Vector3.forward;
            Stand(player, arena + way * distance, arena);
            yield return new WaitForSeconds(0.4f);
            GaleaoMaldito boss = Summon(arena);
            if (boss == null)
            {
                pilot.Note("FALHA galeão não surgiu");
                yield break;
            }
            boss.drill = "nada";
            if (life > 0f) boss.ServerSetHealth01(life);
            float limit = Time.time + 10f;
            while (boss.isIntro && Time.time < limit) yield return null;
            give(boss);
        }

        static IEnumerator Sail(AutoPilot pilot, PlayerAgent player)
        {
            GaleaoMaldito boss = null;
            yield return Ready(pilot, player, made => boss = made, 20f, 0f);
            if (boss == null) yield break;
            float slide = 0f;
            float path = 0f;
            Vector3 last = boss.transform.position;
            float end = Time.time + 13f;
            float next = Time.time + 3f;
            int shot = 0;
            while (Time.time < end && boss != null)
            {
                yield return null;
                Vector3 step = boss.transform.position - last;
                step.y = 0f;
                last = boss.transform.position;
                path += step.magnitude;
                slide += Mathf.Abs(Vector3.Dot(step, boss.transform.right));
                if (Time.time < next || shot >= 14) continue;
                next = Time.time + 0.7f;
                float[] angles = { 38f, 90f, 140f, 20f, 60f, 200f, 300f };
                Frame(pilot, boss, $"navega_{shot:00}", angles[shot % angles.Length], shot % 3 == 0 ? 21f : 28f, shot % 3 == 1 ? 1.8f : 6f, shot % 3 == 0 ? 3f : 6f);
                shot++;
            }
            pilot.Note($"{(slide < path * 0.03f && path > 20f ? "OK" : "FALHA")} navega {path:0} m com {slide:0.00} m de lado");
            boss.ServerVanish();
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Attack(AutoPilot pilot, PlayerAgent player, string move, float life, int frames, float gap)
        {
            GaleaoMaldito boss = null;
            yield return Ready(pilot, player, made => boss = made, move == "ancora" ? 24f : 15f, life);
            if (boss == null) yield break;
            boss.drill = move;
            float limit = Time.time + 16f;
            while (Time.time < limit && boss.currentMove != move) yield return null;
            if (boss.currentMove != move) pilot.Note("FALHA não começou " + move);
            for (int i = 0; i < frames && boss != null && boss.isAlive; i++)
            {
                Vector3 side = boss.starboard.Value ? boss.transform.right : -boss.transform.right;
                Vector3 at = boss.transform.position;
                if (move == "ancora") FrameFrom(pilot, $"{move}_{i:00}", at + boss.transform.forward * 20f + boss.transform.right * 25f + Vector3.up * 9f, at + boss.transform.forward * 13f + Vector3.up * 3f, 56f);
                else if (move == "redemoinho") FrameFrom(pilot, $"{move}_{i:00}", Game.pois.bossArena + new Vector3(26f, 15f, 27f), Vector3.Lerp(at, Game.pois.bossArena, 0.3f) + Vector3.up * 3f, 60f);
                else FrameFrom(pilot, $"{move}_{i:00}", at + side * 34f + boss.transform.forward * (move == "bordada" ? 22f : 15f) + Vector3.up * 12f, at + side * 9f + Vector3.up * 2.5f, 58f);
                if (i % 6 == 3) pilot.Shot($"{move}_jogador_{i:00}");
                yield return new WaitForSeconds(gap);
            }
            if (boss != null && boss.IsSpawned) boss.ServerVanish();
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Death(AutoPilot pilot, PlayerAgent player)
        {
            GaleaoMaldito boss = null;
            yield return Ready(pilot, player, made => boss = made, 20f, 0f);
            if (boss == null) yield break;
            Vector3 at = boss.transform.position;
            Vector3 eye = at + boss.transform.right * 30f + boss.transform.forward * 8f + Vector3.up * 7f;
            boss.ServerKill();
            for (int i = 0; i < 24; i++)
            {
                FrameFrom(pilot, $"morte_{i:00}", eye, at + Vector3.up * 6f, 58f);
                yield return new WaitForSeconds(0.38f);
            }
            yield return new WaitForSeconds(1.5f);
            BossChest[] chests = Object.FindObjectsByType<BossChest>();
            pilot.Note($"{(chests.Length > 0 ? "OK" : "FALHA")} baú: {(chests.Length > 0 ? chests[0].title : "nenhum")}");
            for (int i = 0; i < chests.Length; i++)
            {
                if (chests[i].IsSpawned) chests[i].NetworkObject.Despawn(true);
            }
        }

        static IEnumerator Snap(AutoPilot pilot, PlayerAgent player)
        {
            GaleaoMaldito boss = null;
            yield return Ready(pilot, player, made => boss = made, 24f, 0f);
            if (boss == null) yield break;
            boss.drill = "ancora";
            float limit = Time.time + 22f;
            while (Time.time < limit && !boss.anchorBreakable) yield return null;
            ushort item = Game.items.IndexOf("pistola");
            bool found = false;
            int hits = 0;
            while (boss.anchorBreakable && hits < 40)
            {
                hits++;
                Vector3 spot = boss.anchor.transform.TransformPoint(new Vector3(0f, -2f, 0f));
                Collider[] near = Physics.OverlapSphere(spot, 0.4f, Layers.bossMask);
                Component struck = null;
                foreach (Collider one in near)
                {
                    if (one.GetComponentInParent<IDamageable>() is GalleonAnchor anchor) struck = anchor;
                }
                found |= struck != null;
                if (struck != null) DamageSystem.Apply(struck as IDamageable, new DamageInfo(24f, spot, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, item));
                yield return new WaitForSeconds(0.05f);
            }
            pilot.Note($"{(found && !boss.anchorBreakable && hits < 40 ? "OK" : "FALHA")} âncora arrebenta com {hits} tiros de 24");
            for (int i = 0; i < 8; i++)
            {
                Frame(pilot, boss, $"arrebenta_{i:00}", 60f, 32f, 9f, 4f);
                yield return new WaitForSeconds(0.35f);
            }
            pilot.Note($"{(boss.animState.Value == GaleaoMaldito.stateStagger || boss.exposed.Value ? "OK" : "FALHA")} navio fica exposto depois");
            boss.ServerVanish();
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator March(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 arena = Game.pois.bossArena;
            GaleaoMaldito boss = Summon(arena);
            if (boss == null) yield break;
            Stand(player, arena + new Vector3(-150f, 0f, 60f), arena);
            boss.ServerMarchNow();
            Vector3 start = boss.transform.position;
            Vector3 last = start;
            float path = 0f;
            float end = Time.time + 60f;
            float next = Time.time + 12f;
            int shot = 0;
            while (Time.time < end && boss != null && boss.IsSpawned)
            {
                yield return null;
                path += BossBase.PlanarDistance(last, boss.transform.position);
                last = boss.transform.position;
                if (Time.time < next) continue;
                next = Time.time + 7f;
                Frame(pilot, boss, $"marcha_{shot++:00}", 50f, 34f, 10f, 5f);
            }
            pilot.Note($"{(path > 90f ? "OK" : "FALHA")} marcha andou {path:0} m, chegou a {BossBase.PlanarDistance(start, last):0} m da arena, alvo {(boss.hasTarget ? "encontrado" : "nenhum")}");
            boss.ServerVanish();
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Relic(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 arena = Game.pois.bossArena;
            Vector3 spot = Floor(arena + new Vector3(0f, 0f, 26f), 0.3f);
            Stand(player, spot, spot + Vector3.forward * 10f);
            foreach (string id in new[] { "reliquia_galeao_maldito", "fuzil_ak", "espada_heroi" }) DebugCheats.Give(player, id, 1);
            yield return new WaitForSeconds(1f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(1.5f);
            pilot.Note($"{(player.stats.Has(StatId.GhostCannon) ? "OK" : "FALHA")} relíquia equipada, canhão {player.stats.Get(StatId.GhostCannon):0}");
            Enemy prey = Game.enemies.ServerSpawn("brutamonte", Floor(spot + Vector3.forward * 11f, 0f), 30f);
            yield return new WaitForSeconds(0.8f);
            if (prey == null)
            {
                pilot.Note("FALHA sem alvo");
                yield break;
            }
            for (int round = 0; round < 2; round++)
            {
                DamageSource source = round == 0 ? DamageSource.Bullet : DamageSource.Melee;
                int before = player.weapon.ghostCannonShots;
                for (int i = 0; i < WeaponController.cannonEvery; i++)
                {
                    Vector3 point = prey.transform.position + Vector3.up * 1.2f;
                    DamageSystem.Apply(prey, new DamageInfo(20f, point, Vector3.forward, source).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                    yield return new WaitForSeconds(0.12f);
                }
                float health = prey.health.Value;
                for (int i = 0; i < 9; i++)
                {
                    Vector3 from = player.transform.position;
                    FrameFrom(pilot, $"reliquia_{round}_{i}", from + new Vector3(-3.4f, 2.3f, -2.6f), from + new Vector3(0.6f, 1.5f, 2.6f), 60f);
                    if (i % 2 == 1) pilot.Shot($"reliquia_jogador_{round}_{i}");
                    yield return new WaitForSeconds(0.09f);
                }
                yield return new WaitForSeconds(0.8f);
                float hurt = health - prey.health.Value;
                pilot.Note($"{(player.weapon.ghostCannonShots == before + 1 && hurt >= 59f ? "OK" : "FALHA")} canhão com {source}: disparos {player.weapon.ghostCannonShots - before}, dano {hurt:0}");
                yield return new WaitForSeconds(0.6f);
            }
            pilot.Note("texto: " + InventoryText.Effect(new ModEffect(StatId.GhostCannon, 60f)));
            prey.ServerVanish();
        }
    }
}
