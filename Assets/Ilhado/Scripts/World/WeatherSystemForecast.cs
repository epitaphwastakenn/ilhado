using UnityEngine;

namespace Ilhado
{
    public partial class WeatherSystem
    {
        WeatherKind planned;

        static bool Mild() => Game.world.day.Value <= 1;

        static bool Sunny() => !Game.world.isNight && Game.world.timeUntilPhaseChange > 110f;

        WeatherKind Roll(bool sunny)
        {
            bool mild = Mild();
            return !mild && last != WeatherKind.Eruption && Random.value < VolcanoPlan.chance && canErupt && !Contested() ? WeatherKind.Eruption : WeatherPlan.Pick(Game.terrain.biome, last, mild, sunny, Random.value);
        }

        bool Holds(WeatherKind kind)
        {
            if (kind == WeatherKind.Clear || Mild() && WeatherPlan.Of(kind).severe) return false;
            if (kind == WeatherKind.Eruption) return canErupt && !Contested();
            return kind != WeatherKind.Heat || Sunny();
        }

        public WeatherKind ServerForecast()
        {
            if (planned == WeatherKind.Clear) planned = Roll(false);
            return planned;
        }

        public void ServerPlan(WeatherKind kind) => planned = kind;

        public void ServerHurry(float seconds) => nextAt = clock + seconds;

        WeatherKind TakePlan()
        {
            WeatherKind kind = Holds(planned) ? planned : Roll(Sunny());
            planned = WeatherKind.Clear;
            return kind;
        }
    }
}
