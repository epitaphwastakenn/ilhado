using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class EnemyBehaviourDom
    {
        const byte emptyHand = 0;
        const byte revolver = 1;
        const byte drum = 2;
        const byte sword = 3;
        const byte shotgun = 4;
        const float walkSpeed = 2.7f;
        const float duelSpeed = 4.3f;
        const float runSpeed = 5.6f;
        const float revolverDamage = 24f;
        const float drumDamage = 7f;
        const float pelletDamage = 7f;
        const float slashDamage = 24f;
        const float lungeDamage = 30f;
        const float tableDamage = 12f;

        const float slashWarn = 0.72f;
        const float swingLead = 0.24f;

        static readonly Color warning = new Color(1f, 0.32f, 0.16f, 1f);

        IEnumerator Hold(float seconds, PlayerAgent watched = null)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                if (Alive(watched)) enemy.Face(watched.transform.position - transform.position);
                yield return null;
            }
        }

        IEnumerator FlipTable()
        {
            Say(struck ? DomTalk.Struck : DomTalk.Flip);
            Vector3 front = seatFront;
            Vector3 middle = seatPoint + front * 2.1f;
            if (!tableDown)
            {
                Enter(flipping);
                ShowCone(seatPoint + front * 0.9f, front, 110f, 2.4f, 1f);
                for (float t = 0f; t < 1f; t += Time.deltaTime)
                {
                    enemy.Face(front);
                    yield return null;
                }
                marks.Value |= tableMark;
                foreach (PlayerAgent player in Game.players)
                {
                    if (!Alive(player) || Mathf.Abs(player.transform.position.y - seatPoint.y) > 1.6f || Planar(player.transform.position, middle) > 1.7f) continue;
                    if (enemy.Hurt(player, tableDamage, front, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(front * 5f + Vector3.up * 1.5f);
                }
                yield return Hold(0.55f, prey);
            }
            hold.Value = revolver;
            lastMove = 1;
            Enter(ready);
            yield return Hold(0.6f, prey);
        }

        IEnumerator BeginSecond()
        {
            shielded = true;
            marks.Value |= tableMark;
            Enter(flinching);
            hold.Value = emptyHand;
            yield return Hold(0.8f, prey);
            Say(DomTalk.Drum);
            hold.Value = drum;
            Enter(ready);
            yield return Hold(0.9f, prey);
            shielded = false;
            yield return Whistle();
            yield return Sweep();
        }

        IEnumerator BeginThird()
        {
            shielded = true;
            marks.Value |= tableMark;
            Enter(flinching);
            hold.Value = emptyHand;
            yield return Hold(0.6f, prey);
            Say(DomTalk.Flee);
            yield return Smoke(false);
            yield return Flee();
            Enter(drawing);
            Say(DomTalk.Blade);
            marks.Value |= coatMark;
            yield return Hold(0.7f, prey);
            hold.Value = sword;
            yield return Hold(0.8f, prey);
            shielded = false;
            Enter(ready);
        }

        IEnumerator Decide()
        {
            prey = PickPrey();
            if (prey == null)
            {
                Enter(ready);
                yield return Hold(0.6f);
                yield break;
            }
            if (stage.Value == 1) yield return OfficeDuel();
            else if (stage.Value == 2) yield return DrumFight();
            else yield return BladeFight();
        }

        IEnumerator OfficeDuel()
        {
            hold.Value = revolver;
            if (!Sees(prey) || lastMove == 1) yield return Reposition(walkSpeed, 2.4f);
            lastMove = lastMove == 1 ? 0 : 1;
            yield return Revolver(3);
            if (Random.value < 0.4f) Say(DomTalk.Reload);
            Enter(reloading);
            yield return Hold(1.9f, prey);
            Enter(ready);
        }

        IEnumerator DrumFight()
        {
            hold.Value = drum;
            int crew = CrewSize();
            if (helpers.Count < crew && Time.time - lastWhistle > 32f) yield return Whistle();
            bool pressed = Alive(prey) && Planar(prey.transform.position, transform.position) < 3f;
            if ((pressed || Random.value < 0.3f) && Time.time - lastSmoke > 13f)
            {
                Say(DomTalk.Smoke);
                yield return Smoke(true);
            }
            else yield return Reposition(walkSpeed + 0.4f, 2.6f);
            yield return Sweep();
        }

        IEnumerator BladeFight()
        {
            if (!Alive(prey)) yield break;
            float gap = Planar(prey.transform.position, transform.position);
            bool level = Mathf.Abs(prey.transform.position.y - transform.position.y) < 1.4f;
            int choice = !level || gap > 7.5f ? 2 : lastMove == 2 ? Random.Range(0, 2) : Random.Range(0, 3);
            if (choice == lastMove && choice != 2) choice = 1 - choice;
            lastMove = choice;
            if (choice == 2) yield return Shotgun();
            else if (choice == 1) yield return Lunge();
            else yield return Combo();
            Enter(tired);
            if (Random.value < 0.3f) Say(DomTalk.Tired);
            yield return Hold(1.7f, prey);
            Enter(ready);
        }

        IEnumerator Reposition(float speed, float seconds)
        {
            Enter(ready);
            if (!Alive(prey)) yield break;
            Vector3 center = Sees(prey) ? transform.position : prey.transform.position;
            if (!SpotAround(center, 2f, 6.5f, prey, out Vector3 goal)) goal = prey.transform.position;
            yield return Walk(goal, speed, seconds, true);
        }

        IEnumerator Walk(Vector3 goal, float speed, float seconds, bool watch)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                if (Planar(transform.position, goal) < 0.5f) yield break;
                Vector3 way = enemy.Guide(transform.position, goal, Time.deltaTime);
                wish = way * speed;
                bool sight = watch && Alive(prey) && Sees(prey);
                enemy.Face(sight ? prey.transform.position - transform.position : way);
                yield return null;
            }
        }

        IEnumerator Seek(float seconds)
        {
            Enter(ready);
            for (float t = 0f; t < seconds && Alive(prey) && !Sees(prey); t += Time.deltaTime)
            {
                Vector3 way = enemy.Guide(transform.position, prey.transform.position, Time.deltaTime);
                wish = way * (walkSpeed + 0.6f);
                enemy.Face(way);
                yield return null;
            }
        }

        IEnumerator Revolver(int shots)
        {
            if (!Sees(prey)) yield return Seek(4f);
            for (int i = 0; i < shots; i++)
            {
                if (!Alive(prey) || !Sees(prey)) yield break;
                Enter(aiming);
                CryRpc(SfxId.ReloadEnd, 0.9f, 1.15f);
                yield return Hold(i == 0 ? 0.55f : 0.3f, prey);
                if (!Alive(prey)) yield break;
                Vector3 way = (Chest(prey) - Muzzle(Toward(prey.transform.position))).normalized;
                const float width = 0.7f;
                float warn = Mathf.Max(0.5f, BossBase.LineEscape(width));
                ShowLine(way, width, warn);
                for (float t = 0f; t < warn; t += Time.deltaTime)
                {
                    enemy.Face(way);
                    yield return null;
                }
                enemy.FaceNow(way);
                Enter(firing);
                Fire(way, 0.4f, revolverDamage, 150f, 1);
                yield return Hold(0.28f);
            }
        }

        IEnumerator Sweep()
        {
            if (!Alive(prey)) yield break;
            if (!Sees(prey)) yield return Seek(4.5f);
            if (!Alive(prey) || !Sees(prey)) yield break;
            const float spread = 56f;
            const float reach = 15f;
            Enter(sweepAim);
            CryRpc(SfxId.ReloadEnd, 1f, 0.8f);
            yield return Hold(0.45f, prey);
            if (!Alive(prey)) yield break;
            Vector3 middle = Toward(prey.transform.position);
            float pitch = Mathf.Clamp((Chest(prey).y - Muzzle(middle).y) / Mathf.Max(2f, Planar(prey.transform.position, transform.position)), -0.5f, 0.5f);
            ShowCone(transform.position, middle, spread, reach, 0.95f);
            yield return Turned(middle, 0.95f);
            float side = Random.value < 0.5f ? 1f : -1f;
            Enter(sweeping);
            const float length = 2.1f;
            float next = 0f;
            for (float t = 0f; t < length; t += Time.deltaTime)
            {
                float turn = Mathf.Lerp(-0.5f, 0.5f, Mathf.PingPong(t / length * 1.6f, 1f)) * spread * side;
                Vector3 way = Quaternion.Euler(0f, turn, 0f) * middle;
                enemy.FaceNow(way);
                next -= Time.deltaTime;
                if (next <= 0f)
                {
                    next += 0.075f;
                    Fire((way + Vector3.up * pitch).normalized, 1.6f, drumDamage, 130f, 1);
                }
                yield return null;
            }
            Enter(reloading);
            if (Random.value < 0.35f) Say(DomTalk.Reload);
            yield return Hold(2.2f, prey);
            Enter(ready);
        }

        IEnumerator Turned(Vector3 way, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                enemy.Face(way);
                yield return null;
            }
        }

        int CrewSize()
        {
            int fighters = 0;
            foreach (PlayerAgent player in Game.players) if (Alive(player) && Planar(player.transform.position, transform.position) < 40f) fighters++;
            return fighters >= 3 ? 3 : 2;
        }

        IEnumerator Whistle()
        {
            lastWhistle = Time.time;
            Enter(whistling);
            Say(DomTalk.Whistle);
            yield return Hold(1.2f, prey);
            int crew = CrewSize();
            for (int i = helpers.Count; i < crew; i++)
            {
                string id = i == 2 ? MafiaRules.sawedManId : MafiaRules.henchmanId;
                if (Game.enemies.PrefabFor(id) == null) id = MafiaRules.henchmanId;
                if (Game.enemies.PrefabFor(id) == null) id = "cacador";
                if (!Doorway(out Vector3 point)) continue;
                Enemy helper = Game.enemies.ServerSpawn(id, point, 0.7f, true);
                if (helper == null) continue;
                helper.leashRange = 0f;
                helpers.Add(helper);
                PuffRpc(point + Vector3.up * 0.9f, 1f, false);
                if (Alive(prey)) helper.Pursue(prey);
            }
            Enter(ready);
            yield return Hold(0.4f, prey);
        }

        bool Doorway(out Vector3 point)
        {
            Vector3 best = Vector3.zero;
            bool any = false;
            for (int i = 0; i < 10; i++)
            {
                if (!SpotAround(transform.position, 2.5f, 9f, null, out Vector3 spot)) continue;
                bool open = false;
                foreach (PlayerAgent player in Game.players) if (Alive(player) && Planar(player.transform.position, spot) < 4f) open = true;
                if (open && any) continue;
                best = spot;
                any = true;
                if (!open) break;
            }
            point = best;
            return any;
        }

        IEnumerator Smoke(bool moves)
        {
            lastSmoke = Time.time;
            Enter(smoking);
            yield return Hold(0.65f, prey);
            SmokeRpc(GroundBelow(transform.position), 3.6f, 6.5f);
            yield return Hold(0.75f);
            if (!moves) yield break;
            Vector3 center = Alive(prey) ? prey.transform.position : transform.position;
            if (SpotAround(center, 4f, 9f, prey, out Vector3 free) || SpotAround(transform.position, 3f, 9f, prey, out free)) yield return Vanish(free, 0.2f);
            Enter(ready);
            yield return Hold(0.7f, prey);
        }

        IEnumerator Vanish(Vector3 point, float seconds)
        {
            PuffRpc(transform.position + Vector3.up, 1.6f, true);
            yield return Hold(seconds);
            Vector3 way = Alive(prey) ? Flat(prey.transform.position - point) : enemy.facing;
            Teleport(point, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
            PuffRpc(point + Vector3.up, 1.6f, true);
            stuckClock = 0f;
            stuckAnchor = point;
            yield return Hold(0.35f, prey);
        }

        bool Refuge(out Vector3 goal)
        {
            goal = seatPoint;
            float best = float.MinValue;
            foreach (string tag in new[] { "dom_sacada", "dom_cofre" })
            {
                for (int i = 0; i < PieceHooks.all.Count; i++)
                {
                    PieceHooks.Hook hook = PieceHooks.all[i];
                    if (hook.tag != tag || (hook.position - seatPoint).sqrMagnitude > 70f * 70f) continue;
                    float value = Random.Range(0f, 25f);
                    if (Alive(prey)) value += Mathf.Min(20f, Vector3.Distance(hook.position, prey.transform.position));
                    if (tag == wantedRefuge) value += 100f;
                    if (value <= best) continue;
                    best = value;
                    goal = hook.position;
                }
            }
            if (best > float.MinValue) return true;
            EnemyNav nav = Game.enemies.nav;
            for (int i = 0; i < 24; i++)
            {
                Vector3 point = seatPoint + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(9f, 18f);
                if (!nav.Sample(point, 1.5f, enemy.bodySize, out Vector3 floor) || Mathf.Abs(floor.y - seatPoint.y) > 1.2f) continue;
                if (Physics.CheckSphere(floor + Vector3.up, 0.45f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                float value = Alive(prey) ? Vector3.Distance(floor, prey.transform.position) : 0f;
                if (value <= best) continue;
                best = value;
                goal = floor;
            }
            return best > float.MinValue;
        }

        IEnumerator Flee()
        {
            if (!Refuge(out Vector3 goal)) yield break;
            Enter(fleeing);
            float limit = 14f;
            while (limit > 0f && (Planar(transform.position, goal) > 1f || Mathf.Abs(transform.position.y - goal.y) > 1.6f))
            {
                limit -= Time.deltaTime;
                Vector3 way = enemy.Guide(transform.position, goal, Time.deltaTime);
                wish = way * runSpeed;
                enemy.Face(way);
                yield return null;
            }
            if (limit <= 0f && Game.enemies.nav.Sample(goal, 2f, enemy.bodySize, out Vector3 floor)) yield return Vanish(floor, 0.3f);
            enemy.Rehome(transform.position);
        }

        IEnumerator Approach(float reach, float seconds)
        {
            Enter(ready);
            hold.Value = sword;
            for (float t = 0f; t < seconds && Alive(prey); t += Time.deltaTime)
            {
                if (Planar(prey.transform.position, transform.position) < reach && enemy.Reaches(prey)) yield break;
                Vector3 way = enemy.Guide(transform.position, prey.transform.position, Time.deltaTime);
                wish = way * duelSpeed;
                enemy.Face(way);
                yield return null;
            }
        }

        IEnumerator Combo()
        {
            yield return Approach(2.3f, 3.5f);
            int blows = Random.Range(2, 4);
            for (int i = 0; i < blows; i++)
            {
                if (!Alive(prey) || Planar(prey.transform.position, transform.position) > 4.2f) yield break;
                Vector3 way = Toward(prey.transform.position);
                const float warn = slashWarn;
                Enter(slashWind);
                ShowCone(transform.position, way, 120f, 2.7f, warn);
                yield return Turned(way, warn);
                Enter(slashing);
                Cut(way, 60f, 2.7f, slashDamage, 3.5f);
                for (float t = 0f; t < 0.3f; t += Time.deltaTime)
                {
                    wish = way * 2.2f;
                    enemy.Face(way);
                    yield return null;
                }
                yield return Hold(0.12f, prey);
            }
        }

        void Cut(Vector3 way, float half, float reach, float damage, float push)
        {
            foreach (PlayerAgent player in Game.players)
            {
                if (!Alive(player)) continue;
                Vector3 offset = player.transform.position - transform.position;
                if (Mathf.Abs(offset.y) > 1.7f || Flat(offset).magnitude > reach || Flat(offset).magnitude > 0.6f && Vector3.Angle(way, Flat(offset)) > half || !enemy.Reaches(player)) continue;
                if (enemy.Hurt(player, damage, way, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(way * push + Vector3.up);
            }
        }

        IEnumerator Lunge()
        {
            yield return Approach(5.4f, 2.6f);
            if (!Alive(prey) || !enemy.Reaches(prey)) yield break;
            Vector3 way = Toward(prey.transform.position);
            const float width = 1.2f;
            float length = 6f;
            if (Physics.SphereCast(transform.position + Vector3.up * 0.9f, 0.35f, way, out RaycastHit wall, length, Layers.groundMask, QueryTriggerInteraction.Ignore)) length = Mathf.Max(1f, wall.distance);
            float warn = Mathf.Max(0.75f, BossBase.LineEscape(width));
            Enter(lungeWind);
            Vector3 foot = GroundBelow(transform.position);
            ShowMark(BossTelegraphShape.Line, foot, foot + way * length, width, 0f, warn);
            yield return Turned(way, warn);
            Enter(lunging);
            Vector3 start = transform.position;
            ulong hit = 0;
            for (float t = 0f; t < 0.42f; t += Time.deltaTime)
            {
                if (Planar(transform.position, start) < length - 0.4f && Ledge(way)) wish = way * (length / 0.36f);
                enemy.Face(way);
                foreach (PlayerAgent player in Game.players)
                {
                    ulong bit = 1UL << (int)(player != null ? player.OwnerClientId % 64 : 0);
                    if (!Alive(player) || (hit & bit) != 0) continue;
                    Vector3 offset = player.transform.position - transform.position;
                    if (Mathf.Abs(offset.y) > 1.6f || Flat(offset).magnitude > 1.25f || !enemy.Reaches(player)) continue;
                    hit |= bit;
                    if (enemy.Hurt(player, lungeDamage, way, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(way * 5f + Vector3.up * 1.6f);
                }
                yield return null;
            }
            enemy.Halt();
        }

        bool Ledge(Vector3 way) => Physics.Raycast(transform.position + way * 1f + Vector3.up * 0.6f, Vector3.down, 1.5f, Layers.groundMask, QueryTriggerInteraction.Ignore);

        IEnumerator Shotgun()
        {
            Enter(ready);
            hold.Value = shotgun;
            if (Random.value < 0.5f) Say(DomTalk.Shotgun);
            if (!Sees(prey)) yield return Seek(4f);
            else yield return Hold(0.35f, prey);
            for (int i = 0; i < 2; i++)
            {
                if (!Alive(prey) || !Sees(prey)) yield break;
                Enter(aiming);
                CryRpc(SfxId.ReloadEnd, 1f, 0.7f);
                yield return Hold(i == 0 ? 0.45f : 0.2f, prey);
                if (!Alive(prey)) yield break;
                Vector3 way = (Chest(prey) - Muzzle(Toward(prey.transform.position))).normalized;
                const float warn = 0.72f;
                ShowCone(transform.position, way, 22f, 11f, warn);
                yield return Turned(way, warn);
                enemy.FaceNow(way);
                Enter(firing);
                Fire(way, 7.5f, pelletDamage, 120f, 9);
                yield return Hold(0.32f);
            }
        }

        Vector3 Muzzle(Vector3 way)
        {
            Vector3 flat = Flat(way).sqrMagnitude > 0.001f ? Flat(way).normalized : enemy.facing;
            Vector3 right = Vector3.Cross(Vector3.up, flat);
            Vector3 chest = transform.position + Vector3.up * 1.36f;
            Vector3 point = chest + right * 0.14f + flat * 0.72f;
            return Clear(chest, point) ? point : chest;
        }

        void Fire(Vector3 way, float spread, float amount, float speed, int count)
        {
            ProjectileSystem projectiles = Game.projectiles;
            if (projectiles == null) return;
            Vector3 muzzle = Muzzle(way);
            ItemDefinition item = Held(hold.Value);
            ushort index = item != null && Game.items != null ? Game.items.IndexOf(item) : (ushort)0;
            for (int i = 0; i < count; i++)
            {
                Vector2 blur = Random.insideUnitCircle * spread * 0.5f;
                Vector3 line = Quaternion.LookRotation(way) * Quaternion.Euler(blur.y, blur.x, 0f) * Vector3.forward;
                var spec = new ProjectileSpec { origin = muzzle, velocity = line * speed, gravity = 0.4f, range = 45f, damage = amount, headshotMultiplier = 1.25f, structureMultiplier = 0.05f, ownerClientId = NetworkObjectId, attackerKind = AttackerKind.Enemy, weaponItem = index, tracerColor = enemy.tracerColor };
                projectiles.SpawnServer(spec);
                projectiles.BroadcastShot(spec, DamageInfo.noClient);
            }
            KickRpc();
        }

        void ShowLine(Vector3 way, float width, float seconds)
        {
            Vector3 flat = Flat(way).normalized;
            Vector3 from = GroundBelow(transform.position);
            float reach = Physics.Raycast(transform.position + Vector3.up * 1.3f, flat, out RaycastHit wall, 18f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? Mathf.Max(1.5f, wall.distance) : 18f;
            ShowMark(BossTelegraphShape.Line, from + flat * 0.6f, from + flat * reach, width, 0f, seconds);
        }

        void ShowCone(Vector3 from, Vector3 way, float angle, float reach, float seconds) => ShowMark(BossTelegraphShape.Cone, GroundBelow(from), Flat(way).normalized, reach, angle, seconds);

        void ShowMark(BossTelegraphShape shape, Vector3 origin, Vector3 target, float size, float angle, float seconds) => MarkRpc(new BossTelegraphData { shape = shape, origin = origin, target = target, size = size, angle = angle, seconds = seconds, color = warning, linger = 0.15f });
    }
}
