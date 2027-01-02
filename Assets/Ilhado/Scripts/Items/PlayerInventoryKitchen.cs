using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerInventory
    {
        const float serveRange = 3.6f;

        public static string ServeHint(PlayerAgent viewer)
        {
            ItemDefinition held = viewer != null && viewer.inventory != null ? viewer.inventory.heldItem : null;
            return Meals.Shares(held) ? "[" + (GameInput.usingPad ? "LT" : "Botão direito") + "] Servir " + ItemText.NameOf(held) + " para todo mundo" : null;
        }

        bool ServerCook(CraftingRecipe recipe, int recipeIndex, int times)
        {
            if (recipe.seconds <= 0f) return false;
            CookSpot spot = CookSpot.Nearest(recipe.station, player);
            if (spot == null) return false;
            string name = ItemText.NameOf(recipe.result);
            bool large = Meals.Shares(recipe.result);
            int room = Mathf.Min(times, large ? spot.slots : CookSpot.maxBatch);
            int started = 0;
            while (started < room && recipe.HasIngredients(model, Game.items, 1) && spot.FreeSlot() >= 0)
            {
                if (!ConsumeIngredients(recipe, Game.items, out _)) break;
                started++;
                if (large) spot.ServerStart(recipeIndex, 1);
            }
            if (!large && started > 0) spot.ServerStart(recipeIndex, started);
            structureDirty = true;
            if (started == 0) ServerFeedback(spot.FreeSlot() < 0 ? "Não cabe mais nada aqui. Tire o que está pronto primeiro." : "Faltam ingredientes para " + name + ".", 2, (byte)SfxId.UiError);
            else ServerFeedback(name + (started > 1 ? " x" + started * Mathf.Max(1, recipe.amount) : "") + ": pronto em " + Mathf.CeilToInt(CookSpot.SecondsOf(recipe, large ? 1 : started)) + " s.", 1, (byte)SfxId.UiConfirm);
            return true;
        }

        public void ServerServeCooked(ItemStack stack, bool spoiled)
        {
            ServerAddOrDrop(stack);
            structureDirty = true;
            string name = ItemText.NameOf(stack.definition);
            ServerFeedback(spoiled ? "Esqueceu no fogo. Agora é carvão com sentimento." : "Saiu quentinho: " + name + (stack.amount > 1 ? " x" + stack.amount : "") + ".", (byte)(spoiled ? 2 : 1), (byte)SfxId.UiConfirm);
        }

        bool ServerBite(ItemDefinition definition, ItemLocation at, ushort item)
        {
            if (!Meals.Shares(definition) || !model.TryGet(at, out ItemStack stack) || stack.item != item || Meals.Left(definition, stack) <= 1) return false;
            return model.TrySetData(at, (ushort)(stack.data + 1));
        }

        public void ServerTaste(ItemDefinition definition)
        {
            if (player == null || player.vitals == null || Game.items == null) return;
            player.vitals.ServerConsume(definition);
            UseDoneRpc(Game.items.IndexOf(definition));
        }

        public bool AskServe()
        {
            if (player == null || player.cameraRig == null) return false;
            Ray ray = player.cameraRig.AimRay();
            float reach = serveRange + Vector3.Distance(ray.origin, player.eyePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, reach, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.85f || Vector3.Distance(hit.point, player.eyePosition) > serveRange)
            {
                GameEvents.Notify("Olhe para uma mesa ou para o chão reto, aqui perto.", UiTheme.bad);
                return false;
            }
            ServeRpc(heldLocation, hit.point);
            return true;
        }

        [Rpc(SendTo.Server)]
        void ServeRpc(ItemLocation at, Vector3 point, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams) || player == null || Vector3.Distance(point, player.eyePosition) > serveRange + 1f) return;
            if (!model.TryGet(at, out ItemStack stack) || !Meals.Shares(stack.definition)) return;
            if (!Physics.Raycast(point + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 0.5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return;
            if (Physics.Linecast(player.eyePosition, hit.point + Vector3.up * 0.1f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return;
            if (!model.Take(at, 1, out ItemStack taken)) return;
            structureDirty = true;
            if (WorldItem.ServerServe(taken, hit.point, player.transform.eulerAngles.y) == null) ServerAddOrDrop(taken);
        }
    }
}
