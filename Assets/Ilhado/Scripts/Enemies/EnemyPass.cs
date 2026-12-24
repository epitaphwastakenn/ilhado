using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const float passGap = 0.5f;
        const float passLongest = 1.2f;

        Collider[] shell;
        bool passing;
        float passClock;
        float leapPassFrom;
        float leapPassUntil;

        public bool passesPlayers => passing;

        void TickPass(float dt)
        {
            bool wanted = isAlive && (leapStage == 2 || Time.time >= leapPassFrom && Time.time < leapPassUntil || behaviour != null && behaviour.passesPlayers);
            if (wanted)
            {
                passClock = 0f;
                if (!passing) SetPass(true);
                return;
            }
            if (!passing) return;
            passClock += dt;
            if (passClock >= passLongest || !TouchesPlayer()) SetPass(false);
        }

        void SetPass(bool pass)
        {
            passing = pass;
            if (shell == null) shell = GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < shell.Length; i++)
            {
                if (shell[i] == null) continue;
                int layers = shell[i].excludeLayers;
                shell[i].excludeLayers = pass ? layers | Layers.playerMask : layers & ~Layers.playerMask;
            }
        }

        bool TouchesPlayer()
        {
            Vector3 position = transform.position;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 offset = player.transform.position - position;
                if (offset.y < height + 0.2f && offset.y > -2f && Flat(offset).sqrMagnitude < (radius + passGap) * (radius + passGap)) return true;
            }
            return false;
        }
    }
}
