using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FarmHand
    {
        const float workGap = 0.4f;
        const float plantGap = 0.2f;
        const float waterGap = 0.34f;
        const float sweepGap = 0.16f;
        const float againAfter = 0.35f;
        const float uprootSeconds = 1.1f;
        const float checkStep = 0.08f;

        static string text;
        static int frame = -10;
        static float nextWork;
        static float nextSweep;
        static float heldSince = -1f;
        static float workedAt = -10f;
        static FarmFx worked;
        static ushort lastTile;
        static ushort firstTile;
        static float uproot;
        static ushort uprootTile;
        static bool tilling;
        static float nextCheck;
        static bool groundFound;
        static bool groundGood;
        static Vector3 groundPlace;
        static float groundTurn;
        static Vector2 groundTilt;
        static string groundReason;
        static Vector3 groundAim;

        public static string prompt => frame >= Time.frameCount - 1 ? text : null;
        public static float workAge => Time.time - workedAt;
        public static FarmFx lastWork => worked;

        static string FireKey => "[" + GameInput.FireLabel() + "] ";

        public static void Tick(FarmSystem system, PlayerAgent player, float dt)
        {
            text = null;
            if (!Ready(player))
            {
                heldSince = -1f;
                tilling = false;
                return;
            }
            frame = Time.frameCount;
            ItemDefinition item = player.inventory.heldItem;
            bool busy = player.interactor != null && player.interactor.current != null;
            int aimed = Aim(system, player, out Vector3 ground, out bool grounded);
            if (!busy && Gather(system, player, aimed)) return;
            if (FarmRules.IsHoe(item)) Till(system, player, aimed, ground, grounded, dt);
            else if (FarmRules.IsCan(item)) Water(system, player, aimed);
            else if (FarmRules.IsManure(item)) Enrich(system, aimed);
            else
            {
                CropPlant seed = FarmRules.SeedOf(item);
                if (seed != null) Sow(system, seed, aimed);
                else if (!busy && aimed >= 0) text = Describe(system.all[aimed]);
            }
            if (busy) text = null;
        }

        static bool Ready(PlayerAgent player)
        {
            if (player == null || !player.IsSpawned || !player.isAlive || player.inventory == null || !GameInput.gameplayEnabled) return false;
            if (player.cameraRig == null || !player.cameraRig.isActive || player.seat != null && player.seat.isBusy) return false;
            return player.buildTool == null || !player.buildTool.isActive;
        }

        static int Aim(FarmSystem system, PlayerAgent player, out Vector3 ground, out bool grounded)
        {
            PlayerCameraRig rig = player.cameraRig;
            Ray ray = rig.AimRay();
            float ahead = rig.isThirdPerson ? Mathf.Max(0f, Vector3.Dot(rig.eyePosition - ray.origin, ray.direction)) : 0f;
            float limit = ahead + FarmRules.reach;
            grounded = Physics.Raycast(ray.GetPoint(ahead), ray.direction, out RaycastHit hit, FarmRules.reach, Layers.groundMask, QueryTriggerInteraction.Ignore);
            ground = grounded ? hit.point : ray.GetPoint(limit);
            float far = grounded ? ahead + hit.distance : limit;
            if (system.all.Count == 0) return -1;
            for (float along = ahead + 0.3f; along < far; along += 0.18f)
            {
                Vector3 point = ray.GetPoint(along);
                int index = system.TileAt(point, 0f, 2.6f);
                if (index < 0) continue;
                FarmTileState tile = system.all[index];
                if (point.y - tile.spot.y <= Tall(tile)) return index;
            }
            return grounded ? system.TileAt(ground, 0.02f, 0.9f) : -1;
        }

        static float Tall(in FarmTileState tile)
        {
            if (tile.crop == 0) return 0.18f;
            FarmLibrary library = FarmLibrary.instance;
            Mesh mesh = library != null ? library.Crop(tile.crop, tile.stage) : null;
            return Mathf.Max(0.22f, mesh != null ? mesh.bounds.max.y : 0.5f);
        }

        static bool Gather(FarmSystem system, PlayerAgent player, int aimed)
        {
            bool held = GameInput.gameplayEnabled && GameInput.RawHeld(GameButton.Interact);
            bool pressed = GameInput.interactPressed;
            if (!held && !pressed) heldSince = -1f;
            bool ripe = aimed >= 0 && system.all[aimed].ripe;
            if (ripe)
            {
                FarmTileState tile = system.all[aimed];
                CropPlant plant = tile.plant;
                text = "[E] Colher " + plant.name + (plant.regrows ? " (segure para colher a fileira)" : " (segure para colher e replantar)");
                if (pressed)
                {
                    heldSince = Time.time;
                    firstTile = tile.id;
                    Cut(system, tile, false);
                }
                else if (held && heldSince >= 0f && Time.time >= nextSweep && Time.time - heldSince > againAfter && tile.id != lastTile) Cut(system, tile, !plant.regrows);
                return true;
            }
            if (held && heldSince >= 0f && firstTile != 0 && Time.time - heldSince > againAfter) Replant(system, player);
            if (aimed >= 0) return false;
            if (!CropField.Seek(player, FarmRules.reach, out Vector3 stalk, out CropKind kind)) return false;
            CropPlant wild = CropBook.Find(CropField.ItemOf(kind));
            if (wild == null) return false;
            if (!FarmRules.Works(player.inventory.heldItem)) text = "[E] Colher " + wild.name;
            if (pressed || held && heldSince >= 0f && Time.time >= nextSweep)
            {
                if (pressed) heldSince = Time.time;
                firstTile = 0;
                nextSweep = Time.time + 0.32f;
                Work(FarmFx.Harvest, 0f);
                system.PickFieldRpc(stalk);
            }
            return !string.IsNullOrEmpty(text);
        }

        static ushort replantTile;
        static string replantSeed;

        static void Cut(FarmSystem system, in FarmTileState tile, bool again)
        {
            lastTile = tile.id;
            nextSweep = Time.time + sweepGap;
            replantTile = !again && !tile.plant.regrows ? tile.id : (ushort)0;
            replantSeed = tile.plant.seed;
            Work(FarmFx.Harvest, 0f);
            system.HarvestRpc(tile.id, again);
        }

        static void Replant(FarmSystem system, PlayerAgent player)
        {
            if (replantTile == 0) return;
            ushort id = replantTile;
            replantTile = 0;
            system.ReplantRpc(id, replantSeed);
            Work(FarmFx.Plant, 0f);
        }

        static void Till(FarmSystem system, PlayerAgent player, int aimed, Vector3 ground, bool grounded, float dt)
        {
            if (!GameInput.fireHeld) tilling = false;
            if (aimed >= 0 && system.all[aimed].crop != 0 && !tilling)
            {
                FarmTileState tile = system.all[aimed];
                text = FireKey + "Segure para arrancar (" + tile.plant.name + ")";
                if (!GameInput.fireHeld || uprootTile != tile.id)
                {
                    uproot = 0f;
                    uprootTile = tile.id;
                }
                if (!GameInput.fireHeld) return;
                uproot += dt;
                if (uproot < uprootSeconds) return;
                uproot = 0f;
                Work(FarmFx.Till, workGap * 2f);
                system.UprootRpc(tile.id);
                return;
            }
            if (Time.time >= nextCheck || Time.time < nextCheck - checkStep || (ground - groundAim).sqrMagnitude > 0.04f)
            {
                nextCheck = Time.time + checkStep;
                groundAim = ground;
                groundReason = null;
                groundFound = grounded && Flat(ground);
                groundGood = groundFound && system.Seek(ground, player.transform.eulerAngles.y, out groundPlace, out groundTurn, out groundTilt, out groundReason);
            }
            if (!groundFound) return;
            if (!groundGood)
            {
                text = groundReason;
                if (GameInput.firePressed && groundReason != null) Sfx.Play(SfxId.UiError, 0.5f);
                if (groundReason != null) Frame(ground, Quaternion.identity, false);
                return;
            }
            text = FireKey + (system.all.Count == 0 ? "Arar a terra" : "Arar (segure e ande)");
            Frame(groundPlace, Quaternion.FromToRotation(Vector3.up, new Vector3(groundTilt.x, 1f, groundTilt.y).normalized) * Quaternion.Euler(0f, groundTurn, 0f), true);
            if (!GameInput.fireHeld || Time.time < nextWork) return;
            tilling = true;
            Work(FarmFx.Till, workGap);
            nextCheck = 0f;
            system.TillRpc(groundPlace, groundTurn);
        }

        static bool Flat(Vector3 point) => Game.terrain != null && Game.terrain.isGenerated && point.y - Game.terrain.EarthBase(point.x, point.z) < 0.6f;

        static void Sow(FarmSystem system, CropPlant seed, int aimed)
        {
            bool free = aimed >= 0 && system.all[aimed].crop == 0;
            if (!free)
            {
                text = aimed >= 0 ? Describe(system.all[aimed]) : "Mire em terra arada para plantar " + seed.name;
                return;
            }
            FarmTileState tile = system.all[aimed];
            if (!CropBook.GrowsIn(seed, FarmSystem.mapIndex, tile.Has(FarmMark.Roofed)))
            {
                text = seed.name + " só pega em outro clima, ou numa estufa";
                return;
            }
            if (seed.tree && system.TreeNear(tile.spot, tile.id))
            {
                text = "Muito perto de outra árvore";
                return;
            }
            text = FireKey + "Plantar " + seed.name + " (segure e ande)";
            Frame(tile.spot + Vector3.up * 0.07f, tile.rotation, true);
            if (!GameInput.fireHeld || Time.time < nextWork || tile.id == lastTile && worked == FarmFx.Plant && workAge < 0.6f) return;
            lastTile = tile.id;
            Work(FarmFx.Plant, plantGap);
            system.PlantRpc(tile.id);
        }

        static void Water(FarmSystem system, PlayerAgent player, int aimed)
        {
            int left = FarmRules.CanLeft(player.inventory.heldStack);
            bool tile = aimed >= 0;
            if (left < FarmRules.canUses && (!tile || left == 0) && FarmGround.WaterAt(player))
            {
                text = FireKey + "Encher o regador";
                if (!GameInput.firePressed || Time.time < nextWork) return;
                Work(FarmFx.Fill, 0.7f);
                system.FillCanRpc();
                return;
            }
            if (left == 0)
            {
                text = "Regador vazio: encha na água ou no poço";
                if (GameInput.firePressed) Sfx.Play(SfxId.UiError, 0.5f);
                return;
            }
            if (!tile) return;
            FarmTileState plot = system.all[aimed];
            text = FireKey + "Regar (" + left + "/" + FarmRules.canUses + ")" + (plot.crop != 0 ? "  " + Describe(plot) : string.Empty);
            if (!GameInput.fireHeld || Time.time < nextWork) return;
            if (!GameInput.firePressed && system.Nearest(plot.spot, FarmRules.waterRadius, near => !near.Has(FarmMark.Wet)) < 0) return;
            Work(FarmFx.Water, waterGap);
            system.WaterRpc(plot.spot);
        }

        static void Enrich(FarmSystem system, int aimed)
        {
            if (aimed < 0)
            {
                text = "Mire numa terra arada para adubar";
                return;
            }
            FarmTileState tile = system.all[aimed];
            if (tile.Has(FarmMark.Rich))
            {
                text = "Esta terra já está adubada";
                return;
            }
            text = FireKey + "Adubar: cresce mais rápido e rende mais um";
            if (!GameInput.fireHeld || Time.time < nextWork) return;
            Work(FarmFx.Plant, plantGap * 1.4f);
            system.EnrichRpc(tile.id);
        }

        public static string Describe(in FarmTileState tile)
        {
            CropPlant plant = tile.plant;
            if (plant == null) return tile.Has(FarmMark.Bed) ? "Canteiro vazio: plante uma semente" : "Terra arada: plante uma semente";
            if (tile.ripe) return plant.name + " no ponto";
            string line = plant.name + " " + tile.grown + "%";
            float pace = FarmRules.Pace(plant, FarmSystem.mapIndex, tile.marks);
            if (Game.world != null && pace > 0f)
            {
                float minutes = (1f - tile.growth) / pace * Game.world.cycleLength / 60f;
                line += minutes < 1f ? ", quase lá" : ", uns " + Mathf.CeilToInt(minutes) + " min";
            }
            if (!tile.Has(FarmMark.Wet)) line += ", com sede";
            if (tile.Has(FarmMark.Slow)) line += ", sofrendo com o clima";
            if (tile.bites > 0) line += ", beliscado";
            return line;
        }

        static void Work(FarmFx kind, float gap)
        {
            worked = kind;
            workedAt = Time.time;
            if (gap > 0f) nextWork = Time.time + gap;
            PlayerAgent player = Game.localPlayer;
            if (player != null && player.model != null) player.model.PlayFarm(kind);
            if (kind == FarmFx.Till) Sfx.Play(SfxId.Whoosh, 0.4f, 0.9f);
        }

        static void Frame(Vector3 place, Quaternion turn, bool good)
        {
            FarmLibrary library = FarmLibrary.instance;
            if (library == null || library.frame == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            Material paint = good ? library.frameGood : library.frameBad;
            if (paint == null) return;
            var look = new RenderParams(paint) { layer = Layers.world, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false };
            Graphics.RenderMesh(look, library.frame, 0, Matrix4x4.TRS(place + Vector3.up * 0.03f, turn, Vector3.one));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            text = null;
            frame = -10;
            nextWork = 0f;
            nextSweep = 0f;
            heldSince = -1f;
            workedAt = -10f;
            worked = FarmFx.Till;
            lastTile = 0;
            firstTile = 0;
            uproot = 0f;
            uprootTile = 0;
            tilling = false;
            nextCheck = 0f;
            groundFound = false;
            groundGood = false;
            groundReason = null;
            replantTile = 0;
            replantSeed = null;
        }
    }
}
