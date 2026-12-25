using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const float wardMargin = 5f;
        const float wardLead = 0.3f;
        const float zoneMargin = 8f;
        const float zoneCompany = 90f;

        const float skirtSeconds = 4f;

        float skirtUntil;
        float skirtSide = 1f;
        bool nearWard;
        bool nearZone;
        bool zoneNative;

        public bool isZoneNative => zoneNative;
        bool shunsZone => !zoneNative && !isChampion;

        public void ServerJoinZone() => zoneNative = true;

        void FeelWard(Vector3 position)
        {
            nearWard = !isChampion && Deadzone.Sealed(position, wardMargin);
            nearZone = shunsZone && Deadzone.Contains(position, zoneMargin);
        }

        bool IsForbidden(Vector3 point) => shunsZone && Deadzone.Approaches(point, 0f);

        bool IsWarded(Vector3 point) => !isChampion && Deadzone.Sealed(point, 0f) || IsForbidden(point);

        public bool IsShutOut(Vector3 position, Vector3 step) => IsBarred(position, step);

        bool IsBarred(Vector3 position, Vector3 step)
        {
            if (!nearWard && !nearZone || step.sqrMagnitude < 0.0000001f) return false;
            Vector3 ahead = position + step + step.normalized * wardLead;
            if (nearWard && !Deadzone.Sealed(position, 0f) && Deadzone.Sealed(ahead, 0f)) return true;
            return nearZone && !returning && !Deadzone.Contains(position, 0f) && Deadzone.Contains(ahead, 0f);
        }

        Vector3 Skirt(Vector3 position, Vector3 step)
        {
            if (!nearZone || returning) return Vector3.zero;
            float reach = Flat(step).magnitude;
            var outward = new Vector3(Deadzone.Depth(position + Vector3.left * 0.5f) - Deadzone.Depth(position + Vector3.right * 0.5f), 0f, Deadzone.Depth(position + Vector3.back * 0.5f) - Deadzone.Depth(position + Vector3.forward * 0.5f));
            if (reach < 0.0001f || outward.sqrMagnitude < 0.0001f) return Vector3.zero;
            outward.Normalize();
            var along = new Vector3(-outward.z, 0f, outward.x);
            if (Time.time > skirtUntil) skirtSide = Vector3.Dot(along, step) < 0f ? -1f : 1f;
            skirtUntil = Time.time + skirtSeconds;
            Vector3 slide = KeepOnLand(position, (along * skirtSide + outward * 0.15f).normalized * reach);
            return IsBarred(position, slide) || !IsSafe(position) && IsSafe(position + slide * 8f) ? Vector3.zero : slide;
        }

        void ShunZone(Vector3 position)
        {
            if (!shunsZone || !Deadzone.exists || returning || dismissed) return;
            bool inside = Deadzone.Contains(position, 0f);
            if (leashRange > 0f)
            {
                if (inside) Withdraw();
                return;
            }
            if (target != null || !inside && (nearestPlayer == null || !IsForbidden(nearestPlayer.transform.position) || HasPreyOutside(position))) return;
            ServerDismiss();
        }

        bool HasPreyOutside(Vector3 position)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isAlive && (player.transform.position - position).sqrMagnitude < zoneCompany * zoneCompany && !IsForbidden(player.transform.position)) return true;
            }
            return false;
        }

        void Withdraw()
        {
            if (returning || leashRange <= 0f) return;
            LoseTarget();
            returning = true;
        }
    }
}
