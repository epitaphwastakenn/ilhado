using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerAgent
    {
        const float switchGap = 0.5f;
        const float guessTime = 2f;

        float lastSwitch = -100f;
        byte waitingSwitches;
        bool switchWaiting;
        byte guessedSwitches;
        float guessUntil = -1f;

        public CharacterProfile shownProfile
        {
            get
            {
                CharacterProfile shown = profile.Value;
                if (Time.unscaledTime < guessUntil) shown[Trait.CosmeticsOff] = guessedSwitches;
                return shown;
            }
        }

        public void SwitchCosmetic(CosmeticSlot slot, bool on)
        {
            if (!IsSpawned || !IsOwner) return;
            CharacterProfile next = Cosmetics.Switched(shownProfile, slot, on);
            guessedSwitches = next[Trait.CosmeticsOff];
            guessUntil = Time.unscaledTime + guessTime;
            CharacterProfile saved = GameSettings.profile;
            saved[Trait.CosmeticsOff] = guessedSwitches;
            GameSettings.profile = saved;
            GameSettings.Save();
            SwitchCosmeticsRpc(guessedSwitches);
        }

        [Rpc(SendTo.Server)]
        void SwitchCosmeticsRpc(byte switches, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || switches >= CharacterTraits.CountOf(Trait.CosmeticsOff)) return;
            waitingSwitches = switches;
            switchWaiting = true;
            TendSwitches();
        }

        void TendSwitches()
        {
            if (!switchWaiting || Time.time - lastSwitch < switchGap) return;
            switchWaiting = false;
            lastSwitch = Time.time;
            if (lookWaiting) waitingLook[Trait.CosmeticsOff] = waitingSwitches;
            CharacterProfile next = profile.Value;
            if (next[Trait.CosmeticsOff] == waitingSwitches) return;
            next[Trait.CosmeticsOff] = waitingSwitches;
            profile.Value = next;
        }
    }
}
