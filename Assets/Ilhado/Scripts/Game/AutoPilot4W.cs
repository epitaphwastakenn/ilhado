using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public class WeaponDummy : MonoBehaviour, IDamageable, IHeadshotTarget
    {
        public int hits;
        public int heads;
        public float damage;
        public int lastFrame;
        public float lastTime;

        public bool isAlive => true;

        public bool IsHeadshot(Vector3 point) => point.y > transform.position.y + 0.52f;

        public void ApplyDamage(DamageInfo info)
        {
            hits++;
            if (info.critical) heads++;
            damage += info.amount;
            lastFrame = Time.frameCount;
            lastTime = Time.time;
        }

        public void Clear()
        {
            hits = 0;
            heads = 0;
            damage = 0f;
            lastFrame = 0;
        }

        public static void Paint(GameObject shape, Color color)
        {
            CharacterModel model = Game.localPlayer != null ? Game.localPlayer.model : null;
            Renderer source = model != null ? model.GetComponentInChildren<Renderer>(true) : null;
            if (source == null || source.sharedMaterial == null) return;
            var material = new Material(source.sharedMaterial) { mainTexture = null, color = color };
            shape.GetComponent<Renderer>().sharedMaterial = material;
        }

        public static WeaponDummy Create(Vector3 feet)
        {
            var holder = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            holder.name = "AlvoDeTeste";
            holder.layer = Layers.enemy;
            holder.transform.position = feet + Vector3.up * 0.9f;
            holder.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
            Paint(holder, new Color(0.85f, 0.25f, 0.15f, 1f));
            return holder.AddComponent<WeaponDummy>();
        }
    }

    [DefaultExecutionOrder(1000)]
    public class WeaponTestClient : MonoBehaviour
    {
        void Update() => AutoPilot4W.TickClient();
    }

    [NoAutoStaticsCleanup]
    public static class AutoPilot4W
    {
        struct SprayCase
        {
            public string gun;
            public string label;
            public bool aim;
            public bool crouch;
            public bool control;
            public bool move;

            public SprayCase(string gun, string label, bool aim, bool crouch, bool control, bool move)
            {
                this.gun = gun;
                this.label = label;
                this.aim = aim;
                this.crouch = crouch;
                this.control = control;
                this.move = move;
            }
        }

        static readonly string[] allGuns =
        {
            "revolver", "pistola_22", "carabina_22", "pistola_45", "escopeta_simples",
            "escopeta_dupla", "rifle_caca", "rifle_alavanca", "carabina_sks", "besta",
            "pistola", "smg", "escopeta_pump", "carabina_9mm", "rifle_patrulha",
            "fuzil_ak", "fuzil_m4", "fuzil_dmr", "metralhadora", "sniper_50", "smg_militar"
        };

        static readonly SprayCase[] sprays =
        {
            new SprayCase("fuzil_ak", "AK mira sem controle", true, false, false, false),
            new SprayCase("fuzil_ak", "AK mira controlada", true, false, true, false),
            new SprayCase("fuzil_ak", "AK mira agachado sem controle", true, true, false, false),
            new SprayCase("fuzil_ak", "AK quadril sem controle", false, false, false, false),
            new SprayCase("fuzil_ak", "AK mira andando sem controle", true, false, false, true),
            new SprayCase("fuzil_m4", "M4 mira sem controle", true, false, false, false),
            new SprayCase("fuzil_m4", "M4 mira controlada", true, false, true, false),
            new SprayCase("smg", "SMG mira sem controle", true, false, false, false),
            new SprayCase("smg_militar", "SMG militar mira sem controle", true, false, false, false),
            new SprayCase("metralhadora", "LMG mira sem controle", true, false, false, false),
            new SprayCase("metralhadora", "LMG agachado controlada", true, true, true, false)
        };

        static readonly string[] semis = { "pistola_22", "carabina_22", "pistola", "pistola_45", "revolver", "carabina_9mm", "rifle_patrulha", "carabina_sks", "rifle_alavanca", "fuzil_dmr", "rifle_caca", "escopeta_pump", "escopeta_dupla", "sniper_50" };

        static readonly FieldInfo pressBuffer = typeof(WeaponController).GetField("pressBufferUntil", BindingFlags.NonPublic | BindingFlags.Instance);
        static AutoPilot pilot;
        static bool wantFire;
        static bool wantAim;
        static bool wantCrouch;
        static Vector2 wantMove;
        static int shots;
        static bool listening;
        static bool running;
        static float clientClock;
        static float clientNext;
        static Vector2 clientPull;
        static int clientShots;
        static int clientHits;
        static bool clientListening;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pilot = null;
            wantFire = false;
            wantAim = false;
            wantCrouch = false;
            wantMove = Vector2.zero;
            shots = 0;
            listening = false;
            running = false;
            clientClock = 0f;
            clientNext = 0f;
            clientPull = Vector2.zero;
            clientShots = 0;
            clientHits = 0;
            clientListening = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("w4Recoil", (pilot, player, t) => Drive(pilot, player, t, RecoilTest));
            AutoPilot.RegisterMode("w4Hitscan", (pilot, player, t) => Drive(pilot, player, t, HitscanTest));
            AutoPilot.RegisterMode("w4Guns", (pilot, player, t) => Drive(pilot, player, t, GunsTest));
            AutoPilot.RegisterMode("w4Pvp", (pilot, player, t) => Drive(pilot, player, t, PvpTest));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-w4Pvp") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("WeaponTestClient");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<WeaponTestClient>();
        }

        static void Drive(AutoPilot current, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> script)
        {
            if (t > 1f && !running)
            {
                running = true;
                pilot = current;
                GameSettings.thirdPerson = false;
                if (player.cameraRig != null) player.cameraRig.SetThirdPerson(false);
                current.StartCoroutine(Guard(current, script(current, player)));
            }
            GameInput.simulatedFire = wantFire;
            GameInput.simulatedAim = wantAim;
            GameInput.simulatedCrouch = wantCrouch;
            GameInput.simulatedMove = wantMove;
        }

        static IEnumerator Guard(AutoPilot pilot, IEnumerator script)
        {
            yield return script;
            pilot.Note("W4 concluido");
            pilot.Leave();
        }

        static void Picture(string name)
        {
            Camera screen = Game.pixels != null ? Game.pixels.screenCamera : null;
            if (screen != null && screen.targetTexture != null)
            {
                foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
                {
                    if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera = screen;
                    canvas.planeDistance = 5f;
                }
            }
            pilot.Shot(name);
        }

        static void Listen(PlayerAgent player)
        {
            if (listening) return;
            listening = true;
            player.weapon.actionPlayed += action => { if (action == AvatarAction.Fire) shots++; };
        }

        static Vector3 BuildRange(PlayerAgent player, float length)
        {
            var feet = new Vector3(0f, 240f, 0f);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "PistaDeTeste";
            floor.layer = Layers.structure;
            floor.transform.position = feet + new Vector3(0f, -0.5f, length * 0.5f - 10f);
            floor.transform.localScale = new Vector3(40f, 1f, length + 20f);
            WeaponDummy.Paint(floor, new Color(0.45f, 0.5f, 0.42f, 1f));
            Physics.SyncTransforms();
            player.vitals.godMode = true;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            return feet;
        }

        static IEnumerator Equip(AutoPilot pilot, PlayerAgent player, string gun, params string[] mods)
        {
            wantFire = false;
            wantAim = false;
            player.inventory.ServerClear();
            yield return null;
            foreach (string mod in mods) DebugCheats.Give(player, mod, 1);
            DebugCheats.Give(player, gun, 1);
            yield return null;
            ushort index = Game.items.IndexOf(gun);
            if (mods.Length > 0) pilot.EquipAll(player);
            yield return null;
            int slot = player.inventory.model.Equipped(EquipSlot.Primary).item == index ? 1 : player.inventory.model.Equipped(EquipSlot.Secondary).item == index ? 2 : 3;
            if (slot == 3) player.inventory.RequestBindHotbarRpc(3, index);
            player.inventory.RequestSelectRpc((byte)slot);
            float limit = Time.time + 2f;
            while (Time.time < limit && (player.weapon.heldItem == null || player.weapon.heldItem.id != gun || player.weapon.drawProgress01 < 1f)) yield return null;
            if (player.weapon.heldItem == null || player.weapon.heldItem.id != gun) pilot.Note("FALHA ao segurar " + gun);
        }

        static Vector2 AimError(PlayerAgent player, Vector3 point)
        {
            Vector3 direction = (point - player.eyePosition).normalized;
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            float pitch = -Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) * Mathf.Rad2Deg;
            return new Vector2(Mathf.DeltaAngle(player.motor.yaw, yaw), Mathf.DeltaAngle(pitch, player.motor.pitch));
        }

        static IEnumerator Settle(PlayerAgent player, Vector3 point, float seconds)
        {
            float until = Time.time + seconds;
            while (Time.time < until)
            {
                Vector2 error = AimError(player, point);
                float step = 1f - Mathf.Exp(-9f * Time.deltaTime);
                player.motor.AddRecoil(error.y * step, error.x * step);
                yield return null;
            }
            yield return new WaitForSeconds(0.25f);
        }

        static IEnumerator RecoilTest(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            WeaponDummy dummy = WeaponDummy.Create(feet + Vector3.forward * 30f);
            Vector3 chest = dummy.transform.position + Vector3.up * 0.25f;
            yield return new WaitForSeconds(0.6f);
            foreach (SprayCase spray in sprays)
            {
                yield return Equip(pilot, player, spray.gun);
                player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
                wantAim = spray.aim;
                wantCrouch = spray.crouch;
                yield return Settle(player, chest, 0.6f);
                dummy.Clear();
                shots = 0;
                float pitch = player.motor.pitch;
                float yaw = player.motor.yaw;
                float left = 0f;
                float right = 0f;
                float peak = 0f;
                float tenth = 0f;
                int hitsTen = 0;
                Vector2 pull = Vector2.zero;
                float start = Time.time;
                wantFire = true;
                while (shots < 30 && player.weapon.ammoInMagazine > 0 && Time.time - start < 6f)
                {
                    if (spray.move) wantMove = new Vector2(Mathf.Sin((Time.time - start) * 5f) > 0f ? 1f : -1f, 0f);
                    if (spray.control && Time.time - start > 0.15f)
                    {
                        Vector2 error = AimError(player, chest);
                        float step = 1f - Mathf.Exp(-7f * Time.deltaTime);
                        pull += error * (18f * Time.deltaTime);
                        player.motor.AddRecoil(error.y * step + pull.y * Time.deltaTime, error.x * step + pull.x * Time.deltaTime);
                    }
                    float climbed = Mathf.DeltaAngle(player.motor.pitch, pitch);
                    peak = Mathf.Max(peak, climbed);
                    float side = Mathf.DeltaAngle(yaw, player.motor.yaw);
                    left = Mathf.Min(left, side);
                    right = Mathf.Max(right, side);
                    if (shots <= 10)
                    {
                        tenth = climbed;
                        hitsTen = dummy.hits;
                    }
                    if (spray.label.StartsWith("AK mira sem") && shots == 6 && pilot.Once("w4RecoilShot")) Picture("w4_recuo_ak");
                    yield return null;
                }
                float took = Time.time - start;
                int fired = shots;
                wantFire = false;
                wantMove = Vector2.zero;
                yield return new WaitForSeconds(1.1f);
                float rest = Mathf.DeltaAngle(player.motor.pitch, pitch);
                pilot.Note($"{spray.label}: {dummy.hits}/{fired} acertos a 30 m ({hitsTen} nos 10 primeiros), sobe {tenth:0.0} graus em 10 tiros, pico {peak:0.0}, lateral {left:0.0}..{right:0.0}, volta para {rest:0.0}, {took:0.0}s");
                wantCrouch = false;
            }
            foreach (string gun in semis)
            {
                yield return Equip(pilot, player, gun);
                player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
                wantAim = true;
                yield return Settle(player, chest, 0.6f);
                dummy.Clear();
                shots = 0;
                float pitch = player.motor.pitch;
                float peak = 0f;
                float first = 0f;
                int target = Mathf.Min(5, player.weapon.ammoInMagazine);
                float mouse = 0f;
                int airborne = 0;
                float start = Time.time;
                while (shots < target && Time.time - start < 2.4f)
                {
                    pressBuffer.SetValue(player.weapon, Time.time + 0.1f);
                    float climbed = Mathf.DeltaAngle(player.motor.pitch, pitch);
                    peak = Mathf.Max(peak, climbed);
                    if (shots <= 1) first = Mathf.Max(first, climbed);
                    mouse += GameInput.lookDelta.magnitude;
                    if (!player.motor.isGrounded) airborne++;
                    yield return null;
                }
                float hold = Time.time + 0.12f;
                while (Time.time < hold)
                {
                    peak = Mathf.Max(peak, Mathf.DeltaAngle(player.motor.pitch, pitch));
                    yield return null;
                }
                yield return new WaitForSeconds(0.9f);
                pilot.Note($"{gun}: {shots} tiros seguidos, {dummy.hits} impactos a 30 m, 1o tiro sobe {Mathf.Max(first, shots <= 1 ? peak : 0f):0.0} graus, pico {peak:0.0}, volta para {Mathf.DeltaAngle(player.motor.pitch, pitch):0.0}, mouse real {mouse:0}, quadros no ar {airborne}");
            }
        }

        static IEnumerator HitscanTest(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 420f);
            Listen(player);
            WeaponDummy target = WeaponDummy.Create(feet + Vector3.forward * 120f);
            WeaponDummy lure = WeaponDummy.Create(feet + new Vector3(-5f, 0f, 70f));
            WeaponDummy far = WeaponDummy.Create(feet + new Vector3(6f, 0f, 380f));
            string[] mods = { "mod_balas_magneticas", "mod_bumerangue", "mod_ricochete" };
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in new[] { "carabina_sks", "rifle_caca", "sniper_50" })
            {
                yield return Equip(pilot, player, gun, mods);
                PlayerStats stats = player.stats;
                pilot.Note($"{gun}: imã={stats.Get(StatId.MagneticStrength)} bumerangue={stats.Get(StatId.Boomerang)} ricochete={stats.Get(StatId.Ricochet)}");
                yield return FireAt(player, gun + " com mods, alvo a 120 m e isca 5 m ao lado", target, lure, 3, gun == "rifle_caca" ? "w4_hitscan" : null);
            }
            foreach (string gun in new[] { "rifle_caca", "fuzil_dmr", "sniper_50" })
            {
                yield return Equip(pilot, player, gun);
                yield return FireAt(player, gun + " sem mods, alvo a 380 m", far, lure, 3, null);
            }
            WeaponDummy second = WeaponDummy.Create(feet + Vector3.forward * 135f);
            yield return Equip(pilot, player, "rifle_caca", "mod_perfurante", "mod_vampiro", "mod_calibre");
            second.Clear();
            yield return FireAt(player, "rifle_caca com perfurante e calibre", target, second, 2, null);
            pilot.Note($"perfurante: segundo alvo levou {second.hits} acertos, dano {second.damage:0.0}");
            player.cameraRig.SetThirdPerson(true);
            yield return Equip(pilot, player, "rifle_caca");
            yield return FireAt(player, "rifle_caca terceira pessoa", target, lure, 2, "w4_hitscan_3p");
        }

        static IEnumerator FireAt(PlayerAgent player, string label, WeaponDummy target, WeaponDummy other, int count, string picture)
        {
            wantAim = true;
            Vector3 point = target.transform.position + Vector3.up * 0.2f;
            yield return Settle(player, point, 1f);
            target.Clear();
            other.Clear();
            int slowest = 0;
            float latest = 0f;
            for (int i = 0; i < count; i++)
            {
                yield return Settle(player, point, 0.9f);
                int before = shots;
                int hitsBefore = target.hits;
                float limit = Time.time + 2.5f;
                while (shots == before && Time.time < limit)
                {
                    pressBuffer.SetValue(player.weapon, Time.time + 0.1f);
                    yield return null;
                }
                int fireFrame = Time.frameCount;
                float fireTime = Time.time;
                if (picture != null && i == 0)
                {
                    Picture(picture + "_f1");
                    pilot.DroneShot(picture + "_lado", player.transform.position + new Vector3(9f, 3.5f, 14f), player.transform.position + new Vector3(0f, 1.4f, 26f), 60f, 700f);
                    yield return null;
                    yield return null;
                    Picture(picture + "_f3");
                }
                yield return new WaitForSeconds(0.9f);
                if (target.hits <= hitsBefore) continue;
                slowest = Mathf.Max(slowest, target.lastFrame - fireFrame);
                latest = Mathf.Max(latest, target.lastTime - fireTime);
            }
            pilot.Note($"{label}: {target.hits}/{count} no alvo, {other.hits} no outro, dano {target.damage:0.0}, atraso {slowest} quadros ({latest * 1000f:0} ms)");
        }

        static IEnumerator GunsTest(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            pilot.TeleportNear(player, PoiKind.Town, 26f);
            Listen(player);
            yield return new WaitForSeconds(1.2f);
            Vector3 ahead = player.eyePosition + player.transform.forward * 30f;
            for (int i = 0; i < allGuns.Length; i++)
            {
                string id = allGuns[i];
                yield return Equip(pilot, player, id);
                ItemDefinition item = Game.items.Find(id);
                WeaponDefinition weapon = item.weapon;
                int ammo = player.weapon.ammoInMagazine;
                shots = 0;
                yield return Settle(player, ahead, 0.3f);
                Picture($"g{i:00}_{id}_a");
                wantAim = true;
                yield return new WaitForSeconds(weapon.adsTime + 0.25f);
                Picture($"g{i:00}_{id}_b");
                float limit = Time.time + 1f;
                while (shots == 0 && Time.time < limit)
                {
                    pressBuffer.SetValue(player.weapon, Time.time + 0.1f);
                    yield return null;
                }
                yield return null;
                Picture($"g{i:00}_{id}_c");
                yield return new WaitForSeconds(0.3f);
                wantAim = false;
                string slot = InventoryModel.IsSecondaryItem(item) ? "secundaria" : "primaria";
                pilot.Note($"{id}: atirou={shots > 0} pente {ammo}->{player.weapon.ammoInMagazine} {slot} {InventoryText.WeaponOriginName(weapon.origin)} municao={weapon.ammoItem.id} voz={weapon.voice} x{weapon.voicePitch:0.00}");
            }
            ItemStack stack = Game.items.Create("rifle_caca");
            pilot.Note(InventoryText.Tooltip(Game.items.Find("rifle_caca"), stack, TooltipContext.Plain).Replace('\n', '|'));
            pilot.Note(InventoryText.Tooltip(Game.items.Find("municao_556"), Game.items.Create("municao_556"), TooltipContext.Plain).Replace('\n', '|'));
        }

        static IEnumerator PvpTest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 60f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            if (Game.players.Count < 2)
            {
                pilot.Note("FALHA: cliente nunca entrou");
                yield break;
            }
            PlayerAgent guest = Game.players[0] == player ? Game.players[1] : Game.players[0];
            yield return new WaitForSeconds(3f);
            Vector3 site = OpenSite(player.transform.position);
            player.vitals.baseMaxHealth = 1000f;
            guest.vitals.baseMaxHealth = 1000f;
            player.vitals.spawnProtection = 0f;
            guest.vitals.spawnProtection = 0f;
            player.ServerTeleport(site, 0f);
            Vector3 guestFeet = site + Vector3.forward * 18f;
            guestFeet.y = Game.terrain.GetHeight(guestFeet.x, guestFeet.z) + 0.2f;
            float settled = 0f;
            float giveUp = Time.time + 70f;
            while (settled < 5f && Time.time < giveUp)
            {
                bool near = Vector3.Distance(guest.transform.position, guestFeet) < 3f;
                settled = near ? settled + 0.5f : 0f;
                if (!near) guest.ServerTeleport(guestFeet, 180f);
                yield return new WaitForSeconds(0.5f);
            }
            pilot.Note($"corpo do visitante na fisica: {Profile(guest.GetComponent<CharacterController>())}");
            pilot.Note($"PvP ligado={DamageSystem.pvpEnabled} hostis={DamageSystem.PlayersHostile(player, guest)}");
            foreach (string id in allGuns)
            {
                ItemDefinition item = Game.items.Find(id);
                yield return Measure(player, guest, item, 0.95f);
                float body = measured;
                yield return Measure(player, guest, item, 1.52f);
                float head = measured;
                yield return Measure(player, guest, item, 0.95f, 60f);
                float distant = measured;
                pilot.Note($"PvP {id}: corpo {body:0.0} = {Hits(body)} tiros, cabeca {head:0.0} = {Hits(head)}, corpo a 60 m {distant:0.0}");
            }
            foreach (string id in new[] { "faca", "facao", "machado", "taco" })
            {
                ItemDefinition item = Game.items.Find(id);
                float before = guest.vitals.health.Value;
                DamageInfo info = new DamageInfo(item.weapon.meleeDamage, guest.transform.position + Vector3.up, Vector3.forward, DamageSource.Melee).WithAttacker(AttackerKind.Player, player.OwnerClientId, Game.items.IndexOf(item));
                DamageSystem.Apply(guest.vitals, info);
                float dealt = before - guest.vitals.health.Value;
                pilot.Note($"PvP {id}: {dealt:0.0} = {Hits(dealt)} golpes");
                guest.vitals.ServerHeal(1000f);
            }
            float self = player.vitals.health.Value;
            DamageSystem.Apply(player.vitals, new DamageInfo(40f, player.transform.position, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            pilot.Note($"explosao propria de 40: {self - player.vitals.health.Value:0.0} (sem escala)");
            guest.vitals.ServerHeal(1000f);
            player.vitals.ServerHeal(1000f);
            DebugCheats.Give(guest, "rifle_caca", 1);
            DebugCheats.Give(guest, "municao_308", 20);
            pilot.Note($"rifle entregue ao cliente, distancia {Vector3.Distance(player.transform.position, guest.transform.position):0} m");
            yield return Strafe(player, guest, site, 26f, "com compensacao de atraso");
            Game.projectiles.rewindEnabled = false;
            yield return Strafe(player, guest, site, 26f, "sem compensacao de atraso");
            Game.projectiles.rewindEnabled = true;
            wantMove = Vector2.zero;
            guest.vitals.baseMaxHealth = 100f;
            yield return new WaitForSeconds(0.5f);
            guest.vitals.ServerHeal(1000f);
            int fired = 0;
            while (guest.vitals.isAlive && fired < 20)
            {
                Fire(player, guest, Game.items.Find("fuzil_ak"), 0.95f, 6f);
                fired++;
                yield return new WaitForSeconds(0.12f);
            }
            pilot.Note($"morte real com AK no corpo: {fired} tiros, vivo={guest.vitals.isAlive}");
        }

        static string Profile(CharacterController shape)
        {
            float low = -1f;
            float high = -1f;
            for (int i = 0; i <= 100; i++)
            {
                float height = i * 0.02f;
                if (!shape.Raycast(new Ray(shape.transform.position + new Vector3(-2.5f, height, 0f), Vector3.right), out _, 5f)) continue;
                if (low < 0f) low = height;
                high = height;
            }
            return $"de {low:0.00} a {high:0.00} m";
        }

        static float measured;

        static int Hits(float damage) => damage > 0.01f ? Mathf.CeilToInt(100f / damage - 0.0001f) : -1;

        static Vector3 OpenSite(Vector3 fallback)
        {
            var half = new Vector3(8f, 0.7f, 11f);
            for (int i = 0; i < 4000; i++)
            {
                float angle = i * 2.39996f;
                float distance = 40f + i * 0.12f;
                var position = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                float ground = Game.terrain.GetHeight(position.x, position.z);
                if (ground < 3f || !Level(position, ground)) continue;
                position.y = ground + 0.2f;
                if (Game.pois.IsSafeZone(position)) continue;
                Vector3 middle = position + new Vector3(0f, 1.6f, 9f);
                if (Physics.CheckBox(middle, half, Quaternion.identity, Layers.shootMask, QueryTriggerInteraction.Ignore)) continue;
                return position;
            }
            pilot.Note("FALHA: nenhum lugar aberto");
            return fallback;
        }

        static bool Level(Vector3 position, float ground)
        {
            for (int x = -8; x <= 8; x += 4)
            {
                for (int z = 0; z <= 20; z += 4)
                {
                    if (Mathf.Abs(Game.terrain.GetHeight(position.x + x, position.z + z) - ground) > 0.6f) return false;
                }
            }
            return true;
        }

        static IEnumerator Measure(PlayerAgent shooter, PlayerAgent victim, ItemDefinition item, float height, float distance = 2.5f)
        {
            victim.vitals.ServerHeal(5000f);
            float before = victim.vitals.health.Value;
            Fire(shooter, victim, item, height, distance);
            yield return new WaitForSeconds(0.22f);
            measured = before - victim.vitals.health.Value;
        }

        static void Fire(PlayerAgent shooter, PlayerAgent victim, ItemDefinition item, float height, float distance)
        {
            WeaponDefinition weapon = item.weapon;
            Vector3 point = victim.transform.position + Vector3.up * height;
            Vector3 direction = Vector3.right;
            bool far = distance > 10f;
            Vector3 origin = point - direction * (far ? 2.5f : distance);
            ProjectileSpec spec = WeaponController.BuildSpec(weapon, Game.items.IndexOf(item), null, origin, direction, shooter.OwnerClientId);
            if (far) spec.damage *= Mathf.Lerp(1f, weapon.falloffMinimum, Mathf.InverseLerp(weapon.falloffStart, weapon.falloffEnd, distance));
            spec.gravity = 0f;
            for (int i = 0; i < weapon.pellets; i++) Game.projectiles.SpawnServer(spec);
        }

        static IEnumerator Strafe(PlayerAgent player, PlayerAgent guest, Vector3 site, float seconds, string label)
        {
            player.ServerTeleport(site, 0f);
            float until = Time.time + seconds;
            float taken = 0f;
            float distance = 0f;
            float moving = 0f;
            int hits = 0;
            int fired = 0;
            float last = player.vitals.health.Value;
            int magazine = guest.inventory.model.Equipped(EquipSlot.Primary).data;
            Vector3 before = player.transform.position;
            float side = 1f;
            while (Time.time < until)
            {
                float offset = player.transform.position.x - site.x;
                if (offset > 6.5f) side = -1f;
                if (offset < -6.5f) side = 1f;
                wantMove = new Vector2(side, 0f);
                float now = player.vitals.health.Value;
                if (now < last - 5f)
                {
                    hits++;
                    taken += last - now;
                }
                last = now;
                if (now < 600f)
                {
                    player.vitals.ServerHeal(5000f);
                    last = player.vitals.health.Value;
                }
                int left = guest.inventory.model.Equipped(EquipSlot.Primary).data;
                if (left < magazine) fired += magazine - left;
                magazine = left;
                distance += Vector3.Distance(before, player.transform.position);
                before = player.transform.position;
                Debug.Log($"[W4] pista {player.NetworkManager.ServerTime.Time:0.0000} {player.transform.position.x:0.0000}");
                moving += Time.deltaTime;
                yield return null;
            }
            pilot.Note($"rifle do cliente contra anfitriao correndo de lado a {distance / Mathf.Max(0.1f, moving):0.0} m/s, {label}: {hits}/{fired} acertos, dano {taken:0}");
        }

        public static void TickClient()
        {
            if (clientListening && Game.session != null && Game.session.state != SessionState.InGame)
            {
                Application.Quit();
                return;
            }
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.IsSpawned || player.inventory == null || player.inventory.model == null || !Game.worldReady) return;
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedFire = false;
            if (UiFocus.gameplayBlocked && Game.ui != null) Game.ui.CloseAll();
            ushort rifle = Game.items.IndexOf("rifle_caca");
            if (player.inventory.model.Equipped(EquipSlot.Primary).item != rifle) return;
            clientClock += Time.deltaTime;
            if (!clientListening)
            {
                clientListening = true;
                GameSettings.thirdPerson = false;
                player.cameraRig.SetThirdPerson(false);
                player.inventory.RequestSelectRpc(1);
                GameEvents.hitConfirmed += hit =>
                {
                    clientHits++;
                    Debug.Log($"[W4] confirmado {hit.amount:0.0} jogador={hit.player}");
                };
                player.weapon.actionPlayed += action =>
                {
                    if (action != AvatarAction.Fire) return;
                    clientShots++;
                    PlayerAgent seen = Game.players.Find(other => other != player);
                    if (seen != null) Debug.Log($"[W4] visto {player.NetworkManager.ServerTime.Time:0.0000} {seen.transform.position.x:0.0000} mira {AimError(player, seen.transform.position + Vector3.up * 0.95f)}");
                    Debug.Log($"[W4] tiro {clientShots} acertos ate agora {clientHits}");
                };
            }
            PlayerAgent host = null;
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != player) host = Game.players[i];
            if (host == null) return;
            GameInput.simulatedAim = true;
            Vector2 error = AimError(player, host.transform.position + Vector3.up * 0.95f);
            float step = 1f - Mathf.Exp(-14f * Time.deltaTime);
            clientPull += error * (70f * Time.deltaTime);
            clientPull = Vector2.ClampMagnitude(clientPull, 60f);
            player.motor.AddRecoil(error.y * step + clientPull.y * Time.deltaTime, error.x * step + clientPull.x * Time.deltaTime);
            if (clientClock < 1.5f || Time.time < clientNext || error.magnitude > 0.4f || player.weapon.aimBlend < 1f) return;
            clientNext = Time.time + 1.7f;
            pressBuffer.SetValue(player.weapon, Time.time + 0.1f);
        }
    }
}
