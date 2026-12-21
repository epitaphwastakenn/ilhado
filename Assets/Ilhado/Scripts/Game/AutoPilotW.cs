using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilotW
    {
        struct Stage
        {
            public string gun;
            public string ammo;
            public int amount;
            public byte slot;
            public int burst;

            public Stage(string gun, string ammo, int amount, byte slot, int burst)
            {
                this.gun = gun;
                this.ammo = ammo;
                this.amount = amount;
                this.slot = slot;
                this.burst = burst;
            }
        }

        static readonly Stage[] stages =
        {
            new Stage("fuzil_ak", "municao_762", 120, 3, 6),
            new Stage("pistola", "municao_9mm", 60, 4, 1),
            new Stage("escopeta_pump", "cartucho_12", 30, 5, 1),
            new Stage("sniper_50", "municao_50", 20, 6, 1),
            new Stage("metralhadora", "municao_762", 120, 7, 8),
            new Stage("rifle_caca", "municao_308", 20, 8, 1),
            new Stage("smg", "municao_9mm", 60, 9, 6)
        };

        static readonly string[] clothes = { "camiseta", "calca_cargo", "colete_tatico", "mochila_militar" };
        static readonly List<string> cues = new List<string>(64);
        static readonly List<ItemLocation> locations = new List<ItemLocation>(8);
        static readonly List<(int frame, string name, Vector3 position, Vector3 target)> drones = new List<(int, string, Vector3, Vector3)>(8);
        static int firingStage = -1;
        static int shotsLeft;
        static int lastAmmo;
        static float shotAt = -1f;
        static int shotFrame;
        static string shotLabel;
        static int captureIndex;
        static Vector3 anchor;
        static float anchorYaw;
        static WAudioTap tap;
        static readonly List<float> frameTimes = new List<float>(4096);
        static int perfPhase = -1;
        static long perfAllocated;
        static int perfFrames;
        static float perfRemoteNext;
        static float nextManual;
        static readonly System.Reflection.MethodInfo shoot = typeof(WeaponController).GetMethod("Shoot", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        static double recordStart;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cues.Clear();
            locations.Clear();
            drones.Clear();
            firingStage = -1;
            shotsLeft = 0;
            lastAmmo = 0;
            shotAt = -1f;
            shotFrame = 0;
            shotLabel = null;
            captureIndex = 0;
            anchor = Vector3.zero;
            anchorYaw = 0f;
            tap = null;
            recordStart = 0.0;
            frameTimes.Clear();
            perfPhase = -1;
            perfAllocated = 0;
            perfFrames = 0;
            perfRemoteNext = 0f;
            nextManual = 0f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("wShots", RunShots);
            AutoPilot.RegisterMode("wAudio", RunAudio);
            AutoPilot.RegisterMode("wPerf", RunPerf);
        }

        static void RunShots(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 0.5f && pilot.Once("wFrameRate"))
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = 60;
            }
            if (t > 1f && pilot.Once("wKit")) Kit(pilot, player);
            if (t > 2.2f && pilot.Once("wWear")) Wear(pilot, player);
            if (t > 4f && pilot.Once("wSpot")) Spot(pilot, player);
            if (t > 4.5f && pilot.Once("wFirst") && player.cameraRig != null && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            for (int i = 0; i < stages.Length; i++)
            {
                float start = 6f + i * 4.5f;
                if (t > start && pilot.Once("wGive" + i)) Give(pilot, player, i);
                if (t > start + 0.4f && pilot.Once("wHands" + i)) Select(player, 0);
                if (t > start + 0.8f && pilot.Once("wSelect" + i)) Select(player, 3);
                if (t > start + 1.9f && pilot.Once("wAim" + i)) AimAt(player, AimTarget(player, i));
                if (t > start + 2.6f && pilot.Once("wFire" + i)) Arm(player, i, "w1" + i + "_" + stages[i].gun);
            }
            float third = 6f + stages.Length * 4.5f;
            if (t > third && pilot.Once("wThird")) GameInput.SimulatePress(GameButton.Perspective);
            if (t > third + 0.3f && pilot.Once("wThirdGive")) Give(pilot, player, 0);
            if (t > third + 0.6f && pilot.Once("wThirdHands")) Select(player, 0);
            if (t > third + 1f && pilot.Once("wThirdSelect")) Select(player, 3);
            if (t > third + 2f && pilot.Once("wThirdAim")) AimAt(player, AimTarget(player, 0));
            if (t > third + 2.6f && pilot.Once("wThirdFire")) Arm(player, 0, "w30_3p_fuzil_ak");
            if (t > third + 4.5f && pilot.Once("wThirdShotgunGive")) Give(pilot, player, 2);
            if (t > third + 4.8f && pilot.Once("wThirdShotgunHands")) Select(player, 0);
            if (t > third + 5.2f && pilot.Once("wThirdShotgunSelect")) Select(player, 3);
            if (t > third + 6.4f && pilot.Once("wThirdShotgunFire")) Arm(player, 2, "w31_3p_escopeta");
            if (t > third + 8.5f && pilot.Once("wBackFirst")) GameInput.SimulatePress(GameButton.Perspective);
            float remote = third + 9.5f;
            if (t > remote - 2.4f && pilot.Once("wHolesEarly")) Holes(pilot, player);
            if (t > remote - 0.8f && pilot.Once("wTurn") && player.motor != null) player.motor.Teleport(player.transform.position + Vector3.up * 0.2f, player.transform.eulerAngles.y + 180f);
            if (t > remote && pilot.Once("wRemote0")) Remote(pilot, player, "w40_remoto_cruzando_25m", 25f, 14f, "fuzil_ak");
            if (t > remote + 2f && pilot.Once("wRemote1")) Remote(pilot, player, "w41_remoto_cruzando_90m", 90f, 40f, "metralhadora");
            if (t > remote + 4f && pilot.Once("wRemote2")) Incoming(pilot, player, "w42_remoto_vindo", 70f, "fuzil_ak");
            if (t > remote + 6f && pilot.Once("wRemote3")) Remote(pilot, player, "w43_remoto_cruzando_220m", 220f, 120f, "sniper_50");
            if (t > remote + 8f && pilot.Once("wImpacts")) Impacts(pilot, player);
            if (t > remote + 14f && pilot.Once("wBlast")) Blast(pilot, player);
            float night = remote + 17f;
            if (t > night && pilot.Once("wNight") && Game.world != null) Game.world.SkipToNight();
            if (t > night + 4f && pilot.Once("wNightAim")) AimAt(player, AimTarget(player, 1));
            if (t > night + 4.6f && pilot.Once("wNightFire")) Arm(player, 2, "w70_noite_escopeta");
            if (t > night + 6.5f && pilot.Once("wNightRemote")) Remote(pilot, player, "w71_noite_remoto_25m", 25f, 14f, "fuzil_ak");
            if (t > night + 8.5f && pilot.Once("wNightRemoteFar")) Remote(pilot, player, "w72_noite_remoto_90m", 90f, 40f, "metralhadora");
            if (t > night + 10.5f && pilot.Once("wNightIncoming")) Incoming(pilot, player, "w73_noite_vindo", 60f, "fuzil_ak");
            UpdateFire(pilot, player);
            UpdateCaptures(pilot, player);
            TickDrones(pilot);
            if (t > night + 13f && pilot.Once("wLeave"))
            {
                pilot.Note("wShots concluido: " + captureIndex + " capturas");
                pilot.Leave();
            }
        }

        static void Kit(AutoPilot pilot, PlayerAgent player)
        {
            if (player.vitals != null) player.vitals.godMode = true;
            foreach (string id in clothes) DebugCheats.Give(player, id, 1);
            pilot.Note("kit W entregue");
        }

        static void Wear(AutoPilot pilot, PlayerAgent player)
        {
            if (player.inventory == null || player.inventory.model == null || Game.items == null) return;
            locations.Clear();
            foreach (InventoryPage page in new[] { InventoryPage.Hands, InventoryPage.Shirt, InventoryPage.Pants, InventoryPage.Vest, InventoryPage.Backpack })
            {
                InventoryModel.Grid grid = player.inventory.model.Page(page);
                if (grid == null) continue;
                for (int i = 0; i < grid.items.Count; i++)
                {
                    GridItem item = grid.items[i];
                    ItemDefinition definition = Game.items.Get(item.stack.item);
                    if (definition != null && definition.isClothing) locations.Add(ItemLocation.AtPage(page, item.x, item.y));
                }
            }
            foreach (ItemLocation location in locations) player.inventory.RequestUseRpc(location);
            pilot.Note("roupas: " + locations.Count);
        }

        static void Give(AutoPilot pilot, PlayerAgent player, int index)
        {
            if (Game.items == null || player.inventory == null || player.inventory.model == null) return;
            for (int i = 0; i < stages.Length; i++)
            {
                if (i == index) continue;
                ushort other = Game.items.IndexOf(stages[i].gun);
                if (player.inventory.model.TryFind(other, out ItemLocation location, out ItemStack found)) player.inventory.RequestDropRpc(location, 1);
            }
            Stage stage = stages[index];
            ushort item = Game.items.IndexOf(stage.gun);
            if (!player.inventory.model.TryFind(item, out ItemLocation owned, out ItemStack stack)) DebugCheats.Give(player, stage.gun, 1);
            DebugCheats.Give(player, stage.ammo, stage.amount);
            player.inventory.model.hotbar[2] = item;
            pilot.Note($"arma W: {stage.gun} atalho={player.inventory.model.hotbar[2] == item} segura={(player.weapon != null && player.weapon.heldItem != null ? player.weapon.heldItem.id : "-")}");
        }

        static void Spot(AutoPilot pilot, PlayerAgent player)
        {
            PoiKind kind = PoiKind.Town;
            if (Game.pois == null || !Game.pois.TryFind(kind, out PoiInfo town)) kind = PoiKind.Military;
            pilot.TeleportNear(player, kind, 26f);
            anchor = player.transform.position;
            anchorYaw = player.transform.eulerAngles.y;
        }

        static void Select(PlayerAgent player, byte slot)
        {
            if (player.inventory != null) player.inventory.RequestSelectRpc(slot);
        }

        static Vector3 AimTarget(PlayerAgent player, int index)
        {
            Vector3 eye = player.eyePosition;
            Vector3 forward = Quaternion.Euler(0f, player.transform.eulerAngles.y + (index % 3 - 1) * 9f, 0f) * Vector3.forward;
            float reach = 22f + index * 6f;
            Vector3 point = eye + forward * reach;
            if (Game.terrain != null) point.y = Game.terrain.GetHeight(point.x, point.z) + (index % 2 == 0 ? 0.2f : 1.6f);
            return point;
        }

        static void AimAt(PlayerAgent player, Vector3 point)
        {
            if (player.motor == null || player.cameraRig == null || player.cameraRig.worldCamera == null) return;
            Transform view = player.cameraRig.worldCamera.transform;
            Vector3 direction = (point - view.position).normalized;
            Vector3 forward = view.forward;
            float yawDelta = Mathf.DeltaAngle(Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg);
            float pitchDelta = (Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) - Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f))) * Mathf.Rad2Deg;
            player.motor.AddRecoil(pitchDelta, yawDelta);
        }

        static void Arm(PlayerAgent player, int stage, string label)
        {
            firingStage = stage;
            shotsLeft = Mathf.Max(1, stages[stage].burst);
            lastAmmo = player.weapon != null ? player.weapon.ammoInMagazine : 0;
            shotLabel = label;
            shotAt = -1f;
            if (player.weapon == null) return;
            player.weapon.actionPlayed -= OnAction;
            player.weapon.actionPlayed += OnAction;
        }

        static void OnAction(AvatarAction action)
        {
            if (action != AvatarAction.Fire || shotLabel == null || shotAt >= 0f) return;
            shotAt = Time.unscaledTime;
            shotFrame = Time.frameCount;
        }

        static void UpdateFire(AutoPilot pilot, PlayerAgent player)
        {
            if (firingStage < 0 || player.weapon == null) return;
            int ammo = player.weapon.ammoInMagazine;
            if (ammo < lastAmmo) shotsLeft -= lastAmmo - ammo;
            lastAmmo = ammo;
            if (shotsLeft <= 0)
            {
                firingStage = -1;
                return;
            }
            WeaponDefinition held = player.weapon.heldWeapon;
            if (held != null && held.fireMode == FireMode.Auto)
            {
                GameInput.simulatedFire = true;
                return;
            }
            if (ammo <= 0 || held == null || Time.time < nextManual) return;
            nextManual = Time.time + WeaponController.ShotInterval(held, null) + 0.05f;
            shoot.Invoke(player.weapon, new object[] { Time.time, Time.time });
        }

        static void UpdateCaptures(AutoPilot pilot, PlayerAgent player)
        {
            if (shotAt < 0f || shotLabel == null) return;
            int frames = Time.frameCount - shotFrame;
            if (frames == 0) Capture(pilot, shotLabel + "_f0");
            if (frames == 1) Capture(pilot, shotLabel + "_f1");
            if (frames == 2) Capture(pilot, shotLabel + "_f2");
            if (frames == 3) Capture(pilot, shotLabel + "_f3");
            if (frames == 5) Capture(pilot, shotLabel + "_f5");
            if (frames == 8) Capture(pilot, shotLabel + "_f8");
            if (frames == 13)
            {
                Capture(pilot, shotLabel + "_f13");
                shotLabel = null;
                shotAt = -1f;
            }
        }

        static void Capture(AutoPilot pilot, string name)
        {
            captureIndex++;
            pilot.Shot(name);
        }

        static void Remote(AutoPilot pilot, PlayerAgent player, string label, float distance, float ahead, string gun)
        {
            Vector3 eye = player.eyePosition;
            Quaternion yaw = Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f);
            Vector3 origin = eye + yaw * new Vector3(distance * 0.55f, 0.2f, ahead);
            Vector3 target = eye + yaw * new Vector3(-distance * 0.55f, 0.6f, ahead + distance * 0.1f);
            if (Game.terrain != null)
            {
                origin.y = Mathf.Max(origin.y, Game.terrain.GetHeight(origin.x, origin.z) + 1.4f);
                target.y = Mathf.Max(target.y, Game.terrain.GetHeight(target.x, target.z) + 1.2f);
            }
            Clear(ref origin, eye);
            FireFake(pilot, gun, origin, target, label);
        }

        static void Clear(ref Vector3 origin, Vector3 eye)
        {
            for (int i = 0; i < 8; i++)
            {
                if (!Physics.Linecast(origin, eye, Layers.groundMask, QueryTriggerInteraction.Ignore)) return;
                origin += Vector3.up * 3f;
            }
        }

        static void Incoming(AutoPilot pilot, PlayerAgent player, string label, float distance, string gun)
        {
            Vector3 eye = player.eyePosition;
            Quaternion yaw = Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f);
            Vector3 origin = eye + yaw * new Vector3(6f, 0.4f, distance);
            if (Game.terrain != null) origin.y = Mathf.Max(origin.y, Game.terrain.GetHeight(origin.x, origin.z) + 1.4f);
            Clear(ref origin, eye);
            Vector3 target = eye + yaw * new Vector3(1.3f, 0.25f, 0f);
            FireFake(pilot, gun, origin, target, label);
        }

        static void FireFake(AutoPilot pilot, string gun, Vector3 origin, Vector3 target, string label)
        {
            ItemDefinition item = Game.items != null ? Game.items.Find(gun) : null;
            if (item == null || item.weapon == null || Game.projectiles == null) return;
            ushort index = Game.items.IndexOf(item);
            Vector3 direction = (target - origin).normalized;
            ProjectileSpec spec = WeaponController.BuildSpec(item.weapon, index, null, origin, direction, 7777);
            ShotPattern pattern = WeaponController.BuildPattern(item.weapon, null, Random.Range(1, int.MaxValue), item.weapon.adsSpread, 1f, false);
            Game.projectiles.SpawnVisualPattern(spec, pattern, origin);
            GameObject flash = ShotFx.FlashPrefab(item.weapon, false);
            if (flash != null) Vfx.Spawn(flash, origin, Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 0f, ShotFx.FlashRoll(item.weapon)), WeaponController.FlashScale(item.weapon));
            GunAudio.Remote(item.weapon, origin, GunAudio.EmitterOfObject(4242));
            if (label == null) return;
            shotLabel = label;
            shotAt = Time.unscaledTime;
            shotFrame = Time.frameCount;
            pilot.Note($"{label}: origem a {Vector3.Distance(origin, target):0} m");
        }

        static void Impacts(AutoPilot pilot, PlayerAgent player)
        {
            if (Game.terrain == null) return;
            Quaternion yaw = Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f);
            Vector3 center = player.transform.position + yaw * new Vector3(0f, 0f, 5f);
            ShotSurface[] surfaces = { ShotSurface.Dirt, ShotSurface.Sand, ShotSurface.Snow, ShotSurface.Wood, ShotSurface.Stone, ShotSurface.Metal, ShotSurface.Flesh, ShotSurface.Creature };
            for (int i = 0; i < surfaces.Length; i++)
            {
                Vector3 point = center + yaw * new Vector3((i - 3.5f) * 0.9f, 0f, 0f);
                point.y = Game.terrain.GetHeight(point.x, point.z) + 0.02f;
                ShotFx.Impact(surfaces[i], point, Vector3.up + yaw * Vector3.back * 0.6f, 40f, null, i == 0);
            }
            Vector3 camera = center + yaw * new Vector3(0f, 1.6f, -3.4f);
            camera.y = Game.terrain.GetHeight(camera.x, camera.z) + 1.5f;
            shotLabel = null;
            pilot.Note("impactos lado a lado: terra areia neve madeira pedra metal carne criatura");
            DroneLater(pilot, "w50_impactos", camera, center + Vector3.up * 0.3f, 3);
        }

        static void DroneLater(AutoPilot pilot, string name, Vector3 position, Vector3 target, int frames)
        {
            drones.Add((Time.frameCount + frames, name, position, target));
            drones.Add((Time.frameCount + frames + 8, name + "_b", position, target));
        }

        static void Holes(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 eye = player.eyePosition;
            Vector3 forward = Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f) * Vector3.forward;
            if (!Physics.Raycast(eye, forward, out RaycastHit hit, 80f, Layers.groundMask, QueryTriggerInteraction.Ignore))
            {
                Vector3 ground = eye + forward * 4f;
                if (Game.terrain != null) ground.y = Game.terrain.GetHeight(ground.x, ground.z);
                hit.point = ground;
                hit.normal = Vector3.up;
            }
            for (int i = 0; i < 14; i++)
            {
                Vector3 jitter = Vector3.ProjectOnPlane(Random.insideUnitSphere, hit.normal) * 0.6f;
                ShotFx.Hole(hit.point + jitter, hit.normal, Mathf.Lerp(0.07f, 0.14f, i / 13f), hit.collider);
            }
            ShotSurface wall = ShotFx.Classify(hit.collider, null, hit.point);
            ShotFx.Impact(wall == ShotSurface.Flesh ? ShotSurface.Stone : wall, hit.point, hit.normal, 40f, hit.collider, true);
            Vector3 camera = hit.point + hit.normal * 2.2f + Vector3.up * 0.3f;
            pilot.Note("furos de bala em " + (hit.collider != null ? hit.collider.name : "chao") + " a " + Vector3.Distance(eye, hit.point).ToString("0") + " m");
            DroneLater(pilot, "w51_furos", camera, hit.point, 4);
        }

        static void Blast(AutoPilot pilot, PlayerAgent player)
        {
            if (Game.projectiles == null || Game.terrain == null) return;
            Vector3 point = player.transform.position + Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f) * new Vector3(4f, 0f, 18f);
            point.y = Game.terrain.GetHeight(point.x, point.z);
            Game.projectiles.PlayExplosion(point, 5f, true);
            shotLabel = "w60_explosao";
            shotAt = Time.unscaledTime;
            shotFrame = Time.frameCount;
        }

        static void TickDrones(AutoPilot pilot)
        {
            for (int i = drones.Count - 1; i >= 0; i--)
            {
                if (Time.frameCount < drones[i].frame) continue;
                captureIndex++;
                pilot.DroneShot(drones[i].name, drones[i].position, drones[i].target, 60f, 600f);
                drones.RemoveAt(i);
            }
        }

        static void RunAudio(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 0.5f && pilot.Once("aGod") && player.vitals != null) player.vitals.godMode = true;
            if (tap == null && t > 1f)
            {
                AudioListener listener = player.cameraRig != null && player.cameraRig.worldCamera != null ? player.cameraRig.worldCamera.GetComponent<AudioListener>() : null;
                if (listener != null)
                {
                    tap = listener.gameObject.AddComponent<WAudioTap>();
                    tap.Begin(AudioSettings.outputSampleRate, 120);
                    recordStart = AudioSettings.dspTime;
                    pilot.Note($"gravando saida de audio a {AudioSettings.outputSampleRate} Hz em {listener.name}");
                }
            }
            if (tap == null) return;
            AudioListener.volume = 1f;
            float s = t - 2f;
            GunVoice[] voices = { GunVoice.Pistol, GunVoice.Revolver, GunVoice.Smg, GunVoice.Rifle, GunVoice.Lever, GunVoice.Hunting, GunVoice.Fifty, GunVoice.Shotgun, GunVoice.Lmg };
            for (int i = 0; i < voices.Length; i++)
            {
                GunVoice voice = voices[i];
                if (s > i * 1.8f && pilot.Once("aLocal" + i)) Cue("local_" + voice, 0f, () => GunAudio.Owner(voice, 1f, 990));
            }
            float burst = voices.Length * 1.8f + 0.5f;
            for (int k = 0; k < 10; k++)
            {
                if (s > burst + k / 11f && pilot.Once("aBurst" + k)) Cue("local_rajada_Rifle_" + k, 0f, () => GunAudio.Owner(GunVoice.Rifle, 1f, 990));
            }
            float[] distances = { 8f, 30f, 80f, 160f, 320f, 600f };
            float remote = burst + 4f;
            for (int i = 0; i < distances.Length; i++)
            {
                float d = distances[i];
                if (s > remote + i * 6f && pilot.Once("aRemote" + i)) Cue("remoto_Rifle_" + d + "m", d, () => GunAudio.Shot(GunVoice.Rifle, Ahead(player, d), 1f, 991, 1f));
            }
            float more = remote + distances.Length * 6f;
            if (s > more && pilot.Once("aFifty")) Cue("remoto_Fifty_900m", 900f, () => GunAudio.Shot(GunVoice.Fifty, Ahead(player, 900f), 1f, 992, 1f));
            if (s > more + 7f && pilot.Once("aPistolFar")) Cue("remoto_Pistol_300m", 300f, () => GunAudio.Shot(GunVoice.Pistol, Ahead(player, 300f), 1f, 993, 1f));
            for (int k = 0; k < 12; k++)
            {
                if (s > more + 12f + k / 11f && pilot.Once("aLmg" + k)) Cue("remoto_rajada_Lmg_150m_" + k, 150f, () => GunAudio.Shot(GunVoice.Lmg, Ahead(player, 150f), 1f, 994, 1f));
            }
            float bullets = more + 17.5f;
            if (s > bullets && pilot.Once("aCrack")) Cue("estalo_supersonico", 0f, () => Sfx.PlayAt(SfxId.BulletCrack, player.eyePosition + player.transform.right * 1.5f, 1f, 1f));
            if (s > bullets + 1f && pilot.Once("aWhiz")) Cue("zunido_subsonico", 0f, () => Sfx.PlayAt(SfxId.BulletWhiz, player.eyePosition + player.transform.right * 1.2f, 1f, 1f));
            SfxId[] impacts = { SfxId.ImpactDirt, SfxId.ImpactWood, SfxId.ImpactStone, SfxId.ImpactMetal, SfxId.ImpactFlesh, SfxId.ImpactCreature };
            for (int i = 0; i < impacts.Length; i++)
            {
                SfxId id = impacts[i];
                if (s > bullets + 2f + i * 0.7f && pilot.Once("aImpact" + i)) Cue("impacto_" + id, 6f, () => Sfx.PlayAt(id, Ahead(player, 6f), 0.8f, 1f));
            }
            float blasts = bullets + 7f;
            if (s > blasts && pilot.Once("aBlastNear")) Cue("explosao_20m", 20f, () => GunAudio.Blast(Ahead(player, 20f), 5f, true));
            if (s > blasts + 4f && pilot.Once("aBlastFar")) Cue("explosao_420m", 420f, () => GunAudio.Blast(Ahead(player, 420f), 5f, true));
            if (s > blasts + 9f && pilot.Once("aShell")) Cue("capsula", 1f, () => GunAudio.Shell(player.transform.position + player.transform.right * 0.5f, false, 0f, 0.9f));
            if (s > blasts + 10f && pilot.Once("aStop")) Stop(pilot);
            if (s > blasts + 11f && pilot.Once("aLeave")) pilot.Leave();
        }

        static void RunPerf(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (pilot.Once("pUncap"))
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
            }
            if (t > 1f && pilot.Once("pKit")) Kit(pilot, player);
            if (t > 3f && pilot.Once("pSpot")) Spot(pilot, player);
            if (t > 3.5f && pilot.Once("pFirst") && player.cameraRig != null && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 4f && pilot.Once("pGive")) Give(pilot, player, 0);
            if (t > 4.4f && pilot.Once("pHands")) Select(player, 0);
            if (t > 4.8f && pilot.Once("pSelect")) Select(player, 3);
            if (t > 6f && pilot.Once("pAim")) AimAt(player, AimTarget(player, 0));
            string[] phases = { "parado", "rajada_ak", "parado", "remotos_4x_lmg", "parado" };
            int phase = Mathf.FloorToInt((t - 8f) / 7f);
            if (phase != perfPhase)
            {
                if (perfPhase >= 0 && perfPhase < phases.Length) Report(pilot, phases[perfPhase]);
                perfPhase = phase;
                frameTimes.Clear();
                perfFrames = 0;
                perfAllocated = System.GC.GetAllocatedBytesForCurrentThread();
            }
            if (phase < 0 || phase >= phases.Length)
            {
                if (phase >= phases.Length && pilot.Once("pLeave")) pilot.Leave();
                return;
            }
            frameTimes.Add(Time.unscaledDeltaTime);
            perfFrames++;
            if (phase == 1)
            {
                GameInput.simulatedFire = true;
                if (player.weapon != null && player.weapon.ammoInMagazine <= 2) DebugCheats.Give(player, stages[0].ammo, 60);
            }
            if (phase == 3 && Time.time >= perfRemoteNext)
            {
                perfRemoteNext = Time.time + 1f / 11f;
                for (int k = 0; k < 4; k++)
                {
                    float distance = 30f + k * 25f;
                    Remote(pilot, player, null, distance, 20f + k * 8f, "metralhadora");
                }
            }
        }

        static void Report(AutoPilot pilot, string phase)
        {
            if (frameTimes.Count == 0) return;
            frameTimes.Sort();
            float sum = 0f;
            for (int i = 0; i < frameTimes.Count; i++) sum += frameTimes[i];
            float mean = sum / frameTimes.Count;
            float p95 = frameTimes[Mathf.Min(frameTimes.Count - 1, Mathf.FloorToInt(frameTimes.Count * 0.95f))];
            long allocated = System.GC.GetAllocatedBytesForCurrentThread() - perfAllocated;
            int voices = GunAudio.instance != null ? GunAudio.instance.activeVoices : -1;
            int tracers = Game.projectiles != null ? Game.projectiles.activeVisual : -1;
            pilot.Note($"perf {phase}: {frameTimes.Count} frames, {1f / mean:0} fps medio, {mean * 1000f:0.00} ms, p95 {p95 * 1000f:0.00} ms, alocado {allocated / Mathf.Max(1, perfFrames)} B/frame, vozes {voices}, projeteis visuais {tracers}");
        }

        static Vector3 Ahead(PlayerAgent player, float distance)
        {
            Vector3 point = player.eyePosition + player.transform.forward * distance;
            if (Game.terrain != null) point.y = Mathf.Max(point.y - 0.3f, Game.terrain.GetHeight(point.x, point.z) + 1.4f);
            return point;
        }

        static void Cue(string name, float distance, System.Action action)
        {
            double at = AudioSettings.dspTime - recordStart;
            action();
            cues.Add($"{at:0.0000};{name};{distance:0}");
        }

        static void Stop(AutoPilot pilot)
        {
            if (tap == null) return;
            tap.recording = false;
            string path = Path.Combine(pilot.shotFolder, "w_audio_mix.wav");
            tap.Save(path);
            var builder = new StringBuilder();
            foreach (string cue in cues) builder.AppendLine(cue);
            File.WriteAllText(Path.Combine(pilot.shotFolder, "w_audio_cues.csv"), builder.ToString());
            pilot.Note($"audio salvo: {tap.seconds:0.0} s, {cues.Count} marcas, vozes de tiro ativas agora {(GunAudio.instance != null ? GunAudio.instance.activeVoices : -1)}");
        }
    }

    public class WAudioTap : MonoBehaviour
    {
        public bool recording;
        public bool silence = true;
        float[] buffer;
        int written;
        int channels = 2;
        int rate = 48000;

        public float seconds => written / (float)Mathf.Max(1, channels * rate);

        public void Begin(int sampleRate, int maxSeconds)
        {
            rate = sampleRate;
            buffer = new float[sampleRate * 2 * maxSeconds];
            written = 0;
            recording = true;
        }

        void OnAudioFilterRead(float[] data, int count)
        {
            channels = count;
            if (recording && buffer != null)
            {
                int n = Mathf.Min(data.Length, buffer.Length - written);
                if (n > 0)
                {
                    System.Array.Copy(data, 0, buffer, written, n);
                    written += n;
                }
            }
            if (silence) System.Array.Clear(data, 0, data.Length);
        }

        static void Tag(BinaryWriter writer, string text)
        {
            foreach (char letter in text) writer.Write((byte)letter);
        }

        public void Save(string path)
        {
            int frames = written / Mathf.Max(1, channels);
            using (var stream = new FileStream(path, FileMode.Create))
            using (var writer = new BinaryWriter(stream))
            {
                int bytes = frames * channels * 2;
                Tag(writer, "RIFF");
                writer.Write(36 + bytes);
                Tag(writer, "WAVE");
                Tag(writer, "fmt ");
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)channels);
                writer.Write(rate);
                writer.Write(rate * channels * 2);
                writer.Write((short)(channels * 2));
                writer.Write((short)16);
                Tag(writer, "data");
                writer.Write(bytes);
                for (int i = 0; i < frames * channels; i++) writer.Write((short)Mathf.Clamp(Mathf.RoundToInt(buffer[i] * 32767f), -32768, 32767));
            }
        }
    }
}
