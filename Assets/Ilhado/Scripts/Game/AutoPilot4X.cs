using System.Collections.Generic;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4X
    {
        struct Threat
        {
            public BossTelegraphData data;
            public float shownAt;
            public float strikeAt;
            public float endAt;
            public float seenAt;
            public string move;
        }

        struct Wave
        {
            public Vector3 center;
            public float max;
            public float speed;
            public float startedAt;
            public bool jumped;
            public float jumpError;
        }

        const float walkSpeed = 5.2f;
        const float fixedStep = 1f / 60f;
        const int maxAudit = 64;

        static readonly List<Threat> threats = new List<Threat>();
        static readonly List<Wave> waves = new List<Wave>();
        static readonly List<string> bosses = new List<string>();
        static readonly List<Vector3> orbPositions = new List<Vector3>();
        static readonly List<Vector3> orbVelocities = new List<Vector3>();
        static readonly List<float> orbSizes = new List<float>();
        static readonly Dictionary<string, float> margins = new Dictionary<string, float>();
        static readonly Dictionary<string, int> hitSources = new Dictionary<string, int>();
        static readonly StringBuilder sequence = new StringBuilder();

        static bool dodging = true;
        static bool rooted;
        static int stuckNotes;
        static System.Action<string> pilotNote;
        static Vector3 moveStart;
        static float moveReach;
        static float moveNear;
        static bool wired;
        static int fightsPerBoss = 10;
        static float limitSeconds = 420f;
        static int bossIndex;
        static int fightIndex;
        static bool fighting;
        static float fightStart;
        static float pauseUntil;
        static float life;
        static float lowestLife;
        static int hits;
        static float taken;
        static float bossTaken;
        static float worstHit;
        static float lastHitAt;
        static float shortestGap;
        static int bandages;
        static float bandageUntil;
        static float nextShot;
        static int shots;
        static int lastMoveCount;
        static string lastMove;
        static int repeat;
        static int worstRepeat;
        static bool wasExposed;
        static float exposedAt;
        static float exposedTotal;
        static float shortestRecovery;
        static Vector3 goal;
        static bool hasGoal;
        static float strafe = 1f;
        static float strafeTimer;
        static float lastYaw;
        static Vector3 lastPosition;
        static float stuckTime;
        static int wins;
        static float winTime;
        static int totalHits;
        static float totalTaken;
        static float totalTime;
        static int bossWorstRepeat;
        static float bossWorstHit;
        static float bossShortestRecovery;
        static float bossShortestGap;
        static BossBase current;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            threats.Clear();
            waves.Clear();
            bosses.Clear();
            margins.Clear();
            hitSources.Clear();
            sequence.Clear();
            wired = false;
            dodging = true;
            fighting = false;
            bossIndex = 0;
            fightIndex = 0;
            current = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("bossDuel", RunDuel);
            AutoPilot.RegisterMode("bossView", RunView);
            AutoPilot.RegisterMode("relicTest", RunRelic);
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-relicTest") < 0 || Arg("-autopilot", null) != "client") return;
            GameEvents.relicCarriersChanged += () => Debug.Log("[reliquia] " + DescribePings());
            GameEvents.notified += (text, color) => Debug.Log("[reliquia] aviso: " + text);
        }

        static string Arg(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static void Wire(AutoPilot pilot)
        {
            if (wired) return;
            wired = true;
            pilot.Once("timeout");
            pilotNote = pilot.Note;
            BossFx.telegraphShown += OnTelegraph;
            BossFx.shockwaveShown += OnShockwave;
            GameEvents.localDamaged += OnDamaged;
            bosses.Clear();
            string wanted = Arg("-bosses", null);
            if (!string.IsNullOrEmpty(wanted) && !wanted.StartsWith("-")) bosses.AddRange(wanted.Split(','));
            else if (Game.world != null && Game.world.map != null) bosses.AddRange(Game.world.map.bosses);
            fightsPerBoss = int.TryParse(Arg("-fights", "10"), out int count) ? count : 10;
            dodging = Arg("-bot", "dodge") == "dodge";
            rooted = Arg("-bot", "dodge") == "rooted";
        }

        static void OnTelegraph(BossTelegraphData data)
        {
            if (data.shape == BossTelegraphShape.Shadow) return;
            float now = Time.time;
            bool hazard = data.shape == BossTelegraphShape.Hazard;
            float reaction = Random.Range(0.45f, 0.65f);
            if (Random.value < 0.1f) reaction += 0.5f;
            string move = current != null ? current.currentMove : "?";
            threats.Add(new Threat { data = data, shownAt = now, strikeAt = hazard ? now : now + data.seconds, endAt = now + data.seconds + data.linger + (hazard ? 0f : 0.15f), seenAt = now + reaction, move = move });
            if (!hazard) Audit(data, move);
        }

        static void OnShockwave(Vector3 center, float max, float speed)
        {
            waves.Add(new Wave { center = center, max = max, speed = speed, startedAt = Time.time, jumpError = Random.Range(-0.07f, 0.1f) });
        }

        static void OnDamaged(DamageInfo info)
        {
            if (!fighting) return;
            taken += info.amount;
            life -= info.amount;
            lowestLife = Mathf.Min(lowestLife, life);
            string source = info.source == DamageSource.Boss ? (info.amount < 6f ? "zona" : lastMove ?? "chefe") : info.source + (FromSummon(info) ? "Lacaio" : "Selvagem");
            hitSources.TryGetValue(source, out int known);
            hitSources[source] = known + 1;
            if (info.source != DamageSource.Boss) return;
            bossTaken += info.amount;
            if (info.amount < 6f) return;
            hits++;
            worstHit = Mathf.Max(worstHit, info.amount);
            if (lastHitAt > 0f) shortestGap = Mathf.Min(shortestGap, Time.time - lastHitAt);
            lastHitAt = Time.time;
        }

        static bool FromSummon(DamageInfo info)
        {
            return current != null && current.NetworkManager != null && current.NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(info.attackerClientId, out Unity.Netcode.NetworkObject owner) && current.OwnsSummon(owner);
        }

        static string Around(Vector3 body)
        {
            var text = new StringBuilder();
            Collider[] near = Physics.OverlapSphere(body + Vector3.up * 3f, current.radius * 1.5f, BossWorld.surfaceMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < near.Length && i < 8; i++) text.Append(near[i].name).Append('=').Append(BossWorld.Classify(near[i])).Append(' ');
            return text.ToString();
        }

        static void SyncClock()
        {
            float missing = Time.deltaTime - Time.unscaledDeltaTime;
            Unity.Netcode.NetworkManager network = Unity.Netcode.NetworkManager.Singleton;
            if (Time.captureDeltaTime > 0f && network != null && network.NetworkTimeSystem != null) network.NetworkTimeSystem.Advance(missing);
        }

        static void Audit(BossTelegraphData data, string move)
        {
            if (current == null || data.shape == BossTelegraphShape.Cone && data.linger > 2f) return;
            float worst = 0f;
            float reach = Reach(data);
            Vector3 body = current.transform.position;
            for (float x = -reach; x <= reach; x += 0.75f)
            {
                for (float z = -reach; z <= reach; z += 0.75f)
                {
                    Vector3 point = Middle(data) + new Vector3(x, 0f, z);
                    if (!Inside(data, point, 0.4f) || BossBase.PlanarDistance(point, body) < current.radius * 0.95f) continue;
                    worst = Mathf.Max(worst, ExitDistance(data, point, body, current.radius));
                }
            }
            float margin = data.seconds - (0.45f + worst / walkSpeed);
            string key = current.bossId + "/" + move + "/" + data.shape;
            if (margins.Count < maxAudit && (!margins.TryGetValue(key, out float known) || margin < known)) margins[key] = margin;
        }

        static float Reach(BossTelegraphData data) => data.shape == BossTelegraphShape.Line ? BossBase.PlanarDistance(data.origin, data.target) * 0.5f + data.size : data.size + 1f;

        static Vector3 Middle(BossTelegraphData data) => data.shape == BossTelegraphShape.Line ? (data.origin + data.target) * 0.5f : data.origin;

        static float ExitDistance(BossTelegraphData data, Vector3 point, Vector3 body, float bodyRadius)
        {
            float best = 60f;
            for (int i = 0; i < 24; i++)
            {
                float angle = i * Mathf.PI / 12f;
                Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                for (float d = 0.25f; d < best; d += 0.25f)
                {
                    Vector3 next = point + direction * d;
                    if (BossBase.PlanarDistance(next, body) < bodyRadius * 0.9f) break;
                    if (Inside(data, next, 0.4f)) continue;
                    best = d;
                    break;
                }
            }
            return best;
        }

        static bool Inside(BossTelegraphData data, Vector3 point, float pad)
        {
            switch (data.shape)
            {
                case BossTelegraphShape.Line:
                    return TundraBossKit.SegmentDistance(point, data.origin, data.target) <= data.size * 0.5f + pad;
                case BossTelegraphShape.Cone:
                    Vector3 offset = TundraBossKit.Planar(point - data.origin);
                    float distance = offset.magnitude;
                    if (distance > data.size + pad) return false;
                    if (distance < 1.5f) return true;
                    float slack = Mathf.Asin(Mathf.Clamp01(pad / distance)) * Mathf.Rad2Deg;
                    return Vector3.Angle(TundraBossKit.Planar(data.target), offset) <= data.angle * 0.5f + slack;
                default:
                    return BossBase.PlanarDistance(point, data.origin) <= data.size + pad;
            }
        }

        static void Prepare(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 1.5f && pilot.Once("dKit"))
            {
                foreach (string id in new[] { "camiseta", "calca_cargo", "mochila_militar", Arg("-bossWeapon", "pistola") }) DebugCheats.Give(player, id, 1);
            }
            if (t > 3f && pilot.Once("dEquip")) pilot.EquipAll(player);
            if (t > 4f && pilot.Once("dAmmo")) DebugCheats.Give(player, AmmoId(), 240);
            if (t > 4.5f && pilot.Once("dHand")) GameInput.SimulatePress(GameButton.Hotbar2);
            if (t > 5.5f && pilot.Once("dHand1") && player.weapon != null && !player.weapon.isGunHeld) GameInput.SimulatePress(GameButton.Hotbar1);
        }

        static string AmmoId()
        {
            ItemDefinition weapon = Game.items != null ? Game.items.Find(Arg("-bossWeapon", "pistola")) : null;
            return weapon != null && weapon.weapon != null && weapon.weapon.ammoItem != null ? weapon.weapon.ammoItem.id : "municao_9mm";
        }

        static void RunDuel(AutoPilot pilot, PlayerAgent player, float t)
        {
            Wire(pilot);
            Prepare(pilot, player, t);
            if (t < 8f) return;
            if (pilot.Once("dFast"))
            {
                if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-realtime") < 0) Time.captureDeltaTime = fixedStep;
                Application.targetFrameRate = -1;
                QualitySettings.vSyncCount = 0;
                pilot.Note($"duelo: arma={(player.weapon.heldItem != null ? player.weapon.heldItem.id : "nenhuma")} esquiva={dodging} lutas por chefe={fightsPerBoss}");
                ResetBossTotals();
            }
            SyncClock();
            if (bossIndex >= bosses.Count)
            {
                Time.captureDeltaTime = 0f;
                if (pilot.Once("dDone")) NoteMargins(pilot);
                pilot.Leave();
                return;
            }
            if (!fighting)
            {
                if (Time.time < pauseUntil) return;
                Begin(pilot, player);
                return;
            }
            Fight(pilot, player);
        }

        static void ResetBossTotals()
        {
            wins = 0;
            winTime = 0f;
            totalHits = 0;
            totalTaken = 0f;
            totalTime = 0f;
            bossWorstRepeat = 0;
            bossWorstHit = 0f;
            bossShortestRecovery = 99f;
            bossShortestGap = 99f;
            hitSources.Clear();
        }

        static void Begin(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 arena = Game.pois.bossArena;
            Vector3 stand = arena;
            for (int attempt = 0; attempt < 24; attempt++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                stand = arena + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 22f;
                if (Physics.CheckSphere(Lift(stand, 1.4f), 0.8f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                if (Game.terrain.GetHeight(stand.x, stand.z) > Game.terrain.seaLevel + 0.3f) break;
            }
            player.ServerTeleport(Lift(stand, 0.4f), Mathf.Atan2(arena.x - stand.x, arena.z - stand.z) * Mathf.Rad2Deg);
            BossChest[] chests = Object.FindObjectsByType<BossChest>();
            for (int i = 0; i < chests.Length; i++)
            {
                if (chests[i].IsSpawned) chests[i].NetworkObject.Despawn(true);
            }
            threats.Clear();
            waves.Clear();
            player.vitals.godMode = false;
            player.vitals.ServerHeal(1000f);
            player.vitals.food.Value = 35f;
            player.vitals.water.Value = 35f;
            player.vitals.ServerEat(0f, 0f, 0f, 1000f);
            if (player.weapon.ammoInReserve < 150) DebugCheats.Give(player, AmmoId(), 180);
            current = Game.bosses.ServerSpawnDebug(bosses[bossIndex], arena);
            if (current == null)
            {
                pilot.Note("chefe não surgiu: " + bosses[bossIndex]);
                bossIndex++;
                return;
            }
            if (float.TryParse(Arg("-hpScale", "1"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float scale) && scale != 1f)
            {
                current.maxHealthValue.Value *= scale;
                current.health.Value = current.maxHealthValue.Value;
            }
            fighting = true;
            fightStart = Time.time;
            life = 100f;
            lowestLife = 100f;
            hits = 0;
            taken = 0f;
            bossTaken = 0f;
            worstHit = 0f;
            lastHitAt = 0f;
            shortestGap = 99f;
            bandages = 3;
            bandageUntil = 0f;
            shots = 0;
            lastMoveCount = 0;
            lastMove = null;
            repeat = 0;
            worstRepeat = 0;
            wasExposed = false;
            exposedTotal = 0f;
            shortestRecovery = 99f;
            hasGoal = false;
            sequence.Clear();
        }

        static Vector3 Lift(Vector3 point, float up)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            point.y = BossWorld.SurfaceHeight(point, 1.5f) + up;
            return point;
        }

        static void Fight(AutoPilot pilot, PlayerAgent player)
        {
            float now = Time.time;
            float elapsed = now - fightStart;
            bool alive = current != null && current.IsSpawned && current.isAlive;
            if (alive) Watch(now);
            if (player.vitals.health.Value < 90f) player.vitals.ServerHeal(1000f);
            if (!alive || life <= 0f || elapsed > limitSeconds)
            {
                End(pilot, !alive && life > 0f, elapsed);
                return;
            }
            Prune(now);
            Drive(player, now);
        }

        static void Watch(float now)
        {
            Vector3 body = current.transform.position;
            if (current.moveCount != lastMoveCount)
            {
                if (lastMove != null && sequence.Length < 700) sequence.Append($"({moveReach:0}/{moveNear:0}) ");
                if (moveReach < 0.6f && lastMove == "giro" && stuckNotes < 6)
                {
                    stuckNotes++;
                    pilotNote?.Invoke($"giro parado em ({body.x:0},{body.y:0.0},{body.z:0}) chao={Game.terrain.GetHeight(body.x, body.z):0.0} arena a {BossBase.PlanarDistance(body, Game.pois.bossArena):0}m; perto: {Around(body)}");
                }
                moveStart = body;
                moveReach = 0f;
                moveNear = 99f;
                lastMoveCount = current.moveCount;
                repeat = current.currentMove == lastMove ? repeat + 1 : 1;
                lastMove = current.currentMove;
                worstRepeat = Mathf.Max(worstRepeat, repeat);
                if (sequence.Length < 700) sequence.Append(lastMove);
            }
            moveReach = Mathf.Max(moveReach, BossBase.PlanarDistance(moveStart, body));
            if (Game.localPlayer != null) moveNear = Mathf.Min(moveNear, BossBase.PlanarDistance(Game.localPlayer.transform.position, body));
            bool open = current.exposed.Value;
            if (open && !wasExposed) exposedAt = now;
            if (!open && wasExposed)
            {
                shortestRecovery = Mathf.Min(shortestRecovery, now - exposedAt);
                exposedTotal += now - exposedAt;
            }
            wasExposed = open;
        }

        static void End(AutoPilot pilot, bool won, float elapsed)
        {
            fighting = false;
            float left = current != null && current.IsSpawned ? current.health01 : 0f;
            if (current != null && current.IsSpawned && current.isAlive) current.ServerVanish();
            pilot.Note($"{bosses[bossIndex]} #{fightIndex + 1} {(won ? "VITORIA" : "derrota")} {elapsed:0}s vida={Mathf.Max(0f, life):0} min={Mathf.Max(0f, lowestLife):0} chefe={left * 100f:0}% golpes={hits} dano={taken:0} (chefe {bossTaken:0}) maior={worstHit:0.0} bandagens={3 - bandages} tiros={shots} danoPorTiro={(1f - left) * current.maxHealthValue.Value / Mathf.Max(1, shots):0.0} exposto={exposedTotal / Mathf.Max(1f, elapsed) * 100f:0}% repet={worstRepeat} recupMin={shortestRecovery:0.00}s intervaloMin={shortestGap:0.00}s");
            if (fightIndex < 2 || !won) pilot.Note("  sequencia: " + sequence);
            if (won)
            {
                wins++;
                winTime += elapsed;
            }
            totalHits += hits;
            totalTaken += taken;
            totalTime += elapsed;
            bossWorstRepeat = Mathf.Max(bossWorstRepeat, worstRepeat);
            bossWorstHit = Mathf.Max(bossWorstHit, worstHit);
            bossShortestRecovery = Mathf.Min(bossShortestRecovery, shortestRecovery);
            bossShortestGap = Mathf.Min(bossShortestGap, shortestGap);
            fightIndex++;
            pauseUntil = Time.time + 2f;
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            if (fightIndex < fightsPerBoss) return;
            var sources = new StringBuilder();
            foreach (KeyValuePair<string, int> pair in hitSources) sources.Append(pair.Key).Append('=').Append(pair.Value).Append(' ');
            pilot.Note($"RESUMO {bosses[bossIndex]}: {wins}/{fightIndex} vitorias, tempo medio da vitoria {winTime / Mathf.Max(1, wins):0}s, golpes por luta {totalHits / (float)fightIndex:0.0}, dano por minuto {totalTaken / Mathf.Max(1f, totalTime) * 60f:0}, maior golpe {bossWorstHit:0.0}, max repeticoes {bossWorstRepeat}, menor recuperacao {bossShortestRecovery:0.00}s, menor intervalo entre golpes {bossShortestGap:0.00}s; origem: {sources}");
            fightIndex = 0;
            bossIndex++;
            ResetBossTotals();
        }

        static void NoteMargins(AutoPilot pilot)
        {
            foreach (KeyValuePair<string, float> pair in margins) pilot.Note($"folga andando (0.45s de reacao) {pair.Key}: {pair.Value:+0.00;-0.00}s");
        }

        static void Prune(float now)
        {
            for (int i = threats.Count - 1; i >= 0; i--)
            {
                if (now > threats[i].endAt) threats.RemoveAt(i);
            }
            for (int i = waves.Count - 1; i >= 0; i--)
            {
                if ((now - waves[i].startedAt) * waves[i].speed > waves[i].max + 3f) waves.RemoveAt(i);
            }
        }

        static void Drive(PlayerAgent player, float now)
        {
            Vector3 feet = player.transform.position;
            Vector3 body = current.transform.position;
            bool busy = false;
            Vector3 move = Vector3.zero;
            bool sprint = false;
            if (dodging)
            {
                JumpWaves(now, feet);
                JumpBeam(feet);
                bool danger = Danger(feet, now, 0.7f, out float left);
                if (danger && (!hasGoal || Danger(goal, now, 0.6f, out _))) hasGoal = FindExit(feet, body, now, out goal);
                if (!danger) hasGoal = false;
                if (danger && hasGoal)
                {
                    Vector3 away = TundraBossKit.Planar(goal - feet);
                    move = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.zero;
                    sprint = away.magnitude / walkSpeed + 0.3f > left;
                    busy = true;
                }
                else if (SafeCircle(feet, out Vector3 shelter))
                {
                    move = shelter;
                    sprint = true;
                    busy = true;
                }
                else if (OrbStep(feet, out Vector3 side))
                {
                    move = side;
                    busy = true;
                }
            }
            if (!busy) move = Roam(feet, body, now);
            if (move.sqrMagnitude > 0.01f) move = Unstick(feet, move);
            bool healing = Heal(now, busy);
            Steer(player, move, sprint && !healing, Target(feet, body), now, healing || busy);
        }

        static bool Danger(Vector3 point, float now, float pad, out float left)
        {
            left = 99f;
            bool found = false;
            for (int i = 0; i < threats.Count; i++)
            {
                Threat threat = threats[i];
                if (now < threat.seenAt || !Inside(threat.data, point, pad)) continue;
                found = true;
                left = Mathf.Min(left, Mathf.Max(0f, threat.strikeAt - now));
            }
            return found;
        }

        static bool FindExit(Vector3 feet, Vector3 body, float now, out Vector3 best)
        {
            best = feet;
            float cost = float.MaxValue;
            for (int i = 0; i < 24; i++)
            {
                float angle = i * Mathf.PI / 12f;
                Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float open = Physics.SphereCast(feet + Vector3.up, 0.35f, direction, out RaycastHit wall, 22f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? wall.distance : 22f;
                for (float d = 1f; d <= 22f && d < cost; d += 1f)
                {
                    if (d > open - 0.4f) break;
                    Vector3 point = feet + direction * d;
                    if (BossBase.PlanarDistance(point, body) < current.radius + 1f) break;
                    if (Game.terrain.GetHeight(point.x, point.z) < Game.terrain.seaLevel - 0.5f) break;
                    if (Danger(point, now, 0.9f, out _)) continue;
                    cost = d;
                    best = point;
                    break;
                }
            }
            return cost < float.MaxValue;
        }

        static void JumpWaves(float now, Vector3 feet)
        {
            for (int i = 0; i < waves.Count; i++)
            {
                Wave wave = waves[i];
                if (wave.jumped) continue;
                float distance = BossBase.PlanarDistance(feet, wave.center);
                if (distance > wave.max + 1f) continue;
                float front = 0.4f + (now - wave.startedAt) * wave.speed;
                float arrival = (distance - front) / wave.speed;
                if (arrival > 0.16f + wave.jumpError || arrival < -0.2f || now - wave.startedAt < 0.3f) continue;
                wave.jumped = true;
                waves[i] = wave;
                GameInput.SimulatePress(GameButton.Jump);
            }
        }

        static void JumpBeam(Vector3 feet)
        {
            float yaw = current.transform.eulerAngles.y;
            float rate = Mathf.DeltaAngle(lastYaw, yaw) / Mathf.Max(0.001f, Time.deltaTime);
            lastYaw = yaw;
            if (!(current is GolemGelo golem) || golem.animState.Value != (byte)GolemAction.Beam || Mathf.Abs(rate) < 2f) return;
            Vector3 offset = TundraBossKit.Planar(feet - golem.transform.position);
            float distance = offset.magnitude;
            if (distance > golem.beamRange + 2f) return;
            float edge = Mathf.Asin(Mathf.Clamp01((golem.beamWidth * 0.5f + 0.4f) / Mathf.Max(1f, distance))) * Mathf.Rad2Deg;
            float away = Vector3.SignedAngle(golem.forward, offset, Vector3.up) * Mathf.Sign(rate);
            float arrival = (away - edge) / Mathf.Abs(rate);
            if (arrival > 0f && arrival < 0.14f) GameInput.SimulatePress(GameButton.Jump);
        }

        static bool SafeCircle(Vector3 feet, out Vector3 move)
        {
            move = Vector3.zero;
            if (!(current is FaraoLich lich) || lich.darknessStart.Value < 0d) return false;
            double elapsed = lich.NetworkManager.ServerTime.Time - lich.darknessStart.Value;
            if (elapsed > lich.darkDuration || elapsed < -lich.darkWarning + 0.6f) return false;
            float angle = (lich.darknessSpin.Value.x + lich.darknessSpin.Value.y * Mathf.Max(0f, (float)elapsed)) * Mathf.Deg2Rad;
            Vector3 safe = lich.arena + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * lich.darkOrbit;
            Vector3 offset = TundraBossKit.Planar(safe - feet);
            if (offset.magnitude < lich.darkSafeRadius - 3f) return false;
            move = offset.normalized;
            return true;
        }

        static bool OrbStep(Vector3 feet, out Vector3 side)
        {
            side = Vector3.zero;
            current.CopyOrbs(orbPositions, orbVelocities, orbSizes);
            Vector3 chest = feet + Vector3.up * 1.1f;
            float soonest = 0.85f;
            for (int i = 0; i < orbPositions.Count; i++)
            {
                Vector3 offset = chest - orbPositions[i];
                float speed = orbVelocities[i].magnitude;
                if (speed < 0.5f) continue;
                Vector3 heading = orbVelocities[i] / speed;
                float arrival = Vector3.Dot(offset, heading) / speed;
                if (arrival < 0f || arrival > soonest) continue;
                Vector3 miss = offset - heading * Vector3.Dot(offset, heading);
                if (miss.magnitude > orbSizes[i] * 0.5f + 1.1f) continue;
                soonest = arrival;
                Vector3 cross = Vector3.Cross(Vector3.up, heading);
                side = (Vector3.Dot(cross, miss) >= 0f ? cross : -cross).normalized;
                side.y = 0f;
            }
            return side.sqrMagnitude > 0.01f;
        }

        static Vector3 Roam(Vector3 feet, Vector3 body, float now)
        {
            strafeTimer -= Time.deltaTime;
            if (strafeTimer <= 0f)
            {
                strafeTimer = Random.Range(2f, 5f);
                strafe = -strafe;
            }
            Vector3 offset = TundraBossKit.Planar(feet - body);
            float distance = offset.magnitude;
            Vector3 radial = distance > 0.1f ? offset / distance : Vector3.forward;
            float wanted = current.radius + 11f;
            Vector3 tangent = Vector3.Cross(Vector3.up, radial) * strafe;
            Vector3 home = TundraBossKit.Planar(Game.pois.bossArena - feet);
            Vector3 move = tangent * 0.6f + radial * Mathf.Clamp((wanted - distance) / 5f, -1f, 1f);
            Enemy chaser = dodging && Game.enemies != null ? Game.enemies.FindNearest(feet, 6f, null) : null;
            if (chaser != null && chaser.isAlive) move += TundraBossKit.PlanarDirection(chaser.transform.position, feet, radial) * 1.4f;
            if (home.magnitude > 45f) move += home.normalized;
            move = move.normalized;
            if (!dodging) return rooted ? Vector3.zero : move * 0.5f;
            if (!Danger(feet + move * 1.2f, now, 0.7f, out _)) return move;
            strafe = -strafe;
            return Vector3.zero;
        }

        static Vector3 Unstick(Vector3 feet, Vector3 move)
        {
            float moved = BossBase.PlanarDistance(feet, lastPosition);
            lastPosition = feet;
            stuckTime = moved < 1.2f * Time.deltaTime ? stuckTime + Time.deltaTime : 0f;
            if (stuckTime > 0.35f && Mathf.Repeat(stuckTime, 0.5f) < Time.deltaTime * 1.5f) GameInput.SimulatePress(GameButton.Jump);
            if (stuckTime < 0.25f && !Physics.SphereCast(feet + Vector3.up, 0.35f, move, out _, 1.2f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return move;
            for (int i = 1; i <= 5; i++)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 turned = TundraBossKit.Rotate(move, i * 30f * side);
                    if (!Physics.SphereCast(feet + Vector3.up, 0.35f, turned, out _, 1.8f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return turned;
                }
            }
            return -move;
        }

        static bool Heal(float now, bool busy)
        {
            if (now < bandageUntil) return true;
            if (bandageUntil > 0f)
            {
                bandageUntil = 0f;
                life = Mathf.Min(100f, life + 50f);
            }
            if (busy || life > 45f || bandages <= 0) return false;
            bandages--;
            bandageUntil = now + 2f;
            return true;
        }

        static Vector3 Target(Vector3 feet, Vector3 body)
        {
            Enemy near = Game.enemies != null ? Game.enemies.FindNearest(feet, current is MechaBandido ? 28f : 11f, null) : null;
            if (near != null && near.isAlive && (near.moveSpeed > 0f || current.OwnsSummon(near.NetworkObject))) return near.transform.position + Vector3.up * near.height * 0.55f;
            if (current is GolemGelo && current.invulnerable.Value)
            {
                GolemCrystal[] crystals = Object.FindObjectsByType<GolemCrystal>();
                Vector3 best = current.center;
                float nearest = float.MaxValue;
                for (int i = 0; i < crystals.Length; i++)
                {
                    float distance = BossBase.PlanarDistance(crystals[i].transform.position, feet);
                    if (distance >= nearest) continue;
                    nearest = distance;
                    best = crystals[i].transform.position + Vector3.up * 2f;
                }
                return best;
            }
            if (current is VermeAreia) return body.y > feet.y ? body + Vector3.down * 2f : current.center;
            return current.exposed.Value ? Vector3.Lerp(current.center, current.weakPoint, 0.7f) : current.center;
        }

        static void Steer(PlayerAgent player, Vector3 move, bool sprint, Vector3 aim, float now, bool healing)
        {
            if (player.cameraRig == null || player.cameraRig.worldCamera == null) return;
            Transform view = player.cameraRig.worldCamera.transform;
            Vector3 toAim = aim - view.position;
            Vector3 look = sprint && move.sqrMagnitude > 0.01f ? move : toAim.normalized;
            float wobbleYaw = (Mathf.PerlinNoise(now * 0.9f, 3.1f) - 0.5f) * 6f;
            float wobblePitch = (Mathf.PerlinNoise(7.7f, now * 0.8f) - 0.5f) * 5f;
            float wantedYaw = Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg + (sprint ? 0f : wobbleYaw);
            float wantedPitch = Mathf.Asin(Mathf.Clamp(look.y, -1f, 1f)) * Mathf.Rad2Deg + (sprint ? 0f : wobblePitch);
            float yaw = Mathf.DeltaAngle(player.motor.yaw, wantedYaw);
            float pitch = wantedPitch + player.motor.pitch;
            float step = 1f - Mathf.Exp(-10f * Time.deltaTime);
            player.motor.AddRecoil(pitch * step, yaw * step);
            Vector3 local = Quaternion.Euler(0f, -player.motor.yaw, 0f) * move;
            GameInput.simulatedMove = new Vector2(local.x, local.z);
            GameInput.simulatedSprint = sprint && local.z > 0.3f;
            bool hidden = current.invulnerable.Value && !(current is GolemGelo);
            bool onTarget = !sprint && !healing && !hidden && Mathf.Abs(yaw) < 5f && Mathf.Abs(pitch) < 5f && toAim.magnitude < 70f;
            if (!onTarget || player.weapon == null || player.weapon.isReloading || now < nextShot) return;
            nextShot = now + Random.Range(0.35f, 0.55f);
            GameInput.simulatedFireFrame = Time.frameCount;
            if (player.weapon.ammoInMagazine > 0) shots++;
            else GameInput.SimulatePress(GameButton.Reload);
            if (player.weapon.ammoInReserve < 40) DebugCheats.Give(player, AmmoId(), 120);
        }

        static void RunView(AutoPilot pilot, PlayerAgent player, float t)
        {
            Wire(pilot);
            if (t < 4f || bossIndex >= bosses.Count)
            {
                if (t > 4f) pilot.Leave();
                return;
            }
            string id = bosses[bossIndex];
            if (current == null || !fighting)
            {
                Vector3 arena = Game.pois.bossArena;
                player.ServerTeleport(Lift(arena + new Vector3(0f, 0f, -20f), 0.4f), 0f);
                player.vitals.godMode = true;
                current = Game.bosses.ServerSpawnDebug(id, arena);
                fighting = true;
                fightStart = Time.time;
                threats.Clear();
                lastMoveCount = 0;
                return;
            }
            float elapsed = Time.time - fightStart;
            Watch(Time.time);
            for (int i = 0; i < threats.Count; i++)
            {
                Threat threat = threats[i];
                if (threat.data.shape == BossTelegraphShape.Hazard || Time.time < Mathf.Lerp(threat.shownAt, threat.strikeAt, 0.72f)) continue;
                if (pilot.Once("view" + id + threat.move)) Frame(pilot, $"{id}_{threat.move}_aviso", player);
            }
            if (current.exposed.Value && Time.time > exposedAt + 0.5f && pilot.Once("viewOpen" + id)) Frame(pilot, id + "_exposto", player);
            Prune(Time.time);
            if (elapsed > 30f && pilot.Once("viewHalf" + id)) current.ServerSetHealth01(0.45f);
            if (elapsed < float.Parse(Arg("-viewTime", "55"))) return;
            current.ServerVanish();
            current = null;
            fighting = false;
            bossIndex++;
        }

        static void Frame(AutoPilot pilot, string name, PlayerAgent player)
        {
            Vector3 feet = player.transform.position;
            Vector3 body = current.transform.position;
            body.y = Mathf.Max(body.y, BossWorld.TerrainHeight(body));
            Vector3 back = TundraBossKit.PlanarDirection(body, feet, Vector3.back);
            Vector3 middle = Vector3.Lerp(body, feet, 0.45f);
            Vector3 side = Vector3.Cross(Vector3.up, back);
            float far = BossBase.PlanarDistance(body, feet) * 0.55f + 20f;
            pilot.DroneShot(name, middle + (back + side * 0.45f).normalized * far + Vector3.up * (far * 0.62f), middle + Vector3.up * current.height * 0.2f, 64f, 900f);
        }

        static void RunRelic(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (pilot.Once("rWire"))
            {
                pilot.Once("timeout");
                GameEvents.relicCarriersChanged += () => LogPings(pilot);
                GameEvents.notified += (text, color) => pilot.Note("aviso: " + text);
            }
            if (player.vitals != null) player.vitals.godMode = true;
            if (t > 2f && pilot.Once("rGive")) DebugCheats.Give(player, "camiseta", 1);
            if (t > 3f && pilot.Once("rShirt")) pilot.EquipAll(player);
            if (t > 4f && pilot.Once("rRelic")) DebugCheats.Give(player, "reliquia_rei_gosma", 1);
            if (t > 5f && pilot.Once("rEquip"))
            {
                pilot.EquipAll(player);
                pilot.Note($"reliquia equipada aos {Time.time:0.0}s");
            }
            if (t < 7f) return;
            if (pilot.Once("rCheck")) pilot.Note($"visual da reliquia={player.inventory.visuals.Value.relic} proxima revelacao em {Game.bosses.SecondsToReveal(player):0}s pings={Game.bosses.relicPings.Count}");
            GameInput.simulatedMove = new Vector2(Mathf.Sin(t * 0.3f), 1f);
            if (Game.bosses.relicPings.Count == 0)
            {
                if (t > float.Parse(Arg("-relicTime", "255"))) pilot.Leave();
                return;
            }
            RelicPing ping = Game.bosses.relicPings[0];
            float age = Time.time - ping.shownAt;
            int number = Mathf.RoundToInt(ping.shownAt);
            if (age > 1.5f && pilot.Once("rShot" + number)) pilot.Shot("reliquia_bussola_" + number);
            if (age > 2f && pilot.Once("rMap" + number)) Game.ui.OpenMap();
            if (age > 3.2f && pilot.Once("rMapShot" + number)) pilot.Shot("reliquia_mapa_" + number);
            if (age > 4f && pilot.Once("rFar" + number)) pilot.Note($"portador ja andou {BossBase.PlanarDistance(ping.position, player.transform.position):0.0}m desde o ponto revelado (posicao congelada)");
            if (age > 4.2f && pilot.Once("rClose" + number)) Game.ui.CloseAll();
        }

        static void LogPings(AutoPilot pilot) => pilot.Note(DescribePings());

        static string DescribePings()
        {
            IReadOnlyList<RelicPing> pings = Game.bosses.relicPings;
            return pings.Count == 0 ? $"ping apagado aos {Time.time:0.0}s" : $"ping de {pings[0].name} aos {Time.time:0.0}s em ({pings[0].position.x:0},{pings[0].position.z:0})";
        }
    }
}
