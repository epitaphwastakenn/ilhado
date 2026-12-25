using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        const string previewMark = "previa_";
        const int leafRibs = 40;
        const int slabRibs = 7;
        const float slabRibStep = 0.42f;
        const float slabRibReach = 1.44f;
        const float slabRibWidth = 0.012f;
        const float lipPlace = 1.503f;
        const float lipMiddle = -0.115f;
        const float rampLipMiddle = -0.046f;
        const float lipHeight = 0.07f;
        const float rampLipHeight = 0.088f;
        const float tongue = 0.052f;
        const float coreDepth = 0.04f;
        const float coreLift = 0.012f;
        const float coreInset = 0.05f;
        const float postCore = 0.14f;
        const float stopDepth = 0.06f;
        const float sillTop = 0.0225f;
        const float stripPlace = 1.418f;
        const float stripWidth = 0.084f;
        const float stripHeight = 0.05f;
        const float stripMiddle = -0.045f;

        static readonly string[] sealedShapes = { "porta", "fundacao", "piso", "parede", "batente", "janela", "meiaparede", "mureta", "pilar", "pilarmeio", "pilarbaixo", "rampa" };
        static readonly Dictionary<string, Mesh> previews = new Dictionary<string, Mesh>();

        static string SealedShape(string name, out bool slanted)
        {
            int end = name.LastIndexOf('_');
            string shape = end < 0 ? name : name.Substring(0, end);
            slanted = shape.EndsWith("diagonal");
            if (slanted) shape = shape.Substring(0, shape.Length - "diagonal".Length);
            return System.Array.IndexOf(sealedShapes, shape) >= 0 ? shape : null;
        }

        static Mesh PreviewOf(Mesh mesh)
        {
            if (SealedShape(mesh.name, out _) == null) return mesh;
            if (previews.TryGetValue(mesh.name, out Mesh preview)) return preview;
            return previews[mesh.name] = BuildKit.SaveMesh(KitOf(mesh), meshFolder + "/" + previewMark + mesh.name + ".asset");
        }

        static MeshKit KitOf(Mesh mesh)
        {
            var kit = new MeshKit();
            kit.Weave(mesh.vertices, mesh.normals, mesh.uv, mesh.triangles, Vector3.zero);
            return kit;
        }

        static void SealMeshes(Context context)
        {
            foreach (KeyValuePair<string, Mesh> entry in new List<KeyValuePair<string, Mesh>>(context.meshes))
            {
                string shape = SealedShape(entry.Key, out bool slanted);
                if (shape == null) continue;
                BuildTier tier = entry.Key.EndsWith("madeira") ? BuildTier.Wood : entry.Key.EndsWith("pedra") ? BuildTier.Stone : BuildTier.Metal;
                MeshKit kit = KitOf(entry.Value);
                if (previews.ContainsKey(entry.Key)) BuildKit.SaveMesh(KitOf(entry.Value), meshFolder + "/" + previewMark + entry.Key + ".asset");
                float leaf = tier == BuildTier.Wood ? 0.024f : tier == BuildTier.Stone ? 0.024f : 0.013f;
                Swatch core = shape == "porta" && tier == BuildTier.Metal ? Swatch.MetalPlate : CoreOf(tier);
                Fill(kit, shape, slanted, leaf, core, tier == BuildTier.Metal && shape != "rampa" ? Swatch.MetalPlate : TrimOf(tier));
                if (shape == "fundacao") SealEdges(kit, slanted, core);
                BuildKit.SaveMesh(kit, meshFolder + "/" + entry.Key + ".asset");
            }
        }

        static Mesh SealArmor(BlenderPart part, string name)
        {
            string shape = SealedShape(name, out bool slanted);
            if (shape == null) return part.ToMesh(name);
            bool second = name.EndsWith("2");
            var kit = new MeshKit();
            part.AddTo(kit, Vector3.zero);
            Swatch rim = second ? Swatch.MetalPlateDark : Swatch.RoofSlateDark;
            Fill(kit, shape, slanted, second ? 0.02f : 0.026f, shape == "porta" ? rim : Swatch.MetalDark, rim);
            if (shape == "batente") DoorStops(kit, Swatch.MetalDark);
            return kit.ToMesh(name);
        }

        static void Fill(MeshKit kit, string shape, bool slanted, float leaf, Swatch core, Swatch rim)
        {
            switch (shape)
            {
                case "porta":
                    LeafRibs(kit, leaf, core);
                    break;
                case "fundacao":
                    SlabCore(kit, slanted, -0.32f, 0.4f, core);
                    break;
                case "piso":
                    SlabRibs(kit, -0.122f, 0.1f, slanted, core);
                    SlabCore(kit, slanted, -0.15f, coreDepth, core);
                    SealEdges(kit, slanted, core);
                    EdgeLips(kit, slanted, lipMiddle, lipHeight, rim);
                    break;
                case "parede":
                    WallCore(kit, slanted, bodyTop, core);
                    break;
                case "batente":
                    WallCore(kit, slanted, bodyTop, core, new Rect(-BuildingSystem.doorWidth * 0.5f, bodyBottom, BuildingSystem.doorWidth, BuildingSystem.doorHeight - bodyBottom));
                    break;
                case "janela":
                    WallCore(kit, slanted, bodyTop, core, new Rect(-BuildingSystem.windowWidth * 0.5f, BuildingSystem.windowBottom, BuildingSystem.windowWidth, BuildingSystem.windowTop - BuildingSystem.windowBottom));
                    break;
                case "meiaparede":
                    WallCore(kit, slanted, tallTop, core);
                    break;
                case "mureta":
                    WallCore(kit, slanted, BuildingSystem.parapetTop - 0.09f, core);
                    break;
                case "pilar":
                    PostCore(kit, postTop, core);
                    break;
                case "pilarmeio":
                    PostCore(kit, BuildingSystem.halfRise + postBottom, core);
                    break;
                case "pilarbaixo":
                    PostCore(kit, BuildingSystem.parapetTop - 0.09f, core);
                    break;
                case "rampa":
                    SlopeBox(kit, new Vector3(0f, -0.16f, 0.12f), new Vector3(2.7f, coreDepth, 2.84f), core);
                    EdgeLips(kit, false, rampLipMiddle, rampLipHeight, rim);
                    break;
            }
        }

        static void WallCore(MeshKit kit, bool slanted, float top, Swatch swatch, Rect opening = default)
        {
            float reach = (slanted ? diagonalBody : bodyHalf) + tongue;
            float drop = slanted ? diagonalDrop : 0f;
            float roof = top + coreLift;
            const float floor = bodyBottom + coreLift * 0.5f;
            void Sheet(float left, float right, float bottom, float high)
            {
                if (high - bottom > 0.01f) kit.Box(new Vector3((left + right) * 0.5f, (bottom + high) * 0.5f - drop, 0f), new Vector3(right - left, high - bottom, coreDepth), swatch);
            }
            if (opening.width <= 0f)
            {
                Sheet(-reach, reach, floor, roof);
                return;
            }
            float side = opening.xMax + coreInset;
            Sheet(-reach, -side, floor, roof);
            Sheet(side, reach, floor, roof);
            Sheet(-side, side, opening.yMax + coreInset + drop, roof);
            Sheet(-side, side, floor, opening.yMin - coreInset + drop);
        }

        static void DoorStops(MeshKit kit, Swatch swatch)
        {
            float half = BuildingSystem.doorWidth * 0.5f;
            kit.Box(new Vector3(0f, sillTop - 0.012f, 0f), new Vector3(half * 2f - 0.03f, 0.024f, 0.3f), swatch);
            kit.Box(new Vector3(0f, BuildingSystem.doorHeight - 0.012f, 0f), new Vector3(half * 2f, 0.056f, stopDepth - 0.012f), swatch);
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * (half - 0.012f), BuildingSystem.doorHeight * 0.5f, 0f), new Vector3(0.056f, BuildingSystem.doorHeight - 0.012f, stopDepth), swatch);
        }

        static void PostCore(MeshKit kit, float top, Swatch swatch) => kit.Box(new Vector3(0f, (top + postBottom) * 0.5f, 0f), new Vector3(postCore * 2f, top - postBottom - 0.03f, postCore * 2f), swatch);

        static void SlabCore(MeshKit kit, bool triangle, float y, float height, Swatch swatch)
        {
            const float reach = 1.4f;
            if (!triangle)
            {
                kit.Box(new Vector3(0f, y, 0f), new Vector3(reach * 2f, height, reach * 2f), swatch);
                return;
            }
            const float far = reach - 0.18f;
            float low = y - height * 0.5f;
            Extrude(kit, new[] { new Vector3(-reach, low, -reach), new Vector3(far, low, -reach), new Vector3(-reach, low, far) }, Vector3.up * height, swatch);
        }

        static void SealEdges(MeshKit kit, bool triangle, Swatch swatch)
        {
            if (triangle) TriangleStrips(kit, swatch);
            else EdgeStrips(kit, swatch);
        }

        static void EdgeLips(MeshKit kit, bool triangle, float y, float height, Swatch swatch)
        {
            const float thick = 0.06f;
            const float place = lipPlace - thick * 0.5f;
            const float length = lipPlace * 2f - 0.12f;
            for (int side = triangle ? 2 : 0; side < 4; side++)
            {
                Quaternion rotation = Quaternion.Euler(0f, side * 90f, 0f);
                kit.Box(rotation * new Vector3(0f, y - side % 2 * 0.006f, place), rotation, new Vector3(length, height, thick), swatch);
            }
            if (!triangle) return;
            var turn = Quaternion.Euler(0f, 45f, 0f);
            kit.Box(turn * new Vector3(0f, y, 0.003f - thick * 0.5f), turn, new Vector3(BuildingSystem.diagonalHalf * 2f - 0.2f, height, thick), swatch);
        }

        static void EdgeStrips(MeshKit kit, Swatch swatch)
        {
            for (int side = 0; side < 4; side++)
            {
                Quaternion rotation = Quaternion.Euler(0f, side * 90f, 0f);
                kit.Box(rotation * new Vector3(0f, stripMiddle, stripPlace), rotation, new Vector3((side % 2 == 0 ? stripPlace + stripWidth * 0.5f : stripPlace - stripWidth * 0.5f) * 2f, stripHeight, stripWidth), swatch);
            }
        }

        static void TriangleStrips(MeshKit kit, Swatch swatch)
        {
            const float length = stripPlace * 2f - 0.2f;
            kit.Box(new Vector3(-0.1f, stripMiddle, -stripPlace), new Vector3(length, stripHeight, stripWidth), swatch);
            kit.Box(new Vector3(-stripPlace, stripMiddle, -0.1f), new Vector3(stripWidth, stripHeight, length), swatch);
            var turn = Quaternion.Euler(0f, 45f, 0f);
            kit.Box(turn * new Vector3(0f, stripMiddle - 0.005f, -0.085f), turn, new Vector3(BuildingSystem.diagonalHalf * 2f - 0.2f, stripHeight, stripWidth), swatch);
        }

        static void LeafRibs(MeshKit kit, float depth, Swatch swatch)
        {
            const float bottom = 0.04f;
            float top = BuildingSystem.doorHeight - 0.05f;
            for (int i = 0; i < leafRibs; i++)
            {
                float x = Mathf.Lerp(0.045f, BuildingSystem.doorWidth - 0.045f, i / (leafRibs - 1f));
                for (int side = -1; side <= 1; side += 2) kit.QuadFacing(new Vector3(x, bottom, -depth), new Vector3(x, top, -depth), new Vector3(x, top, depth), new Vector3(x, bottom, depth), Vector3.right * side, swatch);
            }
        }

        static void SlabRibs(MeshKit kit, float y, float height, bool triangle, Swatch swatch)
        {
            for (int i = 0; i < slabRibs; i++)
            {
                float place = (i - (slabRibs - 1) * 0.5f) * slabRibStep;
                float far = triangle ? Mathf.Min(slabRibReach, -place - 0.12f) : slabRibReach;
                float length = far + slabRibReach;
                if (length < 0.1f) continue;
                float middle = (far - slabRibReach) * 0.5f;
                kit.Box(new Vector3(place, y, middle), new Vector3(slabRibWidth, height, length), swatch);
                kit.Box(new Vector3(middle, y, place), new Vector3(length, height - 0.012f, slabRibWidth), swatch);
            }
        }
    }
}
