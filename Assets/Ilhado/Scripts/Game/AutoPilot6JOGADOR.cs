using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6JOGADOR
    {
        const int loot = 123;

        static readonly List<ulong> seen = new List<ulong>();
        static readonly Dictionary<ulong, float> arrivals = new Dictionary<ulong, float>();
        static int step;
        static int passed;
        static int failed;
        static Vector3 site;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            seen.Clear();
            arrivals.Clear();
            step = 0;
            passed = 0;
            failed = 0;
            AutoPilot.RegisterMode("jogPerfil", (pilot, player, t) => Profiles(pilot, player, t, false));
            AutoPilot.RegisterMode("jogPerfilAntigo", (pilot, player, t) => Profiles(pilot, player, t, true));
            AutoPilot6JOGADORSaves.Register();
        }

        public static void Expect(AutoPilot pilot, bool right, string what)
        {
            if (right) passed++;
            else failed++;
            pilot.Note((right ? "OK " : "FALHA ") + what);
        }

        static void Profiles(AutoPilot pilot, PlayerAgent host, float t, bool legacy)
        {
            host.vitals.godMode = true;
            foreach (PlayerAgent guest in Game.players)
            {
                if (guest == null || guest == host || !guest.isIdentified || seen.Contains(guest.OwnerClientId)) continue;
                if (!arrivals.ContainsKey(guest.OwnerClientId)) arrivals[guest.OwnerClientId] = t;
                if (t - arrivals[guest.OwnerClientId] < 2.5f) continue;
                seen.Add(guest.OwnerClientId);
                guest.vitals.godMode = true;
                step++;
                if (legacy) CheckLegacy(pilot, guest);
                else CheckArrival(pilot, host, guest);
                break;
            }
            if (t > AutoPilotDuration() - 6f && pilot.Once("jogSave")) Expect(pilot, Game.save.SaveSilently(), "mundo salvo");
            if (t > AutoPilotDuration() && pilot.Once("jogEnd"))
            {
                pilot.Note(Game.save.DescribeProfiles());
                pilot.Note("RESULTADO certos=" + passed + " falhas=" + failed + " chegadas=" + step);
                Game.session.Leave();
            }
        }

        public static float AutoPilotDuration() => float.TryParse(SaveFolders.Argument("-duration"), out float value) ? value : 100f;

        static int Wood(PlayerAgent player) => player.inventory.model.Count(Game.items.IndexOf("madeira"));

        static void CheckArrival(AutoPilot pilot, PlayerAgent host, PlayerAgent guest)
        {
            string name = guest.displayName;
            if (step == 1)
            {
                Expect(pilot, name == "Bia", "primeira visita com o nome Bia: " + name);
                Expect(pilot, Wood(guest) == 0, "começa sem madeira");
                DebugCheats.Give(guest, "madeira", loot);
                site = guest.transform.position + Vector3.up * 0.2f;
                var pieces = new List<StructureSave>
                {
                    new StructureSave { pieceId = "porta_madeira", position = site + Vector3.forward * 5f, health = 200f, ownerName = "Bia", lockKind = 1, lockOwner = "Bia" },
                    new StructureSave { pieceId = "porta_madeira", position = site + Vector3.forward * 9f, health = 200f, ownerName = host.displayName, lockKind = 2, lockOwner = host.displayName, lockCode = "1234", lockUsers = new List<string> { "Bia" } },
                    new StructureSave { pieceId = "cama", position = site + Vector3.back * 5f, health = 100f, ownerName = "Bia", bedOwner = "Bia" }
                };
                Game.building.RestoreStructures(pieces);
                Game.groups.Restore(new[] { new GroupSave { id = 7, creator = "Bia", leader = "Bia", name = "Turma", members = new List<string> { "Bia", host.displayName } } });
                CheckOwned(pilot, "Bia", guest);
                return;
            }
            if (step == 2 || step == 3)
            {
                string why = step == 2 ? "voltou com outro nome" : "voltou depois de uma queda";
                Expect(pilot, name == "Beatriz", why + ": nome " + name);
                Expect(pilot, Wood(guest) == loot, why + ": madeira " + Wood(guest));
                CheckOwned(pilot, "Beatriz", guest);
                Expect(pilot, Game.players.Count == 2, why + ": só uma cópia no mundo (" + Game.players.Count + ")");
                return;
            }
            Expect(pilot, name == "Bia" || name.StartsWith("Beatriz ("), "intruso entrou como " + name);
            Expect(pilot, Wood(guest) == 0, name + " não levou a madeira: " + Wood(guest));
            Expect(pilot, !Game.building.FindBed(name).HasValue, name + " não tem cama");
            Expect(pilot, guest.groupId.Value == 0, name + " está fora do grupo");
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.door != null) Expect(pilot, !piece.door.IsAllowed(guest), name + " não abre a porta de " + piece.ownerDisplayName);
            }
        }

        static void CheckOwned(AutoPilot pilot, string name, PlayerAgent guest)
        {
            Expect(pilot, Game.building.FindBed(name).HasValue, "cama de " + name);
            int allowed = 0;
            int owned = 0;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.door != null && piece.door.IsAllowed(guest)) allowed++;
                if (piece.ownerDisplayName == name) owned++;
            }
            Expect(pilot, allowed == 2, name + " abre as duas portas: " + allowed);
            Expect(pilot, owned == 2, name + " é dona de porta e cama: " + owned);
            Expect(pilot, guest.groupId.Value == 7 && Game.groups.IsLeader(guest), name + " lidera o grupo " + guest.groupId.Value + " (" + Game.groups.LeaderOf(7) + ")");
        }

        static void CheckLegacy(AutoPilot pilot, PlayerAgent guest)
        {
            string name = guest.displayName;
            if (step == 1)
            {
                Expect(pilot, name == "Beatriz", "mundo antigo: assumiu o nome " + name);
                Expect(pilot, Wood(guest) == loot, "mundo antigo: madeira " + Wood(guest));
                CheckOwned(pilot, "Beatriz", guest);
                return;
            }
            Expect(pilot, name == "Zeca" && Wood(guest) == 0, "nome novo chega sem nada: " + name + " " + Wood(guest));
            pilot.Note(Game.save.ServerGiveBack("Beatriz", guest));
            Expect(pilot, Wood(guest) == loot, "devolver: madeira " + Wood(guest));
            CheckOwned(pilot, "Zeca", guest);
            Expect(pilot, !Game.save.HasRecord("Beatriz"), "o nome antigo ficou livre");
        }
    }
}
