using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class OrbitalSystem
    {
        sealed class Show
        {
            public OrbitalData strike;
            public OrbitalRig rig;
            public GroundCircle circle;
            public bool warned;
            public bool seen;
        }

        const float warningReach = 130f;

        static readonly string[] compass = { "norte", "nordeste", "leste", "sudeste", "sul", "sudoeste", "oeste", "noroeste" };
        static readonly Color dangerColor = new Color(1f, 0.14f, 0.1f, 1f);

        readonly List<Show> shows = new List<Show>();

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CallRpc(ulong client)
        {
            if (!CombatLibrary.canRender) return;
            PlayerAgent player = Game.FindPlayer(client);
            if (player != null) StrikeAudio.PlayCall(player.transform.position + Vector3.up * 1.5f, player == Game.localPlayer, true);
        }

        void ClearShows()
        {
            for (int i = 0; i < shows.Count; i++) Drop(shows[i]);
            shows.Clear();
        }

        static void Drop(Show show)
        {
            if (show.circle != null) Pools.Despawn(show.circle.gameObject);
            if (show.rig != null) Pools.Despawn(show.rig.gameObject);
            show.circle = null;
            show.rig = null;
        }

        void UpdateShows(float now)
        {
            if (strikes.Count == 0 && shows.Count == 0) return;
            for (int i = 0; i < shows.Count; i++) shows[i].seen = false;
            for (int i = 0; i < strikes.Count; i++)
            {
                OrbitalData strike = strikes[i];
                Show show = null;
                for (int k = 0; k < shows.Count && show == null; k++)
                {
                    if (shows[k].strike.Equals(strike)) show = shows[k];
                }
                if (show == null)
                {
                    show = new Show { strike = strike };
                    shows.Add(show);
                }
                show.seen = true;
            }
            OrbitalLibrary library = OrbitalLibrary.instance;
            for (int i = shows.Count - 1; i >= 0; i--)
            {
                float age = now - shows[i].strike.time;
                if (!shows[i].seen || age > OrbitalPlan.endTime)
                {
                    Drop(shows[i]);
                    if (!shows[i].seen) shows.RemoveAt(i);
                    continue;
                }
                if (library != null) Animate(shows[i], age, library);
            }
        }

        static void Animate(Show show, float age, OrbitalLibrary library)
        {
            Announce(show, age);
            Count(show, age);
            if (show.rig == null && library.rig != null)
            {
                show.rig = Pools.Spawn(library.rig, show.strike.target, Quaternion.identity).GetComponent<OrbitalRig>();
                show.rig.Begin(show.strike, age);
            }
            if (show.rig != null) show.rig.Pose(age);
            if (CavernSky.active) CavernRoof.Burn(show.strike, age);
            FireLibrary fire = FireLibrary.instance;
            if (age < OrbitalPlan.stop + 0.4f)
            {
                if (show.circle == null && fire != null && fire.strikeCircle != null) show.circle = Pools.Spawn(fire.strikeCircle, show.strike.target, Quaternion.identity).GetComponent<GroundCircle>();
                if (show.circle != null)
                {
                    show.circle.Place(show.strike.target, OrbitalPlan.radius);
                    show.circle.Warn(dangerColor, age, OrbitalPlan.ignite, OrbitalPlan.burn);
                }
            }
            else if (show.circle != null)
            {
                Pools.Despawn(show.circle.gameObject);
                show.circle = null;
            }
        }

        static void Count(Show show, float age)
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.isAlive || age < 0f || age > OrbitalPlan.ignite) return;
            Vector3 offset = show.strike.target - player.transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            if (distance < warningReach) AirstrikeRadio.Countdown(Mathf.CeilToInt(OrbitalPlan.ignite - age), distance < OrbitalPlan.radius + 1.5f);
        }

        static void Announce(Show show, float age)
        {
            if (show.warned) return;
            show.warned = true;
            PlayerAgent player = Game.localPlayer;
            if (player == null || age > OrbitalPlan.ignite) return;
            Vector3 offset = show.strike.target - player.transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            if (distance < OrbitalPlan.radius + 4f)
            {
                GameEvents.Notify("CANHÃO ORBITAL em cima de você! Saia do círculo AGORA!", UiTheme.bad);
                return;
            }
            if (player.OwnerClientId == show.strike.caller)
            {
                GameEvents.Notify("Satélite travado no alvo. Disparo em 6 segundos: não entre no círculo!", UiTheme.accent);
                return;
            }
            int slot = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg, 360f) / 45f) % 8;
            GameEvents.Notify("Canhão orbital mirando a " + Mathf.RoundToInt(distance / 10f) * 10 + " m, ao " + compass[slot] + (CavernSky.active ? "! Olhe para o teto!" : "! Olhe para o céu!"), UiTheme.bad);
        }
    }
}
