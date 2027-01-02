using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct SupplyMark
    {
        public Vector3 position;
        public Color color;
        public string label;
    }

    public partial class SupplyDropSystem
    {
        sealed class Show
        {
            public SupplyData drop;
            public Quaternion rest;
            public SupplyPlane plane;
            public SupplyParcel parcel;
            public GameObject plume;
            public GameObject mouth;
            public SupplyFlareShot flare;
            public string region;
            public bool warned;
            public bool dropped;
            public bool opened;
            public bool hit;
            public bool done;
            public bool seen;
        }

        const float promptReach = 45f;
        const float markSmoke = 16f;

        static readonly Color[] smokes = { new Color(0.42f, 0.86f, 0.36f, 1f), new Color(0.5f, 0.8f, 1f, 1f), new Color(1f, 0.62f, 0.2f, 1f), new Color(0.74f, 0.46f, 1f, 1f) };
        static readonly Color lockedColor = new Color(1f, 0.62f, 0.2f, 1f);
        static readonly Color openColor = new Color(0.45f, 0.92f, 0.45f, 1f);

        readonly List<Show> shows = new List<Show>();
        readonly List<SupplyMark> marks = new List<SupplyMark>();
        static string nearText;
        static int nearFrame = -10;

        public static IReadOnlyList<SupplyMark> visible => instance != null ? instance.marks : null;
        public static string prompt => SupplyFlare.prompt ?? (nearFrame >= Time.frameCount - 1 ? nearText : null);

        public static Color SmokeOf(int origin) => smokes[Mathf.Clamp(origin, 0, smokes.Length - 1)];

        void ClearShows()
        {
            for (int i = 0; i < shows.Count; i++) Drop(shows[i], true);
            shows.Clear();
            marks.Clear();
        }

        static void Drop(Show show, bool now)
        {
            if (show.plane != null) Pools.Despawn(show.plane.gameObject);
            if (show.parcel != null) Pools.Despawn(show.parcel.gameObject);
            if (show.mouth != null) Pools.Despawn(show.mouth);
            if (show.flare != null) Pools.Despawn(show.flare.gameObject);
            show.plane = null;
            show.parcel = null;
            show.mouth = null;
            show.flare = null;
            EndPlume(show, now);
        }

        static void EndPlume(Show show, bool now)
        {
            if (show.plume == null) return;
            foreach (ParticleSystem system in show.plume.GetComponentsInChildren<ParticleSystem>()) system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (now) Pools.Despawn(show.plume);
            else Pools.DespawnAfter(show.plume, markSmoke);
            show.plume = null;
        }

        void UpdateShows(float now)
        {
            marks.Clear();
            MarkCrates();
            FamilyDelivery.AddMarks(marks);
            if (drops.Count == 0 && shows.Count == 0) return;
            for (int i = 0; i < shows.Count; i++) shows[i].seen = false;
            for (int i = 0; i < drops.Count; i++)
            {
                SupplyData drop = drops[i];
                Show show = null;
                for (int k = 0; k < shows.Count && show == null; k++) if (shows[k].drop.Equals(drop)) show = shows[k];
                if (show == null)
                {
                    show = new Show { drop = drop, rest = RestOf(drop), region = SupplySpots.Region(drop.target) };
                    shows.Add(show);
                }
                show.seen = true;
            }
            for (int i = shows.Count - 1; i >= 0; i--)
            {
                Show show = shows[i];
                float age = now - show.drop.time;
                if (!show.seen || age > SupplyPlan.endTime)
                {
                    Drop(show, false);
                    if (!show.seen) shows.RemoveAt(i);
                    continue;
                }
                Announce(show, age);
                if (age >= SupplyPlan.warn && age < SupplyPlan.land + 1f || show.drop.called && age < SupplyPlan.land + 1f)
                {
                    int left = Mathf.CeilToInt(Mathf.Max(0f, SupplyPlan.land - age));
                    if (!CrateAt(show.drop.target)) marks.Add(new SupplyMark { position = show.drop.target, color = lockedColor, label = left > 0 ? "Carga cai em " + left + " s" : "Carga" });
                }
                if (CombatLibrary.canRender && SupplyLibrary.instance != null) Animate(show, age, SupplyLibrary.instance);
            }
        }

        static bool CrateAt(Vector3 spot)
        {
            for (int i = 0; i < SupplyCrate.all.Count; i++) if (SupplyCrate.all[i] != null && (SupplyCrate.all[i].transform.position - spot).sqrMagnitude < 4f) return true;
            return false;
        }

        void MarkCrates()
        {
            PlayerAgent local = Game.localPlayer;
            float nearest = promptReach * promptReach;
            for (int i = 0; i < SupplyCrate.all.Count; i++)
            {
                SupplyCrate crate = SupplyCrate.all[i];
                if (crate == null || !crate.isAvailable) continue;
                bool locked = crate.isLocked;
                marks.Add(new SupplyMark { position = crate.transform.position, color = locked ? lockedColor : openColor, label = locked ? "Carga trancada" : "Carga aberta" });
                if (!locked || local == null) continue;
                float away = (local.transform.position - crate.transform.position).sqrMagnitude;
                if (away >= nearest) continue;
                nearest = away;
                nearText = crate.LockText();
                nearFrame = Time.frameCount;
            }
        }

        static void Announce(Show show, float age)
        {
            if (Game.localPlayer == null) return;
            bool cavern = CavernSky.active;
            string from = SupplyLoot.OriginOf(show.drop.origin);
            if (!show.warned)
            {
                show.warned = true;
                if (age < SupplyPlan.warn - 3f)
                {
                    Sfx.Play(SfxId.Notify, 0.8f, 0.8f);
                    if (show.drop.called) GameEvents.Notify("Sinalizador aceso " + show.region + ". " + (cavern ? "Vem carga pelo teto!" : "Avião de carga a caminho!"), UiTheme.accent);
                    else GameEvents.Notify(cavern ? "O teto está estalando: vem carga lá de cima" : "Avião de carga a caminho. Olho no céu", UiTheme.accent);
                }
            }
            if (!show.dropped && age >= SupplyPlan.warn)
            {
                show.dropped = true;
                if (age < SupplyPlan.land - 2f) GameEvents.Notify("Carga " + from + " lançada " + show.region + ". Está marcada no mapa", UiTheme.accent);
            }
            if (show.hit || age < SupplyPlan.land) return;
            show.hit = true;
            if (age > SupplyPlan.land + 2f) return;
            GameEvents.Notify("A carga pousou. A tranca abre em " + Mathf.RoundToInt(SupplyPlan.lockSeconds) + " segundos", UiTheme.accent);
            Sfx.PlayAt(SfxId.SlamGround, show.drop.target, 1f, 0.85f, 190f);
            Sfx.PlayAt(SfxId.ImpactWood, show.drop.target, 1f, 0.6f, 90f);
            if (!CombatLibrary.canRender || SupplyLibrary.instance == null) return;
            GameObject dust = Pools.Spawn(SupplyLibrary.instance.dust, show.drop.target, show.rest);
            if (dust != null) Pools.DespawnAfter(dust, 6f);
            BossFx.Shake(show.drop.target, 45f, 0.5f);
        }

        static void Animate(Show show, float age, SupplyLibrary library)
        {
            SupplyData drop = show.drop;
            bool cavern = CavernSky.active;
            if (!cavern) AnimatePlane(show, age, library);
            else AnimateMouth(show, age, library);
            if (drop.called) AnimateFlare(show, age - SupplyPlan.calledAge, library);
            bool smoking = (drop.called || age >= SupplyPlan.warn + 2f) && age < SupplyPlan.land + 0.5f;
            if (smoking && show.plume == null)
            {
                show.plume = Pools.Spawn(library.plume, drop.target, Quaternion.identity);
                foreach (ParticleSystem system in show.plume.GetComponentsInChildren<ParticleSystem>())
                {
                    ParticleSystem.MainModule main = system.main;
                    main.startColor = SmokeOf(drop.origin);
                    system.Play(true);
                }
            }
            if (!smoking) EndPlume(show, false);
            if (age < SupplyPlan.warn) return;
            if (show.parcel == null && !show.done)
            {
                show.parcel = Pools.Spawn(library.parcel, drop.target, Quaternion.identity).GetComponent<SupplyParcel>();
                show.parcel.Begin(drop.origin);
            }
            if (show.parcel == null) return;
            SupplyPlan.Parcel(drop, show.rest, cavern, age, out Vector3 position, out Quaternion rotation);
            if (age < SupplyPlan.land)
            {
                show.parcel.Hang(position, rotation, SupplyPlan.Chute(age), age);
                if (!show.opened && age > SupplyPlan.warn + 1.3f)
                {
                    show.opened = true;
                    if (age < SupplyPlan.warn + 3f) Sfx.PlayAt(SfxId.ParachuteOpen, position, 1f, 0.75f, 320f);
                }
                return;
            }
            show.parcel.transform.SetPositionAndRotation(drop.target, show.rest);
            float since = age - SupplyPlan.land;
            show.parcel.Collapse(since, FireWind.now);
            bool boxed = since < 1.5f && !CrateAt(drop.target);
            if (show.parcel.box.gameObject.activeSelf != boxed) show.parcel.box.gameObject.SetActive(boxed);
            if (since < 6f) return;
            Pools.Despawn(show.parcel.gameObject);
            show.parcel = null;
            show.done = true;
        }

        static void AnimatePlane(Show show, float age, SupplyLibrary library)
        {
            float t = age - SupplyPlan.warn;
            if (t < -SupplyPlan.approach || t > SupplyPlan.leave)
            {
                if (show.plane != null) Pools.Despawn(show.plane.gameObject);
                show.plane = null;
                return;
            }
            SupplyPlan.Plane(show.drop, age, out Vector3 position, out Quaternion rotation);
            if (show.plane == null)
            {
                show.plane = Pools.Spawn(library.plane, position, rotation).GetComponent<SupplyPlane>();
                show.plane.Begin();
            }
            float gain = Mathf.Clamp01((t + SupplyPlan.approach) / 3f) * Mathf.Clamp01((SupplyPlan.leave - t) / 3f);
            show.plane.Fly(position, rotation, age, SupplyPlan.Ramp(age), t < 0f, gain);
        }

        static void AnimateMouth(Show show, float age, SupplyLibrary library)
        {
            float t = age - SupplyPlan.warn;
            float grow = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t + 7f) / 6f)) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((13f - t) / 4f));
            float cracks = Mathf.Clamp01((t + 14f) / 7f) * Mathf.Clamp01((15f - t) / 4f);
            if (cracks <= 0f)
            {
                if (show.mouth != null) Pools.Despawn(show.mouth);
                show.mouth = null;
                return;
            }
            var center = new Vector3(show.drop.target.x, show.drop.altitude, show.drop.target.z);
            CavernRoof.Mark(show.drop.seed, center, grow * 5.4f, cracks * (0.5f + 0.12f * Mathf.Sin(age * 6f)), 7f);
            if (show.mouth == null)
            {
                show.mouth = Pools.Spawn(library.mouth, center, Quaternion.identity);
                Sfx.PlayAt(SfxId.MoleCrack, center + Vector3.down * 8f, 1f, 0.8f, 340f);
                Sfx.PlayAt(SfxId.MoleRumble, center + Vector3.down * 8f, 0.9f, 0.9f, 340f);
            }
            show.mouth.transform.localScale = Vector3.one * Mathf.Max(0.001f, grow);
        }

        static void AnimateFlare(Show show, float since, SupplyLibrary library)
        {
            if (since < 0f || since > SupplyFlareShot.seconds)
            {
                if (show.flare != null) Pools.Despawn(show.flare.gameObject);
                show.flare = null;
                return;
            }
            if (show.flare == null)
            {
                show.flare = Pools.Spawn(library.flare, show.drop.target + Vector3.up, Quaternion.identity).GetComponent<SupplyFlareShot>();
                foreach (TrailRenderer trail in show.flare.GetComponentsInChildren<TrailRenderer>()) trail.Clear();
                if (since < 1f) Sfx.PlayAt(SfxId.RocketLaunch, show.drop.target, 0.6f, 1.5f, 160f);
            }
            show.flare.Fly(show.drop.target + Vector3.up * 1.2f, since, CavernSky.active ? show.drop.altitude : float.MaxValue);
        }
    }
}
