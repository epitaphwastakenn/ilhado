using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class Generator : DefenseDevice, IInteractable
    {
        const float syncStep = 0.25f;
        const float needleSweep = 144f;
        const float shake = 0.0032f;
        const float dayGlow = 0.12f;
        const float nightGlow = 0.6f;

        public float tankLiters = 60f;
        public float litersPerMinute = 0.67f;
        public float powerRange = 20f;
        public bool muffled;
        public float voiceVolume = 1f;
        public Transform fan;
        public Transform flap;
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
        Quaternion fanRest = Quaternion.identity;
        Quaternion flapRest = Quaternion.identity;
        float fanTurn;
        float flapLift;
        float serverFuel;
        float nextRequest;
        float power;
        float shownFuel = -1f;
        float linkShown;
        int lampShown = -1;
        bool headless;

        public bool isRunning => isUsable && running.Value && fuel.Value > 0f;
        public float room => IsServer ? tankLiters - serverFuel : tankLiters - fuel.Value;
        public float fuel01 => tankLiters > 0f ? Mathf.Clamp01(fuel.Value / tankLiters) : 0f;
        public override string killerName => "um gerador";

        void Awake()
        {
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            if (body != null) bodyRest = body.localPosition;
            if (needle != null) needleRest = needle.localRotation;
            if (fan != null) fanRest = fan.localRotation;
            if (flap != null) flapRest = flap.localRotation;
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
            if (serverFuel < 0.1f || player == null || player.inventory == null) return;
            float saved = FuelCan.ServerStore(player.inventory, serverFuel);
            serverFuel = 0f;
            if (saved >= 1f) Tell(player, FuelCan.Whole(saved) + " L do gerador voltaram para os seus galões.", UiTheme.good);
        }

        public void ServerPour(float liters)
        {
            if (!IsServer || liters <= 0f) return;
            serverFuel = Mathf.Min(tankLiters, serverFuel + liters);
            fuel.Value = serverFuel;
        }

        public void ServerSwitch(bool on)
        {
            if (IsServer) running.Value = on && serverFuel > 0f;
        }

        public bool ServerWelcomes(PlayerAgent player) => player != null && player.isAlive && isUsable && BuildingSystem.IsAlly(piece, player) && Vector3.Distance(player.eyePosition, piece.center) < 5.5f && InteractSight.ServerReaches(player, this);

        public void ServerSet(float liters, bool on)
        {
            if (!IsServer) return;
            serverFuel = Mathf.Clamp(liters, 0f, tankLiters);
            fuel.Value = serverFuel;
            running.Value = on && serverFuel > 0f;
        }

        bool Pours(PlayerAgent viewer)
        {
            PlayerInventory inventory = viewer != null ? viewer.inventory : null;
            if (inventory == null || inventory.model == null) return false;
            if (inventory.fuelJob == FuelJob.Generator) return true;
            if (fuel.Value > tankLiters - 1f) return false;
            if (FuelCan.Is(inventory.heldStack)) return inventory.TryFuelCan(true, out _, out _);
            return fuel.Value < 1f && FuelCan.TryBest(inventory.model, true, out _, out _);
        }

        string TimeLeft()
        {
            int minutes = Mathf.CeilToInt(fuel.Value / Mathf.Max(0.01f, litersPerMinute));
            return minutes < 90 ? minutes + " min" : (minutes / 60) + "h" + (minutes % 60).ToString("00");
        }

        public override string Prompt(PlayerAgent viewer)
        {
            string tank = " (" + FuelCan.Whole(fuel.Value) + " de " + Mathf.RoundToInt(tankLiters) + " L" + (fuel.Value > 0f ? ", " + TimeLeft() : "") + ")";
            if (Pours(viewer)) return (viewer.inventory.isFueling ? "[E] Parar de abastecer" : "[E] Abastecer o gerador") + tank;
            if (fuel.Value <= 0f) return "Gerador sem gasolina: traga um galão";
            return (running.Value ? "[E] Desligar o gerador" : "[E] Ligar o gerador") + tank;
        }

        public string GetPrompt(PlayerAgent viewer) => viewer == null || !isUsable || !BuildingSystem.IsAlly(piece, viewer) ? null : Prompt(viewer);

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && isUsable && BuildingSystem.IsAlly(piece, viewer) && (fuel.Value > 0f || Pours(viewer));

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer)) return;
            if (Pours(viewer)) viewer.inventory.AskFuel(FuelJob.Generator, this, default);
            else UseRpc(!running.Value);
        }

        [Rpc(SendTo.Server)]
        void UseRpc(bool wanted, RpcParams rpcParams = default)
        {
            if (Time.time < nextRequest || !Accepts(rpcParams, out PlayerAgent player)) return;
            nextRequest = Time.time + 0.25f;
            if (serverFuel > 0f) running.Value = wanted;
        }

        void OnRunning(bool previous, bool next)
        {
            if (muffled)
            {
                if (next) Sfx.PlayAt(SfxId.GunSuppressedClose, smoke != null ? smoke.transform.position : transform.position, 0.45f, 0.72f, voice != null ? voice.range : 8f);
                if (next && smoke != null && !headless) smoke.Emit(9);
            }
            else Sfx.PlayAt(next ? SfxId.GeneratorStart : SfxId.GeneratorStop, transform.position + Vector3.up * 0.4f, 0.9f, tankLiters > 100f ? 0.82f : 1f);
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
            if (voice != null) voice.Set(live, voiceVolume, Mathf.Lerp(0.6f, 1f, power));
            if (smoke != null && !live && smoke.isEmitting) smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (body != null) body.localPosition = power > 0.01f ? bodyRest + new Vector3(Mathf.Sin(Time.time * 83f), Mathf.Abs(Mathf.Sin(Time.time * 97f)), Mathf.Sin(Time.time * 71f)) * (muffled ? shake * 0.35f * power : shake * power) : bodyRest;
            Stir(dt);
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

        void Stir(float dt)
        {
            if (power <= 0.001f && flapLift <= 0.001f) return;
            if (fan != null)
            {
                fanTurn = Mathf.Repeat(fanTurn + dt * power * 1500f, 360f);
                fan.localRotation = fanRest * Quaternion.Euler(fanTurn, 0f, 0f);
            }
            if (flap == null) return;
            flapLift = Mathf.MoveTowards(flapLift, power > 0.4f ? 0.62f + 0.38f * Mathf.PerlinNoise(Time.time * 17f, 3.1f) : 0f, dt * 9f);
            flap.localRotation = flapRest * Quaternion.Euler(0f, 0f, flapLift * -58f);
        }

        public static bool Planning(PlayerAgent player)
        {
            if (player == null || !player.isAlive) return false;
            BuildTool tool = player.buildTool;
            BuildPiece chosen = tool != null ? tool.selected : null;
            if (chosen != null && (Defenses.RangeOf(chosen) > 0f || chosen.id == Defenses.sentryId)) return true;
            if (tool != null && tool.hammerPiece != null && tool.hammerPiece.device != null) return true;
            return player.interactor != null && (player.interactor.current is Generator || player.interactor.current is DefenseBox box && box.piece != null && box.piece.device is Sentry);
        }

        void ShowLinks(float dt)
        {
            PlayerAgent viewer = Game.localPlayer;
            bool wanted = isRunning && viewer != null && (viewer.transform.position - transform.position).sqrMagnitude < (powerRange + 30f) * (powerRange + 30f) && Planning(viewer);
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
