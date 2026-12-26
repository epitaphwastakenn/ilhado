using UnityEngine;

namespace Ilhado
{
    public class HollowPlate : MonoBehaviour, IDamageable
    {
        public ReiOco king;
        public byte piece;

        public bool isAlive => king != null && king.IsSpawned && king.PieceAlive(piece);

        public void ApplyDamage(DamageInfo info)
        {
            if (king != null) king.ServerPieceHit(piece, info);
        }
    }
}
