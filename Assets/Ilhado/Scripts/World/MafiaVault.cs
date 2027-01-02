using UnityEngine;

namespace Ilhado
{
    public sealed class MafiaVault : MonoBehaviour, IInteractable
    {
        public const string leafId = "cofre_porta";
        public const string wheelId = "cofre_volante";
        public const float turnSeconds = 25f;
        public const float reach = 4.2f;
        const float hingeSide = 1.68f;
        const float hingeDepth = -0.115f;
        const float middle = 1.15f;
        const float wheelDepth = 0.47f;
        const float openAngle = 104f;
        const float wheelSeconds = 1.6f;
        const float swingSeconds = 4.2f;
        const float beatSeconds = 0.2f;

        Transform leaf;
        Transform wheel;
        Rigidbody body;
        float clock;
        float shownTurn;
        float clickAt;
        float nextBeat;
        bool turning;
        bool settled = true;
        string prompt;
        int promptKey = -1;

        [System.NonSerialized] public bool holdForTest;

        public bool isOpen { get; private set; }
        public Vector3 center => transform.position + Vector3.up * middle;
        public bool isTurning => turning;
        public float openness => Mathf.Clamp01((clock - wheelSeconds) / swingSeconds);

        public static MafiaVault Raise(Transform root, PieceHooks.Hook hook)
        {
            GameObject leafPrefab = AbismoLibrary.PieceFor(leafId);
            GameObject wheelPrefab = AbismoLibrary.PieceFor(wheelId);
            if (leafPrefab == null || wheelPrefab == null)
            {
                Debug.LogWarning("[Cofre] Porta do cofre sem modelo.");
                return null;
            }
            AbismoPack.Fill(leafPrefab);
            AbismoPack.Fill(wheelPrefab);
            var holder = new GameObject("Cofre Bellacorte") { layer = Layers.world };
            holder.transform.SetParent(root, false);
            holder.transform.SetPositionAndRotation(hook.position, Quaternion.Euler(0f, hook.yaw, 0f));
            var vault = holder.AddComponent<MafiaVault>();
            var pivot = new GameObject("Folha") { layer = Layers.world };
            pivot.transform.SetParent(holder.transform, false);
            pivot.transform.localPosition = new Vector3(hingeSide, 0f, hingeDepth);
            vault.body = pivot.AddComponent<Rigidbody>();
            vault.body.isKinematic = true;
            vault.leaf = pivot.transform;
            Fit(leafPrefab, pivot.transform, Vector3.zero);
            vault.wheel = Fit(wheelPrefab, pivot.transform, new Vector3(-hingeSide, middle, wheelDepth));
            return vault;
        }

        static Transform Fit(GameObject prefab, Transform parent, Vector3 place)
        {
            GameObject made = Instantiate(prefab, parent);
            made.name = prefab.name;
            made.transform.SetLocalPositionAndRotation(place, Quaternion.identity);
            return made.transform;
        }

        public void SetOpen(bool open, bool instant)
        {
            if (open == isOpen && !instant) return;
            isOpen = open;
            turning = false;
            settled = instant;
            promptKey = -1;
            if (instant) clock = open ? wheelSeconds + swingSeconds : 0f;
            else Sfx.PlayAt(open ? SfxId.VaultOpen : SfxId.VaultClose, center);
            Pose();
        }

        public float Distance(Vector3 point)
        {
            Vector3 local = Quaternion.Inverse(transform.rotation) * (point - transform.position);
            return (local - new Vector3(Mathf.Clamp(local.x, -1.4f, 1.4f), Mathf.Clamp(local.y, 0f, 2.5f), Mathf.Clamp(local.z, -1.7f, 0.5f))).magnitude;
        }

        public bool IsBehind(Vector3 point) => (Quaternion.Inverse(transform.rotation) * (point - transform.position)).z < -0.8f;

        void Update()
        {
            TickHold();
            TickDial();
            if (settled) return;
            float goal = isOpen ? wheelSeconds + swingSeconds : 0f;
            clock = Mathf.MoveTowards(clock, goal, Time.deltaTime);
            Pose();
            if (!Mathf.Approximately(clock, goal)) return;
            settled = true;
            Sfx.PlayAt(SfxId.MoleClang, center, 0.5f, 0.8f);
        }

        void TickHold()
        {
            if (!turning) return;
            PlayerAgent local = Game.localPlayer;
            SecretVault vault = SecretVault.instance;
            bool held = !isOpen && vault != null && local != null && local.isAlive && (holdForTest || GameInput.gameplayEnabled && GameInput.RawHeld(GameButton.Interact)) && Distance(local.eyePosition) < reach;
            if (!held)
            {
                turning = false;
                return;
            }
            if (Time.time < nextBeat) return;
            nextBeat = Time.time + beatSeconds;
            vault.TurnVaultRpc();
        }

        void TickDial()
        {
            SecretVault vault = SecretVault.instance;
            float turn = vault != null ? vault.vaultTurn.Value : 0f;
            if (isOpen || Mathf.Approximately(turn, shownTurn)) return;
            bool forward = turn > shownTurn;
            shownTurn = Mathf.MoveTowards(shownTurn, turn, Time.deltaTime / turnSeconds * (forward ? 1.6f : 4f));
            Pose();
            if (!forward || Time.time < clickAt) return;
            clickAt = Time.time + Mathf.Lerp(0.3f, 0.14f, shownTurn);
            Sfx.PlayAt(SfxId.ReelClick, center, 1f, 0.7f + shownTurn * 0.5f);
        }

        void Pose()
        {
            float spin = Mathf.Clamp01(clock / wheelSeconds);
            float swing = openness;
            swing = swing * swing * (3f - 2f * swing);
            leaf.localRotation = Quaternion.Euler(0f, openAngle * swing, 0f);
            wheel.localRotation = Quaternion.Euler(0f, 0f, Dial(shownTurn) + spin * spin * (3f - 2f * spin) * 420f);
        }

        static float Dial(float turn) => Mathf.Sin(turn * 22f) * 95f + turn * 260f;

        static bool HasKey(PlayerAgent viewer)
        {
            ItemDefinition key = Game.items != null ? Game.items.Find(MafiaRules.vaultKeyId) : null;
            return key != null && viewer.inventory != null && viewer.inventory.model != null && viewer.inventory.model.Count(Game.items.IndexOf(MafiaRules.vaultKeyId)) > 0;
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (viewer == null || isOpen) return null;
            int share = Mathf.RoundToInt(shownTurn * 100f);
            int state = IsBehind(viewer.eyePosition) ? 0 : turning ? 1000 + share : HasKey(viewer) ? 1 : share > 0 ? 2000 + share : 2;
            if (state == promptKey) return prompt;
            promptKey = state;
            prompt = state switch
            {
                0 => "[E] Abrir por dentro",
                1 => "[E] Abrir com a chave do cofre",
                2 => "[E] Segure para girar o segredo: 25 segundos e muito barulho",
                _ => turning ? "Girando o segredo... " + share + "%" : "[E] Segure para girar o segredo: " + share + "%"
            };
            return prompt;
        }

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && !isOpen && SecretVault.instance != null && SecretVault.instance.IsSpawned && Distance(viewer.eyePosition) < reach;

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer)) return;
            if (HasKey(viewer) || IsBehind(viewer.eyePosition))
            {
                SecretVault.instance.UnlockVaultRpc();
                return;
            }
            turning = true;
            nextBeat = 0f;
        }
    }
}
