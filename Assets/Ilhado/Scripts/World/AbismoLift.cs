using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DefaultExecutionOrder(-60)]
    public class AbismoLift : MonoBehaviour
    {
        const string towerPiece = "ferro_lance";
        const string cabinPiece = "ferro_cabine";
        const string stationPiece = "ferro_topo";
        const string gatePiece = "ferro_cancela";
        public static readonly string[] parts = { towerPiece, cabinPiece, stationPiece, gatePiece };
        const float section = 32f;
        const float roofGap = 14f;
        const float cruise = 7.5f;
        const float ease = 2.4f;
        const float rest = 9f;
        const float near = 70f;
        const float shaftWide = 2.1f;
        const float shaftDeep = 2.2f;
        const float cabinTall = 2.95f;
        const float jump = 4f;
        const float earshot = 60f;
        const float gateLift = 2.5f;
        const float gateSpeed = 1.6f;
        const float gateFront = 2.5f;
        const float hush = 8f;
        const float gateWidth = 3.2f;
        static readonly Color lumeColor = new Color(0.36f, 0.85f, 1f);
        static readonly Vector3 winchPlace = new Vector3(11.6f, 1f, -0.6f);

        sealed class Cabin
        {
            public Transform body;
            public float level;
            public Transform gate;
            public float open;
            public SoundLoop hum;
        }

        public static readonly List<AbismoLift> all = new List<AbismoLift>();

        readonly Cabin[] cabins = new Cabin[2];
        Transform winch;
        SoundLoop winchHum;
        float travel;
        Vector3 gate;
        Vector3 gateHalf;
        Vector3 yard;
        float yardYaw;
        bool looping;
        float quietUntil;
        float crossAt = -1f;

        public float height { get; private set; }
        public float period => 2f * (travel + rest);
        public Vector3 station => transform.position + Vector3.up * height;
        public Vector3 returnGate => gate;
        public Vector3 returnYard => yard;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();

        void OnEnable() => all.Add(this);

        void OnDisable() => all.Remove(this);

        static double clock
        {
            get
            {
                NetworkManager manager = NetworkManager.Singleton;
                return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
            }
        }

        public static IEnumerator<LoadPause> Raise(PoiBuild b, PoiGenerator owner, AbismoSet.Spot spot, int depth)
        {
            GameObject tower = AbismoLibrary.PieceFor(towerPiece);
            GameObject cabin = AbismoLibrary.PieceFor(cabinPiece);
            GameObject top = AbismoLibrary.PieceFor(stationPiece);
            if (tower == null || cabin == null || top == null) yield break;
            Vector3 foot = b.World(spot.position);
            float yaw = b.yaw + spot.yaw;
            Quaternion facing = Quaternion.Euler(0f, yaw, 0f);
            AbismoPack.Fill(tower);
            float height = Mathf.Max(24f, Roof(b.terrain, foot, facing, Side(top)) - foot.y - roofGap);
            int sections = Mathf.Max(1, Mathf.RoundToInt(height / section));
            for (int i = 0; i < sections; i++)
            {
                GameObject piece = Instantiate(tower, foot + Vector3.up * (height * i / sections), facing, b.root);
                piece.name = tower.name;
                piece.transform.localScale = new Vector3(1f, height / (sections * section), 1f);
                PoiAbismo.Skins(piece.GetComponent<AbismoSet>());
            }
            yield return LoadPause.slice;
            var host = new GameObject("Elevador de carga");
            host.transform.SetParent(b.root, false);
            host.transform.SetPositionAndRotation(foot, facing);
            var lift = host.AddComponent<AbismoLift>();
            lift.Assemble(cabin, AbismoLibrary.PieceFor(gatePiece), height, spot.size.x);
            var goal = top.GetComponent<AbismoSet>();
            lift.Loop(goal);
            yield return LoadPause.Run(PoiAbismo.Furnish(b, owner, top, foot + Vector3.up * height, yaw, depth + 1));
        }

        static float Side(GameObject top)
        {
            var goal = top.GetComponent<AbismoSet>();
            return goal != null && goal.returns.Length > 0 && goal.returns[0].position.x > 0f ? -1f : 1f;
        }

        static float Roof(TerrainGenerator terrain, Vector3 foot, Quaternion facing, float side)
        {
            if (!terrain.hasCeiling) return foot.y + 90f;
            float lowest = float.MaxValue;
            for (int x = -5; x <= 2; x++)
            {
                for (int z = -1; z <= 2; z++)
                {
                    Vector3 point = foot + facing * new Vector3(x * side * 5f, 0f, z * 4.5f);
                    lowest = Mathf.Min(lowest, terrain.CeilingAt(point.x, point.z));
                }
            }
            return lowest;
        }

        void Assemble(GameObject prefab, GameObject gatePrefab, float tall, float side)
        {
            height = tall;
            travel = height / cruise + ease;
            winch = new GameObject("Guincho").transform;
            winch.SetParent(transform, false);
            winch.localPosition = winchPlace;
            AbismoPack.Fill(prefab);
            AbismoPack.Fill(gatePrefab);
            for (int i = 0; i < cabins.Length; i++)
            {
                GameObject piece = Instantiate(prefab, transform);
                piece.name = prefab.name + " " + (i + 1);
                var drive = piece.AddComponent<Rigidbody>();
                drive.isKinematic = true;
                drive.useGravity = false;
                float level = i == 0 ? 0f : height;
                piece.transform.localPosition = new Vector3(i == 0 ? -side : side, level, 0f);
                PoiAbismo.Unshade(piece);
                cabins[i] = new Cabin { body = piece.transform, level = level, open = i };
                if (gatePrefab == null) continue;
                GameObject barrier = Instantiate(gatePrefab, transform);
                barrier.name = gatePrefab.name + " " + (i + 1);
                barrier.transform.localPosition = new Vector3(piece.transform.localPosition.x, height + cabins[i].open * gateLift, 0f);
                PoiAbismo.Unshade(barrier);
                cabins[i].gate = barrier.transform;
            }
        }

        void Loop(AbismoSet goal)
        {
            if (goal == null || goal.returns.Length == 0) return;
            AbismoSet.Spot mark = goal.returns[0];
            looping = true;
            gate = station + transform.rotation * mark.position;
            gateHalf = new Vector3(Mathf.Max(0.4f, mark.size.x * 0.5f), Mathf.Max(1f, mark.size.y), Mathf.Max(0.5f, mark.size.z * 0.5f));
            yard = transform.position + transform.rotation * new Vector3(0f, 0f, 15f);
            yard.y = Game.terrain != null ? Game.terrain.GetHeight(yard.x, yard.z) + 0.15f : yard.y;
            yardYaw = transform.eulerAngles.y + 180f;
        }

        float Climb(float time, out float speed)
        {
            float push = cruise / ease;
            if (time <= 0f || time >= travel)
            {
                speed = 0f;
                return time <= 0f ? 0f : height;
            }
            if (time < ease)
            {
                speed = push * time;
                return 0.5f * push * time * time;
            }
            if (time > travel - ease)
            {
                float left = travel - time;
                speed = push * left;
                return height - 0.5f * push * left * left;
            }
            speed = cruise;
            return 0.5f * push * ease * ease + cruise * (time - ease);
        }

        void Update()
        {
            if (cabins[0] == null || cabins[1] == null) return;
            float time = (float)(clock % period);
            float level = time < rest + travel ? Climb(time - rest, out float speed) : height - Climb(time - rest * 2f - travel, out speed);
            PlayerAgent local = Game.localPlayer;
            PlayerMotor motor = local != null ? local.motor : null;
            Hum(ref winchHum, winch, speed);
            Move(cabins[0], level, speed, motor);
            Move(cabins[1], height - level, speed, motor);
            foreach (Cabin cabin in cabins) Swing(cabin, motor);
            if (looping && motor != null && local.isAlive) Watch(local, motor);
            else crossAt = -1f;
        }

        void Move(Cabin cabin, float level, float speed, PlayerMotor motor)
        {
            float step = level - cabin.level;
            Hum(ref cabin.hum, cabin.body, speed);
            if (Mathf.Abs(step) < 0.00001f) return;
            bool close = motor != null && (motor.transform.position - cabin.body.position).sqrMagnitude < near;
            bool rider = close && Mathf.Abs(step) < jump && Holds(cabin, motor.transform.position, -0.6f, cabinTall);
            if (rider && step > 0f) motor.Carry(new Vector3(0f, step, 0f));
            if (close && !rider && step < 0f && Holds(cabin, motor.transform.position, -2.6f, -0.3f)) motor.Carry(transform.forward * (5f * Time.deltaTime));
            cabin.level = level;
            Vector3 place = cabin.body.localPosition;
            place.y = level;
            cabin.body.localPosition = place;
            if (!close) return;
            Physics.SyncTransforms();
            if (rider && step < 0f) motor.Carry(new Vector3(0f, step, 0f));
        }

        void Swing(Cabin cabin, PlayerMotor motor)
        {
            if (cabin.gate == null) return;
            float goal = cabin.level > height - 0.3f ? 1f : 0f;
            if (Mathf.Approximately(cabin.open, goal)) return;
            Vector3 place = cabin.gate.localPosition;
            if (goal < cabin.open && motor != null)
            {
                Vector3 near = transform.InverseTransformPoint(motor.transform.position) - new Vector3(place.x, height, gateFront);
                if (Mathf.Abs(near.x) < 1.6f && Mathf.Abs(near.z) < 0.6f && near.y > -0.6f && near.y < 2.6f) return;
            }
            cabin.open = Mathf.MoveTowards(cabin.open, goal, gateSpeed / gateLift * Time.deltaTime);
            place.y = height + cabin.open * gateLift;
            cabin.gate.localPosition = place;
        }

        bool Holds(Cabin cabin, Vector3 point, float low, float high)
        {
            Vector3 local = Quaternion.Inverse(transform.rotation) * (point - cabin.body.position);
            return Mathf.Abs(local.x) < shaftWide && Mathf.Abs(local.z) < shaftDeep && local.y > low && local.y < high;
        }

        void Hum(ref SoundLoop hum, Transform source, float speed)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            if (hum == null)
            {
                if (speed <= 0f || Game.localPlayer == null || (Game.localPlayer.transform.position - source.position).sqrMagnitude > earshot * earshot) return;
                hum = SoundLoop.Attach(source, SfxId.LiftMotor, 44f, 0.7f);
                hum.fadeIn = 0.3f;
                hum.fadeOut = 0.7f;
            }
            hum.Set(speed > 0.02f, 0.7f, Mathf.Lerp(0.7f, 1.05f, speed / cruise));
        }

        void Watch(PlayerAgent local, PlayerMotor motor)
        {
            if (crossAt >= 0f)
            {
                if (Time.time - crossAt >= HudPassage.rise) Arrive(local, motor);
                return;
            }
            Vector3 inside = Quaternion.Inverse(transform.rotation) * (local.transform.position - gate);
            float ahead = Mathf.Abs(inside.x) - gateHalf.x;
            if (ahead < hush && Mathf.Abs(inside.z) < gateWidth && inside.y > -1f && inside.y < gateHalf.y + 1f)
            {
                float share = 1f - Mathf.Clamp01(ahead / hush);
                HudPassage.Near(share);
                FxLights.Submit(gate + Vector3.up * 1.7f, 9f, lumeColor, share * (1.1f + 0.9f * Mathf.Sin(Time.time * Mathf.Lerp(4f, 9f, share))));
            }
            if (Time.time < quietUntil) return;
            if (Mathf.Abs(inside.x) > gateHalf.x || Mathf.Abs(inside.z) > gateHalf.z || inside.y < -0.6f || inside.y > gateHalf.y) return;
            quietUntil = Time.time + 3f;
            crossAt = Time.time;
            HudPassage.Cross();
            Sfx.Play(SfxId.NadirEcho, 0.9f, 0.8f);
            PlayerMotor.ShowPassage(local.transform.position, false);
        }

        void Arrive(PlayerAgent local, PlayerMotor motor)
        {
            crossAt = -1f;
            motor.Teleport(yard, yardYaw);
            motor.ReportPassage();
            PlayerMotor.ShowPassage(yard, true);
        }
    }
}
