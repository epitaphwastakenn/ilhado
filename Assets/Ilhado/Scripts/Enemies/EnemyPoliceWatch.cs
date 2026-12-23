using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const byte watchFlag = 16;
        const byte drawnFlag = 32;
        const float watchRange = 24f;
        const float watchLimit = 36f;
        const float watchForget = 7f;
        const float watchPatience = 5f;
        const float shadowFar = 10f;
        const float shadowNear = 7f;
        const float postReach = 14f;
        const float aimSeconds = 0.5f;
        const float senseAimRange = 14f;

        PlayerAgent watched;
        PlayerAgent doubted;
        float doubt;
        float watchSeen;
        float watchArmed;
        Vector3 watchPoint;
        bool watchVisible;
        bool shadowing;
        PlayerAgent threat;
        float threatTime;
        WorldDoor squeezed;
        float squeezeUntil;

        public PlayerAgent watchedPlayer => watched;
        public bool isWatching => (statusFlags.Value & watchFlag) != 0;
        public bool hasDrawn => (statusFlags.Value & drawnFlag) != 0;

        void ThinkWatch(Vector3 position, float now, float elapsed)
        {
            if (squeezed != null && (now > squeezeUntil || !squeezed.isOpen)) ReleaseLeaf();
            if (engaged || returning || dismissed || isAlerted && PoliceWatch.wantedCount > 0)
            {
                EndWatch();
                return;
            }
            PlayerAgent suspicious = null;
            PlayerAgent aimer = null;
            PlayerAgent feltAim = null;
            float nearest = float.MaxValue;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || PoliceWatch.IsWanted(player.OwnerClientId)) continue;
                Vector3 place = player.transform.position;
                float distance = Vector3.Distance(position, place);
                if (distance > senseLimit || IsSafe(place) || !PoliceWatch.IsArmed(player)) continue;
                if (PoliceWatch.IsAimingAt(player, this))
                {
                    if (PoliceWatch.SeesAim(player, this)) aimer = player;
                    else if (watched == null && distance <= senseAimRange && HasView(player)) feltAim = player;
                }
                if (distance > watchRange || patrol != null && Flat(place - patrol.center).magnitude > patrol.guardRadius) continue;
                if (!Sees(player, Game.enemies.TraceOf(player), distance, player == watched) || distance >= nearest) continue;
                nearest = distance;
                suspicious = player;
            }
            if (aimer != null)
            {
                threatTime = aimer == threat ? threatTime + elapsed : elapsed * 0.5f;
                threat = aimer;
                if (threatTime >= aimSeconds)
                {
                    threat = null;
                    threatTime = 0f;
                    PoliceWatch.ReportAim(aimer, this);
                    return;
                }
            }
            else
            {
                threat = null;
                threatTime = 0f;
            }
            if (watched != null)
            {
                KeepWatch(position, now);
                return;
            }
            if (feltAim != null)
            {
                BeginWatch(feltAim, now);
                return;
            }
            if (suspicious == null)
            {
                doubt = Mathf.MoveTowards(doubt, 0f, elapsed * 0.5f);
                return;
            }
            if (suspicious != doubted)
            {
                doubted = suspicious;
                doubt = 0f;
            }
            doubt += elapsed / Mathf.Lerp(0.6f, 2.2f, nearest / watchRange);
            if (doubt < 1f) return;
            if (PoliceWatch.WatchersOf(suspicious) >= PoliceWatch.maxWatchers)
            {
                doubt = 0.8f;
                return;
            }
            BeginWatch(suspicious, now);
        }

        void BeginWatch(PlayerAgent player, float now)
        {
            if (isAlerted) EndInterest();
            watched = player;
            watchSeen = now;
            watchArmed = now;
            watchPoint = player.transform.position;
            watchVisible = true;
            shadowing = false;
            glanceHold = 0f;
            hasPatrolPoint = false;
            sleeping = false;
            PoliceWatch.WarnWatched(player);
        }

        void KeepWatch(Vector3 position, float now)
        {
            if (!watched.IsSpawned || !watched.isAlive || PoliceWatch.IsWanted(watched.OwnerClientId) || IsSafe(watched.transform.position))
            {
                EndWatch();
                return;
            }
            Vector3 place = watched.transform.position;
            float distance = Vector3.Distance(position, place);
            watchVisible = distance <= watchLimit && Sees(watched, Game.enemies.TraceOf(watched), distance, true);
            if (watchVisible)
            {
                watchSeen = now;
                watchPoint = place;
                if (PoliceWatch.IsArmed(watched)) watchArmed = now;
            }
            if (distance > watchLimit || now - watchSeen > watchForget || now - watchArmed > watchPatience && watchVisible) EndWatch();
        }

        void EndWatch()
        {
            if (watched == null) return;
            watched = null;
            doubted = null;
            doubt = 0f;
            shadowing = false;
            routeTimer = 0f;
            patrolTimer = Random.Range(0.4f, 1.6f);
        }

        Vector3 Shadow(float dt, Vector3 position)
        {
            windupTimer = 0f;
            shotsLeft = 0;
            Vector3 toward = Flat(watchPoint - position);
            float distance = toward.magnitude;
            Vector3 direction = distance > 0.1f ? toward / distance : Forward();
            faceDirection = direction;
            float near = watchVisible ? shadowNear : 1.5f;
            if (shadowing && distance < near) shadowing = false;
            else if (!shadowing && distance > (watchVisible ? shadowFar : 2.5f)) shadowing = true;
            if (!shadowing || OutOfBeat()) return Vector3.zero;
            Vector3 step = Travel(position, watchPoint, dt);
            if (navigating && navEnded || step.sqrMagnitude < 0.01f) return Vector3.zero;
            if (!watchVisible || distance > shadowFar) faceDirection = step;
            return step * (moveSpeed * (distance > 15f ? 0.85f : 0.5f));
        }

        bool OutOfBeat()
        {
            if (!onBeat) return Flat(watchPoint - home).magnitude > postReach;
            return patrol != null && Flat(watchPoint - patrol.center).magnitude > patrol.guardRadius + 6f;
        }

        public void ServerCalm()
        {
            if (!IsServer || !isAlive) return;
            LoseTarget();
            EndWatch();
            EndInterest();
        }

        bool SqueezePast(Collider hit)
        {
            WorldDoor door = hit.GetComponentInParent<WorldDoor>();
            if (door == null || !door.isOpen) return false;
            if (door == squeezed) return true;
            if (stuckTime < 0.4f) return false;
            ReleaseLeaf();
            squeezed = door;
            squeezeUntil = Time.time + 2f;
            IgnoreLeaves(door, true);
            return true;
        }

        void ReleaseLeaf()
        {
            if (squeezed != null) IgnoreLeaves(squeezed, false);
            squeezed = null;
        }

        void IgnoreLeaves(WorldDoor door, bool ignore)
        {
            if (controller == null || !controller.enabled) return;
            for (int i = 0; i < door.leafCount; i++)
            {
                BoxCollider box = door.Box(i);
                if (box != null && box.enabled) Physics.IgnoreCollision(controller, box, ignore);
            }
        }

        public bool Catches(PlayerAgent player, float range)
        {
            Vector3 toward = Flat(player.transform.position - transform.position);
            float distance = toward.magnitude;
            if (distance > range || distance > touchRange && Vector3.Angle(Forward(), toward) > coneHalfAngle) return false;
            return HasView(player);
        }
    }
}
