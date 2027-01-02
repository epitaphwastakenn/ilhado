using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class FarmSystem
    {
        const float pestSight = 75f;
        const float scareRange = 5.5f;
        const float pestSeconds = 34f;
        const float pestGap = 70f;

        sealed class Pest
        {
            public ushort tile;
            public Vector3 spot;
            public float biteAt;
        }

        readonly List<Pest> pests = new List<Pest>();
        readonly List<FarmPestBody> bodies = new List<FarmPestBody>();
        float nextPest;

        [System.NonSerialized] public float pestPace = 1f;

        public int pestCount => pests.Count;

        void ServerPests()
        {
            for (int i = pests.Count - 1; i >= 0; i--)
            {
                Pest pest = pests[i];
                int slot = Slot(pest.tile);
                bool scared = slot < 0 || tiles[slot].plant == null || PlayerClose(pest.spot, scareRange);
                if (!scared && Time.time < pest.biteAt) continue;
                if (!scared)
                {
                    FarmTileState tile = tiles[slot];
                    tile.bites = (byte)Mathf.Min(FarmRules.mostBites, tile.bites + 1);
                    tiles[slot] = tile;
                }
                pests.RemoveAt(i);
                PestLeavesRpc(pest.tile, scared);
            }
            if (nextPest == 0f) nextPest = Time.time + pestGap * 0.5f;
            if (pestPace > 10f) nextPest = Mathf.Min(nextPest, Time.time);
            if (Time.time < nextPest || tiles.Count < 3) return;
            nextPest = Time.time + Random.Range(pestGap, pestGap * 2.4f) / Mathf.Max(0.1f, pestPace);
            if (pests.Count > 1 || mapIndex == CropBook.caveMap) return;
            bool night = Game.world != null && Game.world.isNight;
            FarmPestKind kind = night || Random.value < 0.35f ? FarmPestKind.Rabbit : FarmPestKind.Crow;
            for (int tries = 0; tries < 8; tries++)
            {
                FarmTileState tile = tiles[Random.Range(0, tiles.Count)];
                CropPlant plant = tile.plant;
                if (plant == null || plant.tree || tile.grown < 40 || tile.bites >= FarmRules.mostBites || tile.Has(FarmMark.Roofed) || !PlayerClose(tile.spot, pestSight) || PlayerClose(tile.spot, scareRange * 1.8f)) continue;
                if (kind == FarmPestKind.Crow ? CropScarecrow.Guards(tile.spot) : tile.Has(FarmMark.Bed) || FarmGround.Fenced(tile.spot)) continue;
                pests.Add(new Pest { tile = tile.id, spot = tile.spot, biteAt = Time.time + pestSeconds });
                PestComesRpc(tile.id, tile.spot, kind);
                return;
            }
        }

        static bool PlayerClose(Vector3 spot, float range)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isAlive && (player.transform.position - spot).sqrMagnitude < range * range) return true;
            }
            return false;
        }

        [Rpc(SendTo.ClientsAndHost)]
        void PestComesRpc(ushort tile, Vector3 spot, FarmPestKind kind)
        {
            FarmLibrary library = FarmLibrary.instance;
            GameObject prefab = library == null ? null : kind == FarmPestKind.Crow ? library.crow : library.rabbit;
            if (prefab == null || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            bodies.Add(new FarmPestBody(Instantiate(prefab), tile, spot, kind));
        }

        [Rpc(SendTo.ClientsAndHost)]
        void PestLeavesRpc(ushort tile, bool scared)
        {
            for (int i = 0; i < bodies.Count; i++) if (bodies[i].tile == tile) bodies[i].Leave(scared);
        }

        void TickPests()
        {
            for (int i = bodies.Count - 1; i >= 0; i--)
            {
                if (bodies[i].Tick(Time.deltaTime)) continue;
                bodies[i].Destroy();
                bodies.RemoveAt(i);
            }
        }

        void DropPests()
        {
            for (int i = 0; i < bodies.Count; i++) bodies[i].Destroy();
            bodies.Clear();
            pests.Clear();
        }
    }

    public sealed class FarmPestBody
    {
        const float flightSeconds = 2.6f;
        const float stayLimit = 60f;

        readonly GameObject body;
        readonly Transform root;
        readonly Transform head;
        readonly Transform left;
        readonly Transform right;
        readonly FarmPestKind kind;
        readonly Vector3 spot;
        readonly Vector3 away;
        readonly Quaternion headRest;
        float age;
        float leftAt = -1f;
        float chirpAt;

        public readonly ushort tile;

        public FarmPestBody(GameObject made, ushort target, Vector3 place, FarmPestKind what)
        {
            body = made;
            root = made.transform;
            head = root.Find("cabeca");
            left = root.Find("esquerda");
            right = root.Find("direita");
            headRest = head != null ? head.localRotation : Quaternion.identity;
            tile = target;
            spot = place + new Vector3(0.18f, 0.06f, 0.1f);
            kind = what;
            float turn = (target * 137 % 360) * Mathf.Deg2Rad;
            away = new Vector3(Mathf.Cos(turn) * 16f, kind == FarmPestKind.Crow ? 9f : 0f, Mathf.Sin(turn) * 16f);
            chirpAt = 2f;
            Pose(away, 1f);
        }

        public void Leave(bool scared)
        {
            if (leftAt >= 0f) return;
            leftAt = age;
            if (kind == FarmPestKind.Crow) Sfx.PlayAt(SfxId.Whoosh, root.position, scared ? 0.5f : 0.25f, 1.6f, 25f);
        }

        public bool Tick(float dt)
        {
            if (body == null) return false;
            age += dt;
            if (leftAt < 0f && age > stayLimit) leftAt = age;
            if (leftAt >= 0f)
            {
                float flown = (age - leftAt) / (flightSeconds * 0.75f);
                Pose(Vector3.Scale(away, new Vector3(-1f, 1f, -1f)) * (flown * flown), flown);
                return flown < 1f;
            }
            if (age < flightSeconds)
            {
                float come = 1f - age / flightSeconds;
                Pose(away * (come * come), come);
                return true;
            }
            Pose(Vector3.zero, 0f);
            return true;
        }

        void Pose(Vector3 offset, float motion)
        {
            bool moving = offset.sqrMagnitude > 0.02f;
            Vector3 place = spot + offset;
            if (kind == FarmPestKind.Rabbit)
            {
                if (Game.terrain != null && Game.terrain.isGenerated && moving) place.y = Mathf.Max(Game.terrain.GetHeight(place.x, place.z), spot.y - 4f);
                if (moving) place.y += Mathf.Abs(Mathf.Sin(age * 11f)) * 0.22f;
            }
            Vector3 way = leftAt >= 0f ? offset : -offset;
            way.y *= 0.3f;
            if (moving) root.rotation = Quaternion.Slerp(root.rotation, Quaternion.LookRotation(way), 0.4f);
            root.position = place;
            float peck = moving ? 0f : Mathf.Max(0f, Mathf.Sin(age * 7f)) * (Mathf.Sin(age * 1.3f) > -0.2f ? 1f : 0f);
            if (head != null) head.localRotation = headRest * Quaternion.Euler(peck * (kind == FarmPestKind.Crow ? 62f : 24f), 0f, 0f);
            float flap = kind == FarmPestKind.Crow && moving ? Mathf.Sin(age * 24f) * 48f + 12f : kind == FarmPestKind.Crow ? -78f : 0f;
            if (left != null) left.localRotation = Quaternion.Euler(0f, 0f, -flap);
            if (right != null) right.localRotation = Quaternion.Euler(0f, 0f, flap);
            if (moving || age < chirpAt) return;
            chirpAt = age + Random.Range(2.5f, 5f);
            Sfx.PlayAt(kind == FarmPestKind.Crow ? SfxId.CrowCaw : SfxId.StepGravel, place, kind == FarmPestKind.Crow ? 0.7f : 0.4f, kind == FarmPestKind.Crow ? 1f : 1.5f, kind == FarmPestKind.Crow ? 45f : 14f);
        }

        public void Destroy()
        {
            if (body != null) Object.Destroy(body);
        }
    }
}
