using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class Generator : DefenseDevice, IInteractable
    {
        const float litersPerMinute = 1f;
        const float syncStep = 0.25f;
        const float needleSweep = 144f;
        const float shake = 0.0032f;
        const float dayGlow = 0.12f;
        const float nightGlow = 0.6f;

        public float tankLiters = 60f;
        public Transform body;
        public Transform needle;
        public MeshFilter[] lamps = new MeshFilter[0];
        public Mesh[] lampMeshes = new Mesh[0];
        public MeshFilter glass;
        public Mesh[] glassMeshes = new Mesh[0];
        public Light lamp;
        public float lampIntensity = 2.6f;
        public float lampRange = 9f;
        public ParticleSystem smoke;
        public SoundLoop voice;
        public Transform socket;
        public LineRenderer linkTemplate;

        public NetworkVariable<bool> running = new NetworkVariable<bool>();
        public NetworkVariable<float> fuel = new NetworkVariable<float>();

        readonly List<LineRenderer> links = new List<LineRenderer>();
        LampShade shade;
        Vector3 bodyRest;
        Quaternion needleRest = Quaternion.identity;
        float serverFuel;
        float nextRequest;
        float power;
        float shownFuel = -1f;
        float linkShown;
        int lampShown = -1;
        bool headless;

        public bool isRunning => isUsable && running.Value && fuel.Value > 0f;
        public float fuel01 => tankLiters > 0f ? Mathf.Clamp01(fuel.Value / tankLiters) : 0f;
        public override string killerName => "um gerador";

        void Awake()
        {
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            if (body != null) bodyRest = body.localPosition;
            if (needle != null) needleRest = needle.localRotation;
            if (linkTemplate != null) linkTemplate.gameObject.SetActive(false);
            if (lamp == null) return;
            if (headless) lamp.enabled = false;
            else shade = LampShade.Of(lamp, transform);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (!Defenses.generators.Contains(this)) Defenses.generators.Add(this);
            running.OnValueChanged += OnRunning;
            power = running.Value ? 1f : 0f;
            if (smoke != null && !headless && isRunning) smoke.Play();
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
            Defenses.generators.Remove(this);
            running.OnValueChanged -= OnRunning;
        }

        public override void ServerPrepare(StructureSave state, bool fresh)
        {
            serverFuel = fresh ? 0f : Mathf.Clamp(state.fuel, 0f, tankLiters);
            fuel.Value = serverFuel;
            running.Value = !fresh && !state.switchedOff && serverFuel > 0f;
        }

        public override void ServerCapture(StructureSave save)
        {
            save.fuel = serverFuel;
            save.switchedOff = !running.Value;
        }

        public override void ServerReturn(PlayerAgent player)
        {
            int cans = Mathf.FloorToInt(serverFuel / Vehicle.canLiters);
            for (int i = 0; i < cans; i++) player.inventory.ServerAddOrDrop(new ItemStack(CanItem(), 1));
        }

        public void ServerSet(float liters, bool on)
        {
            if (!IsServer) return;
            serverFuel = Mathf.Clamp(liters, 0f, tankLiters);
            fuel.Value = serverFuel;
            running.Value = on && serverFuel > 0f;
        }

        ushort CanItem() => Game.items != null ? Game.items.IndexOf(Vehicle.canItem) : (ushort)0;

        bool Pours(PlayerAgent viewer)
        {
            if (viewer == null || viewer.inventory == null || viewer.inventory.model == null || fuel.Value > tankLiters - 1f) return false;
            ushort can = CanItem();
            if (can == 0) return false;
            if (viewer.inventory.heldStack.item == can) return true;
            return fuel.Value < 1f && viewer.inventory.model.Count(can) > 0;
        }

        public override string Prompt(PlayerAgent viewer)
        {
            string tank = " (" + Mathf.CeilToInt(fuel.Value) + " de " + Mathf.RoundToInt(tankLiters) + " L)";
            if (Pours(viewer)) return "[E] Abastecer o gerador" + tank;
            if (fuel.Value <= 0f) return "Gerador sem gasolina: traga um galão";
            return (running.Value ? "[E] Desligar o gerador" : "[E] Ligar o gerador") + tank;
        }

        public string GetPrompt(PlayerAgent viewer) => viewer == null || !isUsable || !BuildingSystem.IsAlly(piece, viewer) ? null : Prompt(viewer);

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && isUsable && BuildingSystem.IsAlly(piece, viewer) && (fuel.Value > 0f || Pours(viewer));

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) UseRpc(!running.Value);
        }

        [Rpc(SendTo.Server)]
        void UseRpc(bool wanted, RpcParams rpcParams = default)
        {
            if (Time.time < nextRequest || !Accepts(rpcParams, out PlayerAgent player)) return;
            nextRequest = Time.time + 0.25f;
            if (Pours(player))
            {
                if (!player.inventory.ServerConsume(CanItem(), 1)) return;
                bool empty = serverFuel <= 0f;
                serverFuel = Mathf.Min(tankLiters, serverFuel + Vehicle.canLiters);
                fuel.Value = serverFuel;
                if (empty) running.Value = true;
                PourFxRpc();
                Tell(player, "Gerador: " + Mathf.RoundToInt(serverFuel) + " de " + Mathf.RoundToInt(tankLiters) + " L", UiTheme.good);
                return;
            }
            if (serverFuel > 0f) running.Value = wanted;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void PourFxRpc() => Sfx.PlayAt(SfxId.FuelPour, transform.position + Vector3.up * 0.8f, 0.8f, Random.Range(0.96f, 1.04f));

        void OnRunning(bool previous, bool next)
        {
            Sfx.PlayAt(next ? SfxId.GeneratorStart : SfxId.GeneratorStop, transform.position + Vector3.up * 0.4f, 0.9f);
            if (smoke == null || headless) return;
            if (next) smoke.Play();
            else smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void Update()
        {
            if (!IsSpawned) return;
            Settle();
            if (IsServer) Burn();
            if (!headless) Look();
        }

        void Burn()
        {
            if (!running.Value || !isUsable) return;
            serverFuel = Mathf.Max(0f, serverFuel - litersPerMinute / 60f * Time.deltaTime);
            if (serverFuel <= 0f)
            {
                fuel.Value = 0f;
                running.Value = false;
                PlayerAgent owner = Game.FindPlayerByName(piece.ownerDisplayName);
                Tell(owner, "O gerador ficou sem gasolina: as sentinelas dele pararam.", UiTheme.bad);
                return;
            }
            if (fuel.Value - serverFuel >= syncStep) fuel.Value = serverFuel;
        }

        void Look()
        {
            float dt = Time.deltaTime;
            bool live = isRunning;
            power = Mathf.MoveTowards(power, live ? 1f : 0f, dt * (live ? 1.6f : 1.1f));
            if (voice != null) voice.Set(live, 1f, Mathf.Lerp(0.6f, 1f, power));
            if (smoke != null && !live && smoke.isEmitting) smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (body != null) body.localPosition = power > 0.01f ? bodyRest + new Vector3(Mathf.Sin(Time.time * 83f), Mathf.Abs(Mathf.Sin(Time.time * 97f)), Mathf.Sin(Time.time * 71f)) * (shake * power) : bodyRest;
            if (needle != null && Mathf.Abs(shownFuel - fuel01) > 0.001f)
            {
                shownFuel = shownFuel < 0f ? fuel01 : Mathf.MoveTowards(shownFuel, fuel01, dt * 0.6f);
                needle.localRotation = needleRest * Quaternion.Euler(0f, 0f, Mathf.Lerp(needleSweep * -0.5f, needleSweep * 0.5f, shownFuel));
            }
            int state = live ? fuel01 < 0.12f ? 2 : 1 : fuel.Value <= 0f ? 3 : 0;
            if (state != lampShown)
            {
                lampShown = state;
                for (int i = 0; i < lamps.Length; i++) lamps[i].sharedMesh = lampMeshes[state];
                if (glass != null) glass.sharedMesh = glassMeshes[live ? 1 : 0];
            }
            if (shade != null)
            {
                bool lit = power > 0.02f;
                if (lamp.enabled != lit) lamp.enabled = lit;
                float flutter = live ? 0.94f + 0.06f * Mathf.PerlinNoise(Time.time * 9f, transform.position.x) : power * power;
                if (lit) shade.Shine(lampIntensity * flutter * Mathf.Lerp(dayGlow, nightGlow, Game.dayNight != null ? Game.dayNight.nightBlend : 1f), lampRange);
            }
            ShowLinks(dt);
        }

        public static bool Planning(PlayerAgent player)
        {
            if (player == null || !player.isAlive) return false;
            BuildTool tool = player.buildTool;
            BuildPiece chosen = tool != null ? tool.selected : null;
            if (chosen != null && (chosen.id == Defenses.generatorId || chosen.id == Defenses.sentryId)) return true;
            if (tool != null && tool.hammerPiece != null && tool.hammerPiece.device != null) return true;
            return player.interactor != null && (player.interactor.current is Generator || player.interactor.current is DefenseBox box && box.piece != null && box.piece.device is Sentry);
        }

        void ShowLinks(float dt)
        {
            PlayerAgent viewer = Game.localPlayer;
            bool wanted = isRunning && viewer != null && (viewer.transform.position - transform.position).sqrMagnitude < 2500f && Planning(viewer);
            linkShown = Mathf.MoveTowards(linkShown, wanted ? 1f : 0f, dt * 5f);
            int used = 0;
            if (linkShown > 0f && linkTemplate != null)
            {
                for (int i = 0; i < Defenses.sentries.Count; i++)
                {
                    Sentry sentry = Defenses.sentries[i];
                    if (sentry == null || !sentry.isUsable || sentry.source != this) continue;
                    if (used == links.Count) links.Add(Instantiate(linkTemplate, transform, false));
                    Sag(links[used++], socket != null ? socket.position : transform.position, sentry.plug);
                }
            }
            for (int i = 0; i < links.Count; i++)
            {
                if (links[i].gameObject.activeSelf != i < used) links[i].gameObject.SetActive(i < used);
            }
        }

        void Sag(LineRenderer line, Vector3 from, Vector3 to)
        {
            float drop = Mathf.Min(0.5f, Vector3.Distance(from, to) * 0.05f);
            int count = line.positionCount;
            for (int i = 0; i < count; i++)
            {
                float t = i / (count - 1f);
                line.SetPosition(i, Vector3.Lerp(from, to, t) + Vector3.down * (Mathf.Sin(t * Mathf.PI) * drop));
            }
            line.widthMultiplier = 0.045f * linkShown;
        }
    }
}
