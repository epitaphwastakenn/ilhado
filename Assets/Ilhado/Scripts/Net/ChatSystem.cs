using System;
using System.Collections.Generic;
using System.Text;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class ChatSystem : NetworkBehaviour
    {
        public const int maxMessageLength = 160;

        public int historySize = 12;
        public int spamBurst = 5;
        public float spamRefillSeconds = 0.8f;

        readonly List<ChatEntry> history = new List<ChatEntry>();
        readonly Dictionary<ulong, SpamBucket> spam = new Dictionary<ulong, SpamBucket>();
        readonly List<ulong> targets = new List<ulong>();

        struct SpamBucket
        {
            public float tokens;
            public float updated;
        }

        public override void OnNetworkSpawn()
        {
            Game.chat = this;
        }

        public override void OnNetworkDespawn()
        {
            if (Game.chat == this) Game.chat = null;
            history.Clear();
            spam.Clear();
        }

        public void Send(string text, ChatChannel channel)
        {
            if (!IsSpawned || string.IsNullOrWhiteSpace(text)) return;
            string clean = NetText.Clean(text, maxMessageLength);
            if (clean.Length == 0) return;
            SendRpc(NetText.ToFixed512(clean), channel == ChatChannel.Group ? ChatChannel.Group : ChatChannel.Global);
        }

        public void ServerAnnounce(string text)
        {
            if (!IsServer || !IsSpawned || string.IsNullOrEmpty(text)) return;
            var entry = new ChatEntry { sender = default, text = NetText.ToFixed512(text), channel = ChatChannel.System };
            Remember(entry);
            Debug.Log("[Chat] " + text);
            ReceiveRpc(entry, RpcTarget.ClientsAndHost);
        }

        public void ServerKillFeed(KillFeedEntry entry)
        {
            if (!IsServer || !IsSpawned) return;
            Debug.Log("[Abate] " + entry.killer + " -> " + entry.victim);
            KillFeedRpc(entry);
        }

        public void ServerNotify(ulong clientId, string text, Color color)
        {
            if (!IsServer || !IsSpawned || clientId == DamageInfo.noClient || string.IsNullOrEmpty(text)) return;
            if (!NetworkManager.ConnectedClients.ContainsKey(clientId)) return;
            NotifyRpc(NetText.ToFixed512(text), color, RpcTarget.Single(clientId, RpcTargetUse.Temp));
        }

        public void ServerSendHistory(ulong clientId)
        {
            if (!IsServer || !IsSpawned || history.Count == 0) return;
            if (!NetworkManager.ConnectedClients.ContainsKey(clientId)) return;
            for (int i = 0; i < history.Count; i++) ReceiveRpc(history[i], RpcTarget.Single(clientId, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.Server)]
        void SendRpc(FixedString512Bytes text, ChatChannel channel, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent player = Game.FindPlayer(sender);
            if (player == null || string.IsNullOrEmpty(player.displayName)) return;
            string message = NetText.Clean(text.ToString(), maxMessageLength);
            if (message.Length == 0) return;
            if (!Allow(sender))
            {
                ServerNotify(sender, "Calma! Você está mandando mensagens rápido demais.", UiTheme.bad);
                return;
            }
            if (message[0] == '/')
            {
                HandleCommand(player, message);
                return;
            }
            Broadcast(player, message, channel == ChatChannel.Group ? ChatChannel.Group : ChatChannel.Global);
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void ReceiveRpc(ChatEntry entry, RpcParams rpcParams)
        {
            GameEvents.RaiseChatReceived(entry);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void KillFeedRpc(KillFeedEntry entry)
        {
            GameEvents.RaiseKillFeed(entry);
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void NotifyRpc(FixedString512Bytes text, Color color, RpcParams rpcParams)
        {
            GameEvents.Notify(GameInput.FillKeys(text.ToString()), color);
        }

        void Broadcast(PlayerAgent player, string message, ChatChannel channel)
        {
            var entry = new ChatEntry { sender = NetText.ToFixed64(player.displayName), text = NetText.ToFixed512(message), channel = channel };
            if (channel != ChatChannel.Group)
            {
                Remember(entry);
                Debug.Log("[Chat] " + player.displayName + ": " + message);
                ReceiveRpc(entry, RpcTarget.ClientsAndHost);
                return;
            }
            int groupId = player.groupId.Value;
            if (groupId == 0)
            {
                ServerNotify(player.OwnerClientId, "Você não está em um grupo. Aperte {Group} para convidar alguém.", UiTheme.bad);
                return;
            }
            targets.Clear();
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent member = Game.players[i];
                if (member != null && member.IsSpawned && member.groupId.Value == groupId) targets.Add(member.OwnerClientId);
            }
            if (targets.Count == 0) return;
            Debug.Log("[Chat/Grupo " + groupId + "] " + player.displayName + ": " + message);
            ReceiveRpc(entry, RpcTarget.Group(targets, RpcTargetUse.Temp));
        }

        void HandleCommand(PlayerAgent player, string message)
        {
            ulong sender = player.OwnerClientId;
            string body = message.Substring(1).Trim();
            int space = body.IndexOf(' ');
            string command = (space < 0 ? body : body.Substring(0, space)).ToLowerInvariant();
            string argument = space < 0 ? string.Empty : body.Substring(space + 1).Trim();
            bool host = IsHost && sender == NetworkManager.ServerClientId;
            switch (command)
            {
                case "ajuda":
                case "help":
                case "?":
                    SendHelp(sender, host);
                    break;
                case "online":
                case "jogadores":
                    SendOnline(sender);
                    break;
                case "g":
                case "grupo":
                    if (argument.Length > 0) Broadcast(player, argument, ChatChannel.Group);
                    else ServerNotify(sender, "Use /g <mensagem> para falar só com o seu grupo.", UiTheme.textDim);
                    break;
                case "pvp":
                    if (!RequireHost(sender, host) || Game.world == null) break;
                    Game.world.SetPvp(!Game.world.pvp.Value);
                    break;
                case "coop":
                    if (!RequireHost(sender, host) || Game.world == null || Game.groups == null) break;
                    Game.groups.ServerSetCoop(!Game.world.coop.Value);
                    break;
                case "noite":
                    if (AdminSystem.instance != null) AdminSystem.instance.ServerRun(player, AdminAction.Night, string.Empty, 1, sender);
                    break;
                case "dia":
                    if (AdminSystem.instance != null) AdminSystem.instance.ServerRun(player, AdminAction.Day, string.Empty, 1, sender);
                    break;
                case "clima":
                    ForceWeather(player, argument);
                    break;
                case "admin":
                    if (RequireHost(sender, host)) ToggleAdmin(player, argument);
                    break;
                case "salvar":
                    if (!RequireHost(sender, host) || Game.save == null) break;
                    if (Game.save.SaveSilently()) ServerAnnounce("Mundo salvo pelo host.");
                    else ServerNotify(sender, "Falha ao salvar: " + Game.save.lastError, UiTheme.bad);
                    break;
                case "perfis":
                    if (RequireHost(sender, host) && Game.save != null) ServerNotify(sender, Game.save.DescribeProfiles(), UiTheme.info);
                    break;
                case "devolver":
                    if (RequireHost(sender, host) && Game.save != null) GiveBack(sender, argument);
                    break;
                case "expulsar":
                case "kick":
                    if (RequireHost(sender, host)) Kick(sender, argument);
                    break;
                default:
                    ServerNotify(sender, "Comando desconhecido: /" + command + ". Use /ajuda.", UiTheme.bad);
                    break;
            }
        }

        void ToggleAdmin(PlayerAgent player, string targetName)
        {
            PlayerAgent target = string.IsNullOrEmpty(targetName) ? null : FindByName(targetName);
            if (target == null)
            {
                ServerNotify(player.OwnerClientId, "Use /admin <nome de quem está online> para dar ou tirar o painel.", UiTheme.textDim);
                return;
            }
            if (AdminSystem.instance != null) AdminSystem.instance.ServerRun(player, AdminAction.Grant, string.Empty, 1, target.OwnerClientId);
        }

        void ForceWeather(PlayerAgent player, string argument)
        {
            if (AdminSystem.IsAdmin(player) && !WeatherPlan.TryParse(argument, out _))
            {
                ServerNotify(player.OwnerClientId, "Use /clima com: chuva, tempestade, neve, nevasca, areia, calor, neblina, tornado ou limpo.", UiTheme.info);
                return;
            }
            if (AdminSystem.instance != null) AdminSystem.instance.ServerRun(player, AdminAction.Weather, argument, 1, player.OwnerClientId);
        }

        bool RequireHost(ulong sender, bool host)
        {
            if (host) return true;
            ServerNotify(sender, "Só o host pode usar esse comando.", UiTheme.bad);
            return false;
        }

        void SendHelp(ulong sender, bool host)
        {
            var builder = new StringBuilder("Comandos: /ajuda · /online · /g <mensagem> (grupo)");
            if (host || AdminSystem.IsAdmin(Game.FindPlayer(sender))) builder.Append("\nAdmin: F1 (painel) · /noite · /dia · /clima <tipo>");
            if (host) builder.Append("\nHost: /admin <nome> (dá ou tira o painel) · /pvp (liga/desliga) · /coop (todos no mesmo grupo) · /salvar · /expulsar <nome> · /perfis (progressos salvos) · /devolver <nome salvo> <jogador> (devolve o progresso de quem trocou de nome)");
            ServerNotify(sender, builder.ToString(), UiTheme.info);
        }

        void SendOnline(ulong sender)
        {
            var builder = new StringBuilder();
            int count = 0;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || string.IsNullOrEmpty(player.displayName)) continue;
                builder.Append(count == 0 ? string.Empty : ", ").Append(player.displayName);
                count++;
            }
            ServerNotify(sender, "Online (" + count + "): " + builder, UiTheme.info);
        }

        void GiveBack(ulong sender, string argument)
        {
            for (int split = argument.LastIndexOf(' '); split > 0; split = argument.LastIndexOf(' ', split - 1))
            {
                PlayerAgent target = FindByName(argument.Substring(split + 1).Trim(' ', '"'));
                string saved = argument.Substring(0, split).Trim(' ', '"');
                if (target == null || !Game.save.HasRecord(saved)) continue;
                ServerNotify(sender, Game.save.ServerGiveBack(saved, target), UiTheme.info);
                return;
            }
            ServerNotify(sender, "Use /devolver <nome salvo> <jogador online>. A lista de nomes salvos está em /perfis.", UiTheme.textDim);
        }

        void Kick(ulong sender, string targetName)
        {
            if (string.IsNullOrEmpty(targetName))
            {
                ServerNotify(sender, "Use /expulsar <nome>.", UiTheme.textDim);
                return;
            }
            PlayerAgent target = FindByName(targetName);
            if (target == null)
            {
                ServerNotify(sender, "Ninguém chamado \"" + targetName + "\" está online.", UiTheme.bad);
                return;
            }
            if (target.OwnerClientId == NetworkManager.ServerClientId)
            {
                ServerNotify(sender, "Você não pode expulsar a si mesmo.", UiTheme.bad);
                return;
            }
            string name = target.displayName;
            NetworkManager.DisconnectClient(target.OwnerClientId, NetText.reasonMarker + "Você foi expulso pelo host.");
            ServerAnnounce(name + " foi expulso pelo host.");
        }

        static PlayerAgent FindByName(string name)
        {
            PlayerAgent prefix = null;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || string.IsNullOrEmpty(player.displayName)) continue;
                if (NetText.SameName(player.displayName, name)) return player;
                if (prefix == null && player.displayName.StartsWith(name, StringComparison.OrdinalIgnoreCase)) prefix = player;
            }
            return prefix;
        }

        bool Allow(ulong sender)
        {
            float now = Time.unscaledTime;
            float burst = Mathf.Max(1, spamBurst);
            if (!spam.TryGetValue(sender, out SpamBucket bucket)) bucket = new SpamBucket { tokens = burst, updated = now };
            bucket.tokens = Mathf.Min(burst, bucket.tokens + (now - bucket.updated) / Mathf.Max(0.05f, spamRefillSeconds));
            bucket.updated = now;
            bool allowed = bucket.tokens >= 1f;
            if (allowed) bucket.tokens -= 1f;
            spam[sender] = bucket;
            return allowed;
        }

        void Remember(ChatEntry entry)
        {
            history.Add(entry);
            int limit = Mathf.Max(0, historySize);
            while (history.Count > limit) history.RemoveAt(0);
        }
    }
}
