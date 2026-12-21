using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5H
    {
        static WaterRunner runner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            runner = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            foreach (string flag in WaterRunner.flags)
            {
                AutoPilot.RegisterMode(flag, Idle);
                if (runner != null || System.Array.IndexOf(args, "-" + flag) < 0) continue;
                var holder = new GameObject("[WaterRunner]");
                Object.DontDestroyOnLoad(holder);
                runner = holder.AddComponent<WaterRunner>();
                runner.mode = flag;
            }
        }

        static void Idle(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (runner != null) runner.Feed();
        }
    }

    [DefaultExecutionOrder(400)]
    public class WaterShutter : MonoBehaviour
    {
        readonly Queue<System.Action> pending = new Queue<System.Action>();

        public void Take(System.Action action)
        {
            pending.Enqueue(action);
        }

        void LateUpdate()
        {
            while (pending.Count > 0) pending.Dequeue()();
        }
    }

    [DefaultExecutionOrder(-60)]
    public partial class WaterRunner : MonoBehaviour
    {
        public static readonly string[] flags = { "h5Water", "h5Dive", "h5DiveShots", "h5Slide", "h5Swim", "h5Perf", "h5Sync", "h5Life" };

        struct Shore
        {
            public Vector3 edge;
            public Vector3 seaward;
            public float slope;
            public bool found;
        }

        public string mode;

        AutoPilot pilot;
        WaterShutter shutter;
        PlayerAgent player;
        PlayerMotor motor;
        Vector2 move;
        bool sprint;
        bool crouch;
        bool fire;
        bool aim;
        bool started;
        bool driving;
        int checks;
        int failures;

        void Update()
        {
            if (!started)
            {
                if (Game.localPlayer == null || !Game.worldReady || Game.session == null || Game.session.state != SessionState.InGame) return;
                started = true;
                player = Game.localPlayer;
                motor = player.motor;
                pilot = FindAnyObjectByType<AutoPilot>();
                shutter = gameObject.AddComponent<WaterShutter>();
                StartCoroutine(Run());
            }
            Feed();
        }

        public void Feed()
        {
            if (!driving) return;
            GameInput.simulatedMove = move;
            GameInput.simulatedSprint = sprint;
            GameInput.simulatedCrouch = crouch;
            GameInput.simulatedFire = fire;
            GameInput.simulatedAim = aim;
            GameInput.simulatedRise = rise;
        }

        IEnumerator Shot(string name)
        {
            shutter.Take(() => pilot.Shot(name));
            yield return null;
        }

        IEnumerator Drone(string name, Vector3 position, Vector3 target, float fieldOfView, float farClip)
        {
            shutter.Take(() => pilot.DroneShot(name, position, target, fieldOfView, farClip));
            yield return null;
        }

        void Still()
        {
            move = Vector2.zero;
            sprint = crouch = fire = aim = rise = false;
        }

        void Check(string name, bool ok, string detail)
        {
            checks++;
            if (!ok) failures++;
            pilot.Note($"{(ok ? "OK    " : "FALHA ")}{name}: {detail}");
        }

        IEnumerator Run()
        {
            yield return new WaitUntil(() => motor.isPlaced);
            yield return new WaitForSeconds(1f);
            driving = true;
            if (player.IsServer) player.vitals.godMode = true;
            switch (mode)
            {
                case "h5Water": yield return WaterShots(); break;
                case "h5Dive": yield return DiveTest(); break;
                case "h5DiveShots": yield return DiveShots(); break;
                case "h5Slide": yield return SlideTest(); break;
                case "h5Swim": yield return SwimShots(); break;
                case "h5Perf": yield return PerfTest(); break;
                case "h5Sync": yield return player.IsServer ? SyncHost() : SyncClient(); break;
                case "h5Life": yield return LifeShots(); break;
            }
            Still();
            driving = false;
            GameInput.ClearSimulation();
            pilot.Note($"RESULTADO {mode}: {checks - failures}/{checks} ok, falhas={failures}");
            yield return null;
            pilot.Leave();
        }

        static void Clock(float hour)
        {
            WorldState world = Game.world;
            float day = world.dayLength.Value;
            float night = world.nightLength.Value;
            float time = hour >= 6f && hour < 18f ? (hour - 6f) / 12f * day : day + Mathf.Repeat(hour - 18f, 24f) / 12f * night;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        void Look(float yaw, float pitch)
        {
            motor.AddRecoil(motor.pitch - pitch, Mathf.DeltaAngle(motor.yaw, yaw));
        }

        void LookAt(Vector3 target)
        {
            Vector3 to = target - player.eyePosition;
            Look(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, -Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg);
        }

        static float YawOf(Vector3 direction) => Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        static float Ground(Vector3 point) => Game.terrain.GetHeight(point.x, point.z);

        static Shore FindShore(int order, bool steep)
        {
            TerrainGenerator terrain = Game.terrain;
            float level = terrain.seaLevel;
            var best = new Shore();
            float bestScore = float.MaxValue;
            var taken = new List<float>();
            for (int pass = 0; pass <= order; pass++)
            {
                best = new Shore();
                bestScore = float.MaxValue;
                float bestAngle = 0f;
                for (int k = 0; k < 360; k++)
                {
                    bool near = false;
                    foreach (float other in taken) near |= Mathf.Abs(Mathf.DeltaAngle(other, k)) < 40f;
                    if (near) continue;
                    var outward = new Vector3(Mathf.Sin(k * Mathf.Deg2Rad), 0f, Mathf.Cos(k * Mathf.Deg2Rad));
                    float reach = terrain.boundaryRadius;
                    while (reach > 100f && Ground(outward * reach) < level) reach -= 1f;
                    if (reach <= 100f) continue;
                    Vector3 edge = outward * reach;
                    if (Game.pois.IsInsidePoi(edge, 45f)) continue;
                    float rise = 0f;
                    for (int s = 1; s <= 8; s++) rise = Mathf.Max(rise, (Ground(edge - outward * s * 3f) - level) / (s * 3f));
                    float side = 0f;
                    Vector3 along = Vector3.Cross(Vector3.up, outward);
                    for (int s = -3; s <= 3; s++) side += Mathf.Abs(Ground(edge + along * s * 8f) - level);
                    float score = steep ? -rise + side * 0.01f : Mathf.Abs(rise - 0.085f) * 4f + side * 0.06f;
                    if (score >= bestScore) continue;
                    bestScore = score;
                    bestAngle = k;
                    best = new Shore { edge = new Vector3(edge.x, level, edge.z), seaward = outward, slope = rise, found = true };
                }
                taken.Add(bestAngle);
            }
            return best;
        }

        IEnumerator Stand(Vector3 point, float yaw, float pitch, float settle)
        {
            point.y = Mathf.Max(Ground(point), Game.terrain.seaLevel - 1.4f) + 0.15f;
            player.ServerTeleport(point, yaw);
            yield return new WaitForSeconds(0.35f);
            Look(yaw, pitch);
            yield return new WaitForSeconds(settle);
        }

        static bool Wants(string name)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-only");
            return at < 0 || at + 1 >= args.Length || System.Array.IndexOf(args[at + 1].Split(','), name) >= 0;
        }

        void DumpTerrain()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-dump") < 0) return;
            const int side = 577;
            const float cell = 2.5f;
            using var file = new System.IO.BinaryWriter(System.IO.File.Create(System.IO.Path.Combine(pilot.shotFolder, "terreno.raw")));
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++) file.Write(Game.terrain.GetHeight(-720f + i * cell, -720f + j * cell));
            }
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++)
                {
                    Game.terrain.TryGroundColorAt(-720f + i * cell, -720f + j * cell, out Color color);
                    file.Write(color.r);
                    file.Write(color.g);
                    file.Write(color.b);
                }
            }
        }

        IEnumerator WaterShots()
        {
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            DumpTerrain();
            Shore beach = FindShore(0, false);
            Shore second = FindShore(1, false);
            Shore cliff = FindShore(0, true);
            pilot.Note($"praia {beach.edge:F0} inclinacao={beach.slope:F2}; segunda {second.edge:F0} {second.slope:F2}; costao {cliff.edge:F0} {cliff.slope:F2}");
            float sea = YawOf(beach.seaward);
            if (Wants("praia"))
            {
                Clock(10f);
                yield return Stand(beach.edge - beach.seaward * 9f, sea + 35f, 8f, 2.5f);
                yield return Shot("w01_praia_manha");
                yield return new WaitForSeconds(1.2f);
                yield return Shot("w02_praia_manha_b");
                yield return Stand(beach.edge - beach.seaward * 3f, sea + 75f, 14f, 1.5f);
                yield return Shot("w03_beira");
                yield return Stand(beach.edge - beach.seaward * 22f, sea, 10f, 1f);
                yield return Shot("w04_praia_frente");
            }
            if (Wants("ondas")) yield return SurfStrip(beach, cliff, sea);
            if (Wants("aereo"))
            {
                Clock(11f);
                yield return new WaitForSeconds(1f);
                Vector3 along = Vector3.Cross(Vector3.up, beach.seaward);
                yield return Drone("w05_drone_praia", beach.edge + along * 40f + beach.seaward * 6f + Vector3.up * 14f, beach.edge - along * 20f, 60f, 900f);
                yield return Drone("w06_drone_alto", beach.edge + beach.seaward * 60f + Vector3.up * 70f, beach.edge, 60f, 900f);
            }
            if (Wants("costao") && cliff.found)
            {
                Clock(14f);
                yield return new WaitForSeconds(0.8f);
                Vector3 along = Vector3.Cross(Vector3.up, cliff.seaward);
                yield return Drone("w07_costao", cliff.edge + cliff.seaward * 16f + along * 16f + Vector3.up * 5f, cliff.edge, 65f, 900f);
            }
            if (Wants("lago")) yield return LakeShots();
            if (Wants("pier")) yield return PierShots();
            if (Wants("tarde"))
            {
                float west = SunYaw(17.4f);
                Clock(17.3f);
                Shore dusk = FacingShore(west);
                yield return Stand(dusk.edge - dusk.seaward * 6f, west, 3f, 2.5f);
                yield return Shot("w12_por_do_sol");
                Clock(16f);
                yield return Stand(dusk.edge - dusk.seaward * 4f, west, 8f, 2.5f);
                yield return Shot("w13_tarde");
            }
            if (Wants("noite"))
            {
                Clock(23f);
                yield return new WaitForSeconds(7f);
                float moon = Game.dayNight.sun.transform.eulerAngles.y + 180f;
                Shore bright = FacingShore(moon);
                yield return Stand(bright.edge - bright.seaward * 6f, moon, 5f, 2.5f);
                yield return Shot("w14_noite");
                player.flashlight.Value = true;
                Look(moon + 20f, 14f);
                yield return new WaitForSeconds(0.8f);
                yield return Shot("w15_noite_lanterna");
                yield return null;
                player.flashlight.Value = false;
            }
        }

        IEnumerator SurfStrip(Shore beach, Shore cliff, float sea)
        {
            var spray = FindAnyObjectByType<SurfSpray>();
            Clock(10f);
            yield return Stand(beach.edge - beach.seaward * 1.5f, sea + 48f, 9f, 3f);
            for (int i = 0; i < 12; i++)
            {
                yield return Shot($"x1{i:00}_onda");
                yield return new WaitForSeconds(0.38f);
            }
            yield return Drop(beach.edge + beach.seaward * 19f, -1f, sea + 180f);
            Look(sea + 150f, 2f);
            yield return new WaitForSeconds(2f);
            for (int i = 0; i < 8; i++)
            {
                yield return Shot($"x2{i:00}_onda_de_dentro");
                yield return new WaitForSeconds(0.38f);
            }
            pilot.Note($"      respingos da arrebentacao: {(spray != null ? spray.emitted : -1)}");
            if (!cliff.found) yield break;
            float yaw = YawOf(cliff.seaward);
            yield return Drop(cliff.edge + cliff.seaward * 11f, -1f, yaw + 180f);
            Look(yaw + 205f, -2f);
            yield return new WaitForSeconds(2f);
            for (int i = 0; i < 8; i++)
            {
                yield return Shot($"x3{i:00}_costao");
                yield return new WaitForSeconds(0.45f);
            }
            pilot.Note($"      batidas no costao: {(spray != null ? spray.slammed : -1)}");
            Still();
        }

        static float SunYaw(float hour)
        {
            DayNightColors colors = Game.world.map.colors;
            return colors.sunAzimuth + ((hour - 6f) / 12f - 0.5f) * Game.dayNight.sunArc + 180f;
        }

        static Shore FacingShore(float yaw)
        {
            Shore best = FindShore(0, false);
            float bestAngle = 999f;
            for (int i = 0; i < 5; i++)
            {
                Shore shore = FindShore(i, false);
                float angle = Mathf.Abs(Mathf.DeltaAngle(YawOf(shore.seaward), yaw));
                if (!shore.found || shore.slope > 0.2f || angle >= bestAngle) continue;
                bestAngle = angle;
                best = shore;
            }
            return best;
        }

        IEnumerator LakeShots()
        {
            TerrainShape shape = Game.terrain.shape;
            for (int i = 0; i < Mathf.Min(2, shape.pondCount); i++)
            {
                TerrainPond pond = shape.Pond(i);
                Clock(13f);
                yield return new WaitForSeconds(0.6f);
                var center = new Vector3(pond.center.x, pond.level, pond.center.y);
                Vector3 side = new Vector3(0.7f, 0f, 0.7f) * (pond.radius * 1.15f);
                Vector3 eye = center + side;
                eye.y = Mathf.Max(Game.terrain.SurfaceHeight(eye.x, eye.z), Game.terrain.seaLevel) + 2.2f;
                yield return Drone("w08_lago" + i, eye, center, 65f, 900f);
            }
        }

        IEnumerator PierShots()
        {
            int shown = 0;
            foreach (PoiInfo info in Game.pois.pois)
            {
                if (info.kind != PoiKind.FishingCamp || shown >= 2) continue;
                Clock(15f);
                yield return new WaitForSeconds(0.6f);
                Vector3 water = Vector3.zero;
                for (int k = 0; k < 24; k++)
                {
                    var direction = new Vector3(Mathf.Sin(k * 15f * Mathf.Deg2Rad), 0f, Mathf.Cos(k * 15f * Mathf.Deg2Rad));
                    if (Ground(info.position + direction * 20f) < Game.terrain.seaLevel - 0.3f) water += direction;
                }
                if (water.sqrMagnitude < 0.01f) continue;
                water.Normalize();
                Vector3 side = Vector3.Cross(Vector3.up, water);
                yield return Drone("w10_pier" + shown, info.position + water * 26f + side * 12f + Vector3.up * 4.5f, info.position + water * 8f, 65f, 900f);
                shown++;
            }
        }
    }
}
