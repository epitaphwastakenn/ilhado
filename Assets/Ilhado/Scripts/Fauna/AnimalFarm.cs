using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class AnimalFarm : MonoBehaviour
    {
        public const int mostPerOwner = 24;
        public const float carryDays = 0.35f;
        const float restDays = 1.1f;
        const float ageEvery = 1f;
        const float breedEvery = 6f;
        const float nightEvery = 9f;
        const float pairRange = 9f;
        const float looseArea = 80f;
        const float looseRange = 20f;
        const int mostTogether = 18;
        const float keptRange = 220f;
        const float guardRange = 75f;
        const float warnSeconds = 40f;
        const float huntSeconds = 110f;
        const float prowlChance = 0.3f;
        const int prowlFirstDay = 3;
        const float whistleRange = 260f;
        const float whistleNear = 48f;
        const float lassoRange = 9.5f;
        const float lassoDot = 0.94f;
        const float lassoPause = 0.9f;

        static AnimalFarm current;
        static readonly List<AnimalSave> waiting = new List<AnimalSave>();
        static readonly List<AnimalSave> strangers = new List<AnimalSave>();

        readonly List<AnimalBehaviour> herd = new List<AnimalBehaviour>();
        bool hadWorld;
        SaveSystem watched;
        float ageAt;
        float ageFrom;
        float breedAt;
        float nightAt;
        float lassoAt;
        int prowlDay = -1;
        float warnUntil;
        float huntUntil;
        AnimalBehaviour prey;
        AnimalBehaviour hunter;

        public static AnimalBehaviour preyNow => current != null && Time.time < current.huntUntil && current.prey != null && current.prey.isAlive ? current.prey : null;
        public static int waitingCount => waiting.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            current = null;
            waiting.Clear();
            strangers.Clear();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            if (current != null) return;
            var thing = new GameObject("Criacao");
            DontDestroyOnLoad(thing);
            current = thing.AddComponent<AnimalFarm>();
        }

        void Update()
        {
            WatchSave();
            WatchWorld();
            TickHand();
            if (!Game.isServer || Game.world == null || !Game.world.IsSpawned || AnimalSystem.instance == null)
            {
                ageFrom = Time.time;
                return;
            }
            SpawnWaiting();
            float now = Time.time;
            if (now >= ageAt)
            {
                ageAt = now + ageEvery;
                Collect();
                float days = Mathf.Min(now - ageFrom, 5f) / Mathf.Max(60f, Game.world.cycleLength);
                ageFrom = now;
                for (int i = 0; i < herd.Count; i++) herd[i].ServerAge(days, IsKept(herd[i], keptRange));
            }
            if (now >= breedAt)
            {
                breedAt = now + breedEvery;
                Breed();
            }
            if (now < nightAt) return;
            nightAt = now + nightEvery;
            TickNight();
        }

        void WatchSave()
        {
            if (watched == Game.save) return;
            if (watched != null)
            {
                watched.capturing -= Capture;
                watched.restored -= Restore;
            }
            waiting.Clear();
            strangers.Clear();
            prey = null;
            prowlDay = -1;
            warnUntil = 0f;
            huntUntil = 0f;
            watched = Game.save;
            if (watched == null) return;
            watched.capturing += Capture;
            watched.restored += Restore;
        }

        void WatchWorld()
        {
            if (Game.world != null)
            {
                hadWorld = true;
                return;
            }
            if (!hadWorld) return;
            hadWorld = false;
            waiting.Clear();
            strangers.Clear();
            herd.Clear();
            prey = null;
            hunter = null;
            prowlDay = -1;
            warnUntil = 0f;
            huntUntil = 0f;
        }

        void Collect()
        {
            herd.Clear();
            IReadOnlyList<AnimalBehaviour> all = AnimalSystem.all;
            for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].IsSpawned && all[i].isTamed && all[i].isAlive) herd.Add(all[i]);
        }

        static void Capture(WorldSave save)
        {
            save.herd.Clear();
            if (AnimalSystem.instance != null)
            {
                IReadOnlyList<AnimalBehaviour> all = AnimalSystem.all;
                for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].IsSpawned && all[i].isTamed && all[i].isAlive) save.herd.Add(all[i].ServerCapture());
            }
            save.herd.AddRange(waiting);
            save.herd.AddRange(strangers);
        }

        static void Restore(WorldSave save)
        {
            waiting.Clear();
            strangers.Clear();
            if (save.herd != null) waiting.AddRange(save.herd);
        }

        void SpawnWaiting()
        {
            if (waiting.Count == 0 || !Game.worldReady || Game.enemies == null) return;
            int last = waiting.Count - 1;
            AnimalSave save = waiting[last];
            waiting.RemoveAt(last);
            if (save == null || string.IsNullOrEmpty(save.id)) return;
            if (!AnimalSystem.Exists(save.id))
            {
                strangers.Add(save);
                return;
            }
            Place(save);
        }

        static AnimalBehaviour Place(AnimalSave save)
        {
            AnimalBehaviour animal = AnimalSystem.ServerSpawn(save.id, save.position, save.yaw);
            if (animal == null) return null;
            animal.Settle(save.position);
            animal.ServerRestore(save);
            return animal;
        }

        static bool IsKept(AnimalBehaviour animal, float range)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isAlive && (player.transform.position - animal.transform.position).sqrMagnitude < range * range && animal.IsMine(player)) return true;
            }
            return false;
        }

        public static int CountOf(PlayerAgent player)
        {
            if (AnimalSystem.instance == null) return 0;
            int count = 0;
            IReadOnlyList<AnimalBehaviour> all = AnimalSystem.all;
            for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].isTamed && all[i].IsOwnedBy(player)) count++;
            return count;
        }

        public static AnimalBehaviour PerchedOn(PlayerAgent player)
        {
            if (AnimalSystem.instance == null || player == null) return null;
            IReadOnlyList<AnimalBehaviour> all = AnimalSystem.all;
            for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].isPerched && all[i].perchNow == player) return all[i];
            return null;
        }

        public static void ServerRenameOwner(string old, string next)
        {
            if (AnimalSystem.instance == null) return;
            IReadOnlyList<AnimalBehaviour> all = AnimalSystem.all;
            for (int i = 0; i < all.Count; i++) if (all[i] != null) all[i].ServerRenameOwner(old, next);
            for (int i = 0; i < waiting.Count; i++) if (BuildingSystem.SameName(waiting[i].owner, old)) waiting[i].owner = next;
            for (int i = 0; i < strangers.Count; i++) if (BuildingSystem.SameName(strangers[i].owner, old)) strangers[i].owner = next;
        }

        static float NeedOf(AnimalBehaviour animal) => (1.6f + animal.kind.length * animal.kind.length * 1.5f) * (animal.isYoung ? 0.6f : 1f);

        static int RoomFor(AnimalBehaviour animal)
        {
            Vector3 place = animal.transform.position;
            FarmPen pen = FarmFences.PenAt(place);
            bool closed = pen != null && pen.closed;
            float free = closed ? pen.area : looseArea;
            int living = 0;
            IReadOnlyList<AnimalBehaviour> all = AnimalSystem.all;
            for (int i = 0; i < all.Count; i++)
            {
                AnimalBehaviour other = all[i];
                if (other == null || !other.isTamed || !other.isAlive) continue;
                if (closed ? !pen.Contains(other.transform.position) : (other.transform.position - place).sqrMagnitude > looseRange * looseRange) continue;
                free -= NeedOf(other);
                living++;
            }
            return Mathf.Min(mostTogether - living, Mathf.FloorToInt(free / NeedOf(animal)));
        }

        void Breed()
        {
            for (int i = 0; i < herd.Count; i++)
            {
                AnimalBehaviour mother = herd[i];
                if (mother == null || !mother.isBreeder || mother.kind.id == "galo" || mother.isLeashed || mother.isRidden) continue;
                AnimalBehaviour mate = MateOf(mother);
                if (mate == null || RoomFor(mother) < 1 || Random.value > 0.35f) continue;
                mother.ServerConceive(mate);
                mate.ServerRestBreeding(restDays);
                return;
            }
        }

        AnimalBehaviour MateOf(AnimalBehaviour mother)
        {
            string wanted = mother.kind.id == "galinha" ? "galo" : mother.kind.id;
            for (int i = 0; i < herd.Count; i++)
            {
                AnimalBehaviour other = herd[i];
                if (other == null || other == mother || other.kind.id != wanted || !other.isBreeder) continue;
                Vector3 gap = other.transform.position - mother.transform.position;
                if (gap.sqrMagnitude < pairRange * pairRange && !FarmFences.Blocks(mother.transform.position, other.transform.position)) return other;
            }
            return null;
        }

        public static void ServerBirth(AnimalBehaviour mother)
        {
            mother.ServerRestBreeding(restDays);
            int room = RoomFor(mother);
            int count = Mathf.Min(room, mother.kind.id == "galinha" ? Random.Range(1, 4) : mother.kind.id == "porco" ? Random.Range(1, 3) : 1);
            for (int i = 0; i < count; i++)
            {
                AnimalSave save = mother.ServerCapture();
                save.id = mother.kind.young;
                save.name = string.Empty;
                save.position = mother.transform.position + Quaternion.Euler(0f, 120f * i, 0f) * mother.transform.right * 0.5f;
                save.health = 0f;
                save.fed = 80f;
                save.joy = 70f;
                save.age = 0f;
                save.product = 0f;
                save.carrying = -1f;
                save.breedRest = 0f;
                save.saddled = false;
                save.follows = false;
                save.shorn = false;
                if (mother.mateCoat >= 0 && Random.value < 0.5f) save.coat = mother.mateCoat;
                Place(save);
            }
            if (count > 0) TellOwners(mother, count == 1 ? "Nasceu um filhote: olha " + mother.shownName + " toda prosa." : "Nasceram " + count + " filhotes de " + mother.shownName + ".", false);
        }

        public static void ServerGrow(AnimalBehaviour young)
        {
            AnimalSave save = young.ServerCapture();
            AnimalKind kind = young.kind;
            save.id = kind.young == "pintinho" && Random.value < 0.25f ? "galo" : kind.young == "pintinho" ? "galinha" : kind.id;
            save.health = 0f;
            save.product = 0f;
            save.breedRest = restDays * 0.5f;
            if (Game.enemies == null || !AnimalSystem.Exists(save.id)) return;
            if (string.IsNullOrEmpty(save.name)) save.name = AnimalWords.AnyName();
            AnimalBehaviour grown = Place(save);
            if (grown == null) return;
            TellOwners(grown, grown.shownName + " cresceu.", false);
            if (young.NetworkObject != null && young.NetworkObject.IsSpawned) young.NetworkObject.Despawn(true);
        }

        public static void TellOwners(AnimalBehaviour animal, string text, bool bad)
        {
            if (Game.chat == null) return;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && animal.IsMine(player)) Game.chat.ServerNotify(player.OwnerClientId, text, bad ? UiTheme.bad : UiTheme.good);
            }
        }

        static bool IsExposed(AnimalBehaviour animal)
        {
            if (animal == null || !animal.isAlive || animal.isRidden || animal.isPerched || animal.isLeashed || !IsKept(animal, guardRange)) return false;
            FarmPen pen = FarmFences.PenAt(animal.transform.position);
            return pen == null || !pen.closed;
        }

        void TickNight()
        {
            if (prey != null && Time.time >= huntUntil && warnUntil <= 0f) EndHunt();
            if (warnUntil > 0f)
            {
                if (Time.time < warnUntil) return;
                warnUntil = 0f;
                if (!IsExposed(prey))
                {
                    if (prey != null) TellOwners(prey, "O bicho rondou, viu tudo fechado e foi embora.", false);
                    prey = null;
                    return;
                }
                BeginHunt();
                return;
            }
            if (prey != null || !Game.world.isNight || Game.world.day.Value < prowlFirstDay || prowlDay == Game.world.day.Value || herd.Count < 2) return;
            AnimalBehaviour chosen = herd[Random.Range(0, herd.Count)];
            if (!IsExposed(chosen) || string.IsNullOrEmpty(HunterHere())) return;
            prowlDay = Game.world.day.Value;
            if (Random.value > prowlChance) return;
            ServerProwl(chosen, warnSeconds);
        }

        public static void ServerProwl(AnimalBehaviour chosen, float seconds)
        {
            if (current == null || chosen == null) return;
            current.prey = chosen;
            current.warnUntil = Time.time + seconds;
            chosen.ServerStay(AnimalState.Alert, 4f);
            TellOwners(chosen, "Tem bicho rondando e " + chosen.shownName + " está fora de cerca fechada. Feche a porteira ou fique de guarda.", true);
        }

        static string HunterHere()
        {
            if (Game.enemies == null || Game.world == null) return null;
            string found = null;
            int seen = 0;
            for (int i = 0; i < AnimalBook.all.Count; i++)
            {
                AnimalKind kind = AnimalBook.all[i];
                if (kind.temper != AnimalTemper.Hunter || kind.swims || !AnimalBook.LivesIn(kind, Game.world.mapIndex.Value) || !AnimalSystem.Exists(kind.id)) continue;
                if (Random.Range(0, ++seen) == 0) found = kind.id;
            }
            return found;
        }

        void BeginHunt()
        {
            string id = HunterHere();
            huntUntil = Time.time + huntSeconds;
            if (id == null || Game.terrain == null) return;
            Vector3 center = prey.transform.position;
            for (int i = 0; i < 14; i++)
            {
                Vector3 spot = center + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(36f, 50f);
                if (!Game.terrain.IsLand(spot.x, spot.z) || IsSeen(spot)) continue;
                spot.y = Game.terrain.GetHeight(spot.x, spot.z);
                hunter = AnimalSystem.ServerSpawn(id, spot, Mathf.Atan2(center.x - spot.x, center.z - spot.z) * Mathf.Rad2Deg);
                if (hunter != null) hunter.ServerStalkPrey(prey);
                return;
            }
        }

        static bool IsSeen(Vector3 spot)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 way = spot - player.transform.position;
                if (way.sqrMagnitude < 28f * 28f) return true;
                if (way.sqrMagnitude < 70f * 70f && Vector3.Dot(way.normalized, player.transform.forward) > 0.35f) return true;
            }
            return false;
        }

        void EndHunt()
        {
            if (hunter != null && hunter.isAlive) hunter.ServerStalkPrey(null);
            hunter = null;
            prey = null;
            huntUntil = 0f;
        }

        public static void ServerWhistle(PlayerAgent player)
        {
            if (AnimalSystem.instance == null || player == null) return;
            AnimalBehaviour best = null;
            float limit = whistleRange * whistleRange;
            IReadOnlyList<AnimalBehaviour> all = AnimalSystem.all;
            for (int i = 0; i < all.Count; i++)
            {
                AnimalBehaviour animal = all[i];
                if (animal == null || !animal.isAlive || !animal.kind.rides || !animal.isSaddled || animal.isRidden || !animal.IsMine(player)) continue;
                float away = (animal.transform.position - player.transform.position).sqrMagnitude * (animal.IsOwnedBy(player) ? 1f : 4f);
                if (away >= limit) continue;
                limit = away;
                best = animal;
            }
            if (best == null)
            {
                if (Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, "Você assobia. Nenhuma montaria selada responde.", UiTheme.textSoft);
                return;
            }
            if (FarmFences.PenAt(best.transform.position) is FarmPen pen && pen.closed && !pen.Contains(player.transform.position))
            {
                if (Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, best.shownName + " relincha de dentro do curral. A porteira está fechada.", UiTheme.textSoft);
                return;
            }
            best.ServerCall(player, 45f);
            Vector3 way = best.transform.position - player.transform.position;
            if (way.sqrMagnitude < whistleNear * whistleNear * 1.7f || Game.terrain == null) return;
            way.y = 0f;
            for (int i = 0; i < 12; i++)
            {
                Vector3 spot = player.transform.position + Quaternion.Euler(0f, (i % 2 == 0 ? 1f : -1f) * i * 14f, 0f) * way.normalized * whistleNear;
                if (!Game.terrain.IsLand(spot.x, spot.z) || IsSeen(spot) || IsWatched(best)) continue;
                spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 0.1f;
                best.Settle(spot);
                return;
            }
        }

        static bool IsWatched(AnimalBehaviour animal)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && (player.transform.position - animal.transform.position).sqrMagnitude < 60f * 60f) return true;
            }
            return false;
        }

        void TickHand()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.isAlive || !player.IsOwner || UiFocus.gameplayBlocked || player.seat == null || player.seat.isSeated || player.seat.isSitting) return;
            if (GameInput.whistlePressed && !player.seat.isMounted) player.seat.AskWhistle();
            if (GameInput.dropPressed && player.inventory != null && player.inventory.heldItem == null)
            {
                AnimalBehaviour parrot = PerchedOn(player);
                if (parrot != null) parrot.StepDownRpc();
            }
            if (!GameInput.firePressed || Time.time < lassoAt || player.inventory == null) return;
            ItemDefinition held = player.inventory.heldItem;
            if (held == null || held.id != AnimalBehaviour.lassoId) return;
            lassoAt = Time.time + lassoPause;
            if (player.model != null) player.model.PlayAction(AvatarAction.Throw);
            Sfx.Play(SfxId.LassoThrow, 0.6f, 1f);
            AnimalBehaviour target = LassoTarget(player);
            if (target != null) target.LassoRpc();
        }

        public static AnimalBehaviour LassoTarget(PlayerAgent player)
        {
            if (AnimalSystem.instance == null || player.cameraRig == null) return null;
            Ray ray = player.cameraRig.AimRay();
            AnimalBehaviour best = null;
            float bestDot = lassoDot;
            IReadOnlyList<AnimalBehaviour> all = AnimalSystem.all;
            for (int i = 0; i < all.Count; i++)
            {
                AnimalBehaviour animal = all[i];
                if (animal == null || !animal.isAlive || !animal.kind.farmed || animal.isLeashed || animal.isRidden || animal.isPerched || animal.isTamed && !animal.IsMine(player)) continue;
                Vector3 middle = animal.transform.position + Vector3.up * (animal.kind.height * 0.6f);
                Vector3 way = middle - ray.origin;
                if ((middle - player.eyePosition).sqrMagnitude > lassoRange * lassoRange) continue;
                float dot = Vector3.Dot(way.normalized, ray.direction);
                if (dot <= bestDot || Physics.Linecast(player.eyePosition, middle, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                bestDot = dot;
                best = animal;
            }
            return best;
        }
    }
}
