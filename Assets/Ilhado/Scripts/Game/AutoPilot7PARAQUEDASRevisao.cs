using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7PARAQUEDAS
    {
        static int CountAll(PlayerAgent player, ushort item)
        {
            int total = player.inventory.ServerCount(item);
            foreach (WorldItem loose in Object.FindObjectsByType<WorldItem>())
            {
                if (loose.IsSpawned && loose.stack.Value.item == item) total += loose.stack.Value.amount;
            }
            return total;
        }

        static void Clock(bool night)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + 0.5f * world.nightLength.Value : 0.42f * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static IEnumerator SwapPacks(AutoPilot pilot, PlayerAgent player)
        {
            PlayerInventory bag = player.inventory;
            bag.ServerClear();
            yield return null;
            DebugCheats.Give(player, "mochila_militar", 1);
            yield return new WaitForSeconds(0.3f);
            ushort filler = Game.items.IndexOf("faca");
            InventoryModel model = bag.model;
            InventoryModel.Grid page = model.Page(InventoryPage.Backpack);
            Vector2Int room = Game.items.Get(filler).Size(false);
            int packed = 0;
            for (int y = 0; y < page.height; y++)
            {
                for (int x = 0; x < page.width; x++) packed += page.Place(x, y, false, new ItemStack(filler, 1)) ? 1 : 0;
            }
            int before = CountAll(player, filler);
            DebugCheats.Give(player, packId, 1);
            yield return new WaitForSeconds(0.3f);
            ushort pack = Game.items.IndexOf(packId);
            int spare = CountAll(player, pack);
            bool found = false;
            for (int p = 0; p < 5 && !found; p++)
            {
                InventoryModel.Grid grid = model.Page((InventoryPage)p);
                for (int i = 0; i < grid.items.Count && !found; i++)
                {
                    if (grid.items[i].stack.item != pack) continue;
                    found = true;
                    bag.RequestMoveRpc(ItemLocation.AtPage((InventoryPage)p, grid.items[i].x, grid.items[i].y), ItemLocation.AtEquip(EquipSlot.Backpack), 1);
                }
            }
            yield return new WaitForSeconds(0.6f);
            int inside = 0;
            for (int i = 0; i < page.items.Count; i++)
            {
                GridItem item = page.items[i];
                Vector2Int size = Game.items.Get(item.stack.item).Size(item.rotated);
                if ((item.y + size.y - 1) * page.width + item.x + size.x - 1 >= page.capacity) inside++;
            }
            Check(pilot, found && CountAll(player, filler) == before && inside == 0, "trocar a militar cheia (" + packed + " facas de " + room.x + "x" + room.y + ") pela com paraquedas: antes " + before + ", depois " + CountAll(player, filler) + ", dentro das casas do velame " + inside + ", mochilas " + spare);
        }

        static IEnumerator Review(AutoPilot pilot, PlayerAgent player)
        {
            PlayerMotor motor = player.motor;
            PlayerInventory bag = player.inventory;
            Vector3 home = player.transform.position;
            Vector3 field = Field(home);
            Clock(false);
            yield return Alive(player);

            foreach (float height in new[] { 60f, 119f, 180f, 400f })
            {
                Vector3 back = Game.save.SafePosition(player, field + Vector3.up * height);
                Check(pilot, back.y - field.y < 4f, "salvar a " + height + " m de altura volta no chão: " + (back.y - field.y).ToString("F1") + " m");
            }

            yield return SwapPacks(pilot, player);

            yield return Dress(player);
            for (int i = 0; i < 40; i++) DebugCheats.Give(player, "faca", 1);
            yield return new WaitForSeconds(0.3f);
            ushort filler = Game.items.IndexOf("faca");
            InventoryModel model = bag.model;
            int held = bag.ServerCount(filler);
            InventorySave save = bag.ServerCapture();
            bag.ServerClear();
            yield return null;
            bag.ServerRestore(save);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, held > 0 && bag.ServerCount(filler) == held && PlayerMotor.WearsParachute(player) && model.Page(InventoryPage.Backpack).capacity == 31, "salvar e carregar com a mochila cheia: " + held + " facas antes, " + bag.ServerCount(filler) + " depois, " + model.Page(InventoryPage.Backpack).capacity + " casas");

            yield return Dress(player);
            DebugCheats.Give(player, "fuzil_ak", 1);
            DebugCheats.Give(player, Game.items.Get(Game.items.IndexOf("fuzil_ak")).weapon.ammoItem.id, 60);
            yield return null;
            bag.ServerSelect(1);
            yield return Drop(player, field + Vector3.up * 110f, 0f);
            yield return Pull(player, 3f);
            yield return new WaitForSeconds(2f);
            bag.ServerReload();
            yield return new WaitForSeconds(4f);
            int loaded = bag.heldStack.data;
            firing = true;
            yield return new WaitForSeconds(0.8f);
            firing = false;
            yield return new WaitForSeconds(0.3f);
            int left = bag.heldStack.data;
            Check(pilot, motor.isGliding && loaded > 0 && left < loaded && -motor.velocity.y < 6f, "atira planando: " + loaded + " balas viram " + left + ", continua descendo a " + (-motor.velocity.y).ToString("F1") + " m/s");
            GameInput.simulatedAim = true;
            float heading = motor.canopyHeading;
            motor.Face(motor.yaw + 90f, 0f);
            yield return new WaitForSeconds(1.2f);
            bool aimed = player.weapon.isAiming;
            float swung = Mathf.Abs(Mathf.DeltaAngle(heading, motor.canopyHeading));
            GameInput.simulatedAim = false;
            Check(pilot, aimed && swung < 8f, "mirando para o lado o velame segue reto: virou " + swung.ToString("F0") + " graus");

            float at = motor.groundClearance;
            ItemStack worn = bag.model.Equipped(EquipSlot.Backpack);
            bag.RequestDropRpc(ItemLocation.AtEquip(EquipSlot.Backpack), 1);
            yield return new WaitForSeconds(0.8f);
            bool dropped = !motor.isGliding && motor.canopyState.Value == (byte)CanopyState.Packed;
            yield return Until(() => motor.isGrounded || !player.isAlive, 12f);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, dropped && Canopy(player) == null | !player.isAlive, "largar a mochila no ar a " + at.ToString("F0") + " m fecha o velame: vivo " + player.isAlive + ", dano " + Hurt(player).ToString("F0"));
            yield return new WaitForSeconds(1.6f);

            yield return Alive(player);
            yield return Dress(player);
            yield return Drop(player, field + Vector3.up * 70f, 0f);
            yield return Until(() => motor.canOpenCanopy && motor.groundClearance < 26.5f, 5f);
            float near = motor.groundClearance;
            float rush = -motor.velocity.y;
            GameInput.SimulatePress(GameButton.Jump);
            yield return Until(() => motor.isGrounded || !player.isAlive, 25f);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, player.isAlive && near < 27f && Hurt(player) < 0.01f, "abre a " + near.ToString("F0") + " m, caindo a " + rush.ToString("F0") + " m/s: dano " + Hurt(player).ToString("F1"));
            yield return new WaitForSeconds(1.6f);
            Vehicle jet = VehicleSystem.instance.Spawn("f16", field + Vector3.up * 130f, Quaternion.identity, default);
            if (jet == null) pilot.Note("sem caça nesta build");
            else
            {
                jet.ServerSetup(jet.maxHealth, jet.tankLiters);
                yield return null;
                yield return Alive(player);
                player.seat.ServerEnter(jet, 0);
                yield return Until(() => player.seat.isDriver, 2f);
                jet.body.linearVelocity = jet.transform.forward * 60f;
                yield return new WaitForSeconds(1.2f);
                float pace = jet.speed;
                for (int press = 0; press < 6 && player.seat.isSeated; press++)
                {
                    GameInput.SimulatePress(GameButton.Interact);
                    yield return new WaitForSeconds(0.5f);
                }
                bool ejected = !player.seat.isSeated;
                yield return Pull(player, 5f);
                bool open = motor.isGliding;
                float exit = motor.groundClearance;
                yield return Until(() => motor.isGrounded || motor.isSwimming || !player.isAlive, 60f);
                yield return new WaitForSeconds(0.3f);
                Check(pilot, ejected && open && player.isAlive && Hurt(player) < 0.01f, "ejeta do caça a " + pace.ToString("F0") + " m/s e abre a " + exit.ToString("F0") + " m: dano " + Hurt(player).ToString("F1"));
                yield return new WaitForSeconds(1.6f);
            }

            yield return Drop(player, field + Vector3.up * 70f, 0f);
            yield return Pull(player, 3f);
            yield return new WaitForSeconds(1.5f);
            WeatherSystem weather = WeatherSystem.instance;
            weather.ServerBegin(WeatherKind.Tornado, 1f, 200f, 0f);
            var middle = new Vector2(motor.transform.position.x + 12f, motor.transform.position.z);
            var plan = new TornadoNow { start = weather.clock - 60f, speed = 0.02f, phase = 1.3f };
            Vector2 origin = middle - Vector2.right * TornadoPlan.Travel(60f, 0.02f);
            for (int i = 0; i < TornadoPlan.stops; i++) plan[i] = origin + Vector2.right * ((i - 1) * TornadoPlan.stride);
            weather.route.Value = plan;
            weather.now.Value = new WeatherNow { kind = WeatherKind.Tornado, start = plan.start, duration = 200f, strength = 1f, heading = 30f };
            yield return Until(() => motor.isTossed || motor.isGrounded || !player.isAlive, 25f);
            bool taken = motor.isTossed;
            bool closed = !motor.isGliding;
            yield return new WaitForSeconds(4f);
            weather.now.Value = default;
            yield return Until(() => motor.isGrounded && !motor.isTossed || motor.isSwimming || !player.isAlive, 25f);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, player.isAlive && !motor.isGliding, "tornado e paraquedas: arremessado " + taken + ", velame fechado " + closed + ", vivo com dano " + Hurt(player).ToString("F0"));

            ushort pack = Game.items.IndexOf(packId);
            var tally = new Dictionary<string, int>();
            foreach (LootTable table in Resources.FindObjectsOfTypeAll<LootTable>())
            {
                var rolled = new List<ItemStack>();
                int hits = 0;
                for (int i = 0; i < 4000; i++)
                {
                    rolled.Clear();
                    table.Roll(rolled, 0f);
                    foreach (ItemStack stack in rolled)
                    {
                        if (stack.item != pack) continue;
                        hits++;
                        break;
                    }
                }
                if (hits > 0) tally[table.id] = hits;
            }
            foreach (KeyValuePair<string, int> entry in tally) pilot.Note("  saque " + entry.Key + ": " + (entry.Value / 40f).ToString("F1") + "% das vezes");
            Check(pilot, tally.Count > 0, "a mochila sai em " + tally.Count + " tabelas de saque");

            yield return Alive(player);
            motor.Teleport(home, 0f);
            driving = false;
            End(pilot);
        }

        static IEnumerator KeepAloft(AutoPilot pilot, PlayerAgent player)
        {
            yield return Alive(player);
            yield return SwapPacks(pilot, player);
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) yield return Pages(pilot, player);
            player.vitals.godMode = true;
            yield return Dress(player);
            Vector3 field = Field(player.transform.position);
            Clock(false);
            float limit = Time.time + 150f;
            float seen = 0f;
            driving = true;
            while (Time.time < limit && seen < 14f)
            {
                if (!player.motor.isGliding)
                {
                    player.motor.Teleport(field + Vector3.up * 260f, 0f);
                    yield return Pull(player, 4f);
                }
                if (Visitor(player) != null) seen += Time.deltaTime;
                yield return null;
            }
            Check(pilot, seen >= 14f, "visitante entrou com o anfitrião no ar");
            End(pilot);
        }

        static IEnumerator LateGuest(AutoPilot pilot, PlayerAgent player)
        {
            yield return Until(() => Visitor(player) != null, 30f);
            PlayerAgent host = Visitor(player);
            bool flying = host != null && host.motor.canopyState.Value == (byte)CanopyState.Open;
            yield return new WaitForSeconds(1.5f);
            ParachuteCanopy canopy = host != null ? Canopy(host) : null;
            Check(pilot, flying && canopy != null && canopy.openness > 0.9f, "quem entra depois vê o velame já aberto do outro");
            if (canopy != null)
            {
                yield return new WaitForEndOfFrame();
                Snap(pilot, host, "tarde_visto", new Vector3(7f, 2f, 8f));
            }
            yield return new WaitForSeconds(2f);
            End(pilot);
        }

        static IEnumerator Album(AutoPilot pilot, PlayerAgent player)
        {
            yield return Pages(pilot, player);
            End(pilot);
        }

        static IEnumerator Pages(AutoPilot pilot, PlayerAgent player)
        {
            PlayerMotor motor = player.motor;
            yield return Alive(player);
            yield return Dress(player);
            player.vitals.godMode = true;
            Vector3 field = Field(player.transform.position);
            foreach (bool night in new[] { false, true })
            {
                string mark = night ? "noite_" : "dia_";
                Clock(night);
                player.cameraRig.SetThirdPerson(true);
                motor.Teleport(field + Vector3.up * 0.2f, 0f);
                yield return new WaitForSeconds(2f);
                Snap(pilot, player, mark + "a_costas", new Vector3(0.9f, 1.7f, -2.1f), 1.1f, 40f);
                driving = true;
                motor.Teleport(field + Vector3.up * 110f, 0f);
                yield return Until(() => motor.canOpenCanopy, 3f);
                yield return new WaitForSeconds(0.4f);
                pilot.Shot(mark + "b_aviso");
                yield return null;
                GameInput.SimulatePress(GameButton.Jump);
                yield return new WaitForSeconds(2.2f);
                pilot.Shot(mark + "c_terceira");
                yield return new WaitForEndOfFrame();
                Snap(pilot, player, mark + "d_frente", new Vector3(3f, 2f, 10f));
                Snap(pilot, player, mark + "e_baixo", new Vector3(4f, -5f, 4f));
                player.cameraRig.SetThirdPerson(false);
                yield return new WaitForSeconds(0.6f);
                pilot.Shot(mark + "f_primeira");
                yield return null;
                move = Vector2.right;
                yield return new WaitForSeconds(0.8f);
                pilot.Shot(mark + "g_primeira_curva");
                yield return null;
                move = Vector2.up;
                yield return new WaitForSeconds(0.9f);
                pilot.Shot(mark + "g_primeira_mergulho");
                yield return null;
                move = Vector2.zero;
                motor.Face(motor.yaw, -60f);
                yield return new WaitForSeconds(0.4f);
                pilot.Shot(mark + "h_primeira_cima");
                yield return null;
                motor.Face(motor.yaw, 5f);
                player.cameraRig.SetThirdPerson(true);
                yield return Until(() => motor.groundClearance < 5f, 30f);
                move = Vector2.down;
                yield return new WaitForSeconds(0.8f);
                yield return new WaitForEndOfFrame();
                Snap(pilot, player, mark + "i_freando", new Vector3(8f, 2f, 5f));
                yield return Until(() => motor.isGrounded, 10f);
                move = Vector2.zero;
                yield return new WaitForSeconds(0.45f);
                yield return new WaitForEndOfFrame();
                Snap(pilot, player, mark + "j_dobrando", new Vector3(6f, 2.6f, 4f), 1.2f);
                yield return new WaitForSeconds(0.6f);
                yield return new WaitForEndOfFrame();
                Snap(pilot, player, mark + "k_guardando", new Vector3(3.4f, 2f, -2.6f), 1.1f);
                yield return new WaitForSeconds(1.5f);
                driving = false;
            }
            DebugCheats.Give(player, "faca", 1);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("z_inventario");
            yield return null;
            Game.ui.CloseAll();
        }
    }
}
