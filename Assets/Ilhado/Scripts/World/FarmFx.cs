using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum FarmFx : byte
    {
        Till,
        Plant,
        Water,
        Fill,
        Cut,
        Harvest
    }

    public partial class FarmSystem
    {
        [Rpc(SendTo.ClientsAndHost)]
        void FxRpc(FarmFx kind, Vector3 spot, ulong actor)
        {
            ShowFx(kind, spot);
            if (actor == ulong.MaxValue || NetworkManager.LocalClientId == actor) return;
            PlayerAgent player = Game.FindPlayer(actor);
            if (player != null && player.model != null) player.model.PlayFarm(kind);
        }

        static void ShowFx(FarmFx kind, Vector3 spot)
        {
            FarmLibrary library = FarmLibrary.instance;
            GameObject spray = library == null ? null : kind == FarmFx.Till || kind == FarmFx.Plant ? library.dirt : kind == FarmFx.Water || kind == FarmFx.Fill ? library.water : library.leaves;
            if (spray != null && CombatLibrary.canRender) Vfx.Spawn(spray, spot + Vector3.up * (kind == FarmFx.Water || kind == FarmFx.Harvest || kind == FarmFx.Cut ? 0.35f : 0.05f), Quaternion.identity, kind == FarmFx.Plant ? 0.55f : 1f);
            switch (kind)
            {
                case FarmFx.Till:
                    Sfx.PlayAt(SfxId.HoeDig, spot, 0.9f, Random.Range(0.92f, 1.06f), 28f);
                    break;
                case FarmFx.Plant:
                    Sfx.PlayAt(SfxId.SeedPlant, spot, 0.8f, Random.Range(0.94f, 1.08f), 18f);
                    break;
                case FarmFx.Water:
                    Sfx.PlayAt(SfxId.WaterPlants, spot, 0.7f, Random.Range(0.95f, 1.06f), 20f);
                    break;
                case FarmFx.Fill:
                    Sfx.PlayAt(SfxId.BucketFill, spot, 0.8f, 1f, 24f);
                    break;
                default:
                    Sfx.PlayAt(SfxId.HarvestPull, spot, 0.85f, Random.Range(0.92f, 1.1f), 24f);
                    break;
            }
        }
    }
}
