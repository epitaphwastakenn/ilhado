using UnityEngine;

namespace Ilhado
{
    public partial class AutoPilot
    {
        internal void Fight(PlayerAgent player) => DriveCombat(player, Time.deltaTime);

        internal void Settle(PlayerAgent player) => TeleportToBuildSite(player);

        internal void Raise(PlayerAgent player) => BuildBase(player);
    }
}
