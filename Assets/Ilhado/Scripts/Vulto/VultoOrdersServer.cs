using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VultoOrders
    {
        const float nonceSeconds = 10f;
        const float graceSeconds = 20f;
        const float gateCapacity = 24f;
        const float gateRefill = 3f;
        const float forgedCost = 6f;
        const ulong nobody = ulong.MaxValue;

        sealed class Gate
        {
            public byte[] nonce;
            public float nonceUntil;
            public ulong counter;
            public float tokens = gateCapacity;
            public float updated;
        }

        sealed class Order
        {
            public int id;
            public byte[] owner;
            public ulong ownerClient;
            public ulong target;
            public VultoKind kind;
            public VultoState state;
            public float since;
        }

        readonly Dictionary<ulong, Gate> gates = new Dictionary<ulong, Gate>();
        readonly List<Order> orders = new List<Order>();
        int lastId;

        void ServerTick()
        {
            float now = Time.realtimeSinceStartup;
            for (int i = 0; i < orders.Count; i++)
            {
                Order order = orders[i];
                if (order.state != VultoState.Waiting || now - order.since < waitSeconds + graceSeconds) continue;
                SendDrop(order);
                End(order, VultoState.GaveUp);
            }
        }

        void ServerLeft(ulong client)
        {
            if (manager == null || !manager.IsServer) return;
            gates.Remove(client);
            for (int i = orders.Count - 1; i >= 0; i--)
            {
                Order order = orders[i];
                if (order.ownerClient == client) order.ownerClient = nobody;
                if (order.target != client) continue;
                if (order.state == VultoState.Waiting) End(order, VultoState.GaveUp);
                orders.RemoveAt(i);
            }
        }

        void OnUp(ulong sender, FastBufferReader reader)
        {
            if (!manager.IsServer || !Has(reader, 1)) return;
            reader.ReadValueSafe(out byte kind);
            if (kind == upReport)
            {
                if (!Has(reader, 5)) return;
                reader.ReadValueSafe(out int id);
                reader.ReadValueSafe(out byte state);
                ServerReport(sender, id, (VultoState)state);
                return;
            }
            if (!gates.TryGetValue(sender, out Gate gate)) gates[sender] = gate = new Gate { updated = Time.realtimeSinceStartup };
            if (!Spend(gate, 1f)) return;
            if (kind == upAsk) ServerNonce(sender, gate);
            else if (kind == upOrder && Has(reader, orderLength)) ServerOrder(sender, gate, reader);
        }

        static bool Spend(Gate gate, float cost)
        {
            float now = Time.realtimeSinceStartup;
            gate.tokens = Mathf.Min(gateCapacity, gate.tokens + (now - gate.updated) * gateRefill);
            gate.updated = now;
            if (gate.tokens < cost) return false;
            gate.tokens -= cost;
            return true;
        }

        void ServerNonce(ulong sender, Gate gate)
        {
            gate.nonce = new byte[nonceLength];
            gate.nonceUntil = Time.realtimeSinceStartup + nonceSeconds;
            using (RandomNumberGenerator random = RandomNumberGenerator.Create()) random.GetBytes(gate.nonce);
            using (var writer = new FastBufferWriter(1 + nonceLength, Allocator.Temp))
            {
                writer.WriteValueSafe(downNonce);
                writer.WriteBytesSafe(gate.nonce, nonceLength);
                SendDown(sender, writer);
            }
        }

        void ServerOrder(ulong sender, Gate gate, FastBufferReader reader)
        {
            var owner = new byte[ownerLength];
            var signature = new byte[VultoKey.signatureLength];
            reader.ReadBytesSafe(ref owner, ownerLength);
            reader.ReadValueSafe(out ulong number);
            reader.ReadValueSafe(out byte action);
            reader.ReadValueSafe(out byte kind);
            reader.ReadValueSafe(out ulong target);
            reader.ReadBytesSafe(ref signature, VultoKey.signatureLength);
            byte[] nonce = gate.nonce;
            gate.nonce = null;
            if (nonce == null || Time.realtimeSinceStartup > gate.nonceUntil || number <= gate.counter) return;
            if (action > (byte)VultoAction.Status || kind > (byte)VultoKind.Break) return;
            if (!VultoKey.Verify(Payload(nonce, sender, owner, number, (VultoAction)action, (VultoKind)kind, target), signature))
            {
                gate.tokens = Mathf.Max(0f, gate.tokens - forgedCost);
                return;
            }
            gate.counter = number;
            Claim(owner, sender);
            if (action == (byte)VultoAction.Force) ServerForce(owner, sender, (VultoKind)kind, target);
            else if (action == (byte)VultoAction.Cancel) ServerCancel(owner, target);
            else foreach (Order order in orders) if (Same(order.owner, owner)) SendState(order);
        }

        void Claim(byte[] owner, ulong sender)
        {
            foreach (Order order in orders) if (Same(order.owner, owner)) order.ownerClient = sender;
        }

        void ServerForce(byte[] owner, ulong sender, VultoKind kind, ulong target)
        {
            PlayerAgent player = Game.FindPlayer(target);
            if (player == null || !player.IsSpawned) return;
            for (int i = orders.Count - 1; i >= 0; i--)
            {
                Order old = orders[i];
                if (old.target != target) continue;
                bool mine = Same(old.owner, owner);
                if (old.state == VultoState.Waiting)
                {
                    SendDrop(old);
                    if (!mine) End(old, VultoState.GaveUp);
                }
                if (mine) orders.RemoveAt(i);
            }
            var order = new Order { id = ++lastId, owner = owner, ownerClient = sender, target = target, kind = kind, state = VultoState.Waiting, since = Time.realtimeSinceStartup };
            orders.Add(order);
            SendState(order);
            using (var writer = new FastBufferWriter(6, Allocator.Temp))
            {
                writer.WriteValueSafe(downForce);
                writer.WriteValueSafe(order.id);
                writer.WriteValueSafe((byte)kind);
                SendDown(target, writer);
            }
        }

        void ServerCancel(byte[] owner, ulong target)
        {
            for (int i = orders.Count - 1; i >= 0; i--)
            {
                Order order = orders[i];
                if (order.target != target || !Same(order.owner, owner)) continue;
                if (order.state != VultoState.Waiting)
                {
                    SendState(order);
                    continue;
                }
                orders.RemoveAt(i);
                SendDrop(order);
                End(order, VultoState.None);
            }
        }

        void ServerReport(ulong sender, int id, VultoState state)
        {
            if (state != VultoState.Happened && state != VultoState.GaveUp) return;
            foreach (Order order in orders)
            {
                if (order.id != id || order.target != sender || order.state != VultoState.Waiting) continue;
                End(order, state);
                return;
            }
        }

        void End(Order order, VultoState state)
        {
            order.state = state;
            order.since = Time.realtimeSinceStartup;
            SendState(order);
        }

        void SendState(Order order)
        {
            if (order.ownerClient == nobody) return;
            using (var writer = new FastBufferWriter(15, Allocator.Temp))
            {
                writer.WriteValueSafe(downState);
                writer.WriteValueSafe(order.target);
                writer.WriteValueSafe((byte)order.kind);
                writer.WriteValueSafe((byte)order.state);
                writer.WriteValueSafe(Time.realtimeSinceStartup - order.since);
                SendDown(order.ownerClient, writer);
            }
        }

        void SendDrop(Order order)
        {
            using (var writer = new FastBufferWriter(5, Allocator.Temp))
            {
                writer.WriteValueSafe(downDrop);
                writer.WriteValueSafe(order.id);
                SendDown(order.target, writer);
            }
        }

        void SendDown(ulong client, FastBufferWriter writer)
        {
            if (!CanSend() || client != NetworkManager.ServerClientId && !manager.ConnectedClients.ContainsKey(client)) return;
            messages.SendNamedMessage(downName, client, writer);
        }

        static bool Same(byte[] first, byte[] second)
        {
            if (first.Length != second.Length) return false;
            int difference = 0;
            for (int i = 0; i < first.Length; i++) difference |= first[i] ^ second[i];
            return difference == 0;
        }
    }
}
