using System.Collections.Generic;
using System.Globalization;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FarmTrough : FarmPart, IInteractable, IAnimalTrough
    {
        const float rainInterval = 4f;
        const float rainGain = 0.5f;
        const float bucketFill = 10f;
        const int handful = 5;

        static readonly List<FarmTrough> troughs = new List<FarmTrough>();
        static HashSet<string> fodder;

        public bool holdsWater;
        public float capacity = 30f;
        public Transform filling;
        public float emptyHeight;
        public float fullHeight = 0.2f;
        public Vector3[] places = new Vector3[0];

        public NetworkVariable<float> amount = new NetworkVariable<float>();
        public NetworkVariable<FixedString128Bytes> foods = new NetworkVariable<FixedString128Bytes>();

        readonly List<KeyValuePair<string, int>> stock = new List<KeyValuePair<string, int>>();
        float nextRain;

        public static IReadOnlyList<FarmTrough> all => troughs;
        public string foodId => stock.Count > 0 ? stock[0].Key : null;
        public Vector3 mouth => piece != null ? piece.center : transform.position;
        public bool isNest => false;
        public bool isWater => holdsWater;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            troughs.Clear();
            fodder = null;
        }

        public override void OnNetworkSpawn()
        {
            troughs.Add(this);
            AnimalTroughs.Add(this);
            amount.OnValueChanged += OnAmount;
            foods.OnValueChanged += OnFoods;
            Read(foods.Value.ToString());
            ShowFilling();
        }

        public override void OnNetworkDespawn()
        {
            troughs.Remove(this);
            AnimalTroughs.Remove(this);
            amount.OnValueChanged -= OnAmount;
            foods.OnValueChanged -= OnFoods;
        }

        void OnAmount(float previous, float next) => ShowFilling();

        void OnFoods(FixedString128Bytes previous, FixedString128Bytes next) => Read(next.ToString());

        void Read(string text)
        {
            stock.Clear();
            if (string.IsNullOrEmpty(text)) return;
            foreach (string entry in text.Split(','))
            {
                int mark = entry.IndexOf('*');
                if (mark > 0 && int.TryParse(entry.Substring(mark + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) && count > 0) stock.Add(new KeyValuePair<string, int>(entry.Substring(0, mark), count));
            }
        }

        void Write()
        {
            var text = new System.Text.StringBuilder();
            float total = 0f;
            foreach (KeyValuePair<string, int> entry in stock)
            {
                if (text.Length > 0) text.Append(',');
                text.Append(entry.Key).Append('*').Append(entry.Value.ToString(CultureInfo.InvariantCulture));
                total += entry.Value;
            }
            foods.Value = BuildingSystem.ToFixed128(text.ToString());
            amount.Value = total;
        }

        void ShowFilling()
        {
            if (filling == null) return;
            bool any = amount.Value > 0.2f;
            if (filling.gameObject.activeSelf != any) filling.gameObject.SetActive(any);
            Vector3 place = filling.localPosition;
            filling.localPosition = new Vector3(place.x, Mathf.Lerp(emptyHeight, fullHeight, Mathf.Clamp01(amount.Value / capacity)), place.z);
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (!IsServer || !isWater)
            {
                enabled = false;
                return;
            }
            if (Time.time < nextRain) return;
            nextRain = Time.time + rainInterval;
            if (Weather.isRaining && amount.Value < capacity && !Physics.Raycast(transform.position + Vector3.up * 1.2f, Vector3.up, 12f, Layers.structureMask, QueryTriggerInteraction.Ignore)) amount.Value = Mathf.Min(capacity, amount.Value + rainGain);
        }

        public static FarmTrough Nearest(Vector3 position, float radius, bool water)
        {
            FarmTrough best = null;
            float closest = radius * radius;
            foreach (FarmTrough trough in troughs)
            {
                float away = (trough.transform.position - position).sqrMagnitude;
                if (trough.isWater != water || trough.amount.Value < 1f || away > closest) continue;
                closest = away;
                best = trough;
            }
            return best;
        }

        public Vector3 EatPoint(Vector3 from)
        {
            Vector3 best = transform.position;
            float closest = float.MaxValue;
            for (int i = 0; i < places.Length; i++)
            {
                Vector3 point = transform.TransformPoint(places[i]);
                float away = (point - from).sqrMagnitude;
                if (away >= closest) continue;
                closest = away;
                best = point;
            }
            return best;
        }

        static bool Likes(AnimalKind kind, string id) => System.Array.IndexOf(kind.food, id) >= 0;

        public bool Offers(AnimalKind kind)
        {
            if (!isUsable || amount.Value < 1f) return false;
            return isWater || kind != null && stock.Exists(entry => Likes(kind, entry.Key));
        }

        public bool ServerTake(AnimalKind kind)
        {
            if (!IsServer || !Offers(kind)) return false;
            if (isWater)
            {
                amount.Value = Mathf.Max(0f, amount.Value - 1f);
                return true;
            }
            Add(stock.Find(entry => Likes(kind, entry.Key)).Key, -1);
            return true;
        }

        void Add(string id, int count)
        {
            int index = stock.FindIndex(entry => entry.Key == id);
            int total = (index >= 0 ? stock[index].Value : 0) + count;
            if (index >= 0) stock.RemoveAt(index);
            if (total > 0) stock.Insert(index >= 0 ? index : stock.Count, new KeyValuePair<string, int>(id, total));
            Write();
        }

        public bool ServerLay(string itemId, int count) => false;

        public static bool IsFodder(ItemDefinition item)
        {
            if (item == null) return false;
            if (fodder == null)
            {
                fodder = new HashSet<string>();
                foreach (AnimalKind kind in AnimalBook.all) fodder.UnionWith(kind.food);
            }
            return fodder.Contains(item.id);
        }

        bool HasRoomFor(string id) => amount.Value < capacity - 0.5f && (stock.Count < 5 || stock.Exists(entry => entry.Key == id));

        bool Pours(ItemDefinition held) => isWater ? held != null && held.id == CropBook.bucket && amount.Value < capacity - 0.5f : IsFodder(held) && HasRoomFor(held.id);

        public string GetPrompt(PlayerAgent viewer)
        {
            if (viewer == null || !isUsable) return null;
            string level = Mathf.RoundToInt(amount.Value) + " de " + Mathf.RoundToInt(capacity);
            ItemDefinition held = Held(viewer);
            if (isWater) return Pours(held) ? "[E] Despejar o balde (" + level + ")" : "Água: " + level + (amount.Value < capacity * 0.5f ? ". Encha com o balde ou espere a chuva" : "");
            if (Pours(held)) return "[E] Pôr " + held.displayName.ToLowerInvariant() + " (" + level + ")";
            return amount.Value < 1f ? "Cocho vazio: traga trigo, feno, milho ou legumes" : "Cocho: " + level + " porções";
        }

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && isUsable && Pours(Held(viewer));

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) PourRpc();
        }

        [Rpc(SendTo.Server)]
        void PourRpc(RpcParams rpcParams = default)
        {
            if (!Accepts(rpcParams, false, out PlayerAgent player) || !Pours(Held(player))) return;
            ItemStack held = player.inventory.heldStack;
            if (isWater)
            {
                if (!FarmBucket.ServerEmpty(player)) return;
                amount.Value = Mathf.Min(capacity, amount.Value + bucketFill);
                PouredRpc();
                return;
            }
            string id = held.definition.id;
            int count = Mathf.Min(handful, Mathf.Min(held.amount, Mathf.FloorToInt(capacity - amount.Value)));
            if (count <= 0 || !player.inventory.ServerConsume(held.item, count)) return;
            Add(id, count);
            PouredRpc();
        }

        [Rpc(SendTo.ClientsAndHost)]
        void PouredRpc()
        {
            Sfx.PlayAt(isWater ? SfxId.BucketFill : SfxId.TroughPour, transform.position, 0.7f, 1f, 18f);
            if (piece != null) piece.Nudge(0.1f);
        }

        public override void ServerCapture(StructureSave save)
        {
            save.farmAmount = amount.Value;
            save.farmText = foods.Value.ToString();
        }

        public override void ServerPrepare(StructureSave state, bool fresh)
        {
            if (fresh) return;
            amount.Value = Mathf.Clamp(state.farmAmount, 0f, capacity);
            foods.Value = BuildingSystem.ToFixed128(state.farmText);
        }

        public override void ServerReturn(PlayerAgent player)
        {
            if (player == null || Game.items == null) return;
            foreach (KeyValuePair<string, int> entry in stock)
            {
                ushort item = Game.items.IndexOf(entry.Key);
                if (item != 0) player.inventory.ServerAddOrDrop(new ItemStack(item, entry.Value));
            }
        }
    }
}
