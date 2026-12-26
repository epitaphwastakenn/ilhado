using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class DragaoGeodo
    {
        struct Rooted
        {
            public float until;
            public float health;
            public float max;
            public bool alarmed;
        }

        const float alarmTime = 1.7f;

        public GeodeCrystal[] wallPrefabs = new GeodeCrystal[0];
        public GeodeCrystal sproutPrefab;
        public GeodeCrystal spirePrefab;

        public readonly NetworkList<GeodeCrystalState> crystals = new NetworkList<GeodeCrystalState>();

        readonly List<Rooted> rooted = new List<Rooted>(40);
        readonly Dictionary<ushort, GeodeCrystal> shown = new Dictionary<ushort, GeodeCrystal>(40);
        readonly HashSet<ushort> present = new HashSet<ushort>();
        readonly List<ushort> gone = new List<ushort>(16);
        ushort nextCrystal = 1;

        double ServerNow()
        {
            NetworkManager manager = NetworkManager;
            return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
        }

        int WallsStanding()
        {
            int count = 0;
            for (int i = 0; i < crystals.Count; i++)
            {
                if (crystals[i].kind < sproutKind) count++;
            }
            return count;
        }

        bool SpireStands()
        {
            for (int i = 0; i < crystals.Count; i++)
            {
                if (crystals[i].kind == spireKind) return true;
            }
            return false;
        }

        void Plant(byte kind, Vector3 point, float yaw)
        {
            if (!IsServer || !IsSpawned || !isAlive) return;
            float room = kind < sproutKind ? 1.5f : 1.7f;
            for (int i = 0; i < crystals.Count; i++)
            {
                if (kind != spireKind && PlanarDistance(crystals[i].position, point) < (crystals[i].kind == spireKind ? 5.5f : room)) return;
            }
            if (kind != spireKind && Physics.CheckSphere(point + Vector3.up * 1.4f, 1f, Layers.structureMask, QueryTriggerInteraction.Ignore)) return;
            while (crystals.Count >= crystalLimit && DropOldest()) { }
            float health = kind == spireKind ? maxHealthValue.Value * spireShare : kind == sproutKind ? sproutHealth : wallHealth;
            float life = kind == spireKind ? 120f : kind == sproutKind ? sproutLife : wallLife;
            crystals.Add(new GeodeCrystalState { id = nextCrystal++, kind = kind, position = point + Vector3.down * 0.05f, yaw = yaw, health = 255, born = ServerNow() });
            rooted.Add(new Rooted { until = Time.time + life + Random.Range(0f, 2f), health = health, max = health });
            if (nextCrystal == 0) nextCrystal = 1;
        }

        bool DropOldest()
        {
            for (int i = 0; i < crystals.Count; i++)
            {
                if (crystals[i].kind == spireKind) continue;
                RemoveCrystal(i);
                return true;
            }
            return false;
        }

        void RemoveCrystal(int index)
        {
            crystals.RemoveAt(index);
            rooted.RemoveAt(index);
        }

        void RemoveCrystals()
        {
            if (!IsServer) return;
            rooted.Clear();
            if (IsSpawned) crystals.Clear();
        }

        void RaiseSpire(Vector3 spot)
        {
            BreakCrystalsAt(spot, 5.5f);
            Plant(spireKind, spot, Random.Range(0f, 360f));
            spire.Value = spot;
            DamageCircle(spot, spireRadius, baseDamage * 1.1f, true, 11f);
            ImpactWorld(spot, 6f, 1f);
            PlayFx(fxErupt, spot, 4.2f);
            PlayFx(fxSlam, spot, 2.6f);
            PlaySound(SfxId.DragonCrystal, spot, 1f, 0.45f);
            PlaySound(SfxId.BossSlam, spot, 1f, 0.6f);
            ShakePlayers(spot, 90f, 0.9f);
        }

        void BreakSpire()
        {
            for (int i = crystals.Count - 1; i >= 0; i--)
            {
                if (crystals[i].kind == spireKind) RemoveCrystal(i);
            }
        }

        void BreakCrystalsAt(Vector3 point, float reach)
        {
            for (int i = crystals.Count - 1; i >= 0; i--)
            {
                if (crystals[i].kind != spireKind && PlanarDistance(crystals[i].position, point) < reach) RemoveCrystal(i);
            }
        }

        public void ServerHurtCrystal(ushort id, DamageInfo info)
        {
            if (!IsServer || !IsSpawned || !isAlive || info.amount <= 0f || float.IsNaN(info.amount)) return;
            for (int i = 0; i < crystals.Count; i++)
            {
                if (crystals[i].id != id) continue;
                HurtCrystalAt(i, info.amount);
                return;
            }
        }

        void HurtCrystalAt(int index, float amount)
        {
            Rooted root = rooted[index];
            root.health -= amount;
            if (root.health <= 0f)
            {
                GeodeCrystalState broken = crystals[index];
                RemoveCrystal(index);
                if (broken.kind != spireKind) return;
                PlayFx(fxDeath, broken.position + Vector3.up * 9f, 1.6f);
                PlaySound(SfxId.CrystalBreak, broken.position + Vector3.up * 6f, 1f, 0.45f);
                ShakePlayers(broken.position, 80f, 0.8f);
                return;
            }
            rooted[index] = root;
            GeodeCrystalState state = crystals[index];
            byte health = (byte)Mathf.Clamp(Mathf.CeilToInt(root.health / root.max * 254f), 1, 254);
            if (Mathf.Abs(health - state.health) < 6) return;
            state.health = health;
            crystals[index] = state;
        }

        void Resonate(int most)
        {
            float now = Time.time;
            for (int picked = 0; picked < most; picked++)
            {
                int best = -1;
                float nearest = 34f;
                for (int i = 0; i < crystals.Count; i++)
                {
                    if (crystals[i].kind == spireKind || rooted[i].alarmed || ServerNow() - crystals[i].born < 1.2) continue;
                    float away = NearestPrey(crystals[i].position);
                    if (away >= nearest) continue;
                    nearest = away;
                    best = i;
                }
                if (best < 0) return;
                Alarm(best, now);
            }
        }

        float NearestPrey(Vector3 point)
        {
            float best = float.MaxValue;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isAlive) best = Mathf.Min(best, PlanarDistance(player.transform.position, point));
            }
            return best;
        }

        void Alarm(int index, float now)
        {
            Rooted root = rooted[index];
            root.alarmed = true;
            root.until = now + Mathf.Max(alarmTime, CircleEscape(burstRadius));
            rooted[index] = root;
            GeodeCrystalState state = crystals[index];
            state.alarm = 1;
            crystals[index] = state;
            TelegraphCircle(state.position, burstRadius, root.until - now, telegraphColor);
        }

        void TickCrystals()
        {
            float now = Time.time;
            for (int i = crystals.Count - 1; i >= 0; i--)
            {
                if (i >= rooted.Count || now < rooted[i].until || crystals[i].kind == spireKind) continue;
                if (enraged && !rooted[i].alarmed)
                {
                    Alarm(i, now);
                    continue;
                }
                Vector3 point = crystals[i].position;
                bool burst = rooted[i].alarmed;
                RemoveCrystal(i);
                if (!burst) continue;
                PlayFx(fxBurst, point + Vector3.up * 1.2f, 1.5f);
                PlaySound(SfxId.CrystalBreak, point, 1f, Random.Range(0.8f, 1f));
                DamageCircle(point, burstRadius, baseDamage * burstDamage, true, 6f);
                ShakePlayers(point, 26f, 0.3f);
            }
        }

        protected override void Update()
        {
            base.Update();
            if (!IsSpawned) return;
            if (IsServer && isAlive) TickCrystals();
            ShowCrystals();
        }

        void ShowCrystals()
        {
            present.Clear();
            double now = ServerNow();
            float pulse = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(beatPhase), 4f);
            for (int i = 0; i < crystals.Count; i++)
            {
                GeodeCrystalState state = crystals[i];
                present.Add(state.id);
                if (!shown.TryGetValue(state.id, out GeodeCrystal view) || view == null)
                {
                    GeodeCrystal prefab = state.kind == spireKind ? spirePrefab : state.kind == sproutKind ? sproutPrefab : wallPrefabs.Length > 0 ? wallPrefabs[state.kind % wallPrefabs.Length] : null;
                    if (prefab == null) continue;
                    view = Pools.Spawn(prefab, state.position, Quaternion.Euler(0f, state.yaw, 0f));
                    view.owner = this;
                    view.id = state.id;
                    view.kind = state.kind;
                    shown[state.id] = view;
                }
                view.Show(state, now, pulse);
            }
            if (shown.Count <= present.Count) return;
            gone.Clear();
            foreach (KeyValuePair<ushort, GeodeCrystal> entry in shown)
            {
                if (!present.Contains(entry.Key)) gone.Add(entry.Key);
            }
            for (int i = 0; i < gone.Count; i++) Shatter(gone[i]);
        }

        void Shatter(ushort key)
        {
            GeodeCrystal view = shown[key];
            shown.Remove(key);
            if (view == null) return;
            Vector3 point = view.transform.position;
            byte kind = view.kind;
            Pools.Despawn(view.gameObject);
            if (fx == null || fx.Length <= fxShatter) return;
            if (kind == spireKind)
            {
                for (int i = 0; i < 5; i++) BossFx.Spawn(fx[fxShatter], point + Vector3.up * (1.5f + 3.6f * i), Quaternion.Euler(0f, 72f * i, 0f), 2.7f - 0.25f * i);
                return;
            }
            BossFx.Spawn(fx[fxShatter], point + Vector3.up * (kind == sproutKind ? 0.8f : 1.4f), Quaternion.identity, kind == sproutKind ? 0.8f : 1.25f);
            BossFx.Sound(SfxId.CrystalBreak, point, 0.6f, Random.Range(0.95f, 1.25f), 90f);
        }

        void ClearCrystals()
        {
            foreach (KeyValuePair<ushort, GeodeCrystal> entry in shown)
            {
                if (entry.Value != null) Pools.Despawn(entry.Value.gameObject);
            }
            shown.Clear();
        }

        public override void OnNetworkDespawn()
        {
            ClearCrystals();
            ClearEffects();
            base.OnNetworkDespawn();
        }

        public override void OnDestroy()
        {
            ClearCrystals();
            ClearEffects();
            base.OnDestroy();
        }
    }
}
