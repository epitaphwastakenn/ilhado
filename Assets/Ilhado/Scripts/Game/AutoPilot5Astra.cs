using System.Collections;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5Astra
    {
        static bool firing;
        static bool walking;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            firing = false;
            walking = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-astraNet") >= 0) GameEvents.localPlayerReady += Observe;
            AutoPilot.RegisterMode("astraNet", (pilot, player, t) =>
            {
                if (t > 2 && pilot.Once("astraNet")) pilot.StartCoroutine(SendSwings(pilot, player));
                GameInput.simulatedFire = firing;
            });
            AutoPilot.RegisterMode("astraStone", (pilot, player, t) =>
            {
                if (t > 2 && pilot.Once("astraStone")) pilot.StartCoroutine(StoneTools(pilot, player));
            });
            AutoPilot.RegisterMode("astraMelee", (pilot, player, t) =>
            {
                if (t > 2 && pilot.Once("astra")) pilot.StartCoroutine(Strips(pilot, player));
                GameInput.simulatedMove = walking ? Vector2.up : Vector2.zero;
                GameInput.simulatedFire = firing;
            });
        }

        static void Observe(PlayerAgent player)
        {
            var pilot = Object.FindAnyObjectByType<AutoPilot>();
            if (pilot != null) pilot.StartCoroutine(ObserveSwings(pilot, player));
        }

        static IEnumerator ObserveSwings(AutoPilot pilot, PlayerAgent player)
        {
            while (!Game.worldReady || Game.players.Count < 2) yield return null;
            foreach (PlayerAgent agent in Game.players)
            {
                var actor = agent;
                actor.weapon.actionPlayed += action =>
                {
                    if (action != AvatarAction.Swing) return;
                    pilot.Note($"golpe dono={actor.OwnerClientId} local={actor == player} passo={actor.weapon.meleeStep} item={actor.weapon.heldItem?.id} posição={actor.transform.position} direção={actor.AimRay().direction}");
                };
            }
            if (Game.isServer) yield break;
            PlayerAgent other = null;
            foreach (PlayerAgent actor in Game.players) if (actor != player) other = actor;
            if (other == null) yield break;
            int swings = 0;
            bool valid = true;
            other.weapon.actionPlayed += action =>
            {
                if (action != AvatarAction.Swing) return;
                valid &= other.weapon.meleeStep == swings % 3 && other.model.meleeStep == other.weapon.meleeStep;
                swings++;
                if (swings == 3) pilot.Note($"{(valid ? "OK" : "FALHA")} combo remoto 0/1/2, golpes={swings}");
            };
        }

        static IEnumerator SendSwings(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            player.inventory.ServerClear();
            DebugCheats.Give(player, "faca", 1);
            player.inventory.RequestSelectRpc(2);
            float limit = Time.time + 46f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            yield return new WaitForSeconds(8);
            int sent = 0;
            void Count(AvatarAction action)
            {
                if (action == AvatarAction.Swing) sent++;
            }
            player.weapon.actionPlayed += Count;
            firing = true;
            limit = Time.time + 4;
            while (sent < 3 && Time.time < limit) yield return null;
            firing = false;
            player.weapon.actionPlayed -= Count;
            pilot.Note($"{(sent == 3 && Game.players.Count == 2 ? "OK" : "FALHA")} golpes enviados={sent} jogadores={Game.players.Count}");
            limit = Time.time + 35;
            while (Game.players.Count > 1 && Time.time < limit) yield return null;
            pilot.Leave();
        }

        static IEnumerator StoneTools(AutoPilot pilot, PlayerAgent player)
        {
            int passed = 0;
            int failed = 0;
            void Check(bool ok, string text)
            {
                if (ok) passed++;
                else failed++;
                pilot.Note((ok ? "OK " : "FALHA ") + text);
            }
            player.vitals.godMode = true;
            var view = player.cameraRig.GetComponentInChildren<ViewModel>(true);
            var crafting = Game.data.crafting;
            foreach (string id in new[] { "machado", "picareta", "faca", "facao", "martelo", "taco" }) Check(Game.items.Find(id) != null, $"id antigo {id} continua no banco");
            foreach (var (recipe, result, station) in new[] { ("machado_pedra", "machado_pedra", CraftingStationKind.Bench), ("picareta_pedra", "picareta_pedra", CraftingStationKind.Bench), ("machado", "machado", CraftingStationKind.Anvil), ("picareta", "picareta", CraftingStationKind.Anvil) })
            {
                int index = crafting.IndexOf(recipe);
                var found = index >= 0 ? crafting.Get(index) : null;
                Check(found != null && found.result != null && found.result.id == result && found.station == station, $"receita {recipe} produz {found?.result?.id} em {found?.station}");
            }
            foreach (var (stone, metal, axe) in new[] { ("machado_pedra", "machado", true), ("picareta_pedra", "picareta", false) })
            {
                var item = Game.items.Find(stone);
                var twin = Game.items.Find(metal);
                Check(item != null && item.icon != null && item.mesh != null && item.mesh.vertexCount > 0, $"{stone} tem ícone e modelo ({item?.mesh?.triangles.Length / 3} triângulos)");
                if (item == null || twin == null) continue;
                Check(item.mesh != twin.mesh && item.icon != twin.icon, $"{stone} tem modelo e ícone próprios");
                var tool = item.weapon;
                Check(tool != null && tool.weaponClass == WeaponClass.Tool && item.category == ItemCategory.Tool, $"{stone} é ferramenta");
                Check(item.width == twin.width && item.height == twin.height && item.maxStack == twin.maxStack, $"{stone} ocupa {item.width}x{item.height} como {metal}");
                Check(tool.meleeDamage == twin.weapon.meleeDamage && tool.meleeRange == twin.weapon.meleeRange && tool.meleeRate == twin.weapon.meleeRate, $"{stone} dano={tool.meleeDamage} alcance={tool.meleeRange} cadência={tool.meleeRate}");
                ushort index = Game.items.IndexOf(item);
                float wood = BuildingSystem.ToolDamage(BuildTier.Wood, index);
                float rock = BuildingSystem.ToolDamage(BuildTier.Stone, index);
                float steel = BuildingSystem.ToolDamage(BuildTier.Metal, index);
                Check(wood == (axe ? 2 : 0) && rock == (axe ? 0 : 1) && steel == 0, $"{stone} em construções: madeira {wood} pedra {rock} metal {steel}");
                Check(ResourceSystem.CanGather(tool, ResourceKind.Metal) == !axe, $"{stone} minério de metal: {ResourceSystem.CanGather(tool, ResourceKind.Metal)}");
                Check(InventoryRules.IsSecondaryItem(item) && InventoryRules.IsEquippableWeapon(item) && !InventoryRules.IsThrowable(item), $"{stone} segue as regras de arma secundária");
                var keys = new int[2];
                for (int k = 0; k < 2; k++)
                {
                    player.inventory.ServerClear();
                    yield return null;
                    DebugCheats.Give(player, k == 0 ? stone : metal, 1);
                    yield return null;
                    var model = player.inventory.model;
                    ushort wanted = Game.items.IndexOf(k == 0 ? stone : metal);
                    keys[k] = model.Equipped(EquipSlot.Primary).item == wanted ? 1 : model.Equipped(EquipSlot.Secondary).item == wanted ? 2 : System.Array.IndexOf(model.hotbar, wanted) + 1;
                }
                Check(keys[0] == keys[1], $"{stone} entra na tecla {keys[0]}, {metal} na tecla {keys[1]}");
                player.inventory.ServerClear();
                yield return null;
                DebugCheats.Give(player, stone, 1);
                yield return null;
                player.inventory.RequestBindHotbarRpc(3, index);
                player.inventory.RequestSelectRpc(3);
                float limit = Time.time + 1.5f;
                while (Time.time < limit && (player.weapon.heldItem != item || player.weapon.drawProgress01 < 1f)) yield return null;
                Check(player.weapon.heldItem == item && player.model.heldItem == item && view.weaponFilter.sharedMesh == item.mesh, $"{stone} na mão nas duas câmeras");
                yield return new WaitForSeconds(.3f);
                pilot.Shot("mao_" + stone);
                var dropped = WorldItem.ServerSpawn(Game.items.Create(stone), player.transform.position + player.transform.forward * 1.4f + Vector3.up);
                yield return new WaitForSeconds(.4f);
                Check(dropped != null && dropped.definition == item && dropped.meshFilter.sharedMesh == item.mesh, $"{stone} no chão com o modelo certo");
                if (dropped != null) pilot.DroneShot("chao_" + stone, dropped.transform.position + new Vector3(.55f, .6f, .55f), dropped.transform.position, 40, 60);
            }
            pilot.Note($"ASTRA pedra: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator Strips(AutoPilot pilot, PlayerAgent player)
        {
            var camera = player.cameraRig;
            var view = camera.GetComponentInChildren<ViewModel>(true);
            var model = player.model;
            var weapon = player.weapon;
            player.vitals.godMode = true;
            var end = new WaitForEndOfFrame();
            const int width = 480;
            const int height = 270;
            var tile = RenderTexture.GetTemporary(width, height, 0);
            float[] marks = { 0, .12f, .22f, .32f, .4f, WeaponController.swingContact, .535f, .67f, .8f, .955f };
            var strip = new Texture2D(width * marks.Length, height, TextureFormat.RGB24, false);
            var profile = new Texture2D(strip.width, height, TextureFormat.RGB24, false);
            int checks = 0;
            int failures = 0;
            void Profile(int n, float lift)
            {
                var lens = camera.worldCamera;
                var rig = lens.transform;
                rig.GetPositionAndRotation(out var origin, out var rotation);
                float fov = lens.fieldOfView;
                var target = player.transform.position + Vector3.up * lift + player.transform.forward * .3f;
                rig.position = target + player.transform.right * 1.3f + player.transform.forward * 1.7f + Vector3.up * .22f;
                rig.LookAt(target);
                lens.fieldOfView = 40;
                lens.Render();
                var previous = RenderTexture.active;
                Graphics.Blit(lens.targetTexture, tile);
                RenderTexture.active = tile;
                profile.ReadPixels(new Rect(0, 0, width, height), width * n, 0, false);
                RenderTexture.active = previous;
                lens.fieldOfView = fov;
                rig.SetPositionAndRotation(origin, rotation);
            }
            for (int pass = 0; pass < 2; pass++)
            {
                bool third = pass == 1;
                camera.SetThirdPerson(third);
                if (third) camera.thirdPersonOffset = new Vector3(1.02f, .26f, -1.6f);
                foreach (string id in new[] { "faca", "facao", "machado", "picareta", "taco", "martelo", "machado_pedra", "picareta_pedra" })
                {
                    player.inventory.ServerClear();
                    yield return null;
                    DebugCheats.Give(player, id, 1);
                    yield return null;
                    player.inventory.RequestBindHotbarRpc(3, Game.items.IndexOf(id));
                    player.inventory.RequestSelectRpc(3);
                    float limit = Time.time + 1.5f;
                    while (Time.time < limit && (weapon.heldItem?.id != id || weapon.drawProgress01 < 1f)) yield return null;
                    if (weapon.heldItem?.id != id || model.heldItem?.id != id)
                    {
                        failures++;
                        pilot.Note($"FALHA equipar {id} vista {pass}");
                        continue;
                    }
                    int count = id == "faca" ? 3 : id.EndsWith("_pedra") ? 1 : 2;
                    float previousDelta = Time.captureDeltaTime;
                    Time.captureDeltaTime = Mathf.Min(.6f, weapon.swingDuration * .9f) / 80;
                    for (int step = 0; step < count; step++)
                    {
                        string name = $"{id}_{pass + 1}p_{step}";
                        int n = 0;
                        float gap = 0;
                        float contact = 0;
                        float minZ = float.MaxValue;
                        limit = Time.time + 1.65f;
                        firing = true;
                        bool started = false;
                        while (Time.time < limit && n < marks.Length)
                        {
                            yield return end;
                            float t = weapon.swingProgress01;
                            if (t <= 0 || weapon.meleeStep != step)
                            {
                                if (started) break;
                                continue;
                            }
                            firing = false;
                            started = true;
                            var frame = MeleeMoves.Sample(id, t, step, 0, 0, false);
                            if (third)
                            {
                                var right = model.handRight;
                                var center = right.position + (right.position - model.forearmRight.position).normalized * model.handLength;
                                gap = Mathf.Max(gap, Vector3.Distance(center, model.heldItemTransform.TransformPoint(Vector3.down * frame.slide)));
                                var hand = model.handLeft;
                                var palm = hand.position + (hand.position - model.forearmLeft.position).normalized * model.handLength;
                                if (frame.support > 0) gap = Mathf.Max(gap, Vector3.Distance(palm, model.heldItemTransform.TransformPoint(Vector3.up * (frame.support - frame.slide))));
                            }
                            else
                            {
                                if (frame.support > 0) gap = Mathf.Max(gap, Vector3.Distance(view.leftArm.position, view.weaponPivot.TransformPoint(Vector3.up * (frame.support - frame.slide))));
                                gap = Mathf.Max(gap, Vector3.Distance(view.rightArm.position, view.weaponPivot.TransformPoint(Vector3.down * frame.slide)));
                                var bounds = view.weaponFilter.sharedMesh.bounds;
                                for (int i = 0; i < 8; i++)
                                {
                                    var point = bounds.center + Vector3.Scale(bounds.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                                    minZ = Mathf.Min(minZ, camera.viewModelCamera.transform.InverseTransformPoint(view.weaponPivot.TransformPoint(point)).z);
                                }
                            }
                            if (t < marks[n]) continue;
                            if (marks[n] == WeaponController.swingContact) contact = t;
                            var previous = RenderTexture.active;
                            Graphics.Blit(Game.pixels.screenCamera.targetTexture, tile);
                            RenderTexture.active = tile;
                            strip.ReadPixels(new Rect(0, 0, width, height), width * n, 0, false);
                            RenderTexture.active = previous;
                            if (third) Profile(n, 1.3f);
                            n++;
                        }
                        firing = false;
                        bool ok = n == marks.Length && contact < .52f && gap < .01f && (third || minZ > camera.viewModelCamera.nearClipPlane);
                        checks++;
                        if (!ok) failures++;
                        pilot.Note($"{(ok ? "OK" : "FALHA")} {name} quadros={n} contato={contact:0.000} mão={gap * 1000:0}mm" + (third ? "" : $" z={minZ:0.000}m"));
                        if (third && n == marks.Length) File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + "_side.png"), profile.EncodeToPNG());
                        if (n == marks.Length) File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), strip.EncodeToPNG());
                    }
                    Time.captureDeltaTime = previousDelta;
                }
            }
            foreach (string stance in new[] { "walk", "sprint", "crouch", "prone", "swim" })
            {
                var motor = player.motor;
                if (stance == "prone") GameInput.SimulatePress(GameButton.Prone);
                if (stance == "swim")
                {
                    if (motor.isProne) GameInput.SimulatePress(GameButton.Prone);
                    yield return new WaitForSeconds(.5f);
                    motor.Teleport(new Vector3(Game.terrain.islandRadius * 1.04f, Game.terrain.seaLevel - 1.7f, 0), -90);
                }
                bool move = stance == "walk" || stance == "sprint";
                GameInput.simulatedSprint = stance == "sprint";
                GameInput.simulatedCrouch = stance == "crouch";
                walking = move;
                yield return new WaitForSeconds(.8f);
                bool matches = stance switch
                {
                    "walk" => motor.speed01 > .1f,
                    "sprint" => motor.isSprinting,
                    "crouch" => motor.isCrouching,
                    "prone" => motor.isProne,
                    _ => motor.isSwimming
                };
                float lift = motor.isProne ? .35f : motor.isCrouching ? .95f : stance == "swim" ? .9f : 1.3f;
                foreach (string id in new[] { "faca", "machado" })
                {
                    player.inventory.ServerClear();
                    yield return null;
                    DebugCheats.Give(player, id, 1);
                    yield return null;
                    player.inventory.RequestBindHotbarRpc(3, Game.items.IndexOf(id));
                    player.inventory.RequestSelectRpc(3);
                    float limit = Time.time + 1.5f;
                    while (Time.time < limit && (weapon.heldItem?.id != id || weapon.drawProgress01 < 1f)) yield return null;
                    yield return new WaitForSeconds(.45f);
                    int n = 0;
                    if (move)
                    {
                        yield return end;
                        Profile(0, lift);
                        n = 1;
                    }
                    else
                    {
                        float previousDelta = Time.captureDeltaTime;
                        Time.captureDeltaTime = Mathf.Min(.6f, weapon.swingDuration * .9f) / 80;
                        limit = Time.time + 1.65f;
                        firing = true;
                        bool started = false;
                        while (Time.time < limit && n < marks.Length)
                        {
                            yield return end;
                            float t = weapon.swingProgress01;
                            if (t <= 0)
                            {
                                if (started) break;
                                continue;
                            }
                            firing = false;
                            started = true;
                            if (t < marks[n]) continue;
                            Profile(n, lift);
                            n++;
                        }
                        firing = false;
                        Time.captureDeltaTime = previousDelta;
                        matches &= n == marks.Length;
                    }
                    var cut = new Texture2D(width * n, height, TextureFormat.RGB24, false);
                    if (n > 0) cut.SetPixels(profile.GetPixels(0, 0, width * n, height));
                    File.WriteAllBytes(Path.Combine(pilot.shotFolder, $"{stance}_{id}.png"), cut.EncodeToPNG());
                    Object.Destroy(cut);
                    yield return new WaitForSeconds(.5f);
                }
                walking = false;
                GameInput.simulatedCrouch = false;
                GameInput.simulatedSprint = false;
                if (!matches) failures++;
                pilot.Note($"{(matches ? "OK" : "FALHA")} {stance}");
                yield return new WaitForSeconds(.35f);
            }
            Object.Destroy(profile);
            RenderTexture.ReleaseTemporary(tile);
            Object.Destroy(strip);
            pilot.Note($"ASTRA sequências={checks} posturas=5 falhas={failures}");
            pilot.Leave();
        }
    }
}
