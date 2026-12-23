using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class BarbedWire : DefenseDevice
    {
        public const float length = 3f;
        const float tick = 0.2f;
        const float slowPercent = 62f;
        const float slowSeconds = 0.45f;
        const float cutInterval = 0.55f;
        const float playerCut = 5f;
        const float creatureCut = 9f;
        const float wear = 1.6f;
        const float crushSpeed = 1f;
        const float bodyRadius = 0.3f;
        const float bodyHeight = 1.7f;
        const int catchMask = Layers.enemyMask | Layers.playerMask | Layers.vehicleHullMask;

        struct Cut
        {
            public Component victim;
            public Vector3 place;
            public float next;
        }

        public WireShape shape;
        public BoxCollider groundArea;
        public BoxCollider wallArea;

        [NonSerialized] public NetworkVariable<bool> onWall = new NetworkVariable<bool>();

        static readonly Collider[] caught = new Collider[32];
        static readonly HashSet<Component> seen = new HashSet<Component>();

        readonly List<Cut> cuts = new List<Cut>();
        float nextTick;
        float rattle;
        float nextFx;
        bool shaped;

        public override string killerName => "arame farpado";

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            nextTick = Time.time + Random.Range(0f, tick);
            for (int i = 0; i < piece.colliders.Length; i++)
            {
                if (piece.colliders[i] != null && !piece.colliders[i].isTrigger) piece.colliders[i].excludeLayers = Layers.vehicleMask | Layers.vehicleHullMask;
            }
        }

        public override void ServerPrepare(StructureSave state, bool fresh)
        {
            onWall.Value = fresh ? Game.building != null && Game.building.WallTopAt(state.position) : state.variant == 1;
        }

        public override void ServerCapture(StructureSave save) => save.variant = onWall.Value ? 1 : 0;

        public override string Prompt(PlayerAgent viewer) => null;

        void Update()
        {
            if (!IsSpawned) return;
            if (!shaped && Game.worldReady)
            {
                shaped = true;
                shape.Show(onWall.Value);
                if (Game.building != null) Game.building.MarkPhysicsDirty();
            }
            if (rattle > 0f) Shake();
            if (shaped && isUsable) HoldLocal();
            if (!IsServer || !shaped || Time.time < nextTick || !isUsable) return;
            nextTick = Time.time + tick;
            Snag();
        }

        void HoldLocal()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.isAlive || player.motor == null || (player.transform.position - transform.position).sqrMagnitude > 16f) return;
            if (player.seat != null && player.seat.isBusy) return;
            BoxCollider area = onWall.Value ? wallArea : groundArea;
            Vector3 place = area.transform.InverseTransformPoint(player.transform.position) - area.center;
            Vector3 half = area.size * 0.5f;
            if (Mathf.Abs(place.x) > half.x + bodyRadius || Mathf.Abs(place.z) > half.z + bodyRadius || place.y > half.y || place.y < -half.y - bodyHeight) return;
            player.motor.ApplySlow(slowPercent, slowSeconds);
        }

        void Shake()
        {
            rattle = Mathf.MoveTowards(rattle, 0f, Time.deltaTime * 2.6f);
            for (int i = 0; i < shape.coils.Length; i++) shape.coils[i].localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 47f) * 2.2f * rattle, Mathf.Sin(Time.time * 39f) * 1.1f * rattle, 0f);
        }

        void Snag()
        {
            BoxCollider area = onWall.Value ? wallArea : groundArea;
            Transform frame = area.transform;
            int count = Physics.OverlapBoxNonAlloc(frame.TransformPoint(area.center), Vector3.Scale(area.size, frame.lossyScale) * 0.5f, caught, frame.rotation, catchMask, QueryTriggerInteraction.Ignore);
            if (count == 0)
            {
                if (cuts.Count > 0) cuts.Clear();
                return;
            }
            seen.Clear();
            for (int i = 0; i < count; i++)
            {
                Collider body = caught[i];
                caught[i] = null;
                if (body == null) continue;
                if (body.gameObject.layer == Layers.vehicleHull)
                {
                    if (Crushed(body)) return;
                    continue;
                }
                var player = body.GetComponentInParent<PlayerAgent>();
                if (player != null)
                {
                    if (seen.Add(player)) Catch(player);
                    continue;
                }
                var enemy = body.GetComponentInParent<Enemy>();
                if (enemy != null && enemy.isAlive && !enemy.isBystander && seen.Add(enemy)) Catch(enemy);
            }
            for (int i = cuts.Count - 1; i >= 0; i--)
            {
                if (cuts[i].victim == null || !seen.Contains(cuts[i].victim)) cuts.RemoveAt(i);
            }
            seen.Clear();
        }

        bool Crushed(Collider body)
        {
            Vehicle vehicle = body.GetComponentInParent<Vehicle>();
            if (vehicle == null || vehicle.speed < crushSpeed) return false;
            piece.ServerDestroy(false);
            return true;
        }

        void Catch(PlayerAgent player)
        {
            if (!player.isAlive || player.vitals == null || player.seat != null && player.seat.isBusy) return;
            bool ally = BuildingSystem.IsAlly(piece, player);
            bool cutsHim = ally || Defenses.Hostile(piece, player);
            player.vitals.ApplySlow(slowPercent, slowSeconds);
            if (cutsHim && Due(player, player.transform.position)) Slice(player.vitals, playerCut, player.transform.position + Vector3.up * 0.45f);
        }

        void Catch(Enemy enemy)
        {
            enemy.ApplySlow(slowPercent, slowSeconds);
            if (!Due(enemy, enemy.transform.position)) return;
            Slice(enemy, creatureCut, enemy.transform.position + Vector3.up * Mathf.Min(0.45f, enemy.height * 0.5f));
            piece.ServerWear(wear);
        }

        bool Due(Component victim, Vector3 place)
        {
            float now = Time.time;
            for (int i = 0; i < cuts.Count; i++)
            {
                Cut cut = cuts[i];
                if (cut.victim != victim) continue;
                if (now < cut.next || (place - cut.place).sqrMagnitude < 0.01f) return false;
                cut.next = now + cutInterval;
                cut.place = place;
                cuts[i] = cut;
                return true;
            }
            cuts.Add(new Cut { victim = victim, place = place, next = now + cutInterval });
            return true;
        }

        void Slice(IDamageable victim, float amount, Vector3 point)
        {
            Vector3 away = point - transform.position;
            away.y = 0f;
            if (!DamageSystem.Apply(victim, new DamageInfo(amount, point, away.normalized, DamageSource.Trap)) || Time.time < nextFx) return;
            nextFx = Time.time + 0.18f;
            CutFxRpc(point, victim is Enemy);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void CutFxRpc(Vector3 point, bool creature)
        {
            rattle = 1f;
            Sfx.PlayAt(SfxId.WireSnag, point, 0.8f, Random.Range(0.92f, 1.08f));
            if (CombatLibrary.canRender && creature) ShotFx.Impact(ShotSurface.Metal, point, Vector3.up, 6f, null, false);
        }
    }
}
