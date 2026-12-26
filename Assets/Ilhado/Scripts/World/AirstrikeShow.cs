using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class AirstrikeSystem
    {
        sealed class Show
        {
            public StrikeData strike;
            public GroundCircle circle;
            public readonly StrikePlane[] planes = new StrikePlane[StrikePlan.planeCount];
            public readonly FallingBomb[] bombs = new FallingBomb[StrikePlan.bombCount];
            public readonly Vector3[] grounds = new Vector3[StrikePlan.bombCount];
            public readonly CavernSpike[] spikes = new CavernSpike[StrikePlan.bombCount];
            public readonly bool[] fallen = new bool[StrikePlan.bombCount];
            public bool warned;
            public bool seen;
        }

        static readonly Color dangerColor = new Color(1f, 0.22f, 0.12f, 1f);

        readonly List<Show> shows = new List<Show>();

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CallRpc(ulong client)
        {
            if (!CombatLibrary.canRender) return;
            PlayerAgent player = Game.FindPlayer(client);
            if (player != null) StrikeAudio.PlayCall(player.transform.position + Vector3.up * 1.5f, player == Game.localPlayer);
        }

        void ClearShows()
        {
            for (int i = 0; i < shows.Count; i++) Drop(shows[i]);
            shows.Clear();
        }

        static void Drop(Show show)
        {
            if (show.circle != null) Pools.Despawn(show.circle.gameObject);
            show.circle = null;
            DropSpikes(show);
            for (int i = 0; i < show.planes.Length; i++)
            {
                if (show.planes[i] != null) Pools.Despawn(show.planes[i].gameObject);
                show.planes[i] = null;
            }
            for (int i = 0; i < show.bombs.Length; i++)
            {
                if (show.bombs[i] != null) Pools.Despawn(show.bombs[i].gameObject);
                show.bombs[i] = null;
            }
        }

        void UpdateShows(float now)
        {
            if (strikes.Count == 0 && shows.Count == 0) return;
            for (int i = 0; i < shows.Count; i++) shows[i].seen = false;
            for (int i = 0; i < strikes.Count; i++)
            {
                StrikeData strike = strikes[i];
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
            FireLibrary library = FireLibrary.instance;
            for (int i = shows.Count - 1; i >= 0; i--)
            {
                float age = now - shows[i].strike.time;
                if (!shows[i].seen || age > StrikePlan.endTime)
                {
                    Drop(shows[i]);
                    if (!shows[i].seen) shows.RemoveAt(i);
                    continue;
                }
                if (library != null) Animate(shows[i], age, library);
            }
        }

        static void Animate(Show show, float age, FireLibrary library)
        {
            Announce(show, age);
            StrikeData strike = show.strike;
            float over = StrikePlan.lastImpact + 0.5f;
            if (age < over)
            {
                if (show.circle == null && library.strikeCircle != null) show.circle = Pools.Spawn(library.strikeCircle, strike.target, Quaternion.identity).GetComponent<GroundCircle>();
                if (show.circle != null)
                {
                    show.circle.Place(strike.target, StrikePlan.radius);
                    show.circle.Warn(dangerColor, age, StrikePlan.firstImpact, StrikePlan.lastImpact - StrikePlan.firstImpact);
                }
            }
            else if (show.circle != null)
            {
                Pools.Despawn(show.circle.gameObject);
                show.circle = null;
            }
            if (CavernSky.active)
            {
                AnimateCavern(show, age);
                return;
            }
            for (int i = 0; i < show.planes.Length; i++)
            {
                if (show.planes[i] == null)
                {
                    if (library.plane == null) break;
                    StrikePlan.Plane(strike, i, age, out Vector3 start, out Quaternion facing);
                    show.planes[i] = Pools.Spawn(library.plane, start, facing).GetComponent<StrikePlane>();
                    show.planes[i].Begin(i);
                }
                StrikePlan.Plane(strike, i, age, out Vector3 position, out Quaternion rotation);
                show.planes[i].Fly(position, rotation, age, StrikePlan.endTime);
            }
            for (int i = 0; i < show.bombs.Length; i++) AnimateBomb(show, i, age, library);
        }

        static void AnimateBomb(Show show, int index, float age, FireLibrary library)
        {
            StrikeBomb bomb = StrikePlan.Bomb(show.strike, index);
            bool falling = age >= bomb.release && age < bomb.impact;
            if (!falling)
            {
                if (show.bombs[index] == null) return;
                Pools.Despawn(show.bombs[index].gameObject);
                show.bombs[index] = null;
                return;
            }
            if (show.bombs[index] == null)
            {
                if (library.bomb == null) return;
                show.grounds[index] = StrikePlan.Ground(bomb.x, bomb.z, show.strike.altitude - 4f);
                show.bombs[index] = Pools.Spawn(library.bomb, show.strike.target + Vector3.up * 50f, Quaternion.identity).GetComponent<FallingBomb>();
                show.bombs[index].Begin(index % 4 == 1 || bomb.heavy, age - bomb.release);
            }
            Vector3 position = StrikePlan.Falling(show.strike, bomb, show.grounds[index], age, out Vector3 velocity);
            show.bombs[index].Fly(position, velocity, age - bomb.release);
        }

        static void Announce(Show show, float age)
        {
            if (show.warned) return;
            show.warned = true;
            PlayerAgent player = Game.localPlayer;
            if (player == null || age > StrikePlan.firstImpact) return;
            if (player.OwnerClientId == show.strike.caller)
            {
                GameEvents.Notify(CavernSky.active ? "Rádio: \"Alvo marcado! Sem céu para avião: vamos derrubar o teto. Saia de baixo!\"" : "Rádio: \"Alvo marcado! Três aviões a caminho. Saia de baixo!\"", UiTheme.accent);
                return;
            }
            Vector3 offset = player.transform.position - show.strike.target;
            offset.y = 0f;
            if (offset.magnitude < StrikePlan.radius + 30f) GameEvents.Notify(CavernSky.active ? "O teto está rachando! Saia do círculo vermelho!" : "Ataque aéreo chegando! Saia do círculo vermelho!", UiTheme.bad);
        }
    }
}
