using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct SecretPlace
    {
        public string tone;
        public Vector3 position;
        public float yaw;
        public float stand;
        public bool hasRoom;
        public Vector3 roomCenter;
        public float roomYaw;
        public Vector3 roomSize;
    }

    [NoAutoStaticsCleanup]
    public static class SecretSpots
    {
        public const string anyTone = "qualquer";

        public static readonly List<SecretPlace> doors = new List<SecretPlace>();
        public static readonly List<SecretPlace> cards = new List<SecretPlace>();
        public static readonly List<SecretPlace> papers = new List<SecretPlace>();
        static readonly List<SecretPlace> pieces = new List<SecretPlace>();
        public static readonly List<SecretPlace> extraDoors = new List<SecretPlace>();
        public static readonly List<SecretPlace> extraCards = new List<SecretPlace>();
        public static readonly List<SecretPlace> extraPapers = new List<SecretPlace>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Clear();
            pieces.Clear();
            extraDoors.Clear();
            extraCards.Clear();
            extraPapers.Clear();
        }

        public static void Clear()
        {
            doors.Clear();
            cards.Clear();
            papers.Clear();
        }

        public static void ClearPieces() => pieces.Clear();

        public static void Put(string paperId, Vector3 position, float yaw, bool upright) => pieces.Add(new SecretPlace { tone = paperId, position = position, yaw = yaw, stand = upright ? 1f : 0f });

        public static bool HasPaper(string paperId)
        {
            for (int i = 0; i < papers.Count; i++) if (papers[i].tone == paperId) return true;
            return false;
        }

        public static void Gather()
        {
            Clear();
            IReadOnlyList<Deadzone.Shelter> shelters = Deadzone.shelters;
            for (int i = 0; i < shelters.Count; i++)
            {
                Deadzone.Shelter shelter = shelters[i];
                if (shelter.set == null) continue;
                for (int d = 0; d < shelter.set.doors.Length; d++) doors.Add(Door(shelter, shelter.set.doors[d]));
                for (int c = 0; c < shelter.set.cards.Length; c++) cards.Add(At(shelter, shelter.set.cards[c]));
                for (int p = 0; p < shelter.set.documents.Length; p++) papers.Add(At(shelter, shelter.set.documents[p]));
            }
            doors.AddRange(extraDoors);
            cards.AddRange(extraCards);
            papers.AddRange(pieces);
            papers.AddRange(extraPapers);
            papers.AddRange(AbismoPlaces.papers);
        }

        static SecretPlace At(Deadzone.Shelter shelter, DeadzoneSet.Spot spot) => new SecretPlace { tone = spot.kind, position = shelter.World(spot.position), yaw = shelter.yaw + spot.yaw, stand = spot.size.x };

        static SecretPlace Door(Deadzone.Shelter shelter, DeadzoneSet.Spot spot)
        {
            SecretPlace place = At(shelter, spot);
            for (int i = 0; i < shelter.set.secrets.Length; i++)
            {
                DeadzoneSet.Spot room = shelter.set.secrets[i];
                if (room.kind != spot.kind) continue;
                place.hasRoom = true;
                place.roomCenter = shelter.World(room.position);
                place.roomYaw = shelter.yaw + room.yaw;
                place.roomSize = room.size;
                if (Vector3.Dot(place.roomCenter - place.position, Quaternion.Euler(0f, place.yaw, 0f) * Vector3.forward) > 0f) place.yaw += 180f;
                break;
            }
            return place;
        }
    }
}
