using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct MapMark : INetworkSerializable
    {
        public int id;
        public FixedString32Bytes owner;
        public FixedString64Bytes name;
        public Vector3 position;
        public byte icon;
        public byte color;
        public bool shared;
        public bool mine;
        public float until;

        public bool isQuick => until > 0f;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref id);
            serializer.SerializeValue(ref owner);
            serializer.SerializeValue(ref name);
            serializer.SerializeValue(ref position);
            serializer.SerializeValue(ref icon);
            serializer.SerializeValue(ref color);
            serializer.SerializeValue(ref shared);
            serializer.SerializeValue(ref mine);
            serializer.SerializeValue(ref until);
        }
    }

    [Serializable]
    public class MarkSave
    {
        public int id;
        public string owner;
        public string name;
        public Vector3 position;
        public int icon;
        public int color;
        public bool shared;
    }

    [NoAutoStaticsCleanup]
    public class MapMarks : NetworkBehaviour
    {
        public class View
        {
            public MapMark data;
            public string owner;
            public string name;
            public string title;
            public float seenAt;

            public int id => data.id;
            public Vector3 position => data.position;
            public bool isQuick => data.isQuick;
            public bool mine => data.mine;
        }

        class Record
        {
            public MapMark data;
            public string owner;
        }

        class Client
        {
            public ulong id;
            public int seal;
            public int edition;
            public int group;
            public bool coop;
            public bool served;
            public float credit = burst;
            public float creditAt;
        }

        public const int limit = 20;
        public const int nameLength = 20;
        public const float quickLife = 60f;
        const int batchSize = 8;
        const float serveStep = 0.1f;
        const float burst = 6f;
        const float refill = 4f;
        const float skyRoom = 600f;
        const string followKey = "Ilhado.MapMark.";

        readonly List<Record> marks = new List<Record>();
        readonly List<Client> clients = new List<Client>();
        readonly List<MapMark> chosen = new List<MapMark>();
        readonly List<MapMark> incoming = new List<MapMark>();
        readonly List<View> views = new List<View>();
        readonly List<View> previous = new List<View>();
        GroupManager groups;
        int nextId = 1;
        int edition;
        float nextServe;
        bool subscribed;
        bool received;
        int followed;
        string followWorld;
        int followNewestAfter = int.MaxValue;

        public static MapMarks instance { get; private set; }

        public event Action changed;
        public IReadOnlyList<View> visible => views;
        public int version { get; private set; }
        public int followedId => followed;
        public int storedCount => marks.Count;
        public float clock => IsSpawned && NetworkManager != null ? (float)NetworkManager.ServerTime.Time : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public override void OnNetworkSpawn()
        {
            instance = this;
            if (!IsServer) return;
            groups = Game.groups;
            if (groups != null) groups.memberGroupChanged += GroupChanged;
            if (Game.save == null) return;
            Game.save.capturing += Capture;
            Game.save.restored += Restore;
            Game.save.playerRenamed += Rename;
            subscribed = true;
        }

        public override void OnNetworkDespawn()
        {
            if (subscribed && Game.save != null)
            {
                Game.save.capturing -= Capture;
                Game.save.restored -= Restore;
                Game.save.playerRenamed -= Rename;
            }
            subscribed = false;
            if (groups != null) groups.memberGroupChanged -= GroupChanged;
            groups = null;
            marks.Clear();
            clients.Clear();
            incoming.Clear();
            views.Clear();
            received = false;
            followed = 0;
            followWorld = null;
            followNewestAfter = int.MaxValue;
            nextId = 1;
            if (instance == this) instance = null;
            Announce();
        }

        void Update()
        {
            if (!IsSpawned) return;
            float now = clock;
            bool expired = false;
            for (int i = views.Count - 1; i >= 0; i--)
            {
                if (!views[i].isQuick || views[i].data.until > now) continue;
                views.RemoveAt(i);
                expired = true;
            }
            if (expired) Announce();
            if (!IsServer) return;
            for (int i = marks.Count - 1; i >= 0; i--) if (marks[i].data.isQuick && marks[i].data.until <= now) marks.RemoveAt(i);
            if (Time.unscaledTime < nextServe) return;
            nextServe = Time.unscaledTime + serveStep;
            Serve();
        }

        public View Find(int id)
        {
            for (int i = 0; i < views.Count; i++) if (views[i].id == id) return views[i];
            return null;
        }

        public int CountMine()
        {
            int count = 0;
            for (int i = 0; i < views.Count; i++) if (views[i].mine && !views[i].isQuick) count++;
            return count;
        }

        public void Place(Vector3 position, string title, int icon, int color, bool shared, bool follow = false)
        {
            if (!IsSpawned) return;
            if (follow) followNewestAfter = NewestMine();
            PlaceRpc(position, NetText.ToFixed64(NetText.Clean(title, nameLength)), (byte)icon, (byte)color, shared);
        }

        public void Edit(int id, string title, int icon, int color, bool shared)
        {
            if (IsSpawned) EditRpc(id, NetText.ToFixed64(NetText.Clean(title, nameLength)), (byte)icon, (byte)color, shared);
        }

        public void Remove(int id)
        {
            if (IsSpawned) RemoveRpc(id);
        }

        public void Point(Vector3 position)
        {
            if (IsSpawned) PointRpc(position);
        }

        public void Follow(int id)
        {
            followNewestAfter = int.MaxValue;
            SetFollowed(followed == id ? 0 : id);
            Announce();
        }

        void SetFollowed(int id)
        {
            followed = id;
            if (string.IsNullOrEmpty(followWorld)) return;
            if (id != 0) Prefs.SetInt(followKey + followWorld, id);
            else Prefs.DeleteKey(followKey + followWorld);
        }

        int NewestMine()
        {
            int newest = 0;
            for (int i = 0; i < views.Count; i++) if (views[i].mine) newest = Mathf.Max(newest, views[i].id);
            return newest;
        }

        [Rpc(SendTo.Server)]
        void PlaceRpc(Vector3 position, FixedString64Bytes title, byte icon, byte color, bool shared, RpcParams rpcParams = default)
        {
            PlayerAgent player = Sender(rpcParams);
            if (player == null || !TryPosition(ref position)) return;
            int owned = 0;
            for (int i = 0; i < marks.Count; i++) if (!marks[i].data.isQuick && NetText.SameName(marks[i].owner, player.displayName)) owned++;
            if (owned >= limit)
            {
                if (Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, "Você já tem " + limit + " marcações. Apague uma para criar outra.", UiTheme.bad);
                return;
            }
            Store(Dress(new MapMark { id = nextId++, position = position }, title, icon, color, shared), player.displayName);
        }

        [Rpc(SendTo.Server)]
        void EditRpc(int id, FixedString64Bytes title, byte icon, byte color, bool shared, RpcParams rpcParams = default)
        {
            int index = OwnedBy(Sender(rpcParams), id);
            if (index < 0) return;
            marks[index].data = Dress(marks[index].data, title, icon, color, shared);
            edition++;
        }

        [Rpc(SendTo.Server)]
        void RemoveRpc(int id, RpcParams rpcParams = default)
        {
            int index = OwnedBy(Sender(rpcParams), id);
            if (index < 0) return;
            marks.RemoveAt(index);
            edition++;
        }

        [Rpc(SendTo.Server)]
        void PointRpc(Vector3 position, RpcParams rpcParams = default)
        {
            PlayerAgent player = Sender(rpcParams);
            if (player == null || !player.isAlive || !TryPosition(ref position)) return;
            for (int i = marks.Count - 1; i >= 0; i--) if (marks[i].data.isQuick && NetText.SameName(marks[i].owner, player.displayName)) marks.RemoveAt(i);
            Store(new MapMark { id = nextId++, position = position, icon = (byte)MarkStyle.alertIcon, shared = true, until = clock + quickLife }, player.displayName);
        }

        void Store(MapMark mark, string owner)
        {
            mark.owner = NetText.ToFixed32(owner);
            marks.Add(new Record { data = mark, owner = mark.owner.ToString() });
            edition++;
        }

        void GroupChanged(string member, int group) => edition++;

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void ShowRpc(MapMark[] batch, bool first, bool last, RpcParams rpcParams)
        {
            if (first) incoming.Clear();
            incoming.AddRange(batch);
            if (last) Apply();
        }

        static MapMark Dress(MapMark mark, FixedString64Bytes title, byte icon, byte color, bool shared)
        {
            mark.name = NetText.ToFixed64(NetText.Clean(title.ToString(), nameLength));
            mark.icon = (byte)Mathf.Clamp(icon, 0, MarkStyle.iconCount - 1);
            mark.color = (byte)Mathf.Clamp(color, 0, MarkStyle.colorCount - 1);
            mark.shared = shared;
            return mark;
        }

        PlayerAgent Sender(RpcParams rpcParams)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isIdentified) return null;
            Client client = ClientOf(player.OwnerClientId);
            float now = Time.unscaledTime;
            client.credit = Mathf.Min(burst, client.credit + (now - client.creditAt) * refill);
            client.creditAt = now;
            if (client.credit < 1f) return null;
            client.credit -= 1f;
            return player;
        }

        int OwnedBy(PlayerAgent player, int id)
        {
            if (player == null) return -1;
            for (int i = 0; i < marks.Count; i++) if (marks[i].data.id == id && !marks[i].data.isQuick) return NetText.SameName(marks[i].owner, player.displayName) ? i : -1;
            return -1;
        }

        Client ClientOf(ulong id)
        {
            for (int i = 0; i < clients.Count; i++) if (clients[i].id == id) return clients[i];
            var created = new Client { id = id, creditAt = Time.unscaledTime };
            clients.Add(created);
            return created;
        }

        static bool TryPosition(ref Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || !float.IsFinite(position.x) || !float.IsFinite(position.y) || !float.IsFinite(position.z)) return false;
            float half = terrain.mapWorldSize * 0.5f;
            position.x = Mathf.Clamp(position.x, -half, half);
            position.z = Mathf.Clamp(position.z, -half, half);
            float floor = Mathf.Min(terrain.GetHeight(position.x, position.z), terrain.SurfaceHeight(position.x, position.z));
            position.y = Mathf.Clamp(position.y, floor - 1f, floor + skyRoom);
            return true;
        }

        public static Vector3 Ground(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            position.y = Mathf.Max(terrain.SurfaceHeight(position.x, position.z), terrain.WaterLevelAt(position.x, position.z));
            return position;
        }

        void Serve()
        {
            for (int i = clients.Count - 1; i >= 0; i--) if (Game.FindPlayer(clients[i].id) == null) clients.RemoveAt(i);
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned || !player.isIdentified) continue;
                Client client = ClientOf(player.OwnerClientId);
                int group = player.groupId.Value;
                bool coop = GroupManager.isCoop;
                if (client.served && client.edition == edition && client.group == group && client.coop == coop) continue;
                client.edition = edition;
                client.group = group;
                client.coop = coop;
                int seal = Choose(player);
                if (client.served && client.seal == seal) continue;
                client.served = true;
                client.seal = seal;
                Send(player.OwnerClientId);
            }
        }

        int Choose(PlayerAgent player)
        {
            chosen.Clear();
            int seal = 17;
            for (int i = 0; i < marks.Count; i++)
            {
                MapMark mark = marks[i].data;
                string owner = marks[i].owner;
                mark.mine = NetText.SameName(owner, player.displayName);
                if (!mark.mine && (!mark.shared || groups == null || !groups.IsAllyOf(owner, groups.GroupOf(owner), player))) continue;
                chosen.Add(mark);
                seal = unchecked((((seal * 31 + mark.id) * 31 + mark.icon) * 31 + mark.color) * 31 + mark.name.GetHashCode() + mark.owner.GetHashCode() * 7 + (mark.shared ? 1 : 0));
            }
            return seal;
        }

        void Send(ulong clientId)
        {
            int start = 0;
            do
            {
                var batch = new MapMark[Mathf.Min(batchSize, chosen.Count - start)];
                chosen.CopyTo(start, batch, 0, batch.Length);
                ShowRpc(batch, start == 0, start + batch.Length >= chosen.Count, RpcTarget.Single(clientId, RpcTargetUse.Temp));
                start += batch.Length;
            }
            while (start < chosen.Count);
        }

        static string QuickNotice(View view)
        {
            if (view.mine) return "Lugar marcado no mapa.";
            PlayerAgent local = Game.localPlayer;
            string away = local != null ? " a " + Mathf.RoundToInt(Vector3.Distance(local.transform.position, view.position)) + " m" : string.Empty;
            return view.owner + " marcou um lugar" + away + ". Veja no mapa e na bússola.";
        }

        void Apply()
        {
            previous.Clear();
            previous.AddRange(views);
            views.Clear();
            for (int i = 0; i < incoming.Count; i++)
            {
                MapMark data = incoming[i];
                View known = null;
                for (int k = 0; k < previous.Count && known == null; k++) if (previous[k].id == data.id) known = previous[k];
                View view = known ?? new View { seenAt = Time.unscaledTime };
                view.data = data;
                view.owner = data.owner.ToString();
                view.name = data.name.ToString();
                view.title = data.isQuick ? view.owner : view.name.Length > 0 ? view.name : MarkStyle.IconName(data.icon);
                views.Add(view);
                if (known != null || !received) continue;
                if (data.isQuick || view.mine) Sfx.Play(SfxId.MapMark, view.mine ? 0.7f : 1f, data.isQuick ? 1f : 1.1f);
                if (data.isQuick) GameEvents.Notify(QuickNotice(view), MarkStyle.quickColor);
                if (!view.mine || data.isQuick || data.id <= followNewestAfter) continue;
                followNewestAfter = int.MaxValue;
                SetFollowed(data.id);
            }
            if (followWorld == null && Game.world != null)
            {
                followWorld = Game.world.worldKey.Value.ToString();
                followed = Prefs.GetInt(followKey + followWorld);
            }
            else if (followed != 0 && Find(followed) == null)
            {
                for (int i = 0; i < previous.Count; i++)
                {
                    if (previous[i].id != followed) continue;
                    SetFollowed(0);
                    break;
                }
            }
            received = true;
            Announce();
        }

        void Announce()
        {
            version++;
            changed?.Invoke();
        }

        void Capture(WorldSave save)
        {
            save.marks.Clear();
            for (int i = 0; i < marks.Count; i++)
            {
                MapMark mark = marks[i].data;
                if (!mark.isQuick) save.marks.Add(new MarkSave { id = mark.id, owner = marks[i].owner, name = mark.name.ToString(), position = mark.position, icon = mark.icon, color = mark.color, shared = mark.shared });
            }
        }

        void Restore(WorldSave save)
        {
            if (!IsServer) return;
            marks.Clear();
            nextId = 1;
            for (int i = 0; i < save.marks.Count; i++)
            {
                MarkSave stored = save.marks[i];
                Vector3 position = stored.position;
                if (!TryPosition(ref position)) continue;
                Store(Dress(new MapMark { id = stored.id, position = position }, NetText.ToFixed64(stored.name), (byte)Mathf.Clamp(stored.icon, 0, 255), (byte)Mathf.Clamp(stored.color, 0, 255), stored.shared), stored.owner);
                nextId = Mathf.Max(nextId, stored.id + 1);
            }
        }

        void Rename(string old, string next)
        {
            for (int i = 0; i < marks.Count; i++)
            {
                if (!NetText.SameName(marks[i].owner, old)) continue;
                marks[i].data.owner = NetText.ToFixed32(next);
                marks[i].owner = marks[i].data.owner.ToString();
            }
            edition++;
        }
    }
}
