using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class PoiGenerator
    {
        readonly List<Object> patrolMeshes = new List<Object>();
        GameObject patrolModel;

        public GameObject DressPatrol(Transform holder, Transform car)
        {
            if (patrolModel == null) patrolModel = BuildPatrol();
            GameObject dress = Instantiate(patrolModel, holder, false);
            dress.name = "Viatura";
            dress.transform.SetPositionAndRotation(car.position, car.rotation);
            dress.SetActive(true);
            return dress;
        }

        GameObject BuildPatrol()
        {
            var model = new GameObject("Modelo da viatura");
            model.SetActive(false);
            model.transform.SetParent(transform, false);
            int owned = ownedMeshes.Count;
            PoiBuild sketch = PoiBuild.Sketch(new MeshKit(), map != null ? map.biome : Biome.Island);
            sketch.Frame(Vector3.zero, 0f);
            PoiVehicles.PatrolDress(new ItemFrame(sketch, Vector3.zero, Quaternion.identity));
            Material surface = material != null ? material : terrain.terrainMaterial;
            LoadRun.Finish(ShowPieces(model.transform, sketch.kit, surface, "Pintura", false));
            LoadRun.Finish(ShowPieces(model.transform, sketch.glow, glowMaterial != null ? glowMaterial : surface, "Giroflex", false));
            foreach (Transform part in model.GetComponentsInChildren<Transform>(true))
            {
                part.gameObject.layer = Layers.vehicle;
                part.localPosition = Vector3.zero;
                part.localRotation = Quaternion.identity;
            }
            patrolMeshes.AddRange(ownedMeshes.GetRange(owned, ownedMeshes.Count - owned));
            ownedMeshes.RemoveRange(owned, ownedMeshes.Count - owned);
            return model;
        }

        void ReleasePatrol()
        {
            for (int i = 0; i < patrolMeshes.Count; i++) DestroyAsset(patrolMeshes[i]);
            patrolMeshes.Clear();
        }
    }

    public static partial class PoiVehicles
    {
        public static void Patrol(PoiBuild b, Vector3 position, float yaw)
        {
            int spots = b.owner != null ? b.owner.vehicleSpots.Count : 0;
            Car(b, position, yaw, Swatch.ClothNavy, false);
            if (b.owner != null && b.owner.vehicleSpots.Count > spots) return;
            Quaternion r = Pose(b, position, yaw, 0.8f, 1.35f, out float baseY);
            using (b.Group("Viatura", PartRole.Decor)) LightBar(new ItemFrame(b, new Vector3(position.x, baseY, position.z), r), 1.49f, -0.2f);
        }

        static void LightBar(ItemFrame f, float roof, float z)
        {
            f.Block(V(0f, roof + 0.02f, z), V(1.08f, 0.05f, 0.25f), 0.012f, Swatch.ClothBlack);
            for (int side = -1; side <= 1; side += 2) f.Block(V(side * 0.44f, roof - 0.005f, z), V(0.07f, 0.06f, 0.16f), 0.008f, Swatch.MetalDark);
            f.Block(V(0f, roof + 0.09f, z), V(0.17f, 0.1f, 0.22f), 0.014f, Swatch.White);
            f.Glow(V(-0.31f, roof + 0.09f, z), V(0.43f, 0.095f, 0.19f), Swatch.Red);
            f.Glow(V(0.31f, roof + 0.09f, z), V(0.43f, 0.095f, 0.19f), Swatch.ClothBlue);
        }

        public static void PatrolDress(ItemFrame f)
        {
            LightBar(f, 1.795f, -0.24f);
            System.Span<Vector2> profile = stackalloc Vector2[] { new Vector2(0.934f, 0.45f), new Vector2(0.939f, 0.56f), new Vector2(0.939f, 0.66f), new Vector2(0.921f, 0.81f), new Vector2(0.904f, 0.935f) };
            System.Span<float> arch = stackalloc float[] { -0.82f, -0.86f, -0.92f, -1.17f, -1.29f };
            for (int side = -1; side <= 1; side += 2)
            {
                for (int door = 0; door < 2; door++)
                {
                    float front = door == 0 ? 0.775f : -0.435f;
                    for (int k = 0; k + 1 < profile.Length; k++)
                    {
                        Vector3 a = V(side * profile[k].x, profile[k].y, door == 0 ? -0.405f : arch[k]);
                        Vector3 c = V(side * profile[k].x, profile[k].y, front);
                        Vector3 d = V(side * profile[k + 1].x, profile[k + 1].y, front);
                        Vector3 e = V(side * profile[k + 1].x, profile[k + 1].y, door == 0 ? -0.405f : arch[k + 1]);
                        f.b.kit.QuadFacing(f.At(a), f.At(c), f.At(d), f.At(e), f.rotation * Vector3.right * side, Swatch.ClothWhite);
                    }
                }
                Quaternion lean = PoiShapes.Yaw(side * 90f) * PoiShapes.Pitch(-7f);
                PoiLetters.Write(f.Sub(V(side * 0.9255f, 0.79f, 0.19f), lean), Vector3.zero, 0.0245f, "POLÍCIA", Swatch.ClothNavy);
                ItemFrame badge = f.Sub(V(side * 0.9255f, 0.79f, -0.78f), lean);
                badge.Lathe(Vector3.zero, PoiShapes.toFront, 10, stackalloc Spin[] { new Spin(0.125f, 0f, Swatch.BrassDark), new Spin(0.125f, 0.004f, Swatch.Brass), new Spin(0.108f, 0.006f, Swatch.Gold), new Spin(0f, 0.0065f, Swatch.ClothNavy) });
                Star(badge, V(0f, 0f, 0.002f), Quaternion.identity, 0.082f);
            }
        }
    }
}
