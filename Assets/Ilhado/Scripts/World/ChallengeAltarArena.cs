using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class ChallengeAltar
    {
        const float arenaSight = 110f;
        const float previewSight = 16f;
        const float strikeDelay = 1.25f;
        const float strikeFlash = 0.28f;
        const float strikeRadius = 3.2f;
        const float strikeDamage = 24f;
        const float strikeStructureDamage = 140f;
        const float strikeVehicleDamage = 90f;
        const float strikeReach = 5f;
        const float arenaCeiling = 26f;

        struct Strike
        {
            public int crystal;
            public Vector3 point;
            public float at;
            public bool landed;
        }

        static readonly List<StructurePiece> struckPieces = new List<StructurePiece>(16);
        readonly List<Strike> strikes = new List<Strike>(6);
        readonly Vector3[] flashPoints = new Vector3[3];
        readonly float[] flashUntil = new float[3];

        GroundCircle arena;
        float arenaShown;
        bool wasInside;
        float nextBoundsNotice;

        public static bool Holds(Vector3 center, Vector3 point, float margin) => BossBase.PlanarDistance(point, center) <= arenaRadius + margin && Mathf.Abs(point.y - center.y) <= arenaCeiling;

        void TickBounds()
        {
            PlayerAgent local = Game.localPlayer;
            if (phase != AltarState.Active || omen.Value || local == null || !local.isAlive)
            {
                wasInside = false;
                return;
            }
            bool inside = Holds(transform.position, local.transform.position, 0f);
            if (wasInside && !inside && Time.time >= nextBoundsNotice)
            {
                nextBoundsNotice = Time.time + 8f;
                GameEvents.Notify("Volte para o círculo! Sem ninguém dentro, os gigantes se curam.", UiTheme.bad);
            }
            wasInside = inside;
        }

        public void ServerVolley(PlayerAgent prey, int crystal, int order)
        {
            if (!IsServer || prey == null) return;
            bool riding = prey.seat != null && prey.seat.isSeated;
            Vector3 velocity = riding ? prey.seat.vehicle.velocity : prey.motor != null ? prey.motor.velocity : Vector3.zero;
            float climb = Mathf.Clamp(velocity.y * strikeDelay, -8f, 8f);
            velocity.y = 0f;
            Vector3 goal = prey.transform.position;
            if (order == 0) goal += Vector3.ClampMagnitude(velocity * strikeDelay, 9f);
            else if (order == 1) goal += Vector3.ClampMagnitude(velocity * strikeDelay * 0.45f, 4f);
            else goal += Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(4f, 7f);
            Vector3 middle = transform.position;
            Vector3 offset = Vector3.ClampMagnitude(new Vector3(goal.x - middle.x, 0f, goal.z - middle.z), arenaRadius);
            var point = new Vector3(middle.x + offset.x, goal.y, middle.z + offset.z);
            Vector3 ground = Physics.Raycast(point + Vector3.up * 1.5f, Vector3.down, out RaycastHit hit, 60f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.point + Vector3.up * 0.05f : EnemyManager.GroundAt(point);
            bool flying = riding && point.y - ground.y > strikeReach;
            StrikeRpc((byte)crystal, flying ? point + Vector3.up * climb : ground);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void StrikeRpc(byte crystal, Vector3 point)
        {
            strikes.Add(new Strike { crystal = Mathf.Min(crystal, 2), point = point, at = Time.time + strikeDelay });
            BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Circle, origin = point, size = strikeRadius, seconds = strikeDelay, color = calmColor });
            Sfx.PlayAt(SfxId.Zap, transform.position + Vector3.up * 6f, 0.5f, 0.6f, 70f);
        }

        void TickStrikes()
        {
            for (int i = strikes.Count - 1; i >= 0; i--)
            {
                Strike strike = strikes[i];
                if (Time.time < strike.at) continue;
                strikes.RemoveAt(i);
                flashPoints[strike.crystal] = strike.point;
                flashUntil[strike.crystal] = Time.time + strikeFlash;
                BossFx.LaunchShockwave(strike.point + Vector3.up * 0.15f, strikeRadius + 0.6f, 16f, calmColor);
                BossFx.Shake(strike.point, 16f, 0.3f);
                Sfx.PlayAt(SfxId.Zap, strike.point, 1f, 0.8f, 80f);
                if (IsServer && phase == AltarState.Active) ServerLand(strike.point);
            }
        }

        void ServerLand(Vector3 point)
        {
            ulong source = AltarSystem.instance != null ? AltarSystem.instance.ChampionOf(this) : DamageInfo.noClient;
            const int roof = Layers.worldMask | Layers.structureMask;
            Vehicle struck = null;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || player.vitals == null) continue;
                Vector3 feet = player.transform.position;
                if (BossBase.PlanarDistance(feet, point) > strikeRadius || Mathf.Abs(feet.y - point.y) > strikeReach) continue;
                Vehicle ride = player.seat != null && player.seat.isSeated ? player.seat.vehicle : null;
                if (ride != null && ride != struck && ride.isAlive)
                {
                    struck = ride;
                    DamageSystem.Apply(ride, new DamageInfo(strikeVehicleDamage, feet, Vector3.down, DamageSource.Boss).WithAttacker(AttackerKind.Enemy, source, 0));
                    if (!player.isAlive) continue;
                }
                if (Physics.Raycast(feet + Vector3.up * 1.8f, Vector3.up, 10f, roof, QueryTriggerInteraction.Ignore)) continue;
                DamageSystem.Apply(player.vitals, new DamageInfo(strikeDamage, feet + Vector3.up * 1.2f, Vector3.down, DamageSource.Boss).WithAttacker(AttackerKind.Enemy, source, 0));
            }
            if (Game.building == null) return;
            Game.building.QueryNearby(point, strikeRadius, struckPieces);
            for (int i = struckPieces.Count - 1; i >= 0; i--)
            {
                StructurePiece piece = i < struckPieces.Count ? struckPieces[i] : null;
                if (piece != null && piece.IsSpawned && piece.isAlive) DamageSystem.Apply(piece, new DamageInfo(strikeStructureDamage, piece.center, Vector3.down, DamageSource.Boss).WithAttacker(AttackerKind.Enemy, source, 0));
            }
            struckPieces.Clear();
        }

        void ShowArena(float dt)
        {
            PlayerAgent local = Game.localPlayer;
            float distance = local != null ? BossBase.PlanarDistance(local.transform.position, transform.position) : float.MaxValue;
            bool fighting = phase == AltarState.Active && !omen.Value || phase == AltarState.Summoning;
            float goal = fighting && distance < arenaSight ? 1f : phase == AltarState.Idle && distance < previewSight ? 0.55f : 0f;
            arenaShown = Mathf.MoveTowards(arenaShown, goal, dt * 1.6f);
            if (arenaShown <= 0f)
            {
                HideArena();
                return;
            }
            if (arena == null)
            {
                FireLibrary library = FireLibrary.instance;
                GameObject spawned = library != null && library.strikeCircle != null ? Pools.Spawn(library.strikeCircle, transform.position, Quaternion.identity) : null;
                arena = spawned != null ? spawned.GetComponent<GroundCircle>() : null;
                if (arena == null) return;
            }
            arena.Place(transform.position, arenaRadius);
            Color color = fighting ? angryColor : calmColor;
            color.a = arenaShown;
            arena.Paint(color, 1f, 0f, 0.95f, 0f);
        }

        void HideArena()
        {
            if (arena != null) Pools.Despawn(arena.gameObject);
            arena = null;
            arenaShown = 0f;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        public void WaveRpc()
        {
            for (int i = 0; i < 3; i++) BossFx.Spawn(burstPrefab, SpawnSpot(i), Quaternion.identity, 0.6f);
            Sfx.PlayAt(SfxId.AltarStart, transform.position + Vector3.up * 2f, 0.7f, 1.4f, 80f);
        }
    }
}
