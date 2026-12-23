using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const float cornerReach = 0.38f;
        const float routeStep = 38f;

        Vector3[] corners;
        int cornerCount;
        int cornerIndex;
        Vector3 routeGoal;
        float routeTimer;
        float routePause;
        int routeVersion = -1;
        NavRoute route;
        bool navigating;
        bool navEnded;
        bool calmTurn;

        public bool isNavigating => navigating;
        public NavRoute currentRoute => route;
        public int bodySize => EnemyNav.SizeFor(radius);

        void ForgetRoute()
        {
            route = NavRoute.None;
            cornerCount = 0;
            navigating = false;
            navEnded = false;
            routeTimer = 0f;
        }

        Vector3 Travel(Vector3 position, Vector3 goal, float dt)
        {
            Vector3 straight = Flat(goal - position);
            float distance = straight.magnitude;
            Vector3 direct = distance > 0.01f ? straight / distance : Vector3.zero;
            navigating = false;
            if (routePause > 0f)
            {
                routePause -= dt;
                return direct;
            }
            EnemyNav nav = Game.enemies.nav;
            Vector3 aim = distance > routeStep * 1.3f ? Grounded(position + direct * routeStep) : goal;
            if (!nav.Ready(position, bodySize) || !nav.Ready(aim, bodySize))
            {
                route = NavRoute.None;
                navEnded = false;
                return direct;
            }
            routeTimer -= dt;
            float drift = Mathf.Max(1f, distance * 0.12f);
            bool moved = (aim - routeGoal).sqrMagnitude > drift * drift;
            if (routeTimer <= 0f || moved && cornerIndex >= cornerCount || (moved || routeVersion != nav.version) && routeTimer < 1.4f)
            {
                if (corners == null) corners = new Vector3[40];
                NavRoute found = nav.FindRoute(position, aim, bodySize, corners, out int count);
                if (found != NavRoute.Busy)
                {
                    route = found;
                    cornerCount = count;
                    cornerIndex = Mathf.Min(1, count);
                    routeGoal = aim;
                    routeVersion = nav.version;
                    routeTimer = (found == NavRoute.Complete ? 1.7f : 2.4f) + Random.Range(0f, 0.4f);
                    navEnded = false;
                    moved = false;
                }
            }
            if (route == NavRoute.None || cornerCount == 0) return direct;
            while (cornerIndex < cornerCount && Reached(position, corners[cornerIndex], cornerIndex == cornerCount - 1)) cornerIndex++;
            navEnded = cornerIndex >= cornerCount && !moved;
            if (moved && cornerIndex >= cornerCount) return direct;
            navigating = true;
            if (navEnded) return Vector3.zero;
            return Flat(corners[cornerIndex] - position).normalized;
        }

        bool Reached(Vector3 position, Vector3 corner, bool last)
        {
            Vector3 offset = corner - position;
            float height = Mathf.Abs(offset.y);
            offset.y = 0f;
            float reach = last ? 0.55f : cornerReach;
            return height < 1.9f && offset.sqrMagnitude < reach * reach;
        }

        public string Describe()
        {
            string corner = cornerIndex < cornerCount && corners != null ? (corners[cornerIndex] - transform.position).ToString("0.0") : "fim";
            return $"humor={mood} posto={spotKind} rota={route} navegando={navigating} canto={corner} pausa={routePause:0.0} parede={wallAhead} porta={doorAhead} vel={planarVelocity.magnitude:0.0}";
        }

        static Vector3 Grounded(Vector3 point)
        {
            if (Game.terrain != null) point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }
    }
}
