using System.Collections;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7PARAQUEDAS
    {
        const string packId = "mochila_paraquedas";

        static ParachuteCanopy Canopy(PlayerAgent player) => player.GetComponentInChildren<ParachuteCanopy>(false);

        static IEnumerator Dress(PlayerAgent player)
        {
            player.inventory.ServerClear();
            yield return null;
            DebugCheats.Give(player, packId, 1);
            yield return new WaitForSeconds(0.4f);
        }

        static Vector3 Field(Vector3 from)
        {
            TerrainGenerator terrain = Game.terrain;
            for (float ring = 30f; ring < 700f; ring += 20f)
            {
                for (int i = 0; i < 18; i++)
                {
                    Vector3 point = from + Quaternion.Euler(0f, i * 20f, 0f) * Vector3.forward * ring;
                    float middle = terrain.GetHeight(point.x, point.z);
                    if (middle < terrain.seaLevel + 1.5f) continue;
                    float spread = 0f;
                    for (int k = 0; k < 8; k++)
                    {
                        Vector3 side = point + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 14f;
                        spread = Mathf.Max(spread, Mathf.Abs(terrain.GetHeight(side.x, side.z) - middle));
                    }
                    if (spread > 3f || Physics.CheckSphere(new Vector3(point.x, middle + 12f, point.z), 9f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    return new Vector3(point.x, middle, point.z);
                }
            }
            return new Vector3(from.x, terrain.GetHeight(from.x, from.z), from.z);
        }

        static IEnumerator Drop(PlayerAgent player, Vector3 from, float yaw)
        {
            yield return Alive(player);
            move = Vector2.zero;
            driving = true;
            player.motor.Teleport(from, yaw);
            yield return null;
        }

        static IEnumerator Pull(PlayerAgent player, float limit)
        {
            yield return Until(() => player.motor.canOpenCanopy, limit);
            GameInput.SimulatePress(GameButton.Jump);
            yield return Until(() => player.motor.isGliding, 0.5f);
        }

        static float Hurt(PlayerAgent player) => player.vitals.maxHealth - player.vitals.health.Value;

        static IEnumerator Flights(AutoPilot pilot, PlayerAgent player)
        {
            PlayerMotor motor = player.motor;
            Vector3 home = player.transform.position;
            yield return Alive(player);
            yield return Dress(player);
            Check(pilot, PlayerMotor.WearsParachute(player), "mochila com paraquedas vai para as costas");
            InventoryModel model = player.inventory.model;
            InventoryModel.Grid page = model.Page(InventoryPage.Backpack);
            int single = 0;
            for (int y = 0; y < page.height; y++)
            {
                for (int x = 0; x < page.width; x++) single += page.CanPlace(x, y, 1, 1, -1) ? 1 : 0;
            }
            Check(pilot, page.width * page.height == 36 && single == 31 && page.capacity == 31, "casas livres: " + single + " de " + page.width * page.height);
            Vector3 field = Field(home);

            yield return Drop(player, field + Vector3.up * 9f, 0f);
            bool offered = false;
            while (!motor.isGrounded)
            {
                offered |= motor.canOpenCanopy;
                yield return null;
            }
            Check(pilot, !offered, "queda de 9 m não oferece o paraquedas");

            yield return Drop(player, field + Vector3.up * 60f, 0f);
            yield return Pull(player, 3f);
            float opened = motor.groundClearance;
            Check(pilot, motor.isGliding, "abre a " + opened.ToString("F0") + " m do chão");
            float low = 0f;
            float began = Time.time;
            while (motor.isGliding && Time.time - began < 2f)
            {
                low = motor.groundClearance;
                yield return null;
            }
            Check(pilot, motor.isGliding && motor.velocity.y > -6f, "abertura segura a queda em " + (opened - low).ToString("F0") + " m, descendo a " + (-motor.velocity.y).ToString("F1") + " m/s");
            ParachuteCanopy canopy = Canopy(player);
            Check(pilot, canopy != null && canopy.openness > 0.9f, "velame aberto na tela");
            if (canopy != null)
            {
                Physics.SyncTransforms();
                Vector3 below = canopy.transform.position + Vector3.up * 1.2f + canopy.transform.right * 0.7f;
                bool struck = Physics.Raycast(below, canopy.transform.up, out RaycastHit hit, 12f, Layers.shootMask, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<IDamageable>() is ParachuteCanopy;
                Check(pilot, struck && !DamageSystem.IsHeadshot(canopy, hit.point), "tiro acerta o velame e não conta como cabeça");
            }
            float straight = 0f;
            move = Vector2.up;
            yield return new WaitForSeconds(1.8f);
            straight = Flat(motor.velocity);
            float diving = -motor.velocity.y;
            move = Vector2.right;
            float before = motor.canopyHeading;
            yield return new WaitForSeconds(1f);
            float turned = Mathf.DeltaAngle(before, motor.canopyHeading);
            move = Vector2.down;
            yield return new WaitForSeconds(1.6f);
            float slow = Flat(motor.velocity);
            Check(pilot, straight > 14f && diving > 6f && turned > 25f && slow < 5f, "voo: mergulho " + straight.ToString("F1") + " m/s descendo " + diving.ToString("F1") + ", curva de " + turned.ToString("F0") + " graus por segundo, freado a " + slow.ToString("F1") + " m/s");
            move = Vector2.zero;
            yield return Until(() => motor.isGrounded || motor.isSwimming, 40f);
            float touch = Hurt(player);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, player.isAlive && Hurt(player) < 0.01f && !motor.isGliding, "pouso solto não machuca: dano " + touch.ToString("F1"));
            yield return new WaitForSeconds(2f);
            Check(pilot, Canopy(player) == null && PlayerMotor.WearsParachute(player), "velame dobra e a mochila continua nas costas");

            foreach (float late in new[] { 25f, 12f, 7f })
            {
                yield return Drop(player, field + Vector3.up * 70f, 0f);
                yield return Until(() => motor.groundClearance < late + 1.5f && motor.velocity.y < -8f, 5f);
                float at = motor.groundClearance;
                float speed = -motor.velocity.y;
                GameInput.SimulatePress(GameButton.Jump);
                yield return Until(() => motor.isGrounded || !player.isAlive, 25f);
                yield return new WaitForSeconds(0.3f);
                Check(pilot, player.isAlive && Hurt(player) < 0.01f, "abrir em cima da hora, a " + at.ToString("F0") + " m e " + speed.ToString("F0") + " m/s: dano " + Hurt(player).ToString("F1"));
                yield return new WaitForSeconds(1.5f);
            }

            yield return Drop(player, field + Vector3.up * 70f, 0f);
            yield return Pull(player, 3f);
            yield return new WaitForSeconds(1.5f);
            float height = motor.groundClearance;
            motor.ServerHitCanopy(40f);
            yield return new WaitForSeconds(0.3f);
            bool held = !motor.isCanopyTorn;
            motor.ServerHitCanopy(60f);
            yield return new WaitForSeconds(0.4f);
            bool ripped = motor.isCanopyTorn;
            yield return Until(() => motor.isGrounded || !player.isAlive, 15f);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, held && ripped && player.isAlive && Hurt(player) > 3f && Hurt(player) < 50f, "velame rasgado a " + height.ToString("F0") + " m: aguenta 40, rasga com 100, chega machucado e vivo, dano " + Hurt(player).ToString("F1"));
            yield return new WaitForSeconds(1.5f);

            yield return Drop(player, field + Vector3.up * 70f, 0f);
            yield return Pull(player, 3f);
            yield return new WaitForSeconds(1.6f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.2f);
            bool loose = !motor.isGliding;
            yield return new WaitForSeconds(1.5f);
            yield return Pull(player, 1f);
            bool again = motor.isGliding;
            yield return Until(() => motor.isGrounded || !player.isAlive, 25f);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, loose && again && player.isAlive && Hurt(player) < 0.01f, "solta no ar e abre de novo: dano " + Hurt(player).ToString("F1"));
            yield return new WaitForSeconds(1.5f);

            yield return Alive(player);
            motor.Teleport(field + Vector3.up * 0.3f, 0f);
            yield return Until(() => motor.isGrounded, 3f);
            motor.ServerToss(new Vector3(4f, 38f, 0f));
            yield return Pull(player, 5f);
            Check(pilot, motor.isGliding && !motor.isTossed, "abre depois de ser arremessado para cima");
            yield return Until(() => motor.isGrounded || motor.isSwimming, 25f);
            yield return new WaitForSeconds(1.6f);

            Vehicle heli = VehicleSystem.instance.Spawn("helicoptero", field + Vector3.up * 45f, Quaternion.identity, Swatch.ClothRed);
            heli.ServerSetup(heli.maxHealth, heli.tankLiters);
            yield return null;
            yield return Alive(player);
            player.seat.ServerEnter(heli, 0);
            yield return Until(() => player.seat.isDriver, 2f);
            yield return new WaitForSeconds(1f);
            for (int press = 0; press < 3 && player.seat.isSeated; press++)
            {
                GameInput.SimulatePress(GameButton.Interact);
                yield return Until(() => !player.seat.isSeated, 0.8f);
            }
            yield return Pull(player, 3f);
            bool jumped = motor.isGliding;
            float exit = motor.groundClearance;
            yield return Until(() => motor.isGrounded || motor.isSwimming || !player.isAlive, 30f);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, jumped && player.isAlive && Hurt(player) < 0.01f, "pula do helicóptero e abre a " + exit.ToString("F0") + " m: dano " + Hurt(player).ToString("F1"));
            heli.NetworkObject.Despawn();

            if (FindSea(home, 9f, out Vector3 sea))
            {
                yield return new WaitForSeconds(1.5f);
                yield return Drop(player, sea + Vector3.up * 50f, 0f);
                yield return Pull(player, 3f);
                yield return Until(() => motor.isSwimming || motor.isGrounded, 25f);
                yield return new WaitForSeconds(0.4f);
                Check(pilot, player.isAlive && !motor.isGliding && Hurt(player) < 0.01f, "pousa na água e solta o velame");
            }
            yield return Alive(player);
            motor.Teleport(home, 0f);
            driving = false;
            End(pilot);
        }

        static float Flat(Vector3 velocity) => new Vector2(velocity.x, velocity.z).magnitude;

        static void Snap(AutoPilot pilot, PlayerAgent player, string name, Vector3 offset, float look = 3f, float view = 52f)
        {
            Quaternion turn = Quaternion.Euler(0f, player.motor.canopyHeading, 0f);
            Vector3 middle = player.transform.position + Vector3.up * look;
            pilot.DroneShot(name, player.transform.position + turn * offset, middle, view, 900f);
        }

        static IEnumerator Portraits(AutoPilot pilot, PlayerAgent player)
        {
            PlayerMotor motor = player.motor;
            yield return Alive(player);
            yield return Dress(player);
            foreach (string id in new[] { "capacete", "calca_cargo", "colete_tatico" }) DebugCheats.Give(player, id, 1);
            player.vitals.godMode = true;
            Vector3 field = Field(player.transform.position);
            player.cameraRig.SetThirdPerson(true);
            motor.Teleport(field + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(2.5f);
            Snap(pilot, player, "a0_mochila_costas", new Vector3(0.9f, 1.7f, -2.1f), 1.1f, 40f);
            Snap(pilot, player, "a1_mochila_lado", new Vector3(2.2f, 1.5f, -0.6f), 1.1f, 40f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("a2_inventario");
            yield return null;
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
            driving = true;
            motor.Teleport(field + Vector3.up * 120f, 0f);
            yield return Until(() => motor.canOpenCanopy, 3f);
            yield return new WaitForSeconds(0.55f);
            pilot.Shot("b0_aviso");
            yield return null;
            GameInput.SimulatePress(GameButton.Jump);
            yield return Until(() => motor.isGliding, 0.5f);
            float began = Time.time;
            foreach (float moment in new[] { 0.1f, 0.22f, 0.36f, 0.55f, 0.8f })
            {
                yield return Until(() => Time.time - began >= moment, 1f);
                yield return new WaitForEndOfFrame();
                Snap(pilot, player, "c" + Mathf.RoundToInt(moment * 100f).ToString("000") + "_abrindo", new Vector3(8f, 3.5f, 7f));
            }
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("d0_terceira_pessoa");
            yield return new WaitForEndOfFrame();
            Snap(pilot, player, "d1_frente", new Vector3(3f, 2f, 11f));
            Snap(pilot, player, "d2_tras", new Vector3(-6f, 6f, -9f));
            Snap(pilot, player, "d3_baixo", new Vector3(3f, -7f, 3f));
            Snap(pilot, player, "d4_corpo", new Vector3(1.6f, 1.6f, 2.3f), 1.3f, 50f);
            move = Vector2.right;
            yield return new WaitForSeconds(0.8f);
            yield return new WaitForEndOfFrame();
            Snap(pilot, player, "e0_curva", new Vector3(0f, 3f, -11f));
            pilot.Shot("e1_curva_terceira");
            yield return null;
            move = Vector2.up;
            yield return new WaitForSeconds(1.2f);
            yield return new WaitForEndOfFrame();
            Snap(pilot, player, "e2_mergulho", new Vector3(11f, 3f, 0f));
            player.cameraRig.SetThirdPerson(false);
            move = Vector2.zero;
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("f0_primeira");
            yield return null;
            motor.Face(motor.yaw, -62f);
            yield return new WaitForSeconds(0.4f);
            pilot.Shot("f1_primeira_cima");
            yield return null;
            motor.Face(motor.yaw, 8f);
            move = Vector2.down;
            yield return new WaitForSeconds(0.7f);
            pilot.Shot("f2_primeira_freando");
            yield return null;
            move = Vector2.zero;
            DebugCheats.Give(player, "fuzil_ak", 1);
            yield return null;
            player.inventory.ServerSelect(1);
            yield return new WaitForSeconds(0.9f);
            pilot.Shot("f3_primeira_fuzil");
            yield return null;
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.4f);
            yield return new WaitForEndOfFrame();
            Snap(pilot, player, "f4_corpo_fuzil", new Vector3(1.8f, 1.6f, 2.6f), 1.3f, 50f);
            yield return Until(() => motor.groundClearance < 7f, 25f);
            move = Vector2.down;
            yield return new WaitForSeconds(0.7f);
            yield return new WaitForEndOfFrame();
            Snap(pilot, player, "g0_freando", new Vector3(9f, 2f, 5f));
            yield return Until(() => motor.isGrounded, 10f);
            began = Time.time;
            move = Vector2.zero;
            foreach (float moment in new[] { 0.15f, 0.5f, 0.9f, 1.25f })
            {
                yield return Until(() => Time.time - began >= moment, 2f);
                yield return new WaitForEndOfFrame();
                Snap(pilot, player, "h" + Mathf.RoundToInt(moment * 100f).ToString("000") + "_dobrando", new Vector3(8f, 3f, 5f), 1.5f);
            }
            yield return new WaitForSeconds(1.5f);
            motor.Teleport(field + Vector3.up * 80f, 0f);
            yield return Pull(player, 3f);
            yield return new WaitForSeconds(1.5f);
            motor.ServerHitCanopy(500f);
            yield return new WaitForSeconds(0.6f);
            yield return new WaitForEndOfFrame();
            Snap(pilot, player, "i0_rasgado", new Vector3(8f, 3f, 7f));
            yield return Until(() => motor.isGrounded, 12f);
            driving = false;
            End(pilot);
        }

        static PlayerAgent Visitor(PlayerAgent host) => Game.players.FirstOrDefault(one => one != null && one != host && one.IsSpawned);

        static IEnumerator HostView(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            yield return Until(() => Visitor(player) != null && Visitor(player).isAlive, 90f);
            yield return new WaitForSeconds(6f);
            PlayerAgent guest = Visitor(player);
            Check(pilot, guest != null, "convidado entrou");
            if (guest == null)
            {
                End(pilot);
                yield break;
            }
            guest.inventory.ServerClear();
            yield return null;
            DebugCheats.Give(guest, packId, 1);
            Vector3 field = Field(player.transform.position);
            player.ServerTeleport(field + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(2f);
            Check(pilot, PlayerMotor.WearsParachute(guest), "convidado está com a mochila");
            int tries = 0;
            while (!guest.motor.isGliding && tries < 14)
            {
                tries++;
                if (!guest.isAlive) Game.session.RespawnPlayer(guest, false);
                yield return new WaitForSeconds(0.5f);
                if (!PlayerMotor.WearsParachute(guest)) DebugCheats.Give(guest, packId, 1);
                guest.ServerTeleport(field + Vector3.up * 90f + Vector3.right * 6f, 0f);
                yield return Until(() => guest.motor.isGliding, 6f);
            }
            pilot.Note("tentativas até o convidado estar no mundo: " + tries);
            Check(pilot, guest.motor.isGliding, "anfitrião vê o convidado abrir a " + (guest.transform.position.y - field.y).ToString("F0") + " m");
            yield return new WaitForSeconds(1.8f);
            ParachuteCanopy canopy = Canopy(guest);
            Check(pilot, canopy != null && canopy.openness > 0.9f, "velame do convidado aparece para o anfitrião");
            if (canopy == null)
            {
                End(pilot);
                yield break;
            }
            yield return new WaitForEndOfFrame();
            Snap(pilot, guest, "rede_convidado", new Vector3(8f, 3f, 8f));
            float height = guest.transform.position.y;
            yield return new WaitForSeconds(1f);
            float sink = height - guest.transform.position.y;
            Check(pilot, sink > 1.5f && sink < 9f, "convidado plana: desce " + sink.ToString("F1") + " m por segundo");
            DamageInfo rival = new DamageInfo(30f, canopy.transform.position, Vector3.up, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
            Game.world.SetPvp(true);
            Check(pilot, DamageSystem.pvpEnabled && DamageSystem.Apply(canopy, rival), "com PvP o tiro de outro jogador acerta o velame");
            Game.world.SetPvp(false);
            rival.amount = 500f;
            bool landed = DamageSystem.Apply(canopy, rival);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, !DamageSystem.pvpEnabled && !landed && !guest.motor.isCanopyTorn, "sem PvP o tiro de outro jogador não faz nada");
            DamageSystem.Apply(canopy, new DamageInfo(500f, canopy.transform.position, Vector3.up, DamageSource.Bullet).WithAttacker(AttackerKind.Enemy, 0, 0));
            yield return new WaitForSeconds(0.6f);
            Check(pilot, guest.motor.isCanopyTorn, "tiro de inimigo rasga o velame");
            yield return new WaitForEndOfFrame();
            Snap(pilot, guest, "rede_rasgado", new Vector3(8f, 3f, 8f));
            yield return Until(() => !guest.motor.isGliding, 15f);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, guest.isAlive && Hurt(guest) > 1f, "convidado cai machucado e vivo: dano " + Hurt(guest).ToString("F1"));
            yield return Until(() => Visitor(player) == null, 25f);
            End(pilot);
        }

        static IEnumerator GuestJump(AutoPilot pilot, PlayerAgent player)
        {
            PlayerMotor motor = player.motor;
            yield return Until(() => motor.canOpenCanopy, 120f);
            Check(pilot, motor.canOpenCanopy, "convidado recebe o aviso para abrir");
            GameInput.SimulatePress(GameButton.Jump);
            yield return Until(() => motor.isGliding, 0.5f);
            Check(pilot, motor.isGliding, "convidado abre");
            yield return new WaitForSeconds(1.5f);
            pilot.Shot("convidado_planando");
            Check(pilot, motor.isGliding && motor.canopyState.Value == (byte)CanopyState.Open, "servidor confirma o paraquedas");
            yield return Until(() => motor.isCanopyTorn, 12f);
            Check(pilot, motor.isCanopyTorn, "convidado vê o velame rasgar");
            yield return Until(() => motor.isGrounded, 15f);
            yield return new WaitForSeconds(2f);
            End(pilot);
        }
    }
}
