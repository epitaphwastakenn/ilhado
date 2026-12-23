using System.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot7PARAQUEDAS
    {
        const float labHeight = 300f;

        static int passed;
        static int failed;
        static bool started;
        static bool driving;
        static bool firing;
        static Vector2 move;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
            started = false;
            driving = false;
            firing = false;
            move = Vector2.zero;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        internal static void Register()
        {
            AutoPilot.RegisterMode("quedas", (pilot, player, t) => Drive(pilot, player, t, Falls));
            AutoPilot.RegisterMode("paraquedas", (pilot, player, t) => Drive(pilot, player, t, Flights));
            AutoPilot.RegisterMode("paraquedasFotos", (pilot, player, t) => Drive(pilot, player, t, Portraits));
            AutoPilot.RegisterMode("paraquedasRede", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? HostView : GuestJump));
            AutoPilot.ShareMode("paraquedasRede");
            AutoPilot.RegisterMode("paraquedasRevisao", (pilot, player, t) => Drive(pilot, player, t, Review));
            AutoPilot.RegisterMode("paraquedasTarde", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? KeepAloft : LateGuest));
            AutoPilot.ShareMode("paraquedasTarde");
            AutoPilot.RegisterMode("paraquedasAlbum", (pilot, player, t) => Drive(pilot, player, t, Album));
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> routine)
        {
            if (t < 2f) return;
            if (!started)
            {
                started = true;
                pilot.StartCoroutine(routine(pilot, player));
            }
            if (driving) GameInput.simulatedMove = move;
            if (firing) GameInput.simulatedFire = true;
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void End(AutoPilot pilot)
        {
            pilot.Note("PARAQUEDAS total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            float end = Time.time + limit;
            while (!ready() && Time.time < end) yield return null;
        }

        static IEnumerator Alive(PlayerAgent player)
        {
            player.vitals.godMode = false;
            if (!player.isAlive) Game.session.RespawnPlayer(player, false);
            yield return Until(() => player.isAlive, 3f);
            yield return new WaitForSeconds(0.2f);
            player.vitals.ServerReviveFull();
            yield return null;
        }

        static GameObject Slab(Vector3 center, Vector3 size)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.layer = Layers.world;
            box.transform.position = center;
            box.transform.localScale = size;
            if (Game.terrain != null && Game.terrain.terrainMaterial != null) box.GetComponent<Renderer>().sharedMaterial = Game.terrain.terrainMaterial;
            Physics.SyncTransforms();
            return box;
        }

        static bool FindSea(Vector3 from, float depth, out Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            for (float ring = 40f; ring < 1600f; ring += 25f)
            {
                for (int i = 0; i < 24; i++)
                {
                    Vector3 point = from + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * ring;
                    if ((terrain.ClampToBounds(point) - point).sqrMagnitude > 1f || terrain.GetHeight(point.x, point.z) > terrain.seaLevel - depth) continue;
                    spot = new Vector3(point.x, terrain.seaLevel, point.z);
                    return true;
                }
            }
            spot = from;
            return false;
        }

        static IEnumerator Falls(AutoPilot pilot, PlayerAgent player)
        {
            PlayerMotor motor = player.motor;
            PlayerVitals vitals = player.vitals;
            Vector3 home = player.transform.position;
            var floor = new Vector3(home.x, labHeight, home.z);
            GameObject slab = Slab(floor + Vector3.down * 0.5f, new Vector3(60f, 1f, 60f));
            foreach (float height in new[] { 4f, 6f, 9f, 12f, 16f, 20f, 25f, 28f, 31f, 60f })
            {
                yield return Alive(player);
                motor.Teleport(floor + Vector3.up * height, 0f);
                yield return Until(() => motor.isGrounded || !player.isAlive, 6f);
                yield return new WaitForSeconds(0.25f);
                bool lethal = height > 30f;
                float hurt = vitals.maxHealth - vitals.health.Value;
                float expected = height <= 4.5f ? 0f : height <= 12f ? Mathf.Min(25f, 25f * (height - 4.5f) / 7.5f) : 25f;
                bool sane = lethal ? !player.isAlive : player.isAlive && (height <= 4.5f ? hurt < 0.01f : height <= 12f ? hurt > 0f && hurt <= expected + 0.5f : hurt > 25f && hurt < 100f);
                Check(pilot, sane, "queda de " + height + " m: dano " + hurt.ToString("F1") + (player.isAlive ? "" : ", morreu") + (vitals.isLegBroken ? ", perna quebrada" : ""));
            }
            yield return Alive(player);
            motor.Teleport(floor + Vector3.up * 0.05f, 0f);
            yield return Until(() => motor.isGrounded, 2f);
            yield return new WaitForSeconds(0.2f);
            motor.AddImpulse(new Vector3(0f, 38f, 0f));
            yield return new WaitForSeconds(0.6f);
            yield return Until(() => motor.isGrounded, 8f);
            yield return new WaitForSeconds(0.25f);
            Check(pilot, player.isAlive && vitals.maxHealth - vitals.health.Value <= 25.1f, "golpe que joga 28 m para cima no plano: dano " + (vitals.maxHealth - vitals.health.Value).ToString("F1"));
            yield return Alive(player);
            motor.ServerToss(new Vector3(6f, 40f, 0f));
            yield return new WaitForSeconds(0.6f);
            yield return Until(() => motor.isGrounded && !motor.isTossed, 14f);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, player.isAlive && vitals.health.Value > vitals.maxHealth - 0.5f, "arremesso de carro ou tornado: dano " + (vitals.maxHealth - vitals.health.Value).ToString("F1"));
            yield return Alive(player);
            motor.Teleport(floor + Vector3.up * 50f, 0f);
            motor.ServerSoftenLanding();
            yield return Until(() => motor.isGrounded, 8f);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, player.isAlive && vitals.health.Value > vitals.maxHealth - 0.5f, "pouso amaciado de 50 m: dano " + (vitals.maxHealth - vitals.health.Value).ToString("F1"));
            motor.Teleport(floor + Vector3.up * 14f, 0f);
            yield return Until(() => motor.isGrounded, 8f);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, vitals.health.Value < vitals.maxHealth - 24f, "depois do pouso amaciado a queda volta a machucar: dano " + (vitals.maxHealth - vitals.health.Value).ToString("F1"));
            if (FindSea(home, 9f, out Vector3 sea))
            {
                foreach (float height in new[] { 12f, 18f, 30f, 70f })
                {
                    yield return Alive(player);
                    motor.Teleport(sea + Vector3.up * height, 0f);
                    yield return Until(() => motor.isSwimming, 8f);
                    yield return new WaitForSeconds(0.4f);
                    float hurt = vitals.maxHealth - vitals.health.Value;
                    Check(pilot, player.isAlive && !vitals.isLegBroken && (height <= 20f ? hurt < 0.01f : hurt > 0f && hurt <= 71f), "queda de " + height + " m no mar: dano " + hurt.ToString("F1"));
                }
            }
            else pilot.Note("sem mar fundo por perto");
            Object.Destroy(slab);
            yield return Alive(player);
            motor.Teleport(home, 0f);
            End(pilot);
        }
    }
}
