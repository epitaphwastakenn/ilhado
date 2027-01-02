using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour
    {
        const float mountReach = 4.6f;
        const float kickDamage = 48f;
        const float kickReach = 2.5f;
        const float kickPause = 0.9f;
        const string rearClip = "empinar";

        PlayerAgent rider;
        VehicleSeat saddle;
        Transform saddleBone;
        Quaternion saddleRest = Quaternion.identity;
        Vector3 saddleLocal;
        Quaternion saddleTilt = Quaternion.identity;
        Collider[] shellParts;
        bool rearing;
        float kickedAt = -10f;

        public bool isRidden => rider != null;
        public PlayerAgent riderNow => rider;
        public VehicleSeat saddleSeat => saddle;
        public float rideSpeed { get; private set; }
        public bool isRearing => rearing;
        public float saddleHeight => kind.height * 0.97f;
        public float gallopSeconds => kind.id == "camelo" ? 24f : 15f;

        public bool ServerMount(PlayerAgent player)
        {
            if (!IsServer) return false;
            if (player == null)
            {
                if (rider != null && rider.seat != null) rider.seat.ServerDismount(Vector3.zero);
                return true;
            }
            if (isRidden || !kind.rides || isYoung || !isSaddled || !IsMine(player) || !enemy.isAlive || player.seat == null || !InHand(player, mountReach)) return false;
            ServerLead(null);
            caller = null;
            followShown.Value = false;
            return player.seat.ServerMount(this);
        }

        internal void BindRider(PlayerAgent player)
        {
            rider = player;
            rideSpeed = 0f;
            FindSaddle();
            if (saddle == null)
            {
                Transform anchor = Point("Garupa", transform, Vector3.up * saddleHeight);
                saddle = new VehicleSeat { title = "Sela", recline = 0f, viewLimit = 115f, anchor = anchor };
                float wide = Mathf.Lerp(0.3f, 0.36f, Mathf.InverseLerp(1.5f, 2.1f, kind.height));
                saddle.footLeft = Stirrup("estriboE", anchor, new Vector3(-wide, -0.66f, 0.14f));
                saddle.footRight = Stirrup("estriboD", anchor, new Vector3(wide, -0.66f, 0.14f));
                saddle.handLeft = Point("MaoE", anchor, kind.id == "cavalo" ? new Vector3(-0.055f, 0.13f, 0.3f) : new Vector3(-0.07f, 0.2f, 0.4f));
                saddle.handRight = Point("MaoD", anchor, kind.id == "cavalo" ? new Vector3(0.055f, 0.13f, 0.3f) : new Vector3(0.07f, 0.2f, 0.4f));
            }
            saddle.occupant = player;
            saddleLocal = ReadSaddle(out saddleTilt);
            enemy.SetSolid(false);
            if (player.IsOwner) PassRider(true);
            if (!IsServer) return;
            enemy.Halt();
            Enter(AnimalState.Ridden);
        }

        internal void FreeRider(PlayerAgent player)
        {
            if (rider != player) return;
            if (player != null && player.IsOwner) PassRider(false);
            DropRider();
            if (!IsSpawned || enemy == null || !enemy.isAlive) return;
            enemy.SetSolid(true);
            if (!IsServer) return;
            enemy.ServerFace(transform.eulerAngles.y);
            SetHome(transform.position);
            Linger(AnimalState.Idle, 5f);
        }

        void PassRider(bool pass)
        {
            if (shellParts == null) shellParts = GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < shellParts.Length; i++)
            {
                if (shellParts[i] == null) continue;
                int layers = shellParts[i].excludeLayers;
                shellParts[i].excludeLayers = pass ? layers | Layers.playerMask : layers & ~Layers.playerMask;
            }
        }

        void DropRider()
        {
            if (saddle != null) saddle.occupant = null;
            rider = null;
            rideSpeed = 0f;
            rearing = false;
        }

        Transform Stirrup(string bone, Transform anchor, Vector3 place)
        {
            Transform ring = body != null ? body.Bone(bone) : null;
            return ring != null ? Point("Pe", ring, Vector3.zero) : Point("Pe", anchor, place);
        }

        static Transform Point(string name, Transform parent, Vector3 place)
        {
            Transform point = new GameObject(name).transform;
            point.SetParent(parent, false);
            point.localPosition = place;
            return point;
        }

        void FindSaddle()
        {
            if (saddleBone != null || body == null) return;
            saddleBone = body.Bone("sela");
            if (saddleBone != null) saddleRest = Quaternion.Inverse(transform.rotation) * saddleBone.rotation;
        }

        Vector3 ReadSaddle(out Quaternion tilt)
        {
            tilt = Quaternion.identity;
            if (saddleBone == null) return Vector3.up * saddleHeight;
            tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.Inverse(transform.rotation) * saddleBone.rotation * Quaternion.Inverse(saddleRest), 0.65f);
            return transform.InverseTransformPoint(saddleBone.position);
        }

        internal void CarryRider(Vector3 feet, MountPose pose, float heading, float dt)
        {
            Vector3 wanted = ReadSaddle(out Quaternion tilt);
            saddleLocal = Vector3.Lerp(saddleLocal, wanted, 1f - Mathf.Exp(-20f * dt));
            saddleTilt = Quaternion.Slerp(saddleTilt, tilt, 1f - Mathf.Exp(-14f * dt));
            transform.SetPositionAndRotation(feet, Quaternion.Euler(0f, heading, 0f));
            saddle.anchor.SetLocalPositionAndRotation(saddleLocal, saddleTilt);
            rideSpeed = pose.pace;
            if (IsServer) enemy.ServerFace(heading);
            if (pose.rearing == rearing) return;
            rearing = pose.rearing;
            if (!rearing) return;
            Sfx.PlayAt(kind.id == "camelo" ? SfxId.CamelAlert : SfxId.HorseNeigh, feet + Vector3.up * 1.6f, 0.9f, 1f, 45f);
        }

        bool HoldRider(Vector3 position)
        {
            if (!isRidden) return false;
            enemy.Face(transform.forward);
            Enter(AnimalState.Ridden);
            return true;
        }

        public bool ServerCarried() => isRidden || isPerched;

        public static bool Carries(Collider part, Transform root)
        {
            AnimalBehaviour animal = part.GetComponentInParent<AnimalBehaviour>();
            return animal != null && animal.rider != null && animal.rider.transform == root;
        }

        public void ServerKick(PlayerAgent player)
        {
            if (!IsServer || player == null || rider != player || Time.time - kickedAt < kickPause) return;
            kickedAt = Time.time;
            KickRpc();
            Vector3 back = -transform.forward;
            Vector3 spot = transform.position + back * (kind.length * 0.5f + 0.7f) + Vector3.up * 0.9f;
            if (Game.enemies != null)
            {
                IReadOnlyList<Enemy> foes = Game.enemies.active;
                for (int i = foes.Count - 1; i >= 0; i--)
                {
                    Enemy foe = foes[i];
                    if (foe == null || foe == enemy || !foe.isAlive || (foe.center - spot).sqrMagnitude > (kickReach + foe.radius) * (kickReach + foe.radius)) continue;
                    DamageSystem.Apply(foe, new DamageInfo(kickDamage, foe.center, back, DamageSource.Melee).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                    foe.Shove(back * 9f + Vector3.up * 2f);
                }
            }
            for (int i = AnimalSystem.all.Count - 1; i >= 0; i--)
            {
                AnimalBehaviour other = AnimalSystem.all[i];
                if (other == null || other == this || other.isTamed || !other.isAlive || (other.transform.position + Vector3.up * 0.5f - spot).sqrMagnitude > kickReach * kickReach) continue;
                DamageSystem.Apply(other.enemyBody, new DamageInfo(kickDamage, other.enemyBody.center, back, DamageSource.Melee).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                other.enemyBody.Shove(back * 8f);
            }
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent other = Game.players[i];
                if (other == null || other == player || !other.isAlive || (other.transform.position + Vector3.up - spot).sqrMagnitude > kickReach * kickReach) continue;
                if (DamageSystem.Apply(other.vitals, new DamageInfo(kickDamage * 0.5f, other.eyePosition, back, DamageSource.Melee).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0)) && other.motor != null) other.motor.AddImpulse(back * 7f + Vector3.up * 3f);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void KickRpc()
        {
            if (body != null) body.Kick(transform.forward * 0.6f + Vector3.up * 0.8f, 9f);
            Sfx.PlayAt(SfxId.PunchHit, transform.position - transform.forward * 1.2f + Vector3.up * 0.8f, 0.8f, 0.7f, 25f);
        }
    }
}
