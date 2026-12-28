using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class MillWheel : MonoBehaviour
    {
        const float loadReach = 62f;
        const float filled = 20f;
        const float brimming = 100f;
        const float emptied = 168f;
        const int pourRows = 6;

        AbismoSpin spin;
        Mesh mesh;
        MeshRenderer shown;
        readonly SheetKit kit = new SheetKit();
        Vector3 hub;
        Vector3 way;
        Vector3 side;
        float radius;
        float half;
        int count;
        float turnSign;
        float pool;
        bool pooled;
        float gait;
        float creak;
        int passed;

        public static MillWheel Raise(AbismoWaters owner, PoiBuild b, AbismoSet set, AbismoSet.Spot spot, Material material)
        {
            Transform pivot = set.transform.Find("Giro " + spot.kind);
            AbismoSpin spin = pivot != null ? pivot.GetComponent<AbismoSpin>() : null;
            if (spin == null) return null;
            MeshRenderer body = AbismoWaters.Body("Água da roda", owner.transform, material);
            var wheel = body.gameObject.AddComponent<MillWheel>();
            wheel.spin = spin;
            wheel.shown = body;
            wheel.hub = b.World(spot.position);
            wheel.way = Quaternion.Euler(0f, b.yaw + spot.yaw, 0f) * Vector3.forward;
            wheel.side = new Vector3(wheel.way.z, 0f, -wheel.way.x);
            wheel.radius = spot.size.x;
            wheel.half = spot.size.y;
            wheel.count = Mathf.Max(6, Mathf.RoundToInt(spot.size.z));
            Vector3 axis = pivot.parent.TransformDirection(spin.axis);
            wheel.turnSign = Vector3.Dot(Quaternion.AngleAxis(spin.speed > 0f ? 5f : -5f, axis) * Vector3.up, wheel.way) > 0f ? 1f : -1f;
            wheel.pooled = WaterSpots.BasinUnder(wheel.hub, wheel.radius + 1.5f, out WaterBasin basin);
            wheel.pool = wheel.pooled ? basin.center.y : b.World(spot.position).y - wheel.radius;
            wheel.mesh = new Mesh { name = "AguaDaRoda" };
            wheel.mesh.MarkDynamic();
            body.GetComponent<MeshFilter>().sharedMesh = wheel.mesh;
            wheel.Weigh();
            wheel.mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (wheel.radius * 2f + 3f));
            body.transform.position = wheel.hub;
            return wheel;
        }

        public bool TryPour(out WaterFall pour)
        {
            Vector3 seat = hub + way * (radius * 0.62f);
            seat.y = pool;
            pour = new WaterFall { kind = FallKind.Foam, lip = seat, way = way, side = side, width = half * 1.8f, drop = 0f, reach = 0f, thickness = 0f };
            return pooled;
        }

        void Update()
        {
            Camera view = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : null;
            bool near = !WaterTouch.muted && view != null && (view.transform.position - hub).sqrMagnitude < loadReach * loadReach;
            if (shown.enabled != near) shown.enabled = near;
            if (!near) return;
            float phase = Mathf.Repeat(spin.turned * count / 360f, 1f);
            gait = 1f + 0.16f * Mathf.Sin(phase * Mathf.PI * 2f);
            spin.pace = gait;
            Weigh();
            int step = Mathf.FloorToInt(spin.turned * count / 360f);
            if (step != passed)
            {
                passed = step;
                if (pooled && (view.transform.position - hub).sqrMagnitude < 900f) WaterRings.Add(hub + way * (radius * 0.6f), 0.5f);
            }
            creak -= Time.deltaTime;
            if (creak > 0f) return;
            creak = Random.Range(2.6f, 4.8f);
            if ((view.transform.position - hub).sqrMagnitude < 484f) Sfx.PlayAt(SfxId.GalleonCreak, hub, 0.13f, Random.Range(1.1f, 1.35f));
        }

        void Weigh()
        {
            kit.points.Clear();
            kit.colors.Clear();
            kit.first.Clear();
            kit.second.Clear();
            kit.indices.Clear();
            float turned = spin.turned * turnSign * Mathf.Sign(spin.speed);
            for (int i = 0; i < count; i++)
            {
                float angle = Mathf.Repeat((i + 0.5f) * 360f / count + turned, 360f);
                if (angle > 178f) continue;
                float load = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(4f, filled, angle)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(brimming, emptied, angle)));
                float pour = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(66f, 104f, angle)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(150f, 176f, angle)));
                if (load > 0.02f) Bucket(angle * Mathf.Deg2Rad, load, i);
                if (pour > 0.03f) Pour(angle * Mathf.Deg2Rad, pour, i);
            }
            mesh.Clear();
            FallShapes.Fill(mesh, kit);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (radius * 2f + 3f));
        }

        Vector3 Rim(float angle, float reach) => way * (Mathf.Sin(angle) * reach) + Vector3.up * (Mathf.Cos(angle) * reach);

        void Bucket(float angle, float load, int index)
        {
            float deep = Mathf.Min(0.46f, radius * 0.18f);
            Vector3 inner = Rim(angle, radius - deep) + Vector3.up * 0.03f;
            Vector3 outer = Rim(angle, radius + 0.02f) + Vector3.up * 0.03f;
            float height = deep * 0.62f * load;
            Vector3 innerTop = inner + Vector3.up * height;
            Vector3 outerTop = outer;
            outerTop.y = Mathf.Max(outer.y + height * 0.25f, inner.y + height * 0.8f);
            Vector3 wide = side * (half * 0.95f);
            Slab(innerTop, outerTop, wide, load, index, 0.28f);
            Slab(outerTop, outer, wide, load, index + 5, 0.5f);
            Side(inner, innerTop, outerTop, outer, wide, load, index);
            Side(inner, innerTop, outerTop, outer, -wide, load, index);
        }

        void Slab(Vector3 from, Vector3 to, Vector3 wide, float load, int index, float foam)
        {
            int start = kit.points.Count;
            for (int row = 0; row < 2; row++)
            {
                Vector3 middle = row == 0 ? from : to;
                for (int k = -1; k <= 1; k++) kit.Point(middle + wide * k, new Color(foam, 0.6f, 0f, Mathf.Clamp01(load * 1.6f)), new Vector4(k * half + index * 3.7f, row * 0.14f, 0.85f, 1f), new Vector4(4f, 0f, 0.12f, 0f));
            }
            FallShapes.Weave(kit, start, 1, 2);
        }

        void Side(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 wide, float load, int index)
        {
            int start = kit.points.Count;
            var tone = new Color(0.35f, 0.4f, 0f, Mathf.Clamp01(load * 1.4f));
            kit.Point(a + wide, tone, new Vector4(index, 0f, 0.85f, 1f), new Vector4(4f, 0f, 0.12f, 0f));
            kit.Point(b + wide, tone, new Vector4(index, 0.12f, 0.85f, 1f), new Vector4(4f, 0f, 0.12f, 0f));
            kit.Point(c + wide, tone, new Vector4(index + 0.4f, 0.12f, 0.85f, 1f), new Vector4(4f, 0f, 0.12f, 0f));
            kit.Point(d + wide, tone, new Vector4(index + 0.4f, 0f, 0.85f, 1f), new Vector4(4f, 0f, 0.12f, 0f));
            kit.Quad(start, start + 1, start + 2, start + 3);
        }

        void Pour(float angle, float amount, int index)
        {
            Vector3 lip = Rim(angle, radius + 0.03f);
            float drop = lip.y + hub.y - pool;
            if (drop < 0.12f) return;
            float time = FallShapes.Time(drop);
            int start = kit.points.Count;
            for (int row = 0; row <= pourRows; row++)
            {
                float u = row / (float)pourRows;
                Vector3 middle = lip + way * (0.1f * u) + Vector3.down * (drop * u * u);
                for (int k = -2; k <= 2; k++)
                {
                    float across = k * 0.5f;
                    kit.Point(middle + side * (across * half * 0.93f), new Color(Mathf.Lerp(0.6f, 1f, u), 0.4f, 0f, amount * Mathf.Lerp(0.95f, 0.6f, u)), new Vector4(across * half + index * 2.3f, u * time, Mathf.Lerp(0.75f, 0.3f, Mathf.Abs(across)) * Mathf.Lerp(1f, 0.7f, u), 1f), new Vector4(4.4f, 0f, 0.14f, 0f));
                }
            }
            FallShapes.Weave(kit, start, pourRows, 4);
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }
    }
}
