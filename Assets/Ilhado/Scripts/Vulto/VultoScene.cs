using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(850)]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public sealed partial class VultoScene : MonoBehaviour
    {
        const float longest = 70f;
        const float skyWait = 4f;
        const float tossWait = 3f;

        internal static VultoScene current { get; private set; }
        internal static System.Action<string> traced;
        internal static System.Action<VultoSceneTune> tuned;

        PlayerAgent player;
        VultoActor actor;
        VultoStage stage;
        VultoSceneSound sound;
        VultoShards shards;
        IEnumerator act;
        VultoSceneTune tune = new VultoSceneTune();
        GameObject holder;
        float clock;
        float realStart;
        bool live;
        bool backdrop;

        public static bool isPlaying => current != null && current.live;
        internal float seconds => clock;
        internal string beat { get; private set; } = string.Empty;
        internal VultoActor figure => actor;
        internal VultoStage platform => stage;

        internal static void ResetStatics()
        {
            current = null;
            traced = null;
            tuned = null;
        }

        void Awake()
        {
            current = this;
            GameEvents.sessionEnded += Abort;
            GameEvents.localDied += Died;
        }

        void OnDestroy()
        {
            GameEvents.sessionEnded -= Abort;
            GameEvents.localDied -= Died;
            Stop();
            if (current == this) current = null;
        }

        void OnApplicationQuit() => Stop();

        void Abort() => Stop();

        void Died(string killer) => Stop();

        internal static bool CanBegin(PlayerAgent player)
        {
            if (current == null || current.live || player == null || !player.isAlive || !VultoStage.Supported()) return false;
            if (UiFocus.isActive || Game.session == null || Game.session.state != SessionState.InGame || Game.pixels == null) return false;
            PlayerMotor motor = player.motor;
            return motor != null && !motor.respawnPending;
        }

        internal static bool Begin(VultoActor figure, PlayerAgent player)
        {
            if (!CanBegin(player) || figure == null) return false;
            return current.Open(figure, player);
        }

        internal void Foresee(float aspect)
        {
            if (live) return;
            Warm(aspect);
            VultoSceneSound.Foresee();
        }

        void Warm(float aspect)
        {
            if (live || shards != null && Mathf.Abs(shards.aspect - aspect) < 0.01f && !shards.spent) return;
            shards = VultoShards.Prepare(aspect, (int)(tune.shards * (QualitySettings.GetQualityLevel() > 0 ? 1f : 0.5f)), (int)tune.plates);
        }

        bool Open(VultoActor figure, PlayerAgent agent)
        {
            player = agent;
            actor = figure;
            Camera world = agent.cameraRig.worldCamera;
            if (tuned != null)
            {
                tune = new VultoSceneTune();
                tuned(tune);
                shards = null;
            }
            Warm(world.aspect);
            holder = new GameObject("Cena") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(holder);
            stage = new VultoStage(holder, tune);
            live = true;
            clock = 0f;
            backdrop = false;
            realStart = Time.realtimeSinceStartup;
            if (!stage.Build(world, agent.cameraRig.viewModelCamera, actor, shards))
            {
                Stop();
                return false;
            }
            sound = new VultoSceneSound(holder);
            Capture(true);
            actor.stepped += OnStep;
            StartCoroutine(Take());
            return true;
        }

        void Capture(bool on)
        {
            UiFocus.captive = on;
            if (player == null) return;
            if (player.cameraRig != null) player.cameraRig.held = on;
            if (player.motor == null) return;
            player.motor.detached = on;
            if (!on) player.motor.pinned = false;
            if (!on) return;
            if (player.buildTool != null && player.buildTool.isActive) player.buildTool.Cancel();
            if (Game.ui != null && Game.ui.isTyping) Game.ui.hud.chat.Cancel();
            player.vitals.LeaveWorldRpc();
        }

        IEnumerator Take()
        {
            var last = new WaitForEndOfFrame();
            stage.HideHud();
            EarVeil.Shut(0.6f);
            yield return last;
            if (!live) yield break;
            stage.TakeHeld();
            actor.tempo = 0f;
            actor.Cloak(true);
            EarVeil.Shut(0.95f);
            Camera arms = player.cameraRig.viewModelCamera;
            int armsMask = arms != null ? arms.cullingMask : 0;
            if (arms != null) arms.cullingMask = 0;
            for (int i = 0; i < 3; i++)
            {
                yield return last;
                if (!live)
                {
                    if (arms != null) arms.cullingMask = armsMask;
                    yield break;
                }
                if (stage.Clean()) break;
            }
            if (arms != null) arms.cullingMask = armsMask;
            EarVeil.Shut(1f);
            actor.Mount(Layers.stage);
            actor.stageBlend = 0.0001f;
            stage.Raise(actor.transform.position + Vector3.up * 1.25f);
            backdrop = true;
            clock = 0f;
            act = Play();
        }

        void LateUpdate()
        {
            if (!live) return;
            if (player == null || Game.localPlayer != player || Game.session == null || Game.session.state != SessionState.InGame || Time.realtimeSinceStartup - realStart > (Time.captureFramerate > 0 ? 900f : longest + 40f))
            {
                Stop();
                return;
            }
            if (!backdrop) return;
            try
            {
                clock += step;
                if (act != null && !act.MoveNext())
                {
                    Stop();
                    return;
                }
                if (clock > longest)
                {
                    Stop();
                    return;
                }
                if (stage != null) Render();
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
                Stop();
            }
        }

        void Mark(string name)
        {
            beat = name;
            traced?.Invoke(name);
        }

        internal void Stop()
        {
            if (!live) return;
            live = false;
            act = null;
            StopAllCoroutines();
            bool away = beat != "queda" && beat != "fim";
            beat = string.Empty;
            if (actor != null)
            {
                actor.stepped -= OnStep;
                actor.Dismiss();
            }
            actor = null;
            if (sound != null) sound.Silence();
            sound = null;
            if (stage != null) stage.Dispose();
            stage = null;
            shards = null;
            if (holder != null) Destroy(holder);
            holder = null;
            EarVeil.Shut(0f);
            UiFocus.captive = false;
            if (player != null)
            {
                if (player.cameraRig != null)
                {
                    player.cameraRig.held = false;
                    if (player.cameraRig.isActive) player.cameraRig.Snap();
                }
                if (player.motor != null && (player.motor.pinned || player.motor.detached))
                {
                    if (player.motor.pinned) player.motor.Spare();
                    player.motor.detached = player.motor.pinned = false;
                }
                if (away && player.IsSpawned && player.vitals != null) player.vitals.ReturnRpc(false);
            }
            player = null;
            traced?.Invoke("parou");
        }
    }
}
