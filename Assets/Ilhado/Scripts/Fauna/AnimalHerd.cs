using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class AnimalHerd
    {
        public readonly List<AnimalBehaviour> members = new List<AnimalBehaviour>(8);

        public Vector3 home { get; private set; }
        public Vector3 spot { get; private set; }
        public AnimalState activity { get; private set; } = AnimalState.Graze;
        public float until { get; private set; }
        public float lastScare { get; private set; } = -100f;
        public Vector3 heading { get; set; }
        public AnimalBehaviour leader => members.Count > 0 ? members[0] : null;
        public bool isScared => Time.time - lastScare < 8f;

        float drinkAt;

        public AnimalHerd(Vector3 center)
        {
            home = center;
            spot = center;
            until = Time.time + Random.Range(8f, 20f);
            drinkAt = Time.time + Random.Range(25f, 120f);
        }

        public float spread => 2f + Mathf.Sqrt(members.Count) * (members.Count > 0 ? members[0].kind.length : 1f) * 1.5f;

        public void Add(AnimalBehaviour member)
        {
            if (!members.Contains(member)) members.Add(member);
        }

        public void Leave(AnimalBehaviour member) => members.Remove(member);

        public void Settle(Vector3 center)
        {
            home = center;
            spot = center;
            until = 0f;
        }

        public void Hold(AnimalState next, Vector3 center, float seconds)
        {
            activity = next;
            spot = center;
            until = Time.time + seconds;
        }

        public void Startle(AnimalBehaviour first, Vector3 from, float seconds)
        {
            lastScare = Time.time;
            for (int i = members.Count - 1; i >= 0; i--)
            {
                if (i >= members.Count) continue;
                AnimalBehaviour other = members[i];
                if (other == null || other == first || !other.isAlive) continue;
                float gap = (other.transform.position - first.transform.position).magnitude;
                if (gap < 32f) other.ServerPanic(from, seconds, 0.1f + gap * 0.03f + Random.Range(0f, 0.25f));
            }
        }

        public void Plan(AnimalBehaviour mind)
        {
            if (Time.time < until) return;
            bool night = Game.world != null && Game.world.isNight && !Game.terrain.hasCeiling;
            float leash = mind.isTamed ? 5f : 38f;
            Vector3 position = mind.transform.position;
            if (!AnimalRoster.IsActive(mind.kind, night) || night && mind.kind.hours == AnimalHours.Any && Random.value < 0.55f)
            {
                Hold(AnimalState.Sleep, position, Random.Range(50f, 110f));
                return;
            }
            bool foul = Weather.isRaining || Weather.kind == WeatherKind.Blizzard || Weather.kind == WeatherKind.Sandstorm;
            if (foul && Weather.intensity01 > 0.2f && !mind.kind.swims && !mind.isTamed)
            {
                Hold(AnimalState.Rest, AnimalSystem.FindCover(position, 30f), Random.Range(30f, 60f));
                return;
            }
            if (Time.time > drinkAt)
            {
                drinkAt = Time.time + Random.Range(110f, 260f);
                if (!mind.isTamed && AnimalSystem.FindWater(position, 75f, out Vector3 bank))
                {
                    Hold(AnimalState.Drink, bank, Random.Range(28f, 45f));
                    return;
                }
            }
            if (Random.value < 0.25f)
            {
                Hold(AnimalState.Rest, position, Random.Range(20f, 45f));
                return;
            }
            Vector3 center = home;
            for (int i = 0; i < 6; i++)
            {
                Vector2 offset = Random.insideUnitCircle * leash;
                Vector3 next = home + new Vector3(offset.x, 0f, offset.y);
                if (!mind.isTamed && !AnimalSystem.HomeAt(next.x, next.z, mind.kind.home) && (mind.kind.second == AnimalHome.Farm || !AnimalSystem.HomeAt(next.x, next.z, mind.kind.second)) && i < 5) continue;
                if (!AnimalSystem.Stands(next, mind.swims)) continue;
                center = next;
                break;
            }
            Hold(AnimalState.Graze, center, Random.Range(25f, 60f));
        }
    }
}
