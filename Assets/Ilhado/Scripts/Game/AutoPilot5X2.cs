using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5X2
    {
        static readonly string[] heldItems = { "faca", "machado", "taco", "fuzil_ak", "escopeta_pump", "awp", "sniper_50", "pistola", "megabuster", "bandagem", "agua", "granada" };

        static Vector2 move;
        static bool sprint;
        static bool crouch;
        static bool fire;
        static bool rise;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Still();
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("x2Rules", (pilot, player, t) => Drive(pilot, player, t, Rules));
            AutoPilot.RegisterMode("x2Hands", (pilot, player, t) => Drive(pilot, player, t, Hands));
            AutoPilot.RegisterMode("x2Menu", (pilot, player, t) => pilot.Leave());
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-x2Menu") < 0) return;
            var watcher = new GameObject("[Menu do personagem]");
            Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<MenuWatch>();
        }

        class MenuWatch : MonoBehaviour
        {
            float opened;
            float ready;
            string times = string.Empty;

            void Update()
            {
                if (Game.ui == null || Game.ui.creator == null) return;
                AutoPilot pilot = FindAnyObjectByType<AutoPilot>();
                if (Time.timeSinceLevelLoad > 2f && opened <= 0f && !Game.ui.creator.isOpen)
                {
                    float before = Time.realtimeSinceStartup;
                    Game.ui.OpenCreator();
                    pilot.Note($"abrir a tela no menu: {(Time.realtimeSinceStartup - before) * 1000f:0} ms");
                }
                bool open = Game.ui.creator.isOpen;
                float now = Time.realtimeSinceStartup;
                if (!open)
                {
                    if (opened > 0f && pilot != null && pilot.Once("x2Menu")) pilot.Note($"tela de personagem: miniaturas prontas em {ready * 1000f:0} ms, primeiros quadros em ms:{times}");
                    return;
                }
                if (opened <= 0f) opened = now;
                if (times.Length < 200) times += $" {Time.unscaledDeltaTime * 1000f:0}";
                if (ready > 0f || Game.ui.creator.isBusy || now - opened < 0.3f) return;
                ready = now - opened;
                pilot.Shot("x2_personagem");
            }
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> routine)
        {
            if (t > 2f && player.motor.isPlaced && pilot.Once("x2")) pilot.StartCoroutine(routine(pilot, player));
            GameInput.simulatedMove = move;
            GameInput.simulatedSprint = sprint;
            GameInput.simulatedCrouch = crouch;
            GameInput.simulatedFire = fire;
            GameInput.simulatedRise = rise;
        }

        static void Still()
        {
            move = Vector2.zero;
            sprint = crouch = fire = rise = false;
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static float Flat(Vector3 velocity) => new Vector2(velocity.x, velocity.z).magnitude;

        static IEnumerator Rules(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            GameSettings.thirdPerson = false;
            player.cameraRig.SetThirdPerson(false);
            yield return Shallows(pilot, player);
            yield return Slides(pilot, player);
            yield return Luck(pilot, player);
            yield return Invites(pilot);
            pilot.Note($"resultado x2Rules: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static bool FindDepth(float depth, out Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int k = 0; k < 360; k += 3)
            {
                Vector3 outward = Quaternion.Euler(0f, k, 0f) * Vector3.forward;
                float reach = terrain.boundaryRadius;
                while (reach > 100f && terrain.GetHeight(outward.x * reach, outward.z * reach) < terrain.seaLevel - depth) reach -= 0.25f;
                spot = outward * reach;
                spot.y = terrain.GetHeight(spot.x, spot.z);
                if (reach <= 100f || Mathf.Abs(terrain.seaLevel - depth - spot.y) > 0.1f) continue;
                if (Physics.CheckSphere(spot + Vector3.up * 2.5f, 2f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) continue;
                return true;
            }
            spot = Vector3.zero;
            return false;
        }

        static IEnumerator Shallows(AutoPilot pilot, PlayerAgent player)
        {
            if (!FindDepth(1.3f, out Vector3 spot))
            {
                Check(pilot, false, "sem praia com 1,3 m de água");
                yield break;
            }
            var breath = player.GetComponent<PlayerBreath>();
            foreach (string gun in new[] { "pistola", "megabuster" })
            {
                player.inventory.ServerClear();
                yield return null;
                DebugCheats.Give(player, gun, 1);
                DebugCheats.Give(player, "municao_9mm", 30);
                yield return Hold(player, gun);
                GameInput.SimulatePress(GameButton.Reload);
                yield return new WaitForSeconds(3f);
                int shots = 0;
                void Count(AvatarAction action)
                {
                    if (action == AvatarAction.Fire) shots++;
                }
                player.weapon.actionPlayed += Count;
                foreach (string pose in new[] { "em pé", "agachado", "deitado", "nadando no fundo" })
                {
                    Still();
                    bool deep = pose == "nadando no fundo" && FindDepth(6f, out Vector3 far);
                    Vector3 place = spot;
                    if (deep) FindDepth(6f, out place);
                    if (pose == "agachado") FindDepth(1.52f, out place);
                    player.motor.Teleport(place + Vector3.up * 0.05f, 0f);
                    yield return new WaitForSeconds(0.6f);
                    if (pose == "agachado" || deep) crouch = true;
                    if (pose == "deitado") GameInput.SimulatePress(GameButton.Prone);
                    yield return new WaitForSeconds(1.5f);
                    float air = breath.serverAir;
                    float depth = player.motor.eyeDepth;
                    shots = 0;
                    for (int i = 0; i < 4; i++)
                    {
                        fire = true;
                        GameInput.simulatedFireFrame = Time.frameCount;
                        yield return new WaitForSeconds(0.1f);
                        fire = false;
                        yield return new WaitForSeconds(0.4f);
                    }
                    bool under = pose != "em pé";
                    float lost = air - breath.serverAir;
                    bool ok = under ? shots == 0 && lost > 0.02f : shots > 0 && lost <= 0f;
                    Check(pilot, ok, $"{gun} {pose} em água rasa ou funda: olho {depth:0.00} m abaixo, nadando={player.motor.isSwimming}, tiros={shots}, fôlego perdido em 2 s={lost:0.000}");
                    if (pose == "deitado") GameInput.SimulatePress(GameButton.Prone);
                    Still();
                    yield return new WaitForSeconds(0.8f);
                }
                player.weapon.actionPlayed -= Count;
            }
        }

        static IEnumerator Slides(AutoPilot pilot, PlayerAgent player)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.layer = Layers.world;
            floor.transform.position = new Vector3(0f, 299.5f, 0f);
            floor.transform.localScale = new Vector3(60f, 1f, 200f);
            Physics.SyncTransforms();
            var speeds = new float[2];
            var after = new float[2];
            for (int pass = 0; pass < 2; pass++)
            {
                Still();
                player.motor.Teleport(new Vector3(0f, 300.05f, -80f), 0f);
                yield return new WaitForSeconds(3.2f);
                move = Vector2.up;
                sprint = true;
                yield return new WaitForSeconds(1.2f);
                crouch = true;
                yield return new WaitForSeconds(0.5f);
                if (pass == 1) player.motor.ApplySlow(25f, 0.5f);
                yield return new WaitForSeconds(0.35f);
                speeds[pass] = Flat(player.motor.velocity);
                yield return new WaitForSeconds(0.55f);
                after[pass] = Flat(player.motor.velocity);
            }
            Still();
            Check(pilot, speeds[0] > 9f && Mathf.Abs(speeds[1] / speeds[0] - 0.75f) < 0.06f && after[1] > after[0] * 0.93f, $"choque de 25% no deslize: {speeds[0]:0.0} para {speeds[1]:0.0} m/s, depois do choque {after[1]:0.0} (sem choque {after[0]:0.0})");
            Object.Destroy(floor);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Luck(AutoPilot pilot, PlayerAgent player)
        {
            GroundLoot loot = GroundLoot.instance;
            int found = -1;
            for (int i = 0; i < loot.entries.Count; i++)
            {
                GroundLootEntry entry = loot.entries[i];
                if (entry.isEmpty || entry.amount < 8 || entry.stack.definition.maxStack < entry.amount * 2) continue;
                if (found < 0 || entry.amount > loot.entries[found].amount) found = i;
            }
            if (found < 0)
            {
                Check(pilot, false, "nenhuma pilha no chão para testar a sorte");
                yield break;
            }
            foreach (string way in new[] { "arrastando", "com a tecla de pegar" })
            {
                GroundLootEntry pile = loot.entries[found];
                ItemDefinition item = pile.stack.definition;
                player.inventory.ServerClear();
                yield return null;
                DebugCheats.Give(player, "mod_sorte", 1);
                yield return null;
                pilot.EquipAll(player);
                yield return new WaitForSeconds(0.3f);
                float luck = player.stats.Get(StatId.LootLuckPercent);
                player.inventory.ServerAdd(new ItemStack(pile.item, item.maxStack - 3));
                if (way != "arrastando") Stuff(player);
                yield return null;
                player.inventory.model.TryFind(pile.item, out ItemLocation at, out _);
                player.motor.Teleport(pile.position + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.4f);
                int before = player.inventory.model.Count(pile.item);
                if (way == "arrastando") player.inventory.RequestTakeGroundRpc(GroundItemRef.Loot(found, pile.item), at, 0);
                else loot.ServerPickup(player, found, pile.item);
                yield return new WaitForSeconds(0.3f);
                int gained = player.inventory.model.Count(pile.item) - before;
                int left = loot.entries[found].isEmpty ? 0 : loot.entries[found].amount;
                Check(pilot, luck > 0f && gained == 3 && left == pile.amount - 3, $"{way} {item.id} com {luck:0}% de sorte numa pilha quase cheia: ganhou {gained}, chão {pile.amount} para {left}");
            }
        }

        static void Stuff(PlayerAgent player)
        {
            ushort filler = Game.items.IndexOf("sniper_50");
            ushort small = Game.items.IndexOf("faca");
            for (int i = 0; i < 40 && player.inventory.ServerAdd(new ItemStack(filler, 1)) == 0; i++) { }
            for (int i = 0; i < 80 && player.inventory.ServerAdd(new ItemStack(small, 1)) == 0; i++) { }
            foreach (string id in new[] { "chapeu_cowboy", "bandagem", "pano" })
            {
                ushort index = Game.items.IndexOf(id);
                if (index == 0) continue;
                for (int i = 0; i < 400 && player.inventory.ServerAdd(new ItemStack(index, 1)) == 0; i++) { }
            }
        }

        static IEnumerator Invites(AutoPilot pilot)
        {
            InputSettings.BackgroundBehavior behavior = InputSystem.settings.backgroundBehavior;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            Gamepad pad = InputSystem.AddDevice<Gamepad>();
            bool warm = GroupKeys.acceptPressed || GroupKeys.declinePressed;
            var owner = new object();
            foreach (bool open in new[] { false, true })
            {
                if (open) UiFocus.Push(owner);
                yield return null;
                int accepted = 0;
                int declined = 0;
                foreach (GamepadButton button in new[] { GamepadButton.DpadRight, GamepadButton.LeftShoulder })
                {
                    InputSystem.QueueStateEvent(pad, new GamepadState(button));
                    for (int i = 0; i < 4; i++)
                    {
                        yield return null;
                        if (GroupKeys.acceptPressed) accepted++;
                        if (GroupKeys.declinePressed) declined++;
                    }
                    InputSystem.QueueStateEvent(pad, new GamepadState());
                    yield return null;
                    yield return null;
                }
                Check(pilot, open ? accepted == 0 && declined == 0 : accepted == 1 && declined == 1, $"controle com tela {(open ? "aberta" : "fechada")}: aceitou {accepted}, recusou {declined}");
            }
            UiFocus.Pop(owner);
            InputSystem.RemoveDevice(pad);
            InputSystem.settings.backgroundBehavior = behavior;
        }

        static IEnumerator Hold(PlayerAgent player, string id)
        {
            ushort index = Game.items.IndexOf(id);
            InventoryModel model = player.inventory.model;
            int slot = model.Equipped(EquipSlot.Primary).item == index ? 1 : model.Equipped(EquipSlot.Secondary).item == index ? 2 : 0;
            if (slot == 0)
            {
                slot = 3;
                player.inventory.RequestBindHotbarRpc(3, index);
            }
            player.inventory.RequestSelectRpc((byte)slot);
            float limit = Time.time + 3f;
            while (Time.time < limit && (player.weapon.heldItem == null || player.weapon.heldItem.id != id || player.weapon.drawProgress01 < 1f)) yield return null;
        }

        static float PalmGap(CharacterModel model, out float left)
        {
            Vector3 palm = Palm(model.handRight, model.forearmRight, model.handLength);
            Vector3 other = Palm(model.handLeft, model.forearmLeft, model.handLength);
            var filter = model.heldItemTransform.GetComponent<MeshFilter>();
            left = 9f;
            if (filter == null || filter.sharedMesh == null) return 9f;
            left = Distance(filter, other);
            return Distance(filter, palm);
        }

        static Vector3 Palm(Transform hand, Transform forearm, float length) => hand.position + (hand.position - forearm.position).normalized * length;

        static float Distance(MeshFilter filter, Vector3 point)
        {
            Bounds bounds = filter.sharedMesh.bounds;
            Vector3 local = filter.transform.InverseTransformPoint(point);
            return Vector3.Distance(point, filter.transform.TransformPoint(bounds.ClosestPoint(local)));
        }

        static IEnumerator Hands(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            AutoPilot5ST.FreezeEnemies();
            var outfits = new List<(string name, string[] items)> { ("pelado", new string[0]), ("camiseta", new[] { "camiseta", "calca_cargo" }), ("completo", new[] { "jaqueta", "calca_cargo", "colete_tatico", "mochila_militar" }) };
            player.cameraRig.SetThirdPerson(true);
            foreach ((string name, string[] items) outfit in outfits)
            {
                foreach (string id in heldItems)
                {
                    player.inventory.ServerClear();
                    yield return null;
                    foreach (string cloth in outfit.items) DebugCheats.Give(player, cloth, 1);
                    yield return null;
                    pilot.EquipAll(player);
                    yield return new WaitForSeconds(0.15f);
                    DebugCheats.Give(player, id, 1);
                    yield return null;
                    yield return Hold(player, id);
                    float limit = Time.time + 6f;
                    while (Time.time < limit && (!player.model.lookReady || player.model.lookBusy)) yield return null;
                    yield return new WaitForSeconds(0.9f);
                    yield return new WaitForEndOfFrame();
                    float right = PalmGap(player.model, out float left);
                    bool held = player.model.heldItem != null && player.model.heldItem.id == id;
                    Check(pilot, held && right < 0.07f, $"{outfit.name} {id}: mão direita a {right * 1000f:0} mm do objeto, esquerda a {left * 1000f:0} mm");
                    Transform body = player.transform;
                    Vector3 chest = body.position + Vector3.up * 1.15f;
                    pilot.DroneShot($"{outfit.name}_{id}_a", chest + body.forward * 1.7f + body.right * 1.1f + Vector3.up * 0.25f, chest, 48f, 300f);
                    pilot.DroneShot($"{outfit.name}_{id}_b", chest - body.forward * 0.9f + body.right * 1.8f + Vector3.up * 0.35f, chest, 48f, 300f);
                }
            }
            yield return SwimHands(pilot, player);
            pilot.Note($"resultado x2Hands: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator SwimHands(AutoPilot pilot, PlayerAgent player)
        {
            player.cameraRig.SetThirdPerson(false);
            if (!FindDepth(6f, out Vector3 deep)) yield break;
            foreach (string id in new[] { "faca", "machado" })
            {
                player.inventory.ServerClear();
                yield return null;
                DebugCheats.Give(player, id, 1);
                yield return Hold(player, id);
                player.motor.Teleport(deep + Vector3.up * 3f, 0f);
                Still();
                crouch = true;
                yield return new WaitForSeconds(1f);
                crouch = false;
                yield return new WaitForSeconds(1.2f);
                yield return SwimShot(pilot, player, "nado_" + id + "_parado");
                move = Vector2.up;
                for (int i = 0; i < 4; i++)
                {
                    yield return new WaitForSeconds(0.37f);
                    yield return SwimShot(pilot, player, "nado_" + id + "_bracada" + i);
                }
                move = Vector2.zero;
                fire = true;
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return new WaitForSeconds(0.15f);
                fire = false;
                yield return new WaitForSeconds(0.1f);
                yield return SwimShot(pilot, player, "nado_" + id + "_golpe");
                yield return new WaitForSeconds(0.6f);
            }
            Still();
        }

        static IEnumerator SwimShot(AutoPilot pilot, PlayerAgent player, string name)
        {
            yield return new WaitForEndOfFrame();
            var view = player.cameraRig.GetComponentInChildren<ViewModel>(true);
            Transform eye = player.cameraRig.viewModelCamera.transform;
            pilot.Note($"{name}: mergulhado={player.motor.isDiving} mão esquerda na câmera {eye.InverseTransformPoint(view.leftArm.position):0.00}");
            pilot.Shot(name);
            yield return null;
        }
    }
}
