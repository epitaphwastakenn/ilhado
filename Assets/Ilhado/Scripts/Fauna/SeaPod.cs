using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class SeaPod
    {
        public readonly List<SeaAnimal> members = new List<SeaAnimal>();
        public Vector3 home;
        public bool rare;
        public bool guards;
        public bool leaving;
        public float born;
        public float fearUntil;
        public Vector3 fearFrom;
        public SeaAnimal prey;
        public PlayerAgent foe;
        public float foeUntil;

        public SeaAnimal leader
        {
            get
            {
                for (int i = 0; i < members.Count; i++) if (members[i] != null && members[i].self.isAlive) return members[i];
                return null;
            }
        }

        public bool isAfraid => Time.time < fearUntil;

        public int IndexOf(SeaAnimal animal) => Mathf.Max(0, members.IndexOf(animal));

        public Vector3 Seat(SeaAnimal animal)
        {
            SeaAnimal first = leader;
            if (first == null || first == animal) return animal.position;
            int index = IndexOf(animal);
            float gap = animal.kind.length * 0.9f + 0.6f;
            float side = (index & 1) == 0 ? 1f : -1f;
            int row = (index + 1) / 2;
            Vector3 flat = new Vector3(first.bearing.x, 0f, first.bearing.z).normalized;
            return first.position - flat * (row * gap * 0.9f) + new Vector3(flat.z, 0f, -flat.x) * (side * row * gap) + Vector3.up * (Mathf.Sin(Time.time * 0.4f + index) * 0.4f);
        }

        public void Alarm(SeaAnimal hurt, DamageInfo info)
        {
            fearUntil = Time.time + 14f;
            fearFrom = info.fromPlayer && Game.FindPlayer(info.attackerClientId) is PlayerAgent attacker ? attacker.transform.position : hurt.position;
            if (!info.fromPlayer) return;
            foe = Game.FindPlayer(info.attackerClientId);
            foeUntil = Time.time + 30f;
        }
    }
}
