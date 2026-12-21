using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public class AimPlate : MonoBehaviour, IDamageable
    {
        public int hits;
        public Vector3 point;
        public float amount;
        public float total;
        public float time;
        public DamageSource source;

        public bool isAlive => true;

        public void ApplyDamage(DamageInfo info)
        {
            hits++;
            point = info.point;
            amount = info.amount;
            total += info.amount;
            time = Time.time;
            source = info.source;
        }

        public void Clear()
        {
            hits = 0;
            total = 0f;
            amount = 0f;
        }

        public static AimPlate Create(string name, Vector3 position, Vector3 size, Color color)
        {
            var plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plate.name = name;
            plate.layer = Layers.enemy;
            plate.transform.position = position;
            plate.transform.localScale = size;
            WeaponDummy.Paint(plate, color);
            return plate.AddComponent<AimPlate>();
        }
    }

    [NoAutoStaticsCleanup]
    public static partial class AutoPilot5W
    {
        static readonly string[] allGuns =
        {
            "revolver", "pistola_22", "carabina_22", "pistola_45", "escopeta_simples",
            "escopeta_dupla", "rifle_caca", "rifle_alavanca", "carabina_sks", "besta",
            "pistola", "smg", "escopeta_pump", "carabina_9mm", "rifle_patrulha", "awp",
            "fuzil_ak", "fuzil_m4", "fuzil_dmr", "metralhadora", "sniper_50", "smg_militar"
        };

        static readonly BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        static readonly FieldInfo pressBuffer = typeof(WeaponController).GetField("pressBufferUntil", hidden);
        static readonly FieldInfo viewModelField = typeof(WeaponController).GetField("viewModel", hidden);

        static AutoPilot pilot;
        static bool running;
        static bool wantFire;
        static bool wantAim;
        static bool wantCrouch;
        static float wantLean;
        static Vector2 wantMove;
        static int shots;
        static int passed;
        static int failed;
        static System.Action onShot;
        static bool listening;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pilot = null;
            running = false;
            wantFire = false;
            wantAim = false;
            wantCrouch = false;
            wantLean = 0f;
            wantMove = Vector2.zero;
            shots = 0;
            passed = 0;
            failed = 0;
            onShot = null;
            listening = false;
            measured = Vector2.zero;
            trackedLast = Vector3.zero;
            trackedVelocity = Vector3.zero;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("w5Ads", (pilot, player, t) => Drive(pilot, player, t, AdsFirst));
            AutoPilot.RegisterMode("w5Ads3", (pilot, player, t) => Drive(pilot, player, t, AdsThird));
            AutoPilot.RegisterMode("w5Bolt", (pilot, player, t) => Drive(pilot, player, t, BoltTest));
            AutoPilot.RegisterMode("w5Snipers", (pilot, player, t) => Drive(pilot, player, t, SniperTest));
            AutoPilot.RegisterMode("w5Electric", (pilot, player, t) => Drive(pilot, player, t, ElectricTest));
            AutoPilot.RegisterMode("w5Fire", (pilot, player, t) => Drive(pilot, player, t, FireTest));
            AutoPilot.RegisterMode("w5Buster", (pilot, player, t) => Drive(pilot, player, t, BusterTest));
            AutoPilot.RegisterMode("w5Net", (pilot, player, t) => Drive(pilot, player, t, NetTest));
            AutoPilot.RegisterMode("w5Pose", (pilot, player, t) => Drive(pilot, player, t, PoseTest));
            AutoPilot.RegisterMode("w5Show", (pilot, player, t) => Drive(pilot, player, t, ShowTest));
            RegisterClient();
        }

        static void Drive(AutoPilot current, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> script)
        {
            if (t > 1f && !running)
            {
                running = true;
                pilot = current;
                GameSettings.thirdPerson = false;
                if (player.cameraRig != null) player.cameraRig.SetThirdPerson(false);
                current.StartCoroutine(Guard(script(current, player)));
            }
            GameInput.simulatedFire = wantFire;
            GameInput.simulatedAim = wantAim;
            GameInput.simulatedCrouch = wantCrouch;
            GameInput.simulatedLean = wantLean;
            GameInput.simulatedMove = wantMove;
        }

        static IEnumerator Guard(IEnumerator script)
        {
            yield return script;
            pilot.Note($"W5 concluido: {passed} OK, {failed} FALHA");
            pilot.Leave();
        }

        static void Expect(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + text);
        }

        static void Listen(PlayerAgent player)
        {
            if (listening) return;
            listening = true;
            player.weapon.actionPlayed += action =>
            {
                if (action != AvatarAction.Fire) return;
                shots++;
                onShot?.Invoke();
            };
        }

        static Vector3 BuildRange(PlayerAgent player, float length, float height = 240f)
        {
            var feet = new Vector3(0f, height, 0f);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "PistaDeTeste";
            floor.layer = Layers.structure;
            floor.transform.position = feet + new Vector3(0f, -0.5f, length * 0.5f - 10f);
            floor.transform.localScale = new Vector3(40f, 1f, length + 20f);
            WeaponDummy.Paint(floor, new Color(0.45f, 0.5f, 0.42f, 1f));
            Physics.SyncTransforms();
            if (player == null) return feet;
            player.vitals.godMode = true;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            return feet;
        }

        static IEnumerator Equip(PlayerAgent player, string gun, params string[] mods)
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
            if (player.weapon.heldItem == null || player.weapon.heldItem.id != gun) Expect(false, "segurar " + gun);
        }

        static void Press(PlayerAgent player) => pressBuffer.SetValue(player.weapon, Time.time + 0.1f);
    }
}
