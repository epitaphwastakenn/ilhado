using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class GroupManager : NetworkBehaviour
    {
        public float inviteLifetime = 180f;
        public float inviteCooldown = 1.5f;
        public int maxGroupSize = 8;
        public int maxNameLength = 20;

        public NetworkList<GroupInfo> groupList = new NetworkList<GroupInfo>();
        public NetworkList<GroupMember> roster = new NetworkList<GroupMember>();

        readonly Dictionary<int, GroupRecord> groups = new Dictionary<int, GroupRecord>();
        readonly List<GroupInvite> invites = new List<GroupInvite>();
        readonly Dictionary<ulong, float> lastInviteTimes = new Dictionary<ulong, float>();
        readonly Dictionary<int, string> leaderCache = new Dictionary<int, string>();
        readonly Dictionary<int, string> nameCache = new Dictionary<int, string>();
        readonly List<int> localInvites = new List<int>();
        readonly List<string> localInviters = new List<string>();
        readonly List<float> localExpiry = new List<float>();
        readonly List<PlayerAgent> watched = new List<PlayerAgent>();
        int nextGroupId = 1;

        static readonly Color[] memberColors =
        {
            new Color32(110, 225, 110, 255),
            new Color32(95, 190, 255, 255),
            new Color32(255, 165, 85, 255),
            new Color32(220, 140, 255, 255),
            new Color32(255, 225, 95, 255),
            new Color32(95, 230, 210, 255),
            new Color32(255, 130, 170, 255),
            new Color32(200, 205, 255, 255)
        };

        public event Action<int, string> inviteReceived;
        public event Action changed;
        public event Action<string, int> memberGroupChanged;

        public IReadOnlyList<int> pendingInvites => localInvites;

        class GroupRecord
        {
            public int id;
            public string creator;
            public string leader;
            public string name;
            public bool coop;
            public readonly List<string> members = new List<string>();
        }

        struct GroupInvite
        {
            public int groupId;
            public string target;
            public string inviter;
            public float expires;
        }

        public override void OnNetworkSpawn()
        {
            Game.groups = this;
            groupList.OnListChanged += OnGroupListChanged;
            roster.OnListChanged += OnRosterChanged;
            GameEvents.playerAdded += Watch;
            GameEvents.playerRemoved += Unwatch;
            for (int i = 0; i < Game.players.Count; i++) Watch(Game.players[i]);
            RebuildNameCache();
        }

        public override void OnNetworkDespawn()
        {
            groupList.OnListChanged -= OnGroupListChanged;
            roster.OnListChanged -= OnRosterChanged;
            GameEvents.playerAdded -= Watch;
            GameEvents.playerRemoved -= Unwatch;
            for (int i = 0; i < watched.Count; i++)
            {
                if (watched[i] != null) watched[i].groupId.OnValueChanged -= OnMemberGroupChanged;
            }
            watched.Clear();
            if (Game.groups == this) Game.groups = null;
            groups.Clear();
            invites.Clear();
            lastInviteTimes.Clear();
            nameCache.Clear();
            leaderCache.Clear();
            localInvites.Clear();
            localInviters.Clear();
            localExpiry.Clear();
        }

        void Update()
        {
            if (!IsSpawned || localInvites.Count == 0) return;
            float now = Time.unscaledTime;
            bool removed = false;
            for (int i = localInvites.Count - 1; i >= 0; i--)
            {
                if (now < localExpiry[i]) continue;
                RemoveLocalAt(i);
                removed = true;
            }
            if (removed) changed?.Invoke();
        }

        public static bool isCoop => Game.world != null && Game.world.IsSpawned && Game.world.coop.Value;

        public bool AreAllies(PlayerAgent a, PlayerAgent b)
        {
            if (a == null || b == null) return false;
            if (a == b || isCoop) return true;
            int group = a.groupId.Value;
            return group != 0 && group == b.groupId.Value;
        }

        public bool IsAllyOf(string ownerName, int ownerGroup, PlayerAgent player)
        {
            if (player == null) return false;
            if (isCoop) return true;
            if (!string.IsNullOrEmpty(ownerName) && NetText.SameName(player.displayName, ownerName)) return true;
            return ownerGroup != 0 && player.groupId.Value == ownerGroup;
        }

        public string GroupName(int id)
        {
            if (id <= 0) return "Sem grupo";
            if (nameCache.TryGetValue(id, out string name)) return name;
            return "Grupo " + id;
        }

        public string LeaderOf(int id) => id > 0 && leaderCache.TryGetValue(id, out string leader) ? leader : string.Empty;

        public bool IsLeader(PlayerAgent player) => player != null && player.groupId.Value != 0 && NetText.SameName(LeaderOf(player.groupId.Value), player.displayName);

        public int CopyMembers(int groupId, List<string> results)
        {
            results.Clear();
            if (groupId <= 0) return 0;
            for (int i = 0; i < roster.Count; i++)
            {
                GroupMember member = roster[i];
                if (member.groupId == groupId) results.Add(member.name.ToString());
            }
            return results.Count;
        }

        public Color ColorOf(PlayerAgent player)
        {
            if (player == null) return UiTheme.good;
            int groupId = player.groupId.Value;
            int index = 0;
            for (int i = 0; i < roster.Count; i++)
            {
                GroupMember member = roster[i];
                if (member.groupId != groupId) continue;
                if (member.name.Equals(player.playerName.Value)) break;
                index++;
            }
            return memberColors[index % memberColors.Length];
        }

        public string PendingInviter(int groupId)
        {
            int index = localInvites.IndexOf(groupId);
            return index >= 0 ? localInviters[index] : string.Empty;
        }

        public float PendingSecondsLeft(int groupId)
        {
            int index = localInvites.IndexOf(groupId);
            return index >= 0 ? Mathf.Max(0f, localExpiry[index] - Time.unscaledTime) : 0f;
        }

        public int MemberCount(int groupId)
        {
            if (groupId <= 0) return 0;
            int count = 0;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.groupId.Value == groupId) count++;
            }
            return count;
        }

        public void AcceptInvite(int groupId)
        {
            if (IsSpawned) RequestAcceptRpc(groupId);
        }

        public void DeclineInvite(int groupId)
        {
            int index = localInvites.IndexOf(groupId);
            if (index >= 0)
            {
                RemoveLocalAt(index);
                changed?.Invoke();
            }
            if (IsSpawned) RequestDeclineRpc(groupId);
        }

        public void ServerAssign(PlayerAgent player)
        {
            if (!IsServer || player == null) return;
            if (isCoop)
            {
                JoinCoop(player.displayName);
                return;
            }
            int found = FindGroupOf(player.displayName);
            if (player.groupId.Value != found) player.groupId.Value = found;
        }

        public void ServerSetCoop(bool enabled)
        {
            WorldState world = Game.world;
            if (!IsServer || world == null || world.coop.Value == enabled) return;
            world.coop.Value = enabled;
            if (enabled)
            {
                var names = new List<string>();
                foreach (GroupRecord record in groups.Values) names.AddRange(record.members);
                for (int i = 0; i < Game.players.Count; i++)
                {
                    PlayerAgent player = Game.players[i];
                    if (player != null && player.isIdentified) names.Add(player.displayName);
                }
                foreach (string name in names) JoinCoop(name);
            }
            else
            {
                foreach (GroupRecord record in groups.Values) record.coop = false;
            }
            if (Game.chat != null) Game.chat.ServerAnnounce(enabled ? "Co-op LIGADO: todos os jogadores estão no mesmo grupo." : "Co-op desligado: cada um escolhe o próprio grupo (tecla {Group}).");
        }

        void JoinCoop(string playerName)
        {
            GroupRecord record = null;
            foreach (GroupRecord candidate in groups.Values)
            {
                if (candidate.coop) record = candidate;
            }
            if (record == null) record = NewRecord(playerName, true);
            int previous = FindGroupOf(playerName);
            if (previous != 0 && previous != record.id) Detach(playerName, previous);
            if (IndexOfMember(record, playerName) < 0) AddMember(record, playerName);
            PlayerAgent player = Game.FindPlayerByName(playerName);
            if (player != null && player.groupId.Value != record.id) player.groupId.Value = record.id;
            if (previous != record.id) memberGroupChanged?.Invoke(playerName, record.id);
        }

        public GroupSave[] Capture()
        {
            var result = new GroupSave[groups.Count];
            int index = 0;
            foreach (KeyValuePair<int, GroupRecord> pair in groups)
            {
                var save = new GroupSave { id = pair.Key, creator = pair.Value.creator, leader = pair.Value.leader, name = pair.Value.name, coop = pair.Value.coop };
                save.members.AddRange(pair.Value.members);
                result[index++] = save;
            }
            return result;
        }

        public void Restore(GroupSave[] saves)
        {
            if (!IsServer) return;
            groups.Clear();
            invites.Clear();
            groupList.Clear();
            roster.Clear();
            nextGroupId = 1;
            if (saves != null)
            {
                foreach (GroupSave save in saves)
                {
                    if (save == null || save.id <= 0 || groups.ContainsKey(save.id) || save.members == null) continue;
                    var record = new GroupRecord { id = save.id, creator = string.IsNullOrEmpty(save.creator) ? "?" : save.creator, name = save.name, coop = save.coop };
                    foreach (string member in save.members)
                    {
                        if (!string.IsNullOrWhiteSpace(member) && IndexOfMember(record, member) < 0) record.members.Add(member.Trim());
                    }
                    if (record.members.Count == 0) continue;
                    record.leader = IndexOfMember(record, save.leader) >= 0 ? save.leader : IndexOfMember(record, record.creator) >= 0 ? record.creator : record.members[0];
                    groups.Add(record.id, record);
                    groupList.Add(InfoOf(record));
                    foreach (string member in record.members) roster.Add(new GroupMember { groupId = record.id, name = NetText.ToFixed32(member) });
                    nextGroupId = Mathf.Max(nextGroupId, record.id + 1);
                }
            }
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isIdentified) ServerAssign(player);
            }
        }

        [Rpc(SendTo.Server)]
        public void RequestCreateGroupRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Sender(rpcParams);
            if (player == null) return;
            int current = player.groupId.Value;
            if (current != 0 && groups.ContainsKey(current))
            {
                Notify(player, "Você já está em um grupo.", UiTheme.bad);
                return;
            }
            CreateGroup(player);
            Notify(player, "Grupo criado! Aperte {Group} e convide seus amigos pela lista.", UiTheme.good);
        }

        [Rpc(SendTo.Server)]
        public void RequestInviteRpc(ulong targetClientId, RpcParams rpcParams = default)
        {
            PlayerAgent player = Sender(rpcParams);
            if (player == null) return;
            float now = Time.unscaledTime;
            ulong pair = rpcParams.Receive.SenderClientId * 4096ul + targetClientId;
            if (lastInviteTimes.TryGetValue(pair, out float last) && now - last < inviteCooldown) return;
            lastInviteTimes[pair] = now;
            PlayerAgent target = Game.FindPlayer(targetClientId);
            if (target == null || target == player || string.IsNullOrEmpty(target.displayName))
            {
                Notify(player, "Jogador não encontrado.", UiTheme.bad);
                return;
            }
            int groupId = player.groupId.Value;
            if (AreAllies(player, target))
            {
                Notify(player, target.displayName + " já está no seu grupo.", UiTheme.info);
                return;
            }
            if (groupId == 0 || !groups.ContainsKey(groupId)) groupId = CreateGroup(player);
            if (groups[groupId].members.Count >= maxGroupSize)
            {
                Notify(player, "Seu grupo está cheio.", UiTheme.bad);
                return;
            }
            PruneInvites(now);
            int existing = FindInvite(target.displayName, groupId);
            if (existing >= 0) invites.RemoveAt(existing);
            invites.Add(new GroupInvite { groupId = groupId, target = target.displayName, inviter = player.displayName, expires = now + inviteLifetime });
            InviteRpc(groupId, NetText.ToFixed32(player.displayName), RpcTarget.Single(target.OwnerClientId, RpcTargetUse.Temp));
            Notify(player, "Convite enviado para " + target.displayName + ".", UiTheme.info);
        }

        [Rpc(SendTo.Server)]
        public void RequestAcceptRpc(int groupId, RpcParams rpcParams = default)
        {
            PlayerAgent player = Sender(rpcParams);
            if (player == null) return;
            PruneInvites(Time.unscaledTime);
            int index = FindInvite(player.displayName, groupId);
            if (index < 0 || !groups.TryGetValue(groupId, out GroupRecord record))
            {
                if (index >= 0) invites.RemoveAt(index);
                Notify(player, "Esse convite expirou.", UiTheme.bad);
                CloseInvite(player, groupId);
                return;
            }
            invites.RemoveAt(index);
            CloseInvite(player, groupId);
            int previous = player.groupId.Value;
            if (previous == groupId) return;
            if (record.members.Count >= maxGroupSize)
            {
                Notify(player, "O grupo está cheio.", UiTheme.bad);
                return;
            }
            if (previous != 0) LeaveGroup(player, previous);
            if (IndexOfMember(record, player.displayName) < 0) AddMember(record, player.displayName);
            player.groupId.Value = groupId;
            NotifyGroup(groupId, player.displayName + " entrou no grupo.", UiTheme.good);
            memberGroupChanged?.Invoke(player.displayName, groupId);
        }

        [Rpc(SendTo.Server)]
        public void RequestDeclineRpc(int groupId, RpcParams rpcParams = default)
        {
            PlayerAgent player = Sender(rpcParams);
            if (player == null) return;
            int index = FindInvite(player.displayName, groupId);
            if (index < 0) return;
            string inviter = invites[index].inviter;
            invites.RemoveAt(index);
            PlayerAgent inviterPlayer = Game.FindPlayerByName(inviter);
            if (inviterPlayer != null) Notify(inviterPlayer, player.displayName + " recusou o convite.", UiTheme.textDim);
        }

        [Rpc(SendTo.Server)]
        public void RequestLeaveRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Sender(rpcParams);
            if (player == null) return;
            int groupId = player.groupId.Value;
            if (groupId == 0)
            {
                Notify(player, "Você não está em um grupo.", UiTheme.textDim);
                return;
            }
            if (isCoop)
            {
                Notify(player, "Este mundo é co-op: todos ficam no mesmo grupo.", UiTheme.info);
                return;
            }
            LeaveGroup(player, groupId);
            Notify(player, "Você saiu do grupo.", UiTheme.info);
        }

        [Rpc(SendTo.Server)]
        public void RequestKickRpc(FixedString32Bytes target, RpcParams rpcParams = default)
        {
            PlayerAgent player = Sender(rpcParams);
            if (player == null || !groups.TryGetValue(player.groupId.Value, out GroupRecord record)) return;
            string name = target.ToString();
            if (!NetText.SameName(record.leader, player.displayName))
            {
                Notify(player, "Só o líder pode remover alguém do grupo.", UiTheme.bad);
                return;
            }
            if (isCoop)
            {
                Notify(player, "Este mundo é co-op: todos ficam no mesmo grupo.", UiTheme.info);
                return;
            }
            int index = IndexOfMember(record, name);
            if (index < 0 || NetText.SameName(name, player.displayName)) return;
            name = record.members[index];
            Detach(name, record.id);
            PlayerAgent removed = Game.FindPlayerByName(name);
            if (removed != null)
            {
                removed.groupId.Value = 0;
                Notify(removed, "Você foi removido do grupo por " + player.displayName + ".", UiTheme.bad);
            }
            NotifyGroup(record.id, name + " foi removido do grupo.", UiTheme.textDim);
            memberGroupChanged?.Invoke(name, 0);
        }

        [Rpc(SendTo.Server)]
        public void RequestRenameRpc(FixedString32Bytes requested, RpcParams rpcParams = default)
        {
            PlayerAgent player = Sender(rpcParams);
            if (player == null || !groups.TryGetValue(player.groupId.Value, out GroupRecord record)) return;
            if (!NetText.SameName(record.leader, player.displayName))
            {
                Notify(player, "Só o líder pode mudar o nome do grupo.", UiTheme.bad);
                return;
            }
            string name = NetText.Clean(requested.ToString(), maxNameLength);
            if (name == record.name) return;
            record.name = name;
            Publish(record);
            NotifyGroup(record.id, "O grupo agora se chama " + GroupName(record.id) + ".", UiTheme.info);
        }

        [Rpc(SendTo.Server)]
        public void RequestCoopRpc(bool enabled, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId == NetworkManager.ServerClientId) ServerSetCoop(enabled);
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void InviteRpc(int groupId, FixedString32Bytes inviter, RpcParams rpcParams)
        {
            string inviterName = inviter.ToString();
            float expires = Time.unscaledTime + inviteLifetime;
            int index = localInvites.IndexOf(groupId);
            if (index >= 0)
            {
                localInviters[index] = inviterName;
                localExpiry[index] = expires;
            }
            else
            {
                localInvites.Add(groupId);
                localInviters.Add(inviterName);
                localExpiry.Add(expires);
            }
            inviteReceived?.Invoke(groupId, inviterName);
            Sfx.Play(SfxId.Notify);
            changed?.Invoke();
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void InviteClosedRpc(int groupId, RpcParams rpcParams)
        {
            int index = localInvites.IndexOf(groupId);
            if (index < 0) return;
            RemoveLocalAt(index);
            changed?.Invoke();
        }

        int CreateGroup(PlayerAgent creator)
        {
            GroupRecord record = NewRecord(creator.displayName, false);
            AddMember(record, creator.displayName);
            creator.groupId.Value = record.id;
            memberGroupChanged?.Invoke(creator.displayName, record.id);
            return record.id;
        }

        GroupRecord NewRecord(string creator, bool coop)
        {
            while (groups.ContainsKey(nextGroupId)) nextGroupId++;
            int id = nextGroupId++;
            var record = new GroupRecord { id = id, creator = creator, leader = creator, coop = coop, name = coop ? "Equipe co-op" : string.Empty };
            groups.Add(id, record);
            groupList.Add(InfoOf(record));
            return record;
        }

        static GroupInfo InfoOf(GroupRecord record)
        {
            return new GroupInfo { id = record.id, creator = NetText.ToFixed32(record.creator), leader = NetText.ToFixed32(record.leader), name = NetText.ToFixed32(record.name) };
        }

        void Publish(GroupRecord record)
        {
            for (int i = 0; i < groupList.Count; i++)
            {
                if (groupList[i].id == record.id) groupList[i] = InfoOf(record);
            }
        }

        void AddMember(GroupRecord record, string playerName)
        {
            record.members.Add(playerName);
            roster.Add(new GroupMember { groupId = record.id, name = NetText.ToFixed32(playerName) });
        }

        void Detach(string playerName, int groupId)
        {
            for (int i = roster.Count - 1; i >= 0; i--)
            {
                GroupMember member = roster[i];
                if (member.groupId == groupId && NetText.SameName(member.name.ToString(), playerName)) roster.RemoveAt(i);
            }
            if (!groups.TryGetValue(groupId, out GroupRecord record)) return;
            int index = IndexOfMember(record, playerName);
            if (index >= 0) record.members.RemoveAt(index);
            if (record.members.Count == 0)
            {
                DeleteGroup(groupId);
                return;
            }
            if (!NetText.SameName(record.leader, playerName)) return;
            record.leader = record.members[0];
            foreach (string member in record.members)
            {
                if (Game.FindPlayerByName(member) == null) continue;
                record.leader = member;
                break;
            }
            Publish(record);
            PlayerAgent leader = Game.FindPlayerByName(record.leader);
            if (leader != null) Notify(leader, "Agora você é o líder do grupo.", UiTheme.accent);
        }

        void LeaveGroup(PlayerAgent player, int groupId)
        {
            player.groupId.Value = 0;
            Detach(player.displayName, groupId);
            NotifyGroup(groupId, player.displayName + " saiu do grupo.", UiTheme.textDim);
            memberGroupChanged?.Invoke(player.displayName, 0);
        }

        void DeleteGroup(int groupId)
        {
            groups.Remove(groupId);
            for (int i = groupList.Count - 1; i >= 0; i--)
            {
                if (groupList[i].id == groupId) groupList.RemoveAt(i);
            }
            for (int i = invites.Count - 1; i >= 0; i--)
            {
                if (invites[i].groupId == groupId) invites.RemoveAt(i);
            }
        }

        public int GroupOf(string playerName) => FindGroupOf(playerName);

        int FindGroupOf(string playerName)
        {
            if (string.IsNullOrEmpty(playerName)) return 0;
            foreach (KeyValuePair<int, GroupRecord> pair in groups)
            {
                if (IndexOfMember(pair.Value, playerName) >= 0) return pair.Key;
            }
            return 0;
        }

        static int IndexOfMember(GroupRecord record, string playerName)
        {
            for (int i = 0; i < record.members.Count; i++)
            {
                if (NetText.SameName(record.members[i], playerName)) return i;
            }
            return -1;
        }

        int FindInvite(string target, int groupId)
        {
            for (int i = 0; i < invites.Count; i++)
            {
                if (invites[i].groupId == groupId && NetText.SameName(invites[i].target, target)) return i;
            }
            return -1;
        }

        void PruneInvites(float now)
        {
            for (int i = invites.Count - 1; i >= 0; i--)
            {
                if (invites[i].expires <= now) invites.RemoveAt(i);
            }
        }

        void CloseInvite(PlayerAgent player, int groupId)
        {
            if (player == null || !IsSpawned) return;
            InviteClosedRpc(groupId, RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Temp));
        }

        void NotifyGroup(int groupId, string text, Color color)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent member = Game.players[i];
                if (member != null && member.groupId.Value == groupId) Notify(member, text, color);
            }
        }

        static PlayerAgent Sender(RpcParams rpcParams)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            return player != null && !string.IsNullOrEmpty(player.displayName) ? player : null;
        }

        static void Notify(PlayerAgent player, string text, Color color)
        {
            if (Game.chat != null && player != null) Game.chat.ServerNotify(player.OwnerClientId, text, color);
        }

        void RemoveLocalAt(int index)
        {
            localInvites.RemoveAt(index);
            localInviters.RemoveAt(index);
            localExpiry.RemoveAt(index);
        }

        void OnGroupListChanged(NetworkListEvent<GroupInfo> change)
        {
            RebuildNameCache();
            changed?.Invoke();
        }

        void OnRosterChanged(NetworkListEvent<GroupMember> change)
        {
            changed?.Invoke();
        }

        void Watch(PlayerAgent player)
        {
            if (player == null || watched.Contains(player)) return;
            watched.Add(player);
            player.groupId.OnValueChanged += OnMemberGroupChanged;
            changed?.Invoke();
        }

        void Unwatch(PlayerAgent player)
        {
            if (player == null) return;
            int index = watched.IndexOf(player);
            if (index < 0) return;
            watched.RemoveAt(index);
            player.groupId.OnValueChanged -= OnMemberGroupChanged;
            changed?.Invoke();
        }

        void OnMemberGroupChanged(int previous, int current)
        {
            changed?.Invoke();
        }

        void RebuildNameCache()
        {
            nameCache.Clear();
            leaderCache.Clear();
            for (int i = 0; i < groupList.Count; i++)
            {
                GroupInfo info = groupList[i];
                nameCache[info.id] = info.name.Length > 0 ? info.name.ToString() : "Grupo de " + info.leader.ToString();
                leaderCache[info.id] = info.leader.ToString();
            }
        }
    }
}
