using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class AbismoWaters : MonoBehaviour
    {
        const float curtainReach = 95f;
        const float mistReach = 150f;
        const float humApart = 7f;
        const float foamLift = 0.012f;

        readonly List<Mesh> meshes = new List<Mesh>();
        readonly List<MillWheel> wheels = new List<MillWheel>();

        public static void Raise(PoiBuild b, AbismoSet set)
        {
            if (set.falls.Length + set.basins.Length + set.wheels.Length == 0 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            for (int i = 0; i < set.basins.Length; i++)
            {
                AbismoSet.Spot spot = set.basins[i];
                WaterSpots.Add(new WaterBasin { center = b.World(spot.position), turn = Quaternion.Euler(0f, -(b.yaw + spot.yaw), 0f), half = new Vector2(Mathf.Max(0.05f, spot.size.x), Mathf.Max(0.05f, spot.size.z)), depth = spot.size.y, round = spot.kind != "caixa" });
            }
            WaterTouch.Wake();
            CavernLibrary library = CavernLibrary.instance;
            if (library == null || library.fall == null || set.falls.Length + set.wheels.Length == 0) return;
            var host = new GameObject("Água viva") { layer = Layers.world };
            host.transform.SetParent(set.transform, false);
            host.transform.SetPositionAndRotation(b.World(Vector3.zero), Quaternion.identity);
            host.AddComponent<AbismoWaters>().Fill(b, set, library);
        }

        static WaterFall Read(PoiBuild b, AbismoSet.Spot spot)
        {
            Vector3 way = Quaternion.Euler(0f, b.yaw + spot.yaw, 0f) * Vector3.forward;
            FallKind kind = spot.kind == "fio" ? FallKind.Jet : spot.kind == "sino" ? FallKind.Bell : spot.kind == "espuma" ? FallKind.Foam : spot.kind == "corre" ? FallKind.Stream : FallKind.Sheet;
            return new WaterFall { kind = kind, lip = b.World(spot.position), way = way, side = new Vector3(way.z, 0f, -way.x), width = Mathf.Max(0.02f, spot.size.x), drop = Mathf.Max(0f, spot.size.y), reach = spot.size.z, thickness = 0.12f };
        }

        void Fill(PoiBuild b, AbismoSet set, CavernLibrary library)
        {
            Vector3 origin = transform.position;
            var water = new SheetKit();
            var mist = new SheetKit();
            var random = new System.Random(WorldNoise.Combine(b.poiIndex, set.falls.Length * 31 + 5));
            var mains = new List<WaterFall>();
            for (int i = 0; i < set.falls.Length; i++) mains.Add(Read(b, set.falls[i]));
            for (int i = 0; i < set.wheels.Length; i++)
            {
                MillWheel wheel = MillWheel.Raise(this, b, set, set.wheels[i], library.fall);
                if (wheel == null) continue;
                wheels.Add(wheel);
                if (wheel.TryPour(out WaterFall pour)) mains.Add(pour);
            }
            for (int i = 0; i < mains.Count; i++)
            {
                WaterFall fall = mains[i];
                if (fall.kind == FallKind.Stream)
                {
                    FallShapes.Stream(water, fall, origin, 0.1f, i * 7 + b.poiIndex);
                    continue;
                }
                bool solid = fall.kind != FallKind.Foam;
                float glow = fall.kind == FallKind.Jet || fall.kind == FallKind.Bell ? 0.32f : 0.16f;
                if (solid) FallShapes.Curtain(water, fall, origin, glow, i * 7 + b.poiIndex);
                Vector3 seat = fall.foot;
                fall.pooled = WaterSpots.BasinUnder(seat + Vector3.up * 0.2f, 0.8f, out WaterBasin basin);
                if (fall.pooled)
                {
                    float radius = fall.kind == FallKind.Bell ? fall.width + fall.reach + 0.22f : fall.kind == FallKind.Jet ? 0.5f : Mathf.Clamp(0.9f + fall.width * 0.6f + Mathf.Sqrt(fall.drop) * 0.6f, 1f, 4.6f);
                    float wide = fall.kind == FallKind.Bell ? 0f : fall.width;
                    FallShapes.Disc(water, seat, fall.side, wide, radius, basin.center.y + foamLift + 0.003f * (i % 5), fall.kind == FallKind.Jet ? 0.75f : 1f, fall.kind == FallKind.Jet ? 0.55f : 0.8f, glow, fall.kind == FallKind.Jet ? 5f : 2.4f, basin, true, origin);
                }
                if (fall.kind != FallKind.Jet) FallShapes.Puffs(mist, fall, origin, random);
                WaterSpots.Add(fall);
                Hum(fall, mains, i);
            }
            Show("Queda", water, library.fall, curtainReach);
            Show("Névoa", mist, library.mist, mistReach);
        }

        void Hum(WaterFall fall, List<WaterFall> all, int index)
        {
            float power = Loudness(fall);
            Vector3 foot = fall.foot;
            for (int i = 0; i < all.Count; i++)
            {
                if (i == index || (all[i].foot - foot).sqrMagnitude > humApart * humApart) continue;
                float other = Loudness(all[i]);
                if (other > power || other == power && i < index) return;
            }
            var holder = new GameObject("Som da água");
            holder.transform.SetParent(transform, false);
            holder.transform.position = foot + Vector3.up * 0.6f;
            holder.AddComponent<AbismoHum>().Setup(SfxId.Waterfall, Mathf.Lerp(16f, 34f, Mathf.Clamp01(power / 7f)), Mathf.Lerp(0.16f, 0.42f, Mathf.Clamp01(power / 5f)));
        }

        static float Loudness(WaterFall fall) => fall.kind == FallKind.Stream ? 0f : fall.flow * Mathf.Max(0.3f, fall.drop);

        void Show(string name, SheetKit kit, Material material, float reach)
        {
            if (kit.points.Count == 0 || material == null) return;
            Mesh mesh = FallShapes.Bake(kit, name);
            Bounds bounds = mesh.bounds;
            bounds.Expand(2.4f);
            mesh.bounds = bounds;
            mesh.UploadMeshData(true);
            meshes.Add(mesh);
            MeshRenderer shown = Body(name, transform, material);
            shown.GetComponent<MeshFilter>().sharedMesh = mesh;
            AbismoReach.Add(shown, shown.bounds, reach);
        }

        public static MeshRenderer Body(string name, Transform parent, Material material)
        {
            var host = new GameObject(name) { layer = Layers.world };
            host.transform.SetParent(parent, false);
            host.AddComponent<MeshFilter>();
            var shown = host.AddComponent<MeshRenderer>();
            shown.sharedMaterial = material;
            shown.shadowCastingMode = ShadowCastingMode.Off;
            shown.receiveShadows = false;
            shown.lightProbeUsage = LightProbeUsage.Off;
            shown.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return shown;
        }

        void OnDestroy()
        {
            for (int i = 0; i < meshes.Count; i++) if (meshes[i] != null) Destroy(meshes[i]);
        }
    }
}
