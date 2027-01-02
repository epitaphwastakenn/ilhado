using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class MafiaRules
    {
        public const string setId = "mafia";
        public const string drumId = "metralhadora_tambor";
        public const string sawedId = "escopeta_serrada";
        public const string revolverId = "revolver_cromado";
        public const string knuckleId = "soqueira";
        public const string packageId = "pacote_lacrado";
        public const string vaultKeyId = "chave_cofre";
        public const string hatId = "chapeu_mafia";
        public const string shirtId = "camisa_mafia";
        public const string coatId = "sobretudo_mafia";
        public const string pantsId = "calca_mafia";
        public const string henchmanId = "capanga";
        public const string sawedManId = "capanga_serrada";
        public const string heavyId = "capanga_pesado";
        public const string sniperId = "capanga_atirador";
        public const string bossId = "dom_bellacorte";
        public const string bossHook = "dom";
        public const string vaultHook = "cofre";
        public const string packageHook = "pacote";
        public const string deliveryHook = "entrega";
        public const string forbiddenHook = "sala_proibida";
        public const float sellBonus = 0.15f;
        public const float blownSeconds = 300f;

        static readonly Dictionary<ulong, float> blownUntil = new Dictionary<ulong, float>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => blownUntil.Clear();

        public static bool IsFamily(string enemyId) => enemyId != null && (enemyId.StartsWith(henchmanId) || enemyId == bossId);

        public static int Pieces(PlayerAgent player)
        {
            InventoryModel model = player != null && player.inventory != null ? player.inventory.model : null;
            if (model == null) return 0;
            int worn = 0;
            if (Wears(model, EquipSlot.Hat, hatId)) worn++;
            if (Wears(model, EquipSlot.Shirt, shirtId)) worn++;
            if (Wears(model, EquipSlot.Vest, coatId)) worn++;
            if (Wears(model, EquipSlot.Pants, pantsId)) worn++;
            return worn;
        }

        static bool Wears(InventoryModel model, EquipSlot slot, string id)
        {
            ItemStack stack = model.Equipped(slot);
            return !stack.isEmpty && stack.definition != null && stack.definition.id == id;
        }

        public static bool FullSuit(PlayerAgent player) => Pieces(player) >= 4;

        public static bool Disguised(PlayerAgent player) => FullSuit(player) && (!blownUntil.TryGetValue(player.OwnerClientId, out float until) || Time.time >= until);

        public static void ServerBlow(PlayerAgent player)
        {
            if (player == null || !Game.isServer || !FullSuit(player)) return;
            bool hidden = Disguised(player);
            blownUntil[player.OwnerClientId] = Time.time + blownSeconds;
            if (hidden && Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, "Seu disfarce caiu. A Família sabe quem você é.", UiTheme.bad);
        }
    }
}
