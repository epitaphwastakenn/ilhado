using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class EchoTrail
    {
        public struct Frame
        {
            public float time;
            public Vector3 position;
            public Vector3 velocity;
            public float yaw;
            public float pitch;
            public byte flags;
            public bool prone;
            public bool sliding;
            public bool valid;
            public byte action;
            public ItemDefinition held;
            public uint extra;

            public bool Has(byte flag) => (flags & flag) != 0;
        }

        public const byte noAction = 255;
        const int capacity = 200;
        const float step = 1f / 33f;
        const float jump = 3.2f;

        static readonly Dictionary<PlayerAgent, EchoTrail> trails = new Dictionary<PlayerAgent, EchoTrail>();
        static readonly List<PlayerAgent> gone = new List<PlayerAgent>();
        static int listeners;
        static int tickedFrame = -1;

        readonly Frame[] frames = new Frame[capacity];
        readonly PlayerAgent player;
        WeaponController heard;
        int next;
        int count;
        float last;
        byte action = noAction;

        EchoTrail(PlayerAgent player) => this.player = player;

        public static void Listen() => listeners++;

        public static void Release()
        {
            listeners = Mathf.Max(0, listeners - 1);
            if (listeners > 0) return;
            foreach (EchoTrail trail in trails.Values) trail.Hear(null);
            trails.Clear();
        }

        public static EchoTrail Of(PlayerAgent player) => player != null && trails.TryGetValue(player, out EchoTrail trail) ? trail : null;

        public static void TickAll()
        {
            if (tickedFrame == Time.frameCount) return;
            tickedFrame = Time.frameCount;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned) continue;
                if (!trails.TryGetValue(player, out EchoTrail trail)) trails[player] = trail = new EchoTrail(player);
                trail.Tick();
            }
            if (trails.Count <= players.Count) return;
            foreach (KeyValuePair<PlayerAgent, EchoTrail> entry in trails) if (entry.Key == null || !entry.Key.IsSpawned) gone.Add(entry.Key);
            for (int i = 0; i < gone.Count; i++)
            {
                trails[gone[i]].Hear(null);
                trails.Remove(gone[i]);
            }
            gone.Clear();
        }

        void Hear(WeaponController weapon)
        {
            if (heard == weapon) return;
            if (heard != null) heard.actionPlayed -= OnAction;
            heard = weapon;
            if (heard != null) heard.actionPlayed += OnAction;
        }

        void OnAction(AvatarAction played)
        {
            if (played != AvatarAction.Hurt && action != (byte)AvatarAction.Fire) action = (byte)played;
        }

        void Tick()
        {
            Hear(player.weapon);
            float now = Time.time;
            if (now - last < step && action == noAction) return;
            last = now;
            PlayerMotor motor = player.motor;
            PlayerInventory inventory = player.inventory;
            Vector3 position = player.transform.position;
            bool seated = player.seat != null && player.seat.isSeated;
            bool whole = motor != null && player.isAlive && !seated;
            if (whole && count > 0)
            {
                Frame before = frames[(next + capacity - 1) % capacity];
                if (before.valid && (before.position - position).sqrMagnitude > jump * jump) count = 0;
            }
            ItemDefinition held = null;
            uint extra = 0;
            if (inventory != null && Game.items != null)
            {
                EquipmentVisuals visuals = inventory.visuals.Value;
                held = visuals.held != 0 ? Game.items.Get(visuals.held) : null;
                extra = visuals.heldExtra;
            }
            byte flags = 0;
            if (whole)
            {
                if (motor.isGrounded) flags |= PlayerMotor.flagGrounded;
                if (motor.isCrouching) flags |= PlayerMotor.flagCrouching;
                if (motor.isSprinting) flags |= PlayerMotor.flagSprinting;
                if (motor.isAiming) flags |= PlayerMotor.flagAiming;
                if (motor.isSwimming) flags |= PlayerMotor.flagSwimming;
            }
            frames[next] = new Frame { time = now, position = position, velocity = whole ? motor.velocity : Vector3.zero, yaw = player.transform.eulerAngles.y, pitch = whole ? motor.pitch : 0f, flags = flags, prone = whole && motor.isProne, sliding = whole && motor.isSliding, valid = whole, action = action, held = held, extra = extra };
            action = noAction;
            next = (next + 1) % capacity;
            count = Mathf.Min(count + 1, capacity);
        }

        Frame At(int back) => frames[(next + capacity - 1 - back) % capacity];

        public float oldest => count > 0 ? Time.time - At(count - 1).time : 0f;

        public bool Sample(float ago, out Frame frame)
        {
            frame = default;
            if (count < 2) return false;
            float at = Time.time - ago;
            if (at < At(count - 1).time) return false;
            int low = 0;
            int high = count - 1;
            while (high - low > 1)
            {
                int middle = (low + high) / 2;
                if (At(middle).time > at) low = middle;
                else high = middle;
            }
            Frame older = At(high);
            Frame newer = At(low);
            float share = newer.time > older.time ? Mathf.Clamp01((at - older.time) / (newer.time - older.time)) : 1f;
            frame = share < 0.5f ? older : newer;
            frame.position = Vector3.Lerp(older.position, newer.position, share);
            frame.velocity = Vector3.Lerp(older.velocity, newer.velocity, share);
            frame.yaw = Mathf.LerpAngle(older.yaw, newer.yaw, share);
            frame.pitch = Mathf.Lerp(older.pitch, newer.pitch, share);
            frame.valid = older.valid && newer.valid;
            frame.time = at;
            return frame.valid;
        }

        public bool ActionBetween(float from, float to, out Frame frame)
        {
            frame = default;
            for (int i = 0; i < count; i++)
            {
                Frame candidate = At(i);
                if (candidate.time > to) continue;
                if (candidate.time <= from) return false;
                if (candidate.action == noAction || !candidate.valid) continue;
                frame = candidate;
                return true;
            }
            return false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            trails.Clear();
            gone.Clear();
            listeners = 0;
            tickedFrame = -1;
        }
    }
}
