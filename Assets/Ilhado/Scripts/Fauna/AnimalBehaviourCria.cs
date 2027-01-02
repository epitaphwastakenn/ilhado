using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour : IInteractable
    {
        public const string lassoId = "laco";
        public const string bucketId = "balde";
        public const string shearsId = "tesoura_tosa";
        public const string saddleId = "sela";
        public const string parrotId = "papagaio";
        public const float calmTrust = 30f;
        public const float fullTrust = 100f;
        const float trustPerMeal = 26f;
        const float mealPause = 7f;
        const float petPause = 5f;
        const float handReach = 4.2f;
        const float holdSeconds = 0.45f;

        readonly NetworkVariable<FixedString32Bytes> ownerName = new NetworkVariable<FixedString32Bytes>();
        readonly NetworkVariable<int> ownerGroup = new NetworkVariable<int>();
        readonly NetworkVariable<byte> trustShown = new NetworkVariable<byte>();
        readonly NetworkVariable<byte> fedShown = new NetworkVariable<byte>(100);
        readonly NetworkVariable<byte> joyShown = new NetworkVariable<byte>(60);
        readonly NetworkVariable<bool> carryingShown = new NetworkVariable<bool>();
        readonly NetworkVariable<bool> followShown = new NetworkVariable<bool>();
        readonly NetworkVariable<ulong> leashShown = new NetworkVariable<ulong>();
        readonly NetworkVariable<ulong> perchShown = new NetworkVariable<ulong>();

        readonly NetworkVariable<bool> shornShown = new NetworkVariable<bool>();
        readonly NetworkVariable<byte> coatShown = new NetworkVariable<byte>();

        public Material[] coats = new Material[0];

        float bond;
        float fed = 70f;
        float joy = 55f;
        float age;
        float product;
        float carrying = -1f;
        float breedRest;
        float mealAt = -20f;
        float petAt = -20f;
        float grudgeUntil;
        float tendUntil;
        Vector3 homePoint;
        bool homeKnown;
        float pressedAt = -1f;

        public bool isOwned => isTamed;
        public bool isSaddled => Has(saddledTrait);
        public bool hasProduct => Has(productTrait);
        public bool isLeashed => leashShown.Value != 0;
        public bool isPerched => perchShown.Value != 0;
        public bool follows => followShown.Value;
        public float trustNow => IsServer ? bond : trustShown.Value;
        public float fedNow => IsServer ? fed : fedShown.Value;
        public float joyNow => IsServer ? joy : joyShown.Value;
        public float ageDays => age;
        public bool isCarrying => carryingShown.Value;
        public string owner => ownerName.Value.ToString();
        public int group => ownerGroup.Value;
        public string shownName => petName.Value.Length > 0 ? petName.Value.ToString() : isYoung ? "Filhote de " + kind.name.ToLowerInvariant() : kind.name;
        public bool isBreeder => isOwned && !isYoung && carrying < 0f && breedRest <= 0f && fed > 60f && joy > 45f && !string.IsNullOrEmpty(kind.young) && kind.id != parrotId;
        public Vector3 homeSpot => homeKnown ? homePoint : transform.position;

        public bool IsMine(PlayerAgent player)
        {
            if (player == null || !isTamed) return false;
            string name = owner;
            if (Game.groups != null) return Game.groups.IsAllyOf(name, ownerGroup.Value, player);
            return BuildingSystem.SameName(name, player.displayName) || ownerGroup.Value != 0 && ownerGroup.Value == player.groupId.Value;
        }

        public bool IsOwnedBy(PlayerAgent player) => player != null && isTamed && BuildingSystem.SameName(owner, player.displayName);

        public bool Eats(ItemDefinition item) => item != null && kind != null && System.Array.IndexOf(kind.food, item.id) >= 0;

        static ItemDefinition HeldBy(PlayerAgent player) => player != null && player.inventory != null ? player.inventory.heldItem : null;

        static bool Holds(PlayerAgent player, string id)
        {
            ItemDefinition item = HeldBy(player);
            return item != null && item.id == id;
        }

        bool InHand(PlayerAgent player, float reach) => player != null && player.isAlive && (player.transform.position - transform.position).sqrMagnitude < (reach + kind.length * 0.5f) * (reach + kind.length * 0.5f);

        enum Verb
        {
            None,
            Feed,
            Milk,
            Shear,
            Gather,
            Saddle,
            Lead,
            Untie,
            Ride,
            Perch,
            Pet,
            Wary
        }

        Verb VerbFor(PlayerAgent viewer)
        {
            if (viewer == null || kind == null || enemy == null || !enemy.isAlive || !kind.farmed || isRidden || isPerched) return Verb.None;
            ItemDefinition held = HeldBy(viewer);
            string id = held != null ? held.id : string.Empty;
            bool mine = IsMine(viewer);
            if (isLeashed && leashShown.Value == viewer.OwnerClientId + 1 && id != saddleId && !(mine && Eats(held))) return Verb.Untie;
            if (Eats(held) && (!isTamed || mine || trustNow < fullTrust)) return Verb.Feed;
            if (mine)
            {
                if (hasProduct && !isYoung)
                {
                    if (kind.product == "leite" && id == bucketId) return Verb.Milk;
                    if (kind.product == "la" && id == shearsId) return Verb.Shear;
                    if (kind.product == "ovo" || kind.product == "trufa") return Verb.Gather;
                }
                if (id == saddleId && kind.rides && !isYoung && !isSaddled) return Verb.Saddle;
                if (id == lassoId) return Verb.Lead;
                if (kind.rides && isSaddled && !isYoung) return Verb.Ride;
                if (kind.id == parrotId) return Verb.Perch;
                return Verb.Pet;
            }
            if (isTamed) return Verb.Pet;
            if (id == lassoId) return Verb.Lead;
            return trustNow >= calmTrust ? Verb.Pet : Verb.Wary;
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            Verb verb = VerbFor(viewer);
            string it = AnimalWords.It(kind);
            string more = IsMine(viewer) ? " · segure para cuidar" : string.Empty;
            switch (verb)
            {
                case Verb.None: return null;
                case Verb.Feed: return "[E] Dar " + HeldBy(viewer).displayName.ToLowerInvariant() + " para " + shownName;
                case Verb.Milk: return "[E] Ordenhar " + shownName + more;
                case Verb.Shear: return "[E] Tosar " + shownName + more;
                case Verb.Gather: return "[E] Pegar " + (kind.product == "ovo" ? "o ovo" : "a trufa") + more;
                case Verb.Saddle: return "[E] Pôr a sela em " + shownName;
                case Verb.Lead: return "[E] Passar a corda em " + shownName;
                case Verb.Untie: return "[E] Soltar a corda de " + shownName;
                case Verb.Ride: return "[E] Montar em " + shownName + more;
                case Verb.Perch: return "[E] Chamar " + shownName + " para o ombro" + more;
                case Verb.Pet: return "[E] Fazer carinho em " + shownName + more;
                default: return shownName + " não confia em você. Ofereça " + AnimalWords.FoodList(kind) + ", ou use um laço n" + it + ".";
            }
        }

        public bool CanInteract(PlayerAgent viewer)
        {
            Verb verb = VerbFor(viewer);
            return verb != Verb.None && verb != Verb.Wary && InHand(viewer, handReach);
        }

        public void Interact(PlayerAgent viewer)
        {
            if (IsMine(viewer)) pressedAt = Time.time;
            else ActRpc();
        }

        void TickHold()
        {
            if (pressedAt < 0f) return;
            PlayerAgent viewer = Game.localPlayer;
            if (viewer == null || !CanInteract(viewer) || UiFocus.gameplayBlocked)
            {
                pressedAt = -1f;
                return;
            }
            if (!GameInput.RawHeld(GameButton.Interact))
            {
                pressedAt = -1f;
                ActRpc();
                return;
            }
            if (Time.time - pressedAt < holdSeconds) return;
            pressedAt = -1f;
            if (Game.ui != null && Game.ui.animal != null) Game.ui.animal.Show(this);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        void ActRpc(RpcParams rpcParams = default) => ServerAct(Game.FindPlayer(rpcParams.Receive.SenderClientId));

        public bool ServerAct(PlayerAgent player)
        {
            if (!IsServer || player == null || !InHand(player, handReach + 0.8f)) return false;
            switch (VerbFor(player))
            {
                case Verb.Feed: return ServerFeed(player);
                case Verb.Milk: return ServerCollect(player, 2, "Leite fresquinho.");
                case Verb.Shear: return ServerCollect(player, 3, AnimalWords.IsFeminine(kind) ? "Ficou mais leve e meio ofendida." : "Ficou mais leve.");
                case Verb.Gather: return ServerCollect(player, 1, null);
                case Verb.Saddle: return ServerSaddle(player);
                case Verb.Lead:
                    ServerLead(player);
                    return true;
                case Verb.Untie:
                    ServerLead(null);
                    return true;
                case Verb.Ride: return ServerMount(player);
                case Verb.Perch: return ServerPerch(player);
                case Verb.Pet: return ServerPet(player);
                default: return false;
            }
        }

        bool ServerFeed(PlayerAgent player)
        {
            if (Time.time - mealAt < mealPause)
            {
                Tell(player, shownName + " ainda está mastigando.", false);
                return false;
            }
            if (isTamed && fed > 96f && bond >= fullTrust)
            {
                Tell(player, shownName + " está de barriga cheia.", false);
                return false;
            }
            ItemDefinition food = HeldBy(player);
            if (!player.inventory.ServerConsume(Game.items.IndexOf(food.id), 1)) return false;
            mealAt = Time.time;
            FaceTo(player.transform.position);
            Linger(AnimalState.Graze, 3.2f);
            fed = Mathf.Min(100f, fed + 38f);
            joy = Mathf.Min(100f, joy + 8f);
            bond = Mathf.Min(fullTrust, bond + trustPerMeal * (food.id == kind.food[0] ? 1.35f : 1f));
            JoyRpc(bond >= fullTrust ? (byte)2 : (byte)1);
            if (!isTamed && bond >= fullTrust) ServerTame(player);
            else if (isTamed && kind.hide > 0 && Random.value < 0.35f) ResourceSystem.GiveShown(player, FarmRules.manure, 1, transform.position);
            ShowCare();
            return true;
        }

        bool ServerPet(PlayerAgent player)
        {
            if (Time.time - petAt < petPause) return false;
            petAt = Time.time;
            FaceTo(player.transform.position);
            Linger(AnimalState.Idle, 2f);
            joy = Mathf.Min(100f, joy + 10f);
            if (!isTamed) bond = Mathf.Min(fullTrust - 1f, bond + 6f);
            JoyRpc(1);
            ShowCare();
            return true;
        }

        bool ServerCollect(PlayerAgent player, int amount, string word)
        {
            ushort item = Game.items.IndexOf(kind.product);
            if (item == 0) return false;
            if (joy > 75f && amount > 1) amount++;
            player.inventory.ServerAddOrDrop(new ItemStack(item, amount));
            product = 0f;
            ServerMark(productTrait, false);
            if (kind.product == "la") shornShown.Value = true;
            FaceTo(player.transform.position);
            Linger(AnimalState.Idle, 2.5f);
            JoyRpc(kind.product == "leite" ? (byte)3 : kind.product == "la" ? (byte)4 : (byte)0);
            if (word != null) Tell(player, word, false);
            return true;
        }

        bool ServerSaddle(PlayerAgent player)
        {
            if (!player.inventory.ServerConsume(Game.items.IndexOf(saddleId), 1)) return false;
            ServerMark(saddledTrait, true);
            Linger(AnimalState.Idle, 2f);
            JoyRpc(5);
            Tell(player, shownName + " aceitou a sela. Chame com {Whistle} de longe.", false);
            return true;
        }

        public bool ServerTame(PlayerAgent player)
        {
            if (!IsServer || player == null || !isAlive || isTamed || !kind.farmed) return false;
            if (AnimalFarm.CountOf(player) >= AnimalFarm.mostPerOwner)
            {
                Tell(player, "Você já tem bicho demais para cuidar.", true);
                return false;
            }
            ServerMark(tamedTrait, true);
            ownerName.Value = BuildingSystem.ToFixed32(player.displayName);
            ownerGroup.Value = player.groupId.Value;
            bond = fullTrust;
            fed = Mathf.Max(fed, 60f);
            if (petName.Value.Length == 0) petName.Value = BuildingSystem.ToFixed32(AnimalWords.AnyName());
            SetHome(transform.position);
            followShown.Value = true;
            ServerJoin(new AnimalHerd(transform.position));
            ShowCare();
            Tell(player, shownName + " agora é sua companhia. Leve para casa e feche a porteira.", false);
            return true;
        }

        void SetHome(Vector3 point)
        {
            homePoint = point;
            homeKnown = true;
            enemy.Rehome(point);
            if (isTamed && herd != null) herd.Settle(point);
        }

        void ShowCare()
        {
            Put(trustShown, bond);
            Put(fedShown, fed);
            Put(joyShown, joy);
            if (carryingShown.Value != carrying >= 0f) carryingShown.Value = carrying >= 0f;
        }

        static void Put(NetworkVariable<byte> shown, float value)
        {
            byte next = (byte)Mathf.Clamp(Mathf.RoundToInt(value), 0, 100);
            if (shown.Value != next) shown.Value = next;
        }

        public void Settle(Vector3 point)
        {
            enemy.Relocate(point);
            SetHome(point);
        }

        void Linger(AnimalState next, float seconds)
        {
            ServerStay(next, seconds);
            tendUntil = Time.time + seconds;
        }

        void FaceTo(Vector3 point) => enemy.FaceNow(point - transform.position);

        static void Tell(PlayerAgent player, string text, bool bad)
        {
            if (player != null && Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, text, bad ? UiTheme.bad : UiTheme.good);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void RenameRpc(FixedString32Bytes wanted, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (!IsMine(player) || !InHand(player, 8f)) return;
            string clean = NetText.CleanPlayerName(wanted.ToString());
            if (string.IsNullOrWhiteSpace(clean) || NetText.SameName(clean, NetText.defaultPlayerName)) return;
            petName.Value = BuildingSystem.ToFixed32(clean);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void OrderRpc(bool follow, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (IsMine(player) && InHand(player, 8f)) ServerOrder(follow);
        }

        public void AskAct() => ActRpc();

        public void ServerFill()
        {
            fed = 100f;
            joy = 90f;
            ShowCare();
        }

        public void ServerOrder(bool follow)
        {
            if (!IsServer) return;
            followShown.Value = follow;
            if (follow) return;
            SetHome(transform.position);
            ServerLead(null);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void UnsaddleRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (!IsMine(player) || !InHand(player, 8f) || !isSaddled || isRidden) return;
            ServerMark(saddledTrait, false);
            player.inventory.ServerAddOrDrop(new ItemStack(Game.items.IndexOf(saddleId), 1));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void ReleaseRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (!IsMine(player) || !InHand(player, 8f) || isRidden) return;
            if (isSaddled) player.inventory.ServerAddOrDrop(new ItemStack(Game.items.IndexOf(saddleId), 1));
            ServerLead(null);
            perchShown.Value = 0;
            traits.Value = (byte)(traits.Value & ~(tamedTrait | saddledTrait | pennedTrait | productTrait));
            petName.Value = default;
            ownerName.Value = default;
            ownerGroup.Value = 0;
            followShown.Value = false;
            bond = 50f;
            ShowCare();
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void JoyRpc(byte strength) => ShowJoy(strength);

        public void ServerRenameOwner(string old, string next)
        {
            if (IsServer && isTamed && BuildingSystem.SameName(owner, old)) ownerName.Value = BuildingSystem.ToFixed32(next);
        }

        public AnimalSave ServerCapture()
        {
            return new AnimalSave
            {
                id = enemy.enemyId,
                name = petName.Value.ToString(),
                owner = owner,
                group = ownerGroup.Value,
                position = transform.position,
                yaw = transform.eulerAngles.y,
                home = homeSpot,
                health = enemy.health.Value,
                trust = bond,
                fed = fed,
                joy = joy,
                age = age,
                product = product,
                carrying = carrying,
                breedRest = breedRest,
                coat = coatShown.Value,
                shorn = shornShown.Value,
                saddled = isSaddled,
                follows = follows
            };
        }

        public void ServerRestore(AnimalSave save)
        {
            if (!IsServer || save == null) return;
            traits.Value = (byte)(tamedTrait | (save.saddled ? saddledTrait : 0));
            petName.Value = BuildingSystem.ToFixed32(save.name ?? string.Empty);
            ownerName.Value = BuildingSystem.ToFixed32(save.owner ?? string.Empty);
            ownerGroup.Value = save.group;
            bond = save.trust;
            fed = Mathf.Clamp(save.fed, 0f, 100f);
            joy = Mathf.Clamp(save.joy, 0f, 100f);
            age = Mathf.Max(0f, save.age);
            product = Mathf.Clamp01(save.product);
            carrying = save.carrying;
            breedRest = save.breedRest;
            followShown.Value = save.follows;
            coatShown.Value = (byte)Mathf.Clamp(save.coat, 0, 255);
            shornShown.Value = save.shorn;
            if (save.health > 0f) enemy.health.Value = Mathf.Min(save.health, enemy.healthMax.Value);
            ServerMark(productTrait, product >= 1f && !string.IsNullOrEmpty(kind.product) && !isYoung);
            SetHome(save.home);
            ServerJoin(new AnimalHerd(transform.position));
            ShowCare();
        }
    }
}
