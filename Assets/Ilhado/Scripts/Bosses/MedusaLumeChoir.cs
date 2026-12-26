using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public partial class MedusaLume
    {
        IEnumerator Choir()
        {
            BeginMove(moveChoir);
            SetAnimState(stateToll);
            choirHurt = 0f;
            choirBroken = false;
            for (int i = 0; i < mirrorHealth.Length; i++) mirrorHealth[i] = maxHealthValue.Value * mirrorShare;
            double now = NetTime();
            choirSerial = (byte)(choirSerial % 250 + 1);
            var plan = new MedusaChoir { start = now + tollSeconds, gather = now + tollSeconds + shuffleSeconds, blast = now + tollSeconds + shuffleSeconds + choirSeconds, center = ChoirCenter(), angle = Random.Range(0f, 360f), way = Random.value < 0.5f ? -1f : 1f, radius = 14f, range = 36f, serial = choirSerial };
            choir.Value = plan;
            PlaySound(SfxId.CastleBell, center, 1f, 0.7f);
            ShakePlayers(transform.position, 70f, 0.4f);
            yield return Wait(tollSeconds - 0.5f);
            if (!isAlive) yield break;
            invulnerable.Value = true;
            yield return Wait(0.3f);
            if (!isAlive) yield break;
            burrowed = true;
            Teleport(Hover(plan.Spot(plan.start)));
            yield return Wait(0.2f);
            SetAnimState(stateShuffle);
            while (isAlive && NetTime() < plan.gather)
            {
                transform.position = Hover(plan.Spot(NetTime()));
                yield return null;
            }
            if (!isAlive) yield break;
            transform.position = Hover(plan.Spot(plan.gather));
            invulnerable.Value = false;
            SetAnimState(stateChoir);
            singing = true;
            while (isAlive && NetTime() < plan.blast && !choirBroken) yield return null;
            singing = false;
            if (!isAlive) yield break;
            if (choirBroken)
            {
                plan = choir.Value;
                plan.broken |= 7;
                plan.blast = NetTime();
                choir.Value = plan;
                yield return Fall();
                yield break;
            }
            SetAnimState(stateBlast);
            Blast(plan);
            yield return Wait(1f);
            burrowed = false;
            SnapToSurface();
            choir.Value = default;
            if (!isAlive) yield break;
            yield return Rest(3f, 3f);
            choirReady = Time.time + 27f;
        }

        IEnumerator Fall()
        {
            SetAnimState(stateStunned);
            Roar();
            PlayFx(fxBreak, center, 1f);
            PlaySound(SfxId.CastleBell, center, 1f, 0.45f);
            ShakePlayers(transform.position, 60f, 0.7f);
            burrowed = false;
            SnapToSurface();
            yield return Wait(0.5f);
            choir.Value = default;
            yield return Recover(5.4f, 5.4f);
            SetAnimState(animIdle);
            rested = false;
            choirReady = Time.time + 30f;
        }

        Vector3 Hover(Vector3 spot)
        {
            spot.y = GroundHeight(spot) + hoverHeight;
            return spot;
        }

        void Teleport(Vector3 position)
        {
            if (mover == null) mover = GetComponent<Unity.Netcode.Components.NetworkTransform>();
            if (mover != null && IsSpawned) mover.Teleport(position, transform.rotation, transform.localScale);
            else transform.position = position;
        }

        Vector3 ChoirCenter()
        {
            Vector3 middle = transform.position;
            CollectTargets(marks);
            if (marks.Count > 0)
            {
                Vector3 sum = Vector3.zero;
                for (int i = 0; i < marks.Count; i++) sum += marks[i].transform.position;
                middle = Vector3.Lerp(middle, sum / marks.Count, 0.6f);
            }
            marks.Clear();
            middle = ClampToLeash(middle);
            if (Game.terrain != null && Game.terrain.isGenerated) middle = Game.terrain.ClampToBounds(middle);
            return Ground(middle);
        }

        public static Vector3 MirrorSpot(MedusaChoir plan, Vector3 real, int slot)
        {
            Vector3 offset = real - plan.center;
            Vector3 turned = DesertBossKit.Rotate(new Vector3(offset.x, 0f, offset.z), slot == 0 ? 120f : 240f);
            return new Vector3(plan.center.x + turned.x, real.y, plan.center.z + turned.z);
        }

        void Blast(MedusaChoir plan)
        {
            PlaySound(SfxId.MedusaPulse, plan.center, 1f, 0.6f);
            PlaySound(SfxId.CastleBell, plan.center + Vector3.up * 8f, 1f, 0.5f);
            ShakePlayers(plan.center, 90f, 0.9f);
            CollectTargets(marks);
            for (int i = 0; i < marks.Count; i++)
            {
                PlayerAgent player = marks[i];
                Vector3 feet = player.transform.position;
                if (PlanarDistance(feet, plan.center) > plan.range || PlanarDistance(feet, transform.position) <= shadeRadius + 0.5f || !Lit(plan, player)) continue;
                HitPlayer(player, Hit(1.4f), plan.center, 7f);
            }
            marks.Clear();
        }

        bool Lit(MedusaChoir plan, PlayerAgent player)
        {
            Vector3 lamp = Vector3.up * 1.5f;
            if (HasLineOfFire(transform.position + lamp, player)) return true;
            for (int slot = 0; slot < 2; slot++)
            {
                if ((plan.broken & 2 << slot) == 0 && HasLineOfFire(MirrorSpot(plan, transform.position, slot) + lamp, player)) return true;
            }
            return false;
        }

        public void ServerHurtMirror(int slot, DamageInfo info)
        {
            if (!IsServer || !singing || slot < 0 || slot >= mirrorHealth.Length || mirrorHealth[slot] <= 0f) return;
            if (float.IsNaN(info.amount) || info.amount <= 0f) return;
            mirrorHealth[slot] -= info.amount;
            if (mirrorHealth[slot] > 0f) return;
            MedusaChoir plan = choir.Value;
            plan.broken |= (byte)(2 << slot);
            choir.Value = plan;
            PlaySound(SfxId.CrystalBreak, MirrorSpot(plan, transform.position, slot), 1f, 0.7f);
        }

        protected override void OnDamaged(DamageInfo info)
        {
            if (!singing || choirBroken) return;
            choirHurt += info.amount;
            if (choirHurt >= maxHealthValue.Value * breakShare) choirBroken = true;
        }
    }
}
