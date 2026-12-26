using UnityEngine;

namespace Ilhado
{
    public class MedusaMirror : MonoBehaviour, IDamageable
    {
        public MedusaSkin skin;
        public Collider[] hulls = new Collider[0];

        MedusaLume boss;
        int slot;
        bool solid = true;

        public bool isAlive => boss != null && boss.isAlive && solid;
        public int index => slot;

        public void Bind(MedusaLume owner, int place)
        {
            boss = owner;
            slot = place;
            SetSolid(false);
        }

        public void SetSolid(bool value)
        {
            if (solid == value) return;
            solid = value;
            for (int i = 0; i < hulls.Length; i++) hulls[i].enabled = value;
        }

        public void ApplyDamage(DamageInfo info)
        {
            if (boss != null) boss.ServerHurtMirror(slot, info);
        }
    }
}
