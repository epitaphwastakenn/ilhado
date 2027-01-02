using UnityEngine;

namespace Ilhado
{
    public sealed class AuroraPoint : MonoBehaviour, IInteractable
    {
        const float powerSeconds = 1.6f;
        const float leverSeconds = 1.1f;
        const float clickEvery = 0.4f;

        [System.NonSerialized] public bool holdForTest;

        SoundLoop hum;
        float charge;
        float clicked;
        bool charging;

        public int relay { get; private set; }
        public bool isCentral => relay < 0;
        public bool isCharging => charging;

        public static AuroraPoint Raise(PieceHooks.Hook hook, int relay)
        {
            var body = new GameObject(relay < 0 ? "Aurora Central" : "Aurora Rele " + (relay + 1)) { layer = Layers.item };
            body.transform.SetPositionAndRotation(hook.position, Quaternion.Euler(0f, hook.yaw, 0f));
            var zone = body.AddComponent<BoxCollider>();
            zone.isTrigger = true;
            var half = new Vector2(hook.size.x > 0.05f ? hook.size.x : 0.55f, hook.size.y > 0.05f ? hook.size.y : 0.5f);
            zone.center = new Vector3(0f, 0.6f, 0f);
            zone.size = new Vector3(half.x * 2f, 1.8f, half.y * 2f);
            AuroraPoint point = body.AddComponent<AuroraPoint>();
            point.relay = relay;
            point.hum = SoundLoop.Attach(body.transform, relay < 0 ? SfxId.ServerRoom : SfxId.GeneratorQuietLoop, relay < 0 ? 22f : 16f, 0.55f);
            return point;
        }

        void Update()
        {
            AuroraNet net = AuroraNet.instance;
            if (net == null) return;
            bool live = isCentral ? net.isOn : net.IsPowered(relay);
            if (live != hum.isPlaying) hum.Set(live, 0.55f, 1f);
            TickCharge(net);
        }

        bool Open(AuroraNet net) => !net.isOn && !net.isResting && (isCentral ? net.isReady : !net.IsAligned(relay));

        void TickCharge(AuroraNet net)
        {
            if (!charging) return;
            PlayerAgent local = Game.localPlayer;
            bool held = Open(net) && local != null && local.isAlive && GameInput.gameplayEnabled && (GameInput.RawHeld(GameButton.Interact) || holdForTest) && (local.transform.position - transform.position).sqrMagnitude < AuroraNet.reach * AuroraNet.reach;
            if (!held || !isCentral && net.IsPowered(relay))
            {
                charging = false;
                charge = 0f;
                return;
            }
            charge += Time.deltaTime / (isCentral ? leverSeconds : powerSeconds);
            if (Time.time >= clicked)
            {
                clicked = Time.time + clickEvery;
                Sfx.PlayAt(isCentral ? SfxId.ChainRattle : SfxId.ReelClick, transform.position + Vector3.up, 0.6f, 0.7f + charge * 0.5f, 18f);
            }
            if (charge < 1f) return;
            charging = false;
            charge = 0f;
            holdForTest = false;
            if (isCentral)
            {
                net.PullRpc();
                return;
            }
            net.PowerRpc(relay);
            Tune();
        }

        void Tune()
        {
            if (Game.ui != null && Game.ui.aurora != null) Game.ui.aurora.Show(relay);
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            AuroraNet net = AuroraNet.instance;
            if (net == null) return null;
            if (net.isOn) return "Rede Aurora no ar por mais " + AuroraNet.Minutes(net.listenLeft) + " min";
            if (net.isResting) return "Válvulas quentes demais. Religue em " + AuroraNet.Minutes(net.restLeft) + " min";
            if (charging) return (isCentral ? "Puxando a alavanca... " : "Religando a energia... ") + Mathf.RoundToInt(Mathf.Clamp01(charge) * 100f) + "%";
            if (isCentral) return net.isReady ? "[E] Segure para puxar a alavanca" : "Central muda: " + net.alignedCount + " de " + net.relayCount + " no ar. Falta: " + net.Missing();
            if (net.IsAligned(relay)) return "Antena alinhada. " + (net.isReady ? "Agora, a central" : "Falta: " + net.Missing());
            return net.IsPowered(relay) ? "[E] Alinhar a antena" : "[E] Segure para religar a energia";
        }

        public bool CanInteract(PlayerAgent viewer) => AuroraNet.instance != null && viewer != null && viewer.isAlive && Open(AuroraNet.instance);

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer) || charging) return;
            if (!isCentral && AuroraNet.instance.IsPowered(relay))
            {
                Tune();
                return;
            }
            charging = true;
            charge = 0f;
            clicked = 0f;
        }
    }
}
