using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot87CAPANGASProva
    {
        static readonly string[] everyone = { MafiaRules.henchmanId, MafiaRules.sawedManId, MafiaRules.heavyId, MafiaRules.sniperId };
        static readonly string[] suit = { MafiaRules.hatId, MafiaRules.shirtId, MafiaRules.coatId, MafiaRules.pantsId };
        static int failures;

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (!ok) failures++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator Until(System.Func<bool> done, float seconds)
        {
            float limit = Time.time + seconds;
            while (!done() && Time.time < limit) yield return null;
        }

        static Vector3 At(Vector3 flat, float x, float z) => AutoPilot6BICHOS.Ground(flat + new Vector3(x, 0f, z));

        static IEnumerator Clear(PlayerAgent player, Vector3 spot)
        {
            AutoPilot6BICHOS.Quiet();
            player.ServerTeleport(spot + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.8f);
        }

        static CastleGarrison Guard(params (string id, Vector3 spot, float yaw, float leash)[] posts) => CastleGarrison.CreateTest(posts.Select(post => new AbismoPost { enemyId = post.id, position = post.spot, yaw = post.yaw, leash = post.leash, sturdy = 1f }).ToList());

        static void Dismiss(CastleGarrison garrison)
        {
            if (garrison != null) Object.Destroy(garrison.gameObject);
        }

        static void Strip(PlayerAgent player)
        {
            for (EquipSlot slot = EquipSlot.Hat; slot <= EquipSlot.Pants; slot++) player.inventory.model.TakeOff(slot, out _);
        }

        static void Wear(PlayerAgent player)
        {
            Strip(player);
            foreach (string id in suit) DebugCheats.Give(player, id, 1);
        }

        public static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            failures = 0;
            player.vitals.godMode = true;
            AutoPilot6BICHOS.Quiet();
            AutoPilot6BICHOS.SetClock(false, 0.36f);
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(14f);
            yield return Clear(player, At(flat, 0f, -30f));
            yield return new WaitForSeconds(4f);
            Strip(player);
            yield return Fights(pilot, player, flat);
            yield return Shoves(pilot, player, flat);
            yield return Bodies(pilot, player, flat);
            yield return Alarm(pilot, player, flat);
            yield return Truce(pilot, player, flat);
            yield return Disguise(pilot, player, flat);
            pilot.Note($"resultado capangasProva: {failures} falhas");
            pilot.Leave();
        }

        static IEnumerator Fights(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            foreach (string id in everyone)
            {
                bool sniper = id == MafiaRules.sniperId;
                yield return Clear(player, At(flat, 0f, sniper ? -26f : -12f));
                Vector3 post = At(flat, 0f, 0f);
                CastleGarrison garrison = Guard((id, post, 180f, 18f));
                yield return Until(() => garrison.places[0].enemy != null, 8f);
                Enemy enemy = garrison.places[0].enemy;
                Check(pilot, enemy != null, id + " nasce no posto");
                if (enemy == null) continue;
                yield return Until(() => enemy == null || enemy.target != null, 8f);
                Check(pilot, enemy != null && enemy.target == player, id + " vê o jogador");
                yield return Until(() => enemy == null || enemy.shotsFired >= 2, 14f);
                Check(pilot, enemy != null && enemy.shotsFired >= 2, id + $" atira ({(enemy != null ? enemy.shotsFired : 0)} tiros, arma {(enemy != null && enemy.gun != null ? enemy.gun.item.id : "nenhuma")})");
                if (sniper) Check(pilot, AutoPilot6BICHOS.FlatGap(enemy.transform.position, post) < 1.5f, id + " não sai do posto");
                player.ServerTeleport(At(flat, 0f, -95f) + Vector3.up * 0.1f, 0f);
                yield return Until(() => enemy == null || enemy.target == null && AutoPilot6BICHOS.FlatGap(enemy.transform.position, post) < 6f, 26f);
                Check(pilot, enemy != null && AutoPilot6BICHOS.FlatGap(enemy.transform.position, post) < 8f, id + $" volta para o posto e respeita a coleira ({(enemy != null ? AutoPilot6BICHOS.FlatGap(enemy.transform.position, post) : -1f):0.0} m)");
                int before = WorldCount();
                enemy.ServerKill();
                yield return new WaitForSeconds(0.6f);
                Check(pilot, !enemy.isAlive && WorldCount() > before, id + $" morre e deixa saque ({WorldCount() - before} itens)");
                Dismiss(garrison);
                yield return null;
            }
        }

        static int WorldCount() => Object.FindObjectsByType<WorldItem>().Sum(item => Mathf.Max(1, item.stack.Value.amount));

        static IEnumerator Shoves(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Vector3 place = At(flat, 0f, -2f);
            yield return Clear(player, place);
            CastleGarrison garrison = Guard((MafiaRules.heavyId, At(flat, 0f, 0f), 180f, 18f));
            yield return Until(() => garrison.places[0].enemy != null && garrison.places[0].enemy.special.phase.Value == 2, 12f);
            yield return new WaitForSeconds(0.8f);
            float pushed = AutoPilot6BICHOS.FlatGap(player.transform.position, place);
            Check(pilot, pushed > 1.2f, $"pesado empurra ({pushed:0.0} m)");
            Dismiss(garrison);
        }

        static IEnumerator Bodies(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            yield return Clear(player, At(flat, 0f, -48f));
            CastleGarrison garrison = Guard((MafiaRules.henchmanId, At(flat, 0f, 0f), 0f, 14f), (MafiaRules.sawedManId, At(flat, 0f, 7f), 180f, 14f), (MafiaRules.henchmanId, At(flat, 9f, 2f), 90f, 14f));
            yield return Until(() => garrison.places.All(post => post.enemy != null), 8f);
            int spoken = SpeechBubbles.spokenCount;
            garrison.places[0].enemy.ServerKill();
            Enemy finder = garrison.places[1].enemy;
            Enemy third = garrison.places[2].enemy;
            yield return Until(() => finder.isAlerted && third.isAlerted, 10f);
            Check(pilot, finder.isAlerted && third.isAlerted && SpeechBubbles.spokenCount > spoken, "corpo encontrado chama a área: " + SpeechBubbles.lastSpoken);
            Dismiss(garrison);
        }

        static IEnumerator Alarm(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            yield return Clear(player, At(flat, 0f, -11f));
            yield return new WaitForSeconds(6f);
            CastleGarrison first = Guard((MafiaRules.henchmanId, At(flat, 0f, 0f), 180f, 20f));
            CastleGarrison second = Guard((MafiaRules.henchmanId, At(flat, 3f, 13f), 0f, 20f));
            yield return Until(() => first.places[0].enemy != null && second.places[0].enemy != null, 8f);
            Enemy far = second.places[0].enemy;
            yield return Until(() => first.places[0].enemy.target != null && (far.isAlerted || far.target != null), 10f);
            Check(pilot, first.places[0].enemy.target == player && (far.isAlerted || far.target != null), "grito acorda capanga de costas em outra guarnição: " + SpeechBubbles.lastSpoken);
            Dismiss(first);
            Dismiss(second);
        }

        static IEnumerator Truce(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            yield return Clear(player, At(flat, 0f, -50f));
            Enemy officer = AutoPilot6BICHOS.Spawn(PolicePatrol.officerId, At(flat, 0f, 0f), 0f);
            Enemy henchman = AutoPilot6BICHOS.Spawn(MafiaRules.henchmanId, At(flat, 0f, 8f), 180f);
            yield return new WaitForSeconds(5f);
            Check(pilot, officer.rival == null && henchman.rival == null, "polícia e Família se toleram");
            var info = new DamageInfo(5f, henchman.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Enemy, officer.attackerId, 0);
            DamageSystem.Apply(henchman, info);
            yield return Until(() => henchman.rival == officer && henchman.shotsFired > 0, 8f);
            Check(pilot, henchman.rival == officer && henchman.shotsFired > 0, "a Família responde quando a polícia atira primeiro");
            yield return Until(() => !officer.isAlive || officer.rival == henchman, 8f);
            Check(pilot, !officer.isAlive || officer.rival == henchman, "a polícia reage à Família");
            AutoPilot6BICHOS.Quiet();
        }

        static IEnumerator Disguise(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Wear(player);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, MafiaRules.Disguised(player), $"roupa completa vale como disfarce ({MafiaRules.Pieces(player)} peças)");
            if (!MafiaRules.Disguised(player)) yield break;
            yield return Clear(player, At(flat, 0f, -6f));
            int spoken = SpeechBubbles.spokenCount;
            CastleGarrison garrison = Guard((MafiaRules.henchmanId, At(flat, 0f, 0f), 180f, 18f), (MafiaRules.heavyId, At(flat, 3f, 1f), 180f, 18f));
            yield return Until(() => garrison.places.All(post => post.enemy != null), 8f);
            Enemy host = garrison.places[0].enemy;
            yield return Until(() => SpeechBubbles.spokenCount > spoken, 8f);
            Check(pilot, SpeechBubbles.spokenCount > spoken, "cumprimenta: " + SpeechBubbles.lastSpoken);
            yield return new WaitForSeconds(0.7f);
            AutoPilot87CAPANGAS.View(pilot, "p_aceno", host, 14f, 1.3f, 3f, 0.1f);
            pilot.Shot("p_fala");
            player.ServerTeleport(At(flat, -4f, -4f) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(1.6f);
            float off = Vector3.Angle(host.facing, Vector3.ProjectOnPlane(player.transform.position - host.transform.position, Vector3.up));
            Check(pilot, off < 35f && host.target == null, $"segue com o olhar sem atacar (erro {off:0} graus)");
            Vector3 room = At(flat, 0f, -5f);
            PieceHooks.Add(new AbismoSet.Spot { kind = PieceHooks.prefix + MafiaRules.forbiddenHook, size = new Vector3(2f, 2f, 0f) }, room, 0f, -1);
            spoken = SpeechBubbles.spokenCount;
            player.ServerTeleport(room + Vector3.up * 0.1f, 0f);
            yield return Until(() => SpeechBubbles.spokenCount > spoken, 5f);
            Check(pilot, SpeechBubbles.spokenCount > spoken && MafiaRules.Disguised(player), "avisa na sala proibida: " + SpeechBubbles.lastSpoken);
            yield return Until(() => host.target == player, 12f);
            Check(pilot, !MafiaRules.Disguised(player) && host.target == player, "insistir derruba o disfarce e ele ataca: " + SpeechBubbles.lastSpoken);
            PieceHooks.Clear();
            Dismiss(garrison);
        }

        public static IEnumerator Share(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            if (!player.IsServer)
            {
                yield return Until(() => Object.FindObjectsByType<Enemy>().Count(enemy => enemy.isFamily) >= 4, 60f);
                List<Enemy> seen = Object.FindObjectsByType<Enemy>().Where(enemy => enemy.isFamily).ToList();
                Check(pilot, everyone.All(id => seen.Any(enemy => enemy.enemyId == id)), $"convidado vê os quatro ({seen.Count})");
                yield return Until(() => seen.Any(enemy => enemy != null && enemy.hasDrawn), 30f);
                Check(pilot, seen.Any(enemy => enemy != null && enemy.hasDrawn), "convidado vê arma sacada");
                yield return Until(() => SpeechBubbles.spokenCount > 0, 20f);
                Check(pilot, SpeechBubbles.spokenCount > 0, "convidado recebe a fala: " + SpeechBubbles.lastSpoken);
                yield return Until(() => seen.Any(enemy => enemy == null || !enemy.isAlive), 40f);
                Check(pilot, seen.Any(enemy => enemy == null || !enemy.isAlive), "convidado vê a morte");
                yield return new WaitForSeconds(2f);
                pilot.Leave();
                yield break;
            }
            player.vitals.godMode = true;
            AutoPilot6BICHOS.Quiet();
            AutoPilot6BICHOS.SetClock(false, 0.3f);
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(14f);
            yield return Until(() => Game.players.Count > 1 && Game.players.All(one => one != null && one.isIdentified), 50f);
            Check(pilot, Game.players.Count > 1, "convidado entrou");
            yield return new WaitForSeconds(6f);
            foreach (PlayerAgent one in Game.players)
            {
                one.vitals.godMode = true;
                one.ServerTeleport(At(flat, one == player ? -2f : 2f, -40f) + Vector3.up * 0.1f, 0f);
            }
            yield return new WaitForSeconds(3f);
            CastleGarrison garrison = Guard((everyone[0], At(flat, -4f, 0f), 0f, 20f), (everyone[1], At(flat, -1f, 0f), 0f, 20f), (everyone[2], At(flat, 2f, 0f), 0f, 20f), (everyone[3], At(flat, 5f, 0f), 0f, 20f));
            yield return new WaitForSeconds(8f);
            PlayerAgent guest = Game.players.FirstOrDefault(one => one != player);
            if (guest != null) guest.ServerTeleport(At(flat, 0f, 8f) + Vector3.up * 0.1f, 180f);
            yield return Until(() => garrison.places.Any(post => post.enemy != null && post.enemy.target == guest), 15f);
            Check(pilot, garrison.places.Any(post => post.enemy != null && post.enemy.target == guest), "capanga ataca o convidado");
            yield return new WaitForSeconds(6f);
            foreach (CastleGarrison.Post post in garrison.places) if (post.enemy != null) post.enemy.ServerKill();
            yield return new WaitForSeconds(12f);
            pilot.Leave();
        }

        public static IEnumerator Places(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            failures = 0;
            player.vitals.godMode = true;
            AutoPilot6BICHOS.SetClock(false, 0.3f);
            yield return Until(() => Game.world.contentReady, 30f);
            Strip(player);
            List<CastleGarrison> all = Object.FindObjectsByType<CastleGarrison>().ToList();
            List<AbismoPost> own = all.SelectMany(garrison => garrison.places).Select(post => post.plan).Where(plan => MafiaRules.IsFamily(plan.enemyId)).ToList();
            pilot.Note($"postos da Família no mapa: {own.Count} em {own.Select(plan => plan.poi).Distinct().Count()} lugares");
            int born = 0;
            foreach (CastleGarrison garrison in all)
            {
                foreach (CastleGarrison.Post post in garrison.places)
                {
                    if (!MafiaRules.IsFamily(post.plan.enemyId)) continue;
                    player.ServerTeleport(post.plan.position + Vector3.up * 45f, 0f);
                    yield return Until(() => post.enemy != null, 3f);
                    yield return new WaitForSeconds(0.3f);
                    if (post.enemy == null)
                    {
                        player.ServerTeleport(post.plan.position + Vector3.up * 0.1f, 0f);
                        yield return Until(() => post.enemy != null, 9f);
                    }
                    Enemy enemy = post.enemy;
                    bool fine = enemy != null && Mathf.Abs(enemy.transform.position.y - post.plan.position.y) < 1.2f && Vector3.Distance(enemy.transform.position, post.plan.position) < post.plan.leash + 1f;
                    if (fine) born++;
                    else Check(pilot, false, $"{post.plan.enemyId} em {post.plan.position} {(enemy == null ? "não nasceu" : "escorregou " + Vector3.Distance(enemy.transform.position, post.plan.position).ToString("0.0") + " m")}");
                }
            }
            if (own.Count > 0) Check(pilot, born == own.Count, $"nascem no lugar certo: {born} de {own.Count}");
            yield return Snipers(pilot, player, all);
            List<AbismoPost> spots = own.Count > 1 ? own : all.SelectMany(garrison => garrison.places).Select(post => post.plan).ToList();
            foreach (CastleGarrison garrison in all) Dismiss(garrison);
            yield return new WaitForSeconds(1f);
            var pairs = new List<(AbismoPost from, AbismoPost to)>();
            foreach (AbismoPost from in spots)
            {
                foreach (AbismoPost to in spots)
                {
                    float rise = Mathf.Abs(from.position.y - to.position.y);
                    if (from.poi != to.poi || rise < 2.4f || rise > 9f || AutoPilot6BICHOS.FlatGap(from.position, to.position) > 30f || pairs.Count(pair => pair.from.poi == from.poi) >= 3) continue;
                    pairs.Add((from, to));
                }
            }
            pilot.Note($"pares em andares diferentes: {pairs.Count}");
            int arrived = 0;
            int tried = 0;
            foreach ((AbismoPost from, AbismoPost to) in pairs.Take(8))
            {
                AutoPilot6BICHOS.Quiet();
                player.ServerTeleport(to.position + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(5f);
                string id = tried++ % 2 == 0 ? MafiaRules.sawedManId : MafiaRules.heavyId;
                Enemy enemy = Game.enemies.ServerSpawn(id, from.position + Vector3.up * 0.05f, 1f, true);
                enemy.leashRange = 0f;
                enemy.ServerHunt(player);
                float closest = float.MaxValue;
                float limit = Time.time + 60f;
                while (Time.time < limit && closest > 4f && enemy.shotsFired < 2)
                {
                    Vector3 gap = enemy.transform.position - player.transform.position;
                    if (Mathf.Abs(gap.y) < 1.6f) closest = Mathf.Min(closest, gap.magnitude);
                    yield return null;
                }
                bool there = closest <= 9f || enemy.shotsFired >= 2;
                if (there) arrived++;
                pilot.Note($"{(there ? "chega" : "NÃO CHEGA")} {id} de {from.position} até {to.position}: {(closest < 1000f ? closest.ToString("0.0") + " m" : "outro andar")} {enemy.Describe()}");
                enemy.NetworkObject.Despawn(true);
            }
            if (tried > 0) Check(pilot, arrived >= Mathf.CeilToInt(tried * 0.75f), $"sobem escada e passam porta: {arrived} de {tried}");
            pilot.Note($"resultado capangasLugar: {failures} falhas");
            pilot.Leave();
        }

        static IEnumerator Snipers(AutoPilot pilot, PlayerAgent player, List<CastleGarrison> all)
        {
            List<CastleGarrison.Post> towers = all.SelectMany(garrison => garrison.places).Where(post => post.plan.enemyId == MafiaRules.sniperId).ToList();
            pilot.Note($"postos de atirador: {towers.Count}");
            foreach (CastleGarrison.Post post in towers)
            {
                player.ServerTeleport(post.plan.position + Quaternion.Euler(0f, post.plan.yaw + 180f, 0f) * Vector3.forward * 3f + Vector3.up * 45f, 0f);
                yield return Until(() => post.enemy != null, 6f);
                yield return new WaitForSeconds(7f);
                Vector3 stand = post.enemy != null ? post.enemy.transform.position : post.plan.position;
                Vector3 eye = stand + Vector3.up * 1.54f;
                int open = 0;
                int ahead = 0;
                string wall = string.Empty;
                Vector3 chosen = Vector3.zero;
                float straight = float.MaxValue;
                for (int i = 0; i < 24; i++)
                {
                    float turn = i * 15f - 180f;
                    bool sees = false;
                    for (float reach = 14f; reach <= 50f; reach += 6f)
                    {
                        Vector3 ground = AutoPilot6BICHOS.Ground(post.plan.position + Quaternion.Euler(0f, post.plan.yaw + turn, 0f) * Vector3.forward * reach);
                        if (Physics.Linecast(eye, ground + Vector3.up * 1.2f, out RaycastHit hit, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore))
                        {
                            if (i == 12 && reach < 15f) wall = $"{hit.collider.name} a {hit.distance:0.0} m";
                            continue;
                        }
                        sees = true;
                        if (Mathf.Abs(turn) >= straight) continue;
                        straight = Mathf.Abs(turn);
                        chosen = ground;
                    }
                    if (!sees) continue;
                    open++;
                    if (Mathf.Abs(turn) <= 60f) ahead++;
                }
                string note = $" andou {AutoPilot6BICHOS.FlatGap(stand, post.plan.position):0.0} m até a beirada, vista livre {open} de 24 lados, {ahead} de 9 na frente;";
                if (wall.Length > 0) note += " na frente: " + wall + ";";
                int best = 0;
                if (open > 0)
                {
                    player.ServerTeleport(chosen + Vector3.up * 0.1f, 0f);
                    yield return Until(() => post.enemy != null, 6f);
                    int before = post.enemy != null ? post.enemy.shotsFired : 0;
                    yield return Until(() => post.enemy == null || post.enemy.shotsFired > before, 12f);
                    best = post.enemy != null ? post.enemy.shotsFired - before : 0;
                }
                if (open == 0) pilot.Note($"sem vista, vira guarda que anda: {post.plan.position}{note} fixo={post.enemy != null && ((EnemyBehaviourHenchman)post.enemy.special).anchored}");
                else Check(pilot, best > 0, $"atirador em {post.plan.position} giro {post.plan.yaw:0}:{note} alvo={post.enemy != null && post.enemy.target == player} distância={AutoPilot6BICHOS.FlatGap(stand, player.transform.position):0}");
            }
        }

        public static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot6BICHOS.Quiet();
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(11f);
            player.ServerTeleport(flat + new Vector3(0f, 0.1f, -22f), 0f);
            yield return new WaitForSeconds(3f);
            Light lamp = new GameObject("LuzDaProva").AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = new Color(1f, 0.78f, 0.5f);
            lamp.range = 14f;
            lamp.intensity = 9f;
            lamp.transform.position = flat + new Vector3(1.6f, 3.2f, -3.4f);
            for (int pass = 0; pass < 2; pass++)
            {
                lamp.enabled = pass == 1;
                AutoPilot6BICHOS.SetClock(pass == 1, pass == 1 ? 0.4f : 0.36f);
                yield return new WaitForSeconds(2.5f);
                AutoPilot6BICHOS.Quiet();
                string tag = pass == 1 ? "noite_" : "dia_";
                Time.captureDeltaTime = 1f / 30f;
                foreach (string id in everyone)
                {
                    Enemy enemy = AutoPilot6BICHOS.Statue(id, flat, 180f);
                    if (enemy == null) continue;
                    float scale = enemy.height / 1.8f;
                    yield return AutoPilot6BICHOS.Frames(50);
                    AutoPilot87CAPANGAS.Shots(pilot, enemy, tag + id, scale);
                    enemy.statusFlags.Value = 32;
                    enemy.animState.Value = (byte)EnemyAnim.Windup;
                    yield return AutoPilot6BICHOS.Frames(28);
                    AutoPilot87CAPANGAS.View(pilot, tag + id + "_6mira", enemy, 30f, 1.2f * scale, 2.8f * scale, 0.2f);
                    enemy.NetworkObject.Despawn(true);
                    yield return null;
                }
                Time.captureDeltaTime = 0f;
            }
            pilot.Leave();
        }
    }
}
