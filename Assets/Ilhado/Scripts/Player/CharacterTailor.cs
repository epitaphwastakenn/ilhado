using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public sealed partial class CharacterAssembly
    {
        NativeArray<byte> influenceCounts;
        NativeArray<BoneWeight1> influences;
        int influenceCount;

        public void Seal(bool leveled)
        {
            if (!influenceCounts.IsCreated || influenceCounts.Length < vertexCount)
            {
                Release();
                influenceCounts = new NativeArray<byte>(positions.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                influences = new NativeArray<BoneWeight1>(positions.Length * 4, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
            }
            influenceCount = 0;
            for (int i = 0; i < vertexCount; i++)
            {
                int start = influenceCount;
                for (int k = i * 4; k < i * 4 + 4; k++)
                {
                    float weight = weights[k];
                    if (weight <= 0f) continue;
                    int at = influenceCount++;
                    while (at > start && influences[at - 1].weight < weight)
                    {
                        influences[at] = influences[at - 1];
                        at--;
                    }
                    influences[at] = new BoneWeight1 { boneIndex = bones[k], weight = weight };
                }
                if (influenceCount == start) influences[influenceCount++] = new BoneWeight1 { boneIndex = 0, weight = 1f };
                influenceCounts[i] = (byte)(influenceCount - start);
            }
            if (leveled) Level();
            else ranges.Clear();
        }

        public Mesh ToMesh(string name, Bounds bounds, Matrix4x4[] bindposes)
        {
            var mesh = new Mesh { name = name, indexFormat = vertexCount > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(positions, 0, vertexCount);
            mesh.SetNormals(normals, 0, vertexCount);
            mesh.SetUVs(0, uvs, 0, vertexCount);
            if (bindposes != null)
            {
                mesh.SetBoneWeights(influenceCounts.GetSubArray(0, vertexCount), influences.GetSubArray(0, influenceCount));
                mesh.bindposes = bindposes;
            }
            bool leveled = bindposes != null && ranges.Count > 1;
            if (leveled)
            {
                mesh.SetTriangles(layered, 0, layeredCount, 0, false);
                mesh.lodCount = ranges.Count;
                mesh.SetLods(ranges, 0);
            }
            else mesh.SetTriangles(indices, 0, indexCount, 0, false);
            mesh.bounds = bounds;
            mesh.UploadMeshData(true);
            return mesh;
        }

        public void Release()
        {
            if (influenceCounts.IsCreated) influenceCounts.Dispose();
            if (influences.IsCreated) influences.Dispose();
        }
    }

    [NoAutoStaticsCleanup]
    [DefaultExecutionOrder(400)]
    [DisallowMultipleComponent]
    public sealed class CharacterTailor : MonoBehaviour
    {
        public const int crowdWidth = 512;
        public const int playerWidth = 1024;
        public const int portraitWidth = 2048;
        public const int mipCount = 4;
        const float frameBudget = 0.0025f;

        public sealed class Order
        {
            public CharacterProfile profile;
            public CharacterWear wear;
            public List<CharacterPiece> extras;
            public bool wantsMesh;
            public bool wantsPaint;
            public bool wantsView;
            public bool urgent;
            public bool leveled;
            public int width;
            public Func<Order, bool> deliver;
            public Texture2D paint;
            public Texture2D viewPaint;
            public CharacterAssembly body;
            public CharacterAssembly viewRight;
            public CharacterAssembly viewLeft;
            public readonly CharacterAssembly[] palms = new CharacterAssembly[4];
            public Color32[] pixels;
            public Color32[] viewPixels;
            public volatile bool cancelled;
            public string error;
            public float workTime;

            public int height => width * 3 / 4;
        }

        static readonly object gate = new object();
        static readonly List<Order> waiting = new List<Order>();
        static readonly Queue<Order> done = new Queue<Order>();
        static readonly Stack<CharacterAssembly> assemblies = new Stack<CharacterAssembly>();
        static readonly Dictionary<int, Stack<Color32[]>> sheets = new Dictionary<int, Stack<Color32[]>>();
        static readonly List<CharacterModel> changed = new List<CharacterModel>();
        static CharacterTailor instance;
        static Order delivering;
        static int workers;
        static int session;

        public static int finishedCount { get; private set; }
        public static float slowestWork { get; private set; }
        public static float slowestUpload { get; private set; }

        public static int waitingCount
        {
            get
            {
                lock (gate) return waiting.Count + done.Count + workers;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            lock (gate)
            {
                session++;
                workers = 0;
                waiting.Clear();
                done.Clear();
                while (assemblies.Count > 0) assemblies.Pop().Release();
                sheets.Clear();
            }
            changed.Clear();
            instance = null;
            delivering = null;
            ResetTimers();
        }

        public static void ResetTimers()
        {
            finishedCount = 0;
            slowestWork = 0f;
            slowestUpload = 0f;
        }

        public static int PixelCount(int width)
        {
            int total = 0;
            int height = width * 3 / 4;
            for (int i = 0; i < mipCount; i++) total += (width >> i) * (height >> i);
            return total;
        }

        static void Wake()
        {
            if (instance != null) return;
            var go = new GameObject("CharacterTailor") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            instance = go.AddComponent<CharacterTailor>();
        }

        public static void Remember(CharacterModel model)
        {
            Wake();
            changed.Add(model);
        }

        public static void Send(Order order)
        {
            Wake();
            bool start = false;
            int ticket;
            lock (gate)
            {
                if (order.urgent) waiting.Insert(0, order);
                else waiting.Add(order);
                ticket = session;
                if (workers < Mathf.Clamp(SystemInfo.processorCount / 4, 1, 3))
                {
                    workers++;
                    start = true;
                }
            }
            if (start) Task.Run(() => Work(ticket));
        }

        static void Work(int ticket)
        {
            var watch = new System.Diagnostics.Stopwatch();
            while (true)
            {
                Order order;
                lock (gate)
                {
                    if (ticket != session) return;
                    if (waiting.Count == 0)
                    {
                        workers--;
                        return;
                    }
                    order = waiting[0];
                    waiting.RemoveAt(0);
                }
                if (!order.cancelled)
                {
                    watch.Restart();
                    try
                    {
                        Make(order);
                    }
                    catch (Exception failure)
                    {
                        order.error = failure.ToString();
                    }
                    order.workTime = (float)watch.Elapsed.TotalSeconds;
                }
                lock (gate)
                {
                    if (ticket == session) done.Enqueue(order);
                }
            }
        }

        public static void Make(Order order)
        {
            if (order.wantsMesh)
            {
                order.body = RentAssembly();
                order.body.Build(order.profile, order.wear, order.extras);
                order.body.Seal(order.leveled);
            }
            if (order.wantsPaint)
            {
                order.pixels = RentSheet(order.width);
                CharacterPaint.Paint(order.pixels, order.width, order.height, order.profile, order.wear);
                Shrink(order.pixels, order.width, order.height);
            }
            if (!order.wantsView) return;
            order.viewRight = RentAssembly();
            order.viewRight.BuildView(order.profile, order.wear, true);
            order.viewLeft = RentAssembly();
            order.viewLeft.BuildView(order.profile, order.wear, false);
            for (int i = 0; i < order.palms.Length && CharacterLibrary.Has(CharacterPartGroup.ViewArmRight, 1); i++)
            {
                order.palms[i] = RentAssembly();
                order.palms[i].BuildView(order.profile, order.wear, i < 2, 1 + i % 2);
            }
            order.viewPixels = RentSheet(playerWidth);
            CharacterPaint.PaintView(order.viewPixels, playerWidth, playerWidth * 3 / 4, order.profile, order.wear);
            Shrink(order.viewPixels, playerWidth, playerWidth * 3 / 4);
        }

        static void Shrink(Color32[] pixels, int width, int height)
        {
            int source = 0;
            for (int level = 1; level < mipCount; level++)
            {
                int target = source + width * height;
                int halfWidth = width >> 1;
                int halfHeight = height >> 1;
                for (int y = 0; y < halfHeight; y++)
                {
                    int row = source + y * 2 * width;
                    int to = target + y * halfWidth;
                    for (int x = 0; x < halfWidth; x++)
                    {
                        Color32 a = pixels[row + x * 2];
                        Color32 b = pixels[row + x * 2 + 1];
                        Color32 c = pixels[row + x * 2 + width];
                        Color32 d = pixels[row + x * 2 + width + 1];
                        pixels[to + x] = new Color32((byte)(a.r + b.r + c.r + d.r + 2 >> 2), (byte)(a.g + b.g + c.g + d.g + 2 >> 2), (byte)(a.b + b.b + c.b + d.b + 2 >> 2), 255);
                    }
                }
                source = target;
                width = halfWidth;
                height = halfHeight;
            }
        }

        public static Texture2D ToTexture(string name, Color32[] pixels, int width)
        {
            int height = width * 3 / 4;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, mipCount, false) { name = name, filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 };
            int from = 0;
            for (int i = 0; i < mipCount; i++)
            {
                texture.SetPixelData(pixels, i, from);
                from += (width >> i) * (height >> i);
            }
            texture.Apply(false, true);
            return texture;
        }

        static CharacterAssembly RentAssembly()
        {
            lock (gate)
            {
                if (assemblies.Count > 0) return assemblies.Pop();
            }
            return new CharacterAssembly();
        }

        static Color32[] RentSheet(int width)
        {
            lock (gate)
            {
                if (sheets.TryGetValue(width, out Stack<Color32[]> free) && free.Count > 0) return free.Pop();
            }
            return new Color32[PixelCount(width)];
        }

        public static void Recycle(Order order)
        {
            if (order.paint != null) Destroy(order.paint);
            if (order.viewPaint != null) Destroy(order.viewPaint);
            order.paint = null;
            order.viewPaint = null;
            lock (gate)
            {
                Return(ref order.body);
                Return(ref order.viewRight);
                Return(ref order.viewLeft);
                for (int i = 0; i < order.palms.Length; i++) Return(ref order.palms[i]);
                Return(ref order.pixels, order.width);
                Return(ref order.viewPixels, playerWidth);
            }
        }

        static void Return(ref CharacterAssembly assembly)
        {
            if (assembly == null) return;
            if (assemblies.Count < 8) assemblies.Push(assembly);
            else assembly.Release();
            assembly = null;
        }

        static void Return(ref Color32[] pixels, int width)
        {
            if (pixels == null) return;
            if (!sheets.TryGetValue(width, out Stack<Color32[]> free)) sheets[width] = free = new Stack<Color32[]>();
            if (free.Count < 3) free.Push(pixels);
            pixels = null;
        }

        void LateUpdate()
        {
            for (int i = 0; i < changed.Count; i++)
            {
                if (changed[i] != null) changed[i].OrderLook();
            }
            changed.Clear();
            Deliver();
        }

        static void Deliver()
        {
            float started = Time.realtimeSinceStartup;
            while (true)
            {
                if (delivering == null)
                {
                    lock (gate)
                    {
                        if (done.Count == 0) return;
                        delivering = done.Dequeue();
                    }
                }
                Order order = delivering;
                float before = Time.realtimeSinceStartup;
                if (order.error != null) Debug.LogError("Visual do personagem: " + order.error);
                bool complete = order.error != null || order.cancelled || order.deliver == null || order.deliver(order);
                float now = Time.realtimeSinceStartup;
                slowestUpload = Mathf.Max(slowestUpload, now - before);
                if (complete)
                {
                    delivering = null;
                    Recycle(order);
                    finishedCount++;
                    slowestWork = Mathf.Max(slowestWork, order.workTime);
                }
                if (now - started > frameBudget) return;
            }
        }

        void OnDestroy()
        {
            if (instance != this) return;
            instance = null;
            lock (gate)
            {
                while (assemblies.Count > 0) assemblies.Pop().Release();
            }
        }
    }
}
