using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerVitals
    {
        public NetworkVariable<byte> mealKind = new NetworkVariable<byte>();
        public NetworkVariable<double> mealUntil = new NetworkVariable<double>(0.0);

        public float mealRemaining => IsSpawned && NetworkManager != null && mealKind.Value != 0 ? Mathf.Max(0f, (float)(mealUntil.Value - NetworkManager.ServerTime.Time)) : 0f;
        public MealEffect meal => alive.Value && mealRemaining > 0f ? (MealEffect)mealKind.Value : MealEffect.None;

        public void ServerMeal(MealEffect effect, float seconds)
        {
            if (!IsServer || !alive.Value || effect == MealEffect.None || seconds <= 0f) return;
            double until = NetworkManager.ServerTime.Time + seconds;
            if (meal == effect) until = System.Math.Max(until, mealUntil.Value);
            mealUntil.Value = until;
            mealKind.Value = (byte)effect;
        }

        public float MealBonus(StatId stat)
        {
            if (mealKind.Value == 0) return 0f;
            if (stat == StatId.MoveSpeedPercent) return meal == MealEffect.Swift ? Meals.swiftPercent : 0f;
            if (stat == StatId.HungerReductionPercent) return meal == MealEffect.Hearty ? Meals.heartyPercent : meal == MealEffect.Warmth ? Meals.comfortPercent : 0f;
            if (stat == StatId.ThirstReductionPercent) return meal == MealEffect.Fresh ? Meals.comfortPercent : 0f;
            return 0f;
        }

        float ColdHunger() => meal == MealEffect.Warmth ? 1f : WeatherSystem.HungerFor(agent);

        float HeatThirst() => meal == MealEffect.Fresh ? 1f : WeatherSystem.ThirstFor(agent);

        void ClearMeal()
        {
            mealKind.Value = 0;
            mealUntil.Value = 0.0;
        }
    }
}
