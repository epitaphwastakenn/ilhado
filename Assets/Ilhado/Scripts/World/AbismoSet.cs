using System;
using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class AbismoSet : MonoBehaviour
    {
        [Serializable]
        public struct Spot
        {
            public string kind;
            public Vector3 position;
            public float yaw;
            public Vector3 size;
        }

        [Serializable]
        public struct Area
        {
            public string name;
            public Vector3 position;
            public float yaw;
            public Vector3 size;
            public bool open;
        }

        [Serializable]
        public struct Skin
        {
            public Renderer renderer;
            public byte layer;
            public string block;
            public Bounds room;
        }

        public const byte shellLayer = 0;
        public const byte detailLayer = 1;
        public const byte furnitureLayer = 2;
        public const byte flameLayer = 3;
        public const byte duskLayer = 4;
        public const byte nearLayer = 5;
        public const byte farLayer = 6;

        public static byte LayerOf(string tag) => tag.StartsWith("moveis") ? furnitureLayer : tag.StartsWith("detalhe") ? detailLayer : tag.StartsWith("chama") ? flameLayer : tag.StartsWith("noite") ? duskLayer : tag.StartsWith("perto") ? nearLayer : tag.StartsWith("longe") ? farLayer : shellLayer;

        public static bool Solid(byte layer) => layer == shellLayer || layer == nearLayer || layer == farLayer;

        public string id = string.Empty;
        public string title = string.Empty;
        public float reach;
        public Spot[] crates = new Spot[0];
        public Spot[] rooms = new Spot[0];
        public Spot[] loots = new Spot[0];
        public Spot[] tops = new Spot[0];
        public Spot[] posts = new Spot[0];
        public Spot[] leaves = new Spot[0];
        public Spot[] torches = new Spot[0];
        public Spot[] fires = new Spot[0];
        public Spot[] traders = new Spot[0];
        public Spot[] papers = new Spot[0];
        public Spot[] drafts = new Spot[0];
        public Spot[] banners = new Spot[0];
        public Spot[] pieces = new Spot[0];
        public Spot[] pits = new Spot[0];
        public Spot[] solids = new Spot[0];
        public Spot[] marks = new Spot[0];
        public Spot[] hums = new Spot[0];
        public Spot[] views = new Spot[0];
        public Spot[] vehicles = new Spot[0];
        public Spot[] pockets = new Spot[0];
        public Spot[] lifts = new Spot[0];
        public Spot[] movers = new Spot[0];
        public Spot[] smokes = new Spot[0];
        public Spot[] returns = new Spot[0];
        public Spot[] falls = new Spot[0];
        public Spot[] basins = new Spot[0];
        public Spot[] wheels = new Spot[0];
        public Area[] areas = new Area[0];
        public MeshFilter[] earth = new MeshFilter[0];
        public Skin[] skins = new Skin[0];
        public int triangles;
        public Spot[] seats = new Spot[0];
        public Spot[] shores = new Spot[0];
        public Spot[] gates = new Spot[0];
        public Spot[] beats = new Spot[0];
        public Spot[] strips = new Spot[0];
        public Spot[] pumps = new Spot[0];
        public string label = string.Empty;
        public TextAsset weave;
        public MeshFilter[] woven = new MeshFilter[0];

        static readonly byte[] noFloors = new byte[0];
        static readonly float[] noRelief = new float[0];
        PieceGround ground;
        bool settled;

        public byte[] floors { get => Ground() is null ? noFloors : ground.floors; set => Own().floors = value; }
        public int floorSide { get => Ground() is null ? 0 : ground.floorSide; set => Own().floorSide = value; }
        public float floorReach { get => Ground() is null ? 0f : ground.floorReach; set => Own().floorReach = value; }
        public float[] relief { get => Ground() is null ? noRelief : ground.relief; set => Own().relief = value; }
        public int reliefSide { get => Ground() is null ? 0 : ground.reliefSide; set => Own().reliefSide = value; }
        public float reliefStep { get => Ground() is null ? 0f : ground.reliefStep; set => Own().reliefStep = value; }
        public Vector2 reliefCorner { get => Ground() is null ? Vector2.zero : ground.reliefCorner; set => Own().reliefCorner = value; }

        public PieceGround Ground()
        {
            if (settled) return ground;
            ground = TryGetComponent(out PieceGround found) ? found : null;
            settled = true;
            return ground;
        }

        PieceGround Own() => Ground() is null ? ground = gameObject.AddComponent<PieceGround>() : ground;

        public const string beam = "giro";
        public const string lens = "lente";
        public const string screen = "tela";

        public static Spot[] Both(Spot[] first, Spot[] second)
        {
            var all = new Spot[first.Length + second.Length];
            first.CopyTo(all, 0);
            second.CopyTo(all, first.Length);
            return all;
        }

        public bool follows => seats.Length > 0 && seats[0].kind == "acompanha";

        public bool sloped => follows && seats[0].size.z > 0.1f && seats[0].size.x > 1f;

        public Vector2 slope => sloped ? new Vector2(Mathf.Sin(seats[0].yaw * Mathf.Deg2Rad), Mathf.Cos(seats[0].yaw * Mathf.Deg2Rad)) * (seats[0].size.z / (2f * seats[0].size.x)) : Vector2.zero;

        public float StageAt(float x, float z)
        {
            if (!sloped) return ReliefAt(x, z);
            float past = Mathf.Max(0f, new Vector2(x, z).magnitude - seats[0].size.x);
            return ReliefAt(x, z) + Vector2.Dot(slope, new Vector2(x, z)) * Mathf.Clamp01(1f - past / 14f);
        }

        public bool shaped => pits.Length > 0 || reliefSide > 1;

        public bool FloorAt(float x, float z)
        {
            int i = Mathf.FloorToInt((x + floorReach) / PieceFloors.cell);
            int j = Mathf.FloorToInt((z + floorReach) / PieceFloors.cell);
            if (i < 0 || j < 0 || i >= floorSide || j >= floorSide || floors.Length == 0) return false;
            int index = j * floorSide + i;
            return (floors[index >> 3] & 1 << (index & 7)) != 0;
        }

        static float MoldAt(float[] relief, int reliefSide, float reliefStep, Vector2 reliefCorner, float x, float z)
        {
            if (reliefSide < 2) return 0f;
            float u = (x - reliefCorner.x) / reliefStep;
            float v = (z - reliefCorner.y) / reliefStep;
            if (u < 0f || v < 0f || u >= reliefSide - 1 || v >= reliefSide - 1) return 0f;
            int i = (int)u;
            int j = (int)v;
            int index = j * reliefSide + i;
            return Mathf.Lerp(Mathf.Lerp(relief[index], relief[index + 1], u - i), Mathf.Lerp(relief[index + reliefSide], relief[index + reliefSide + 1], u - i), v - j);
        }

        public System.Func<float, float, float> Mold()
        {
            Spot[] dents = pits;
            float[] raised = relief;
            int side = reliefSide;
            float stride = reliefStep;
            Vector2 corner = reliefCorner;
            return (x, z) => Dent(dents, MoldAt(raised, side, stride, corner, x, z), x, z);
        }

        public float ReliefAt(float x, float z)
        {
            return Dent(pits, MoldAt(relief, reliefSide, reliefStep, reliefCorner, x, z), x, z);
        }

        static float Dent(Spot[] pits, float depth, float x, float z)
        {
            for (int i = 0; i < pits.Length; i++)
            {
                Spot pit = pits[i];
                float share = DeadzoneGround.Pit(new DeadzoneSet.Spot { position = pit.position, yaw = pit.yaw, size = pit.size }, x, z);
                if (Mathf.Abs(share) > Mathf.Abs(depth)) depth = share;
            }
            return depth;
        }
    }
}
