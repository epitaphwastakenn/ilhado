using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(905)]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public sealed class VultoMenu : MonoBehaviour
    {
        enum Stage : byte { Waiting, Looking, Judging, Coming, Staring, Going, Checking }

        const float size = 5.5f;
        const float chance = 0.01f;
        const float calmPace = 0.72f;
        const float stareSeconds = 20f;
        const float mouseReach = 0.085f;
        const int pairCount = 18;
        const int ringSpots = 9;

        static readonly int rimId = Shader.PropertyToID("_VultoRim");

        internal static bool invited;
        internal static System.Action<string, VultoMenu> traced;

        readonly VultoViewer viewer = new VultoViewer();
        readonly VultoEye lens = new VultoEye();
        readonly System.Random random = new System.Random();
        readonly List<Vector3> spots = new List<Vector3>(VultoEye.poseLimit);
        readonly float[] shares = new float[VultoEye.poseLimit];
        readonly int[] pixels = new int[VultoEye.poseLimit];
        readonly Vector3[] places = new Vector3[20];
        readonly Quaternion[] turns = new Quaternion[20];
        Transform[] bones;
        MaterialPropertyBlock block;
        VultoActor actor;
        Stage stage;
        Vector3 hidden;
        Vector3 stand;
        float readyAt = -1f;
        float stageAt;
        float travelled;
        float distance;
        int ticket;
        int clean;
        int tries;

        internal VultoActor figure => actor;
        internal string phase => stage.ToString();
        internal string story => $"{stage} tentativas {tries} julgadas {judged} melhor {bestShare:0.00} calmo {Quiet()} pronto {readyAt:0.0}";
        bool grounding;
        int judged;
        float bestShare;
        internal Vector3 mouth => stand;
        internal float shownSeconds => Time.unscaledTime - stageAt;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            invited = false;
            traced = null;
        }

        void Start()
        {
            VultoMemory.CountLaunch();
            bool drawn = VultoMemory.launches > 1 && random.NextDouble() < chance;
            if (!drawn && !invited) enabled = false;
            else if (MenuStage.current != null) MenuStage.current.hurried = true;
        }

        void OnDestroy() => End();

        void End()
        {
            if (actor != null)
            {
                traced?.Invoke("saiu", this);
                actor.Show(false);
                actor.Dismiss();
                actor = null;
            }
            if (lens.isAlive) lens.Close();
            if (MenuStage.current != null) MenuStage.current.held = false;
            enabled = false;
        }

        static bool Quiet()
        {
            if (Game.session == null || Game.session.state != SessionState.Menu || Game.localPlayer != null || Game.ui == null || Game.ui.mainMenu == null || !Game.ui.mainMenu.isOpen) return false;
            return UpdateManager.instance == null || !UpdateManager.instance.hasUpdate && !UpdateManager.instance.isBusy;
        }

        void LateUpdate()
        {
            Camera view = Game.session != null ? Game.session.menuCamera : null;
            if (stage != Stage.Waiting && (Game.session == null || Game.session.state != SessionState.Menu || view == null || !view.enabled))
            {
                End();
                return;
            }
            if (stage == Stage.Waiting)
            {
                Wait(view);
                return;
            }
            if (actor == null && (MenuStage.current == null || !MenuStage.current.isAloft))
            {
                Rest();
                return;
            }
            viewer.Refresh(null, view, Time.unscaledDeltaTime);
            switch (stage)
            {
                case Stage.Looking:
                    Look();
                    break;
                case Stage.Judging:
                    Choose();
                    break;
                case Stage.Coming:
                    if (Travel(distance)) Turn(Stage.Staring);
                    break;
                case Stage.Staring:
                    actor.Stand();
                    if (MouseNear() || Time.unscaledTime - stageAt > stareSeconds || !Quiet()) Turn(Stage.Going);
                    break;
                case Stage.Going:
                    if (Travel(0f)) Turn(Stage.Checking);
                    break;
                default:
                    Check();
                    break;
            }
            if (actor != null) Enlarge();
        }

        void Rest()
        {
            grounding = false;
            ticket = 0;
            readyAt = -1f;
            if (lens.isAlive) lens.Close();
            Turn(Stage.Waiting);
        }

        void Turn(Stage next)
        {
            stage = next;
            stageAt = Time.unscaledTime;
        }

        void Wait(Camera view)
        {
            if (Game.localPlayer != null || Game.session != null && Game.session.state != SessionState.Menu)
            {
                End();
                return;
            }
            bool ready = Quiet() && view != null && view.enabled && Game.terrain != null && Game.terrain.isGenerated && Game.world == null && MenuStage.current != null && MenuStage.current.isReady && MenuStage.current.isAloft;
            if (!ready)
            {
                readyAt = -1f;
                return;
            }
            if (readyAt < 0f) readyAt = Time.unscaledTime + (invited ? 1f : 2f + (float)random.NextDouble() * 9f);
            if (Time.unscaledTime < readyAt) return;
            if (!lens.Open())
            {
                End();
                return;
            }
            Resources.LoadAsync<VultoActor>("Vulto");
            Turn(Stage.Looking);
        }

        float Range(float low, float high) => low + (float)random.NextDouble() * (high - low);

        void Look()
        {
            if (++tries > 2400)
            {
                End();
                return;
            }
            if (grounding)
            {
                spots.Clear();
                float far = Vector3.Distance(viewer.eye, stand);
                spots.Add(stand);
                spots.Add(hidden);
                spots.Add(Vector3.Lerp(stand, hidden, 0.5f));
                ticket = lens.Ask(viewer.view, stand + Vector3.up * size, spots, 0, 3, 0.05f, null, far * 2f + 400f, size, Vector3.up * far * 0.9f);
                if (ticket > 0) Turn(Stage.Judging);
                return;
            }
            spots.Clear();
            TerrainGenerator terrain = Game.terrain;
            var toward = new Vector3(viewer.eye.x, 0f, viewer.eye.z).normalized;
            for (int i = 0; i < 70 && spots.Count < pairCount * 2; i++)
            {
                Vector3 spot = Quaternion.Euler(0f, Range(-58f, 58f), 0f) * toward * (terrain.islandRadius * Range(0.2f, 0.95f));
                spot.y = terrain.GetHeight(spot.x, spot.z);
                if (spot.y < terrain.seaLevel + 1.5f || Vector3.Distance(viewer.eye, spot) > 580f || !Centred(spot)) continue;
                Vector3 away = Vector3.ProjectOnPlane(spot - viewer.eye, Vector3.up).normalized;
                float gap = Range(9f, 38f);
                Vector3 behind = spot + Quaternion.Euler(0f, Range(-100f, 100f), 0f) * away * gap;
                behind.y = terrain.GetHeight(behind.x, behind.z);
                if (behind.y < terrain.seaLevel + 1f || Mathf.Abs(behind.y - spot.y) > gap * 1.2f) continue;
                spots.Add(spot);
                spots.Add(behind);
            }
            if (spots.Count == 0) return;
            ticket = lens.Ask(viewer.view, viewer.eye + viewer.forward * 400f, spots, 0, spots.Count, 0.05f, null, 760f, size);
            if (ticket > 0) Turn(Stage.Judging);
        }

        bool Centred(Vector3 spot)
        {
            Vector3 port = viewer.view.WorldToViewportPoint(spot);
            if (port.z < 0f || port.x < 0.5f || port.x > 0.86f || port.y < 0.1f || port.y > 0.8f) return false;
            Vector3 later = viewer.view.WorldToViewportPoint(Quaternion.Euler(0f, -18f * MenuStage.orbitSpeed, 0f) * spot);
            return later.z > 0f && later.x > 0.36f && later.x < 0.93f && later.y > 0.05f;
        }

        void Choose()
        {
            if (!lens.Ready(ticket)) return;
            bool good = lens.Take(ticket, shares, pixels, out int _, out Vector3 _);
            ticket = 0;
            Turn(Stage.Looking);
            if (grounding)
            {
                grounding = false;
                if (good) bestShare = shares[0];
                if (good && shares[0] > 0.86f && shares[1] > 0.62f && shares[2] > 0.62f) Bring();
                return;
            }
            judged++;
            int fit = 0;
            for (int i = 0; good && i + 1 < spots.Count; i += 2)
            {
                if (shares[i] < 0.8f || pixels[i] < 20 || pixels[i + 1] != 0 || random.NextDouble() * ++fit >= 1.0) continue;
                stand = spots[i];
                hidden = spots[i + 1];
                distance = Vector3.Distance(stand, hidden);
                grounding = true;
            }
        }

        void Bring()
        {
            Vector3 way = Vector3.ProjectOnPlane(viewer.eye - hidden, Vector3.up);
            actor = VultoActor.Create(hidden, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
            if (actor == null)
            {
                End();
                return;
            }
            MenuStage.current.held = true;
            actor.shadow = 0f;
            actor.gazePoint = viewer.eye;
            VultoActor.Rig rig = actor.rig;
            bones = new[] { rig.hips, rig.spine, rig.chest, rig.neck, rig.head, rig.freeArm, rig.freeFore, rig.freeHand, rig.arm, rig.fore, rig.hand, rig.thighL, rig.shinL, rig.footL, rig.thighR, rig.shinR, rig.footR, rig.umbrella };
            block = new MaterialPropertyBlock();
            travelled = 0f;
            actor.Show(true);
            Turn(Stage.Coming);
            traced?.Invoke("posto", this);
        }

        bool Travel(float goal)
        {
            actor.gazePoint = viewer.eye;
            Vector3 course = Vector3.ProjectOnPlane(stand - hidden, Vector3.up).normalized;
            travelled = Vector3.Dot(actor.transform.position - hidden, course) * size;
            float left = (goal - travelled) / size;
            if (Mathf.Abs(left) < 0.025f) return true;
            Vector3 facing = viewer.eye - stand;
            float speed = Mathf.Min(calmPace * (distance > 18f ? 1.35f : 1f), Mathf.Sqrt(3f * Mathf.Abs(left)));
            actor.Walk(course * (Mathf.Sign(left) * speed), Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg);
            return false;
        }

        bool MouseNear()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return false;
            Vector2 pointer = mouse.position.ReadValue();
            return Near(new Vector2(pointer.x / Mathf.Max(1, Screen.width), pointer.y / Mathf.Max(1, Screen.height)));
        }

        internal bool Near(Vector2 pointer)
        {
            Vector3 port = viewer.view.WorldToViewportPoint(stand + Vector3.up * size);
            float aspect = viewer.view.aspect;
            return new Vector2((pointer.x - port.x) * aspect, pointer.y - port.y).magnitude < mouseReach;
        }

        internal void Startle()
        {
            if (stage == Stage.Staring) Turn(Stage.Going);
        }

        void Check()
        {
            actor.Stand();
            if (ticket > 0)
            {
                if (!lens.Ready(ticket)) return;
                bool good = lens.Take(ticket, shares, pixels, out int _, out Vector3 _);
                ticket = 0;
                clean = good && pixels[0] == 0 ? clean + 1 : 0;
                if (clean >= 2)
                {
                    End();
                    return;
                }
                if (good && pixels[0] > 0) Retreat();
            }
            spots.Clear();
            spots.Add(hidden);
            Vector3 away = Vector3.ProjectOnPlane(hidden - viewer.eye, Vector3.up).normalized;
            for (int r = 1; r <= 3; r++)
            {
                for (int k = 0; k < ringSpots; k++)
                {
                    Vector3 next = hidden + Quaternion.Euler(0f, (k - ringSpots / 2) * 28f, 0f) * away * (r * 10f);
                    next.y = Game.terrain.GetHeight(next.x, next.z);
                    spots.Add(next);
                }
            }
            ticket = lens.Ask(viewer.view, hidden + Vector3.up * size, spots, 0, spots.Count, 0.05f, null, Vector3.Distance(viewer.eye, hidden) + 60f, size);
        }

        void Retreat()
        {
            int best = -1;
            float nearest = float.MaxValue;
            for (int i = 1; i < spots.Count; i++)
            {
                if (pixels[i] != 0) continue;
                float gap = Vector3.Distance(spots[i], hidden);
                if (gap >= nearest) continue;
                nearest = gap;
                best = i;
            }
            if (best < 0) return;
            stand = hidden;
            hidden = spots[best];
            distance = nearest;
            travelled = nearest;
            actor.Place(hidden + Vector3.ProjectOnPlane(stand - hidden, Vector3.up).normalized * (travelled / size), actor.transform.eulerAngles.y);
            clean = 0;
            Turn(Stage.Going);
        }

        void Enlarge()
        {
            Transform root = actor.transform;
            Vector3 anchor = hidden;
            Vector3 origin = root.position;
            Vector3 shown = anchor + (origin - anchor) * size;
            float lift = Game.terrain.GetHeight(shown.x, shown.z) - shown.y;
            Vector3 raise = Vector3.up * lift;
            for (int i = 0; i < bones.Length; i++)
            {
                places[i] = bones[i].position;
                turns[i] = bones[i].rotation;
            }
            root.localScale = Vector3.one * size;
            for (int i = 0; i < bones.Length; i++) bones[i].SetPositionAndRotation(anchor + (places[i] - anchor) * size + raise, turns[i]);
            actor.shadeSkin.enabled = false;
            Vector3 rim = actor.rig.umbrella.TransformPoint(actor.rig.rim);
            for (int i = 0; i < actor.skins.Length; i++)
            {
                actor.skins[i].GetPropertyBlock(block);
                actor.Drape(i, block);
                block.SetVector(rimId, new Vector4(rim.x, rim.y, rim.z, actor.rig.rimRadius * size));
                actor.skins[i].SetPropertyBlock(block);
            }
        }
    }
}
