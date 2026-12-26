using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class MedusaLume
    {
        IEnumerator Shed()
        {
            BeginMove(moveBrood);
            SetAnimState(stateBrood);
            PlaySound(SfxId.MedusaPulse, center, 0.9f, 1.3f);
            yield return Wait(0.75f);
            PruneBrood();
            int count = Mathf.Min(enraged ? 8 : 6, broodLimit - brood.Count);
            float first = Random.Range(0f, 360f);
            for (int i = 0; i < count && isAlive; i++)
            {
                Launch(first + i * 360f / count);
                yield return Wait(0.17f);
            }
            if (!isAlive) yield break;
            if (broodRoutine == null && brood.Count > 0) broodRoutine = StartCoroutine(Weave());
            yield return Wait(0.5f);
            yield return Rest(2.5f, 1.9f);
            broodReady = Time.time + (enraged ? 15f : 19f);
        }

        void Launch(float angle)
        {
            if (spawnlingPrefab == null) return;
            Vector3 way = DesertBossKit.Rotate(Vector3.forward, angle);
            Vector3 rim = transform.position + way * (MedusaShape.rimRadius * 0.92f) + Vector3.down * 0.9f;
            Vector3 end = Ground(ClampToLeash(transform.position + way * Random.Range(8.5f, 13f))) + Vector3.up * Random.Range(1.9f, 3.2f);
            GameObject made = Instantiate(spawnlingPrefab, rim, Quaternion.Euler(0f, angle, 0f));
            var spawnling = made.GetComponent<MedusaSpawnling>();
            var body = made.GetComponent<NetworkObject>();
            if (spawnling == null || body == null)
            {
                Destroy(made);
                return;
            }
            body.Spawn(true);
            spawnling.ServerLaunch(this, rim, end, 30f * Mathf.Sqrt(Mathf.Max(0.5f, healthMultiplier)), Random.value);
            brood.Add(spawnling);
            PlayFx(fxShed, rim, 0.8f);
        }

        void PruneBrood() => brood.RemoveAll(item => item == null || !item.IsSpawned || !item.isAlive);

        void ScatterBrood()
        {
            broodRoutine = null;
            NetworkManager manager = NetworkManager;
            if (manager != null && manager.IsListening && !manager.ShutdownInProgress)
            {
                for (int i = brood.Count - 1; i >= 0; i--)
                {
                    if (brood[i] != null) brood[i].ServerPop();
                }
            }
            brood.Clear();
        }

        public PlayerAgent NearestPrey(Vector3 from, float range)
        {
            PlayerAgent best = null;
            float nearest = range * range;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive || !IsValidTarget(player)) continue;
                float distance = (player.transform.position - from).sqrMagnitude;
                if (distance >= nearest) continue;
                nearest = distance;
                best = player;
            }
            return best;
        }

        public Vector3 Spread(MedusaSpawnling me)
        {
            Vector3 push = Vector3.zero;
            for (int i = 0; i < brood.Count; i++)
            {
                MedusaSpawnling other = brood[i];
                if (other == null || other == me) continue;
                Vector3 way = me.core - other.core;
                float distance = way.magnitude;
                if (distance > 5.5f || distance < 0.01f) continue;
                push += way / distance * (1f - distance / 5.5f);
            }
            return push;
        }

        IEnumerator Weave()
        {
            float pause = 2.2f;
            while (isAlive)
            {
                yield return Wait(pause);
                pause = enraged ? 1.5f : 2f;
                PruneBrood();
                if (!isAlive || brood.Count == 0) break;
                Link();
                if (linkTails.Count == 0) continue;
                var tails = new ulong[linkTails.Count];
                var heads = new ulong[linkTails.Count];
                for (int i = 0; i < tails.Length; i++)
                {
                    tails[i] = linkTails[i].NetworkObjectId;
                    heads[i] = linkHeads[i].NetworkObjectId;
                }
                WeaveRpc(tails, heads, linkWarn);
                yield return Wait(linkWarn);
                if (!isAlive) break;
                for (int i = 0; i < linkTails.Count; i++) Zap(linkTails[i], linkHeads[i]);
            }
            broodRoutine = null;
        }

        void Link()
        {
            linkTails.Clear();
            linkHeads.Clear();
            for (int i = 0; i < brood.Count; i++)
            {
                MedusaSpawnling me = brood[i];
                if (me == null || !me.armed.Value) continue;
                MedusaSpawnling best = null;
                float nearest = linkReach;
                for (int k = 0; k < brood.Count; k++)
                {
                    MedusaSpawnling other = brood[k];
                    if (k == i || other == null || !other.armed.Value || Linked(me, other)) continue;
                    float distance = Vector3.Distance(me.core, other.core);
                    if (distance >= nearest) continue;
                    nearest = distance;
                    best = other;
                }
                if (best == null) continue;
                linkTails.Add(me);
                linkHeads.Add(best);
            }
        }

        bool Linked(MedusaSpawnling a, MedusaSpawnling b)
        {
            for (int i = 0; i < linkTails.Count; i++)
            {
                if (linkTails[i] == a && linkHeads[i] == b || linkTails[i] == b && linkHeads[i] == a) return true;
            }
            return false;
        }

        void Zap(MedusaSpawnling tail, MedusaSpawnling head)
        {
            if (tail == null || head == null || !tail.IsSpawned || !head.IsSpawned || !tail.isAlive || !head.isAlive) return;
            Vector3 from = tail.core;
            Vector3 to = head.core;
            CollectTargets(marks);
            for (int i = 0; i < marks.Count; i++)
            {
                Vector3 feet = marks[i].transform.position;
                if (Gap(from, to, feet + Vector3.up * 0.35f, feet + Vector3.up * 1.55f) > linkThick) continue;
                HitPlayer(marks[i], Hit(0.7f), (from + to) * 0.5f, 3f);
            }
            marks.Clear();
        }

        static float Gap(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            float best = float.MaxValue;
            for (int i = 0; i <= 4; i++)
            {
                Vector3 point = Vector3.Lerp(c, d, i * 0.25f);
                Vector3 way = b - a;
                float t = Mathf.Clamp01(Vector3.Dot(point - a, way) / Mathf.Max(0.0001f, way.sqrMagnitude));
                best = Mathf.Min(best, Vector3.Distance(a + way * t, point));
            }
            return best;
        }

        public void ServerSpawnlingTouch(MedusaSpawnling spawnling, PlayerAgent player)
        {
            Vector3 at = spawnling.core;
            brood.Remove(spawnling);
            spawnling.ServerPop();
            HitPlayer(player, Hit(0.6f), at, 5f);
            PlayFx(fxBolt, at, 0.9f);
            PlaySound(SfxId.MedusaBolt, at, 0.8f, 1.35f);
        }

        public void ServerSpawnlingBroken(MedusaSpawnling spawnling, DamageInfo info)
        {
            Vector3 at = spawnling.core;
            brood.Remove(spawnling);
            spawnling.ServerPop();
            if (!isAlive) return;
            StartCoroutine(Burst(at, info));
        }

        IEnumerator Burst(Vector3 at, DamageInfo info)
        {
            yield return Wait(0.09f);
            if (!isAlive) yield break;
            for (int i = brood.Count - 1; i >= 0; i--)
            {
                MedusaSpawnling other = brood[i];
                if (other == null || !other.isAlive || (other.core - at).sqrMagnitude > 12f) continue;
                ArcRpc(at, other.core, 0.9f);
                DamageInfo next = info;
                next.amount = 999f;
                next.point = other.core;
                other.ApplyDamage(next);
                break;
            }
            Vector3 core = skin != null ? skin.heart : center;
            if (!isAlive || invulnerable.Value || (core - at).sqrMagnitude > 121f) yield break;
            ArcRpc(at, core, 1.6f);
            DamageInfo back = info;
            back.amount = maxHealthValue.Value * backlash;
            back.point = core;
            back.critical = false;
            DamageSystem.Apply(this, back);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void WeaveRpc(ulong[] tails, ulong[] heads, float warn)
        {
            if (tails == null || heads == null) return;
            for (int i = 0; i < tails.Length && i < heads.Length; i++) ShowLink(tails[i], heads[i], warn);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void ArcRpc(Vector3 from, Vector3 to, float size) => ShowArc(from, to, size);
    }
}
