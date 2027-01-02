using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public struct CookSlot : INetworkSerializable, IEquatable<CookSlot>
    {
        public ushort recipe;
        public byte times;
        public double start;

        public bool isEmpty => recipe == 0;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref recipe);
            serializer.SerializeValue(ref times);
            serializer.SerializeValue(ref start);
        }

        public bool Equals(CookSlot other) => recipe == other.recipe && times == other.times && start == other.start;
    }

    public struct CookTable : INetworkSerializable, IEquatable<CookTable>
    {
        public CookSlot first;
        public CookSlot second;
        public CookSlot third;
        public CookSlot fourth;

        public CookSlot this[int index]
        {
            get => index == 0 ? first : index == 1 ? second : index == 2 ? third : fourth;
            set
            {
                if (index == 0) first = value;
                else if (index == 1) second = value;
                else if (index == 2) third = value;
                else fourth = value;
            }
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            first.NetworkSerialize(serializer);
            second.NetworkSerialize(serializer);
            third.NetworkSerialize(serializer);
            fourth.NetworkSerialize(serializer);
        }

        public bool Equals(CookTable other) => first.Equals(other.first) && second.Equals(other.second) && third.Equals(other.third) && fourth.Equals(other.fourth);
    }

    [Serializable]
    public class CookSave
    {
        public string recipe;
        public int times;
        public float elapsed;
    }

    public enum CookPhase : byte
    {
        Empty,
        Working,
        Ready,
        Burnt
    }

    [NoAutoStaticsCleanup]
    public class CookSpot : NetworkBehaviour
    {
        public const int maxSlots = 4;
        public const int maxBatch = 10;
        public const float burnDelay = 75f;
        public const float smokeDelay = 45f;

        static readonly List<CookSpot> active = new List<CookSpot>();
        static readonly int tintId = Shader.PropertyToID("_BaseColor");
        static readonly Color raw = new Color(1.32f, 1.34f, 1.42f);
        static readonly Color burnt = new Color(0.16f, 0.13f, 0.12f);

        public Vector3[] points = new Vector3[0];
        public float slotSize = 0.4f;
        public bool heats = true;
        public Material lit;
        public ParticleSystem[] steam = new ParticleSystem[0];
        public ParticleSystem[] smoke = new ParticleSystem[0];
        public Transform spinner;
        public Vector3 spinAxis = Vector3.forward;
        public float spinSpeed = 70f;
        public Transform plunger;
        public float plungerTravel = 0.16f;
        public SfxId workSound = SfxId.OvenLoop;
        public SfxId doneSound = SfxId.CookDing;

        public NetworkVariable<CookTable> table = new NetworkVariable<CookTable>();

        readonly Shown[] shown = new Shown[maxSlots];
        CraftingStation cachedStation;
        MaterialPropertyBlock block;
        SoundLoop voice;
        Vector3 plungerRest;
        float spinPower;
        float beat;
        bool headless;

        struct Shown
        {
            public MeshFilter filter;
            public MeshRenderer renderer;
            public ushort recipe;
            public CookPhase phase;
            public bool pot;
        }

        public int slots => Mathf.Min(maxSlots, points.Length);

        public CraftingStation station
        {
            get
            {
                if (cachedStation == null) cachedStation = GetComponent<CraftingStation>();
                return cachedStation;
            }
        }

        static double now => NetworkManager.Singleton != null ? NetworkManager.Singleton.ServerTime.Time : Time.timeAsDouble;

        void Awake()
        {
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            if (plunger != null) plungerRest = plunger.localPosition;
        }

        public override void OnNetworkSpawn()
        {
            if (!active.Contains(this)) active.Add(this);
            for (int i = 0; i < slots; i++) shown[i].phase = PhaseOf(i);
        }

        public override void OnNetworkDespawn() => active.Remove(this);

        static CraftingRecipe RecipeOf(CookSlot slot) => slot.isEmpty || Game.data == null || Game.data.crafting == null ? null : Game.data.crafting.Get(slot.recipe - 1);

        public static float SecondsOf(CraftingRecipe recipe, int times) => recipe.seconds * (1f + 0.15f * (Mathf.Max(1, times) - 1));

        public CookPhase PhaseOf(int index)
        {
            CookSlot slot = table.Value[index];
            CraftingRecipe recipe = RecipeOf(slot);
            if (recipe == null) return CookPhase.Empty;
            double over = now - slot.start - SecondsOf(recipe, slot.times);
            if (over < 0.0) return CookPhase.Working;
            return heats && recipe.burns && over >= burnDelay ? CookPhase.Burnt : CookPhase.Ready;
        }

        public ItemDefinition ResultOf(int index) => RecipeOf(table.Value[index])?.result;

        public static CookSpot Nearest(CraftingStationKind kind, PlayerAgent player)
        {
            CookSpot best = null;
            float closest = float.MaxValue;
            bool bestFree = false;
            for (int i = 0; i < active.Count; i++)
            {
                CookSpot spot = active[i];
                if (spot == null || !spot.IsSpawned || spot.station == null || spot.station.kind != kind || !spot.station.CanReach(player, CraftingStation.serverTolerance)) continue;
                bool free = spot.FreeSlot() >= 0;
                float away = (spot.transform.position - player.transform.position).sqrMagnitude;
                if (bestFree && !free || bestFree == free && away >= closest) continue;
                best = spot;
                bestFree = free;
                closest = away;
            }
            return best;
        }

        public int FreeSlot()
        {
            for (int i = 0; i < slots; i++)
            {
                if (table.Value[i].isEmpty) return i;
            }
            return -1;
        }

        public bool ServerStart(int recipeIndex, int times, double elapsed = 0.0)
        {
            int free = FreeSlot();
            if (!IsServer || free < 0) return false;
            CookTable next = table.Value;
            next[free] = new CookSlot { recipe = (ushort)(recipeIndex + 1), times = (byte)Mathf.Clamp(times, 1, maxBatch), start = now - elapsed };
            table.Value = next;
            return true;
        }

        public void ServerHurry(int index, float seconds)
        {
            CookTable next = table.Value;
            CookSlot slot = next[index];
            if (!IsServer || slot.isEmpty) return;
            slot.start -= seconds;
            next[index] = slot;
            table.Value = next;
        }

        public ItemStack ServerResult(int index)
        {
            CookSlot slot = table.Value[index];
            CraftingRecipe recipe = RecipeOf(slot);
            CookPhase phase = PhaseOf(index);
            if (recipe == null || phase == CookPhase.Working || phase == CookPhase.Empty || Game.items == null) return ItemStack.empty;
            if (phase == CookPhase.Burnt) return Game.items.Create(Meals.burntId, slot.times);
            return new ItemStack(Game.items.IndexOf(recipe.result), Mathf.Max(1, recipe.amount) * slot.times);
        }

        public void ServerEmpty(int index)
        {
            CookTable next = table.Value;
            next[index] = default;
            table.Value = next;
        }

        public void ServerDrop()
        {
            if (!IsServer) return;
            for (int i = 0; i < slots; i++)
            {
                ItemStack stack = ServerResult(i);
                if (!stack.isEmpty) WorldItem.ServerSpawn(stack, transform.position + new Vector3(0.3f * i - 0.4f, 0.4f, 0.5f));
                if (!table.Value[i].isEmpty) ServerEmpty(i);
            }
        }

        public void ServerCapture(StructureSave save)
        {
            for (int i = 0; i < slots; i++)
            {
                CookSlot slot = table.Value[i];
                CraftingRecipe recipe = RecipeOf(slot);
                if (recipe != null) save.cooking.Add(new CookSave { recipe = recipe.id, times = slot.times, elapsed = (float)(now - slot.start) });
            }
        }

        public void ServerRestore(StructureSave save)
        {
            if (save.cooking == null || Game.data == null || Game.data.crafting == null) return;
            foreach (CookSave entry in save.cooking)
            {
                int index = entry != null ? Game.data.crafting.IndexOf(entry.recipe) : -1;
                if (index >= 0) ServerStart(index, entry.times, entry.elapsed);
            }
        }

        public int DoneSlot()
        {
            for (int i = 0; i < slots; i++)
            {
                CookPhase phase = PhaseOf(i);
                if (phase == CookPhase.Ready || phase == CookPhase.Burnt) return i;
            }
            return -1;
        }

        public string Prompt(string usual)
        {
            int done = DoneSlot();
            if (done >= 0) return PhaseOf(done) == CookPhase.Burnt ? "[E] Tirar o que sobrou (queimou)" : "[E] Pegar " + ItemText.NameOf(ResultOf(done));
            string text = usual;
            for (int i = 0; i < slots; i++)
            {
                CookSlot slot = table.Value[i];
                CraftingRecipe recipe = RecipeOf(slot);
                if (recipe == null) continue;
                int left = Mathf.CeilToInt((float)(slot.start + SecondsOf(recipe, slot.times) - now));
                text += "  ·  " + ItemText.NameOf(recipe.result) + " " + Mathf.Max(1, left) + " s";
            }
            return text;
        }

        public void AskCollect() => CollectRpc();

        [Rpc(SendTo.Server)]
        void CollectRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || player.inventory == null || station == null || !station.CanReach(player, CraftingStation.serverTolerance)) return;
            int done = DoneSlot();
            if (done < 0) return;
            bool spoiled = PhaseOf(done) == CookPhase.Burnt;
            ItemStack stack = ServerResult(done);
            ServerEmpty(done);
            if (stack.isEmpty) return;
            player.inventory.ServerServeCooked(stack, spoiled);
        }

        void Update()
        {
            if (!IsSpawned) return;
            bool working = false;
            for (int i = 0; i < slots; i++)
            {
                CookPhase phase = PhaseOf(i);
                working |= phase == CookPhase.Working;
                if (phase != shown[i].phase) PhaseChanged(i, phase);
                if (!headless) Draw(i, phase);
            }
            if (headless) return;
            Move(working);
            Sound(working);
        }

        void PhaseChanged(int index, CookPhase phase)
        {
            CookPhase before = shown[index].phase;
            shown[index].phase = phase;
            if (headless) return;
            Vector3 at = transform.TransformPoint(points[index]);
            if (phase == CookPhase.Working) Sfx.PlayAt(StartSound(), at, 0.7f);
            if (phase == CookPhase.Ready && before == CookPhase.Working) Sfx.PlayAt(RecipeOf(table.Value[index]).result.category == ItemCategory.Drink && heats ? SfxId.KettleWhistle : doneSound, at, 0.85f);
            if (phase == CookPhase.Burnt && before != CookPhase.Empty) Sfx.PlayAt(SfxId.CookBurnt, at, 0.8f);
        }

        SfxId StartSound()
        {
            switch (station != null ? station.kind : CraftingStationKind.Campfire)
            {
                case CraftingStationKind.Oven: return SfxId.OvenDoor;
                case CraftingStationKind.PrepTable: return SfxId.KnifeChop;
                case CraftingStationKind.Mill: return SfxId.UiConfirm;
                case CraftingStationKind.Churn: return SfxId.MilkSquirt;
                default: return SfxId.CookSteam;
            }
        }

        SfxId LoopSound()
        {
            if (station == null || station.kind != CraftingStationKind.Campfire) return workSound;
            for (int i = 0; i < slots; i++)
            {
                if (shown[i].phase == CookPhase.Working && RecipeOf(table.Value[i])?.pan != null) return SfxId.BoilLoop;
            }
            return SfxId.FryLoop;
        }

        void Draw(int index, CookPhase phase)
        {
            CookSlot slot = table.Value[index];
            CraftingRecipe recipe = RecipeOf(slot);
            ParticleSystem vapor = index < steam.Length ? steam[index] : null;
            ParticleSystem soot = index < smoke.Length ? smoke[index] : null;
            float over = recipe != null ? (float)(now - slot.start) - SecondsOf(recipe, slot.times) : 0f;
            Emit(vapor, heats && (phase == CookPhase.Ready && over < smokeDelay || phase == CookPhase.Working && over > -SecondsOf(recipe, slot.times) * 0.6f));
            Emit(soot, heats && recipe != null && recipe.burns && over > smokeDelay && over < burnDelay + 30f);
            if (recipe == null)
            {
                if (shown[index].renderer != null && shown[index].renderer.enabled) shown[index].renderer.enabled = false;
                shown[index].recipe = 0;
                return;
            }
            if (shown[index].renderer == null) Create(index);
            bool pot = phase == CookPhase.Working && recipe.pan != null;
            if (shown[index].recipe != slot.recipe || shown[index].pot != pot)
            {
                shown[index].recipe = slot.recipe;
                shown[index].pot = pot;
                shown[index].filter.sharedMesh = pot ? recipe.pan : recipe.result.mesh;
            }
            MeshRenderer view = shown[index].renderer;
            view.enabled = shown[index].filter.sharedMesh != null;
            if (!view.enabled) return;
            float done = Mathf.Clamp01(1f + over / SecondsOf(recipe, slot.times));
            Bounds bounds = shown[index].filter.sharedMesh.bounds;
            float fit = Mathf.Min(1f, slotSize / Mathf.Max(0.05f, Mathf.Max(bounds.size.x, bounds.size.z)));
            float grow = pot ? 1f : Mathf.Lerp(heats ? 0.78f : 0.3f, 1f, Mathf.SmoothStep(0f, 1f, done));
            float shake = pot ? Mathf.Sin(Time.time * 21f + index) * 0.0016f * done : 0f;
            Transform body = view.transform;
            body.localScale = Vector3.one * (fit * grow);
            body.localPosition = points[index] + Vector3.up * (shake - bounds.min.y * fit * grow);
            Color tint = phase == CookPhase.Burnt ? burnt : over > smokeDelay && heats && recipe.burns ? Color.Lerp(Color.white, burnt, (over - smokeDelay) / (burnDelay - smokeDelay) * 0.7f) : heats && !pot ? Color.Lerp(raw, Color.white, done) : Color.white;
            block.SetColor(tintId, tint);
            view.SetPropertyBlock(block);
        }

        void Create(int index)
        {
            if (block == null) block = new MaterialPropertyBlock();
            var holder = new GameObject("Comida" + index);
            holder.transform.SetParent(transform, false);
            holder.transform.localRotation = Quaternion.Euler(0f, 25f * index, 0f);
            shown[index].filter = holder.AddComponent<MeshFilter>();
            shown[index].renderer = holder.AddComponent<MeshRenderer>();
            shown[index].renderer.sharedMaterial = lit;
        }

        static void Emit(ParticleSystem system, bool on)
        {
            if (system == null || system.isEmitting == on) return;
            if (on) system.Play(true);
            else system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void Move(bool working)
        {
            if (spinner == null && plunger == null) return;
            spinPower = Mathf.MoveTowards(spinPower, working ? 1f : 0f, Time.deltaTime * 0.8f);
            if (spinPower <= 0f) return;
            if (spinner != null) spinner.Rotate(spinAxis, spinSpeed * spinPower * Time.deltaTime, Space.Self);
            beat += Time.deltaTime * spinPower * 7f;
            if (plunger != null) plunger.localPosition = plungerRest + Vector3.up * (Mathf.Sin(beat) * 0.5f * plungerTravel * spinPower);
        }

        void Sound(bool working)
        {
            if (voice == null)
            {
                if (!working) return;
                voice = SoundLoop.Attach(transform, LoopSound(), 12f, 0.6f);
            }
            if (working && voice.sound != LoopSound())
            {
                Destroy(voice.gameObject);
                voice = null;
            }
            else if (working && !voice.isPlaying) voice.Play();
            else if (!working && voice.isPlaying) voice.Stop();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => active.Clear();
    }
}
