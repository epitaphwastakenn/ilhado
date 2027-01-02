using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleBoat
    {
        public const float towedCatch = 20f;
        public const float idleCatch = 48f;
        const float netDepth = 2f;

        public Transform winch;
        public Transform netBody;
        public VehicleTrunk holdTrunk;

        public NetworkVariable<bool> netDown = new NetworkVariable<bool>(false);

        float haul;
        bool fullTold;
        float nextNet;

        public bool hasNet => spec != null && spec.kind == BoatBook.trawler;

        public string NetPrompt() => netDown.Value ? "[E] Puxar a rede" : "[E] Lançar a rede";

        [Rpc(SendTo.Server)]
        public void NetRpc(bool down, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !hasNet || !isRunnable || Time.time < nextNet || !IsAllowed(player) || !InReach(player, boardRange)) return;
            nextNet = Time.time + 0.8f;
            if (down && WaterDepthHere() < netDepth)
            {
                Tell(player, "Raso demais para a rede", UiTheme.bad);
                return;
            }
            haul = 0f;
            fullTold = false;
            netDown.Value = down;
            Tell(player, down ? "Rede na água. Devagar rende mais." : "Rede recolhida", UiTheme.accent);
        }

        void WorkNet(float step)
        {
            if (!netDown.Value) return;
            if (!isRunnable || isTipped)
            {
                netDown.Value = false;
                return;
            }
            if (isParked || WaterDepthHere() < netDepth || trunk == null) return;
            bool towing = speed > 0.7f && speed < 5f;
            haul += step / (towing ? towedCatch : idleCatch) * (speed >= 5f ? 0f : 1f);
            if (haul < 1f) return;
            haul = Random.Range(0f, 0.25f);
            ServerCatch();
        }

        public bool ServerCatch()
        {
            Vector3 spot = transform.position;
            int kind = FishBook.Roll(FishBook.PlaceAt(spot), FishBook.LandOf(Game.terrain.biome), WaterDepthHere(), Random.value);
            string id = FishBook.all[kind].id;
            if (id == TreasureSystem.itemId) id = FishBook.commonId;
            ushort item = Game.items.IndexOf(id);
            if (item == 0) return false;
            int left = holdTrunk != null ? holdTrunk.ServerAdd(new ItemStack(item, 1)) : 1;
            if (left > 0) left = trunk.ServerAdd(new ItemStack(item, 1));
            if (left <= 0)
            {
                TellCrew("A rede trouxe: " + Game.items.Get(item).displayName, UiTheme.good);
                return true;
            }
            if (fullTold) return false;
            fullTold = true;
            TellCrew("Porão cheio: a rede está devolvendo peixe ao mar", UiTheme.bad);
            return false;
        }

        void TellCrew(string text, Color color)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && (Aboard(player, out _) || player.seat != null && player.seat.isSeated && player.seat.vehicle == this)) Tell(player, text, color);
            }
        }
    }
}
