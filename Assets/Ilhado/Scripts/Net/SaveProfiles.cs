using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public struct ProfileClaim
    {
        public bool accepted;
        public string name;
        public string notice;
        public string hostNotice;
    }

    public partial class SaveSystem
    {
        const string shelvedKey = "guardado";
        const int listedProfiles = 14;

        readonly Dictionary<PlayerAgent, string> profileKeys = new Dictionary<PlayerAgent, string>();
        string worldKey = string.Empty;

        public string currentWorldKey => worldKey;

        public event Action<string, string> playerRenamed;

        public ProfileClaim ServerClaim(PlayerAgent player, string profileKey, string requestedName)
        {
            var claim = new ProfileClaim();
            if (!Game.isServer || player == null || string.IsNullOrEmpty(profileKey)) return claim;
            if (!DropOlderCopy(player, profileKey)) return claim;
            string requested = NetText.CleanPlayerName(requestedName);
            PlayerSave record = FindByKey(profileKey);
            bool legacy = false;
            if (record == null)
            {
                record = FindUnclaimed(requested);
                legacy = record != null;
                if (legacy) record.profileKey = profileKey;
            }
            claim.accepted = true;
            claim.name = record != null ? record.name : FreeName(requested);
            if (record != null && record.name != requested && !(legacy && IsNumbered(record.name, requested)))
            {
                if (!IsNameTaken(requested, record))
                {
                    string old = record.name;
                    ServerRename(old, requested);
                    claim.name = requested;
                    if (!NetText.SameName(old, requested))
                    {
                        claim.notice = "Seu progresso veio junto com o nome novo: você era \"" + old + "\" e agora é \"" + requested + "\".";
                        claim.hostNotice = "\"" + old + "\" agora se chama \"" + requested + "\". O progresso foi junto.";
                    }
                }
                else if (!IsNumbered(record.name, requested)) claim.notice = "Já existe alguém chamado \"" + requested + "\" neste mundo. Você continua como \"" + record.name + "\", com o seu progresso.";
            }
            if (record == null && !NetText.SameName(claim.name, requested)) claim.notice = "O nome \"" + requested + "\" já é de outra pessoa neste mundo, então você entrou como \"" + claim.name + "\".";
            if (legacy) claim.hostNotice = "\"" + claim.name + "\" entrou e ficou com o progresso salvo desse nome. Se não for a pessoa certa, use /devolver.";
            else if (record == null && CountUnclaimed() > 0 && player.OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId) claim.notice = "Você entrou como novo sobrevivente. Se já jogava neste mundo com outro nome, veja /perfis e use /devolver <nome antigo> " + claim.name + ".";
            else if (record == null && CountUnclaimed() > 0) claim.hostNotice = "\"" + claim.name + "\" entrou como novo sobrevivente. Se já jogava aqui com outro nome, use /perfis e /devolver.";
            profileKeys[player] = profileKey;
            return claim;
        }

        public string ServerGiveBack(string savedName, PlayerAgent target)
        {
            if (!Game.isServer || !contentRestored || target == null || !IsTracked(target)) return "Esse jogador ainda está entrando.";
            if (!profileKeys.TryGetValue(target, out string profileKey)) return "Esse jogador não tem um perfil.";
            if (!records.TryGetValue(savedName, out PlayerSave saved)) return "Não existe progresso salvo de \"" + savedName + "\". Veja a lista com /perfis.";
            string name = target.displayName;
            if (NetText.SameName(saved.name, name)) return "Esse progresso já é de \"" + name + "\".";
            if (IsOnline(saved.name, target)) return "\"" + saved.name + "\" está jogando agora.";
            if (!target.isAlive) return "Espere \"" + name + "\" renascer.";
            string old = saved.name;
            CapturePlayer(target);
            records.Remove(old);
            if (!saved.alive || saved.health <= 0.5f)
            {
                ServerMoveOwnership(old, name);
                if (saved.reputation != 0 || saved.bounty > 0) target.ServerRestoreReputation(saved);
                Notify(target, "O host passou para você tudo que era de \"" + old + "\": construções, camas, trancas e grupo.", UiTheme.good);
                return "Pronto: as construções, camas, trancas e o grupo de \"" + old + "\" agora são de \"" + name + "\". A mochila estava vazia, porque ele saiu morto.";
            }
            string shelf = null;
            if (records.TryGetValue(name, out PlayerSave replaced))
            {
                records.Remove(name);
                shelf = FreeName(NetText.CleanPlayerName(name) + " (guardado)");
                replaced.name = shelf;
                replaced.profileKey = shelvedKey;
                records[shelf] = replaced;
            }
            ServerMoveOwnership(old, name);
            saved.name = name;
            saved.profileKey = profileKey;
            records[name] = saved;
            Apply(target, saved);
            if (Game.groups != null) Game.groups.ServerAssign(target);
            Notify(target, "O host devolveu para você o progresso de \"" + old + "\".", UiTheme.good);
            return "Pronto: \"" + name + "\" recebeu o progresso de \"" + old + "\"." + (shelf != null ? " O que ele tinha agora ficou guardado como \"" + shelf + "\"." : string.Empty);
        }

        public string DescribeProfiles()
        {
            var ordered = new List<PlayerSave>(records.Values);
            ordered.Sort((a, b) => b.lastSeenTicks.CompareTo(a.lastSeenTicks));
            var builder = new StringBuilder("Progresso salvo (" + ordered.Count + "):");
            for (int i = 0; i < ordered.Count && i < listedProfiles; i++)
            {
                PlayerSave record = ordered[i];
                builder.Append(i == 0 ? " " : " · ").Append(record.name);
                if (IsOnline(record.name, null)) builder.Append(" (jogando)");
                else if (record.lastSeenTicks > 0 && record.lastSeenTicks < DateTime.MaxValue.Ticks) builder.Append(" (").Append(new DateTime(record.lastSeenTicks).ToString("dd/MM", CultureInfo.InvariantCulture)).Append(")");
            }
            if (ordered.Count > listedProfiles) builder.Append(" · e mais ").Append(ordered.Count - listedProfiles);
            return builder.ToString();
        }

        void ServerRename(string old, string next)
        {
            if (records.TryGetValue(old, out PlayerSave record))
            {
                records.Remove(old);
                record.name = next;
                records[next] = record;
            }
            ServerMoveOwnership(old, next);
        }

        void ServerMoveOwnership(string old, string next)
        {
            FinishWrite(true);
            for (int i = 0; i < carriedStructures.Count; i++) MoveOwner(carriedStructures[i], old, next);
            if (Game.groups != null) Game.groups.ServerRenameMember(old, next);
            if (Game.building != null) Game.building.ServerRenameOwner(old, next);
            DeathBag.ServerRenameOwner(old, next);
            AnimalFarm.ServerRenameOwner(old, next);
            if (VehicleSystem.instance != null) VehicleSystem.instance.ServerRenameOwner(old, next);
            for (int i = 0; i < BossBase.all.Count; i++)
            {
                if (BossBase.all[i] != null) BossBase.all[i].ServerRenameFighter(old, next);
            }
            if (playerRenamed == null) return;
            foreach (Delegate handler in playerRenamed.GetInvocationList())
            {
                try
                {
                    ((Action<string, string>)handler)(old, next);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        static void MoveOwner(StructureSave save, string old, string next)
        {
            if (NetText.SameName(save.ownerName, old)) save.ownerName = next;
            if (NetText.SameName(save.bedOwner, old)) save.bedOwner = next;
            if (NetText.SameName(save.lockOwner, old)) save.lockOwner = next;
            if (save.lockUsers == null) return;
            for (int i = 0; i < save.lockUsers.Count; i++)
            {
                if (NetText.SameName(save.lockUsers[i], old)) save.lockUsers[i] = next;
            }
        }

        bool DropOlderCopy(PlayerAgent player, string profileKey)
        {
            PlayerAgent older = null;
            foreach (KeyValuePair<PlayerAgent, string> pair in profileKeys)
            {
                if (pair.Value == profileKey && pair.Key != null && pair.Key.IsSpawned && !ReferenceEquals(pair.Key, player)) older = pair.Key;
            }
            if (older == null) return true;
            if (older.OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId) return false;
            CapturePlayer(older);
            tracked.Remove(older);
            Game.network.DisconnectClient(older.OwnerClientId, NetText.reasonMarker + "Você entrou neste mundo por outra janela.");
            profileKeys.Remove(older);
            return true;
        }

        void ForgetGonePlayers()
        {
            List<PlayerAgent> gone = null;
            foreach (PlayerAgent player in profileKeys.Keys)
            {
                if (player == null || !player.IsSpawned) (gone ??= new List<PlayerAgent>()).Add(player);
            }
            if (gone == null) return;
            for (int i = 0; i < gone.Count; i++) profileKeys.Remove(gone[i]);
        }

        string ProfileKeyFor(PlayerAgent player, PlayerSave previous) => profileKeys.TryGetValue(player, out string profileKey) ? profileKey : previous != null ? previous.profileKey : string.Empty;

        PlayerSave FindByKey(string profileKey)
        {
            foreach (PlayerSave record in records.Values)
            {
                if (string.Equals(record.profileKey, profileKey, StringComparison.Ordinal)) return record;
            }
            return null;
        }

        PlayerSave FindUnclaimed(string requested)
        {
            for (int number = 1; number < 10; number++)
            {
                string candidate = number == 1 ? requested : Numbered(requested, number);
                if (records.TryGetValue(candidate, out PlayerSave record) && string.IsNullOrEmpty(record.profileKey) && !IsOnline(candidate, null)) return record;
            }
            return null;
        }

        int CountUnclaimed()
        {
            int count = 0;
            foreach (PlayerSave record in records.Values)
            {
                if (string.IsNullOrEmpty(record.profileKey)) count++;
            }
            return count;
        }

        bool IsNameTaken(string candidate, PlayerSave except)
        {
            if (records.TryGetValue(candidate, out PlayerSave record) && !ReferenceEquals(record, except)) return true;
            return IsOnline(candidate, null);
        }

        static bool IsOnline(string candidate, PlayerAgent except)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent other = Game.players[i];
                if (other != null && other != except && other.IsSpawned && other.isIdentified && NetText.SameName(other.displayName, candidate)) return true;
            }
            return false;
        }

        public bool AnyoneAwayAt(Predicate<Vector3> place)
        {
            foreach (PlayerSave record in records.Values) if (record.alive && place(record.position) && !IsOnline(record.name, null)) return true;
            return false;
        }

        string FreeName(string requested)
        {
            string candidate = Fit(requested, string.Empty);
            for (int number = 2; number < 10000 && IsNameTaken(candidate, null); number++) candidate = Numbered(requested, number);
            return candidate;
        }

        static string Numbered(string text, int number)
        {
            string suffix = " (" + number + ")";
            return Fit(text, suffix) + suffix;
        }

        static bool IsNumbered(string name, string requested)
        {
            for (int number = 2; number < 100; number++)
            {
                if (NetText.SameName(name, Numbered(requested, number))) return true;
            }
            return false;
        }

        static string Fit(string text, string suffix)
        {
            int budget = NetText.maxPlayerNameBytes - Encoding.UTF8.GetByteCount(suffix);
            string result = text;
            while (result.Length > 0 && Encoding.UTF8.GetByteCount(result) > budget) result = result.Substring(0, result.Length - 1);
            return result.TrimEnd();
        }
    }
}
