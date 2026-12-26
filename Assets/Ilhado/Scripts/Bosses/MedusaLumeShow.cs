using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class MedusaLume
    {
        struct Thread
        {
            public Transform tail;
            public Transform head;
            public float zapAt;
        }

        const float deathRelease = 0.3f;
        const float bellGravity = 15f;

        readonly List<Thread> links = new List<Thread>(broodLimit);
        MedusaDance shownDance;
        MedusaTide shownTide;
        MedusaChoir shownChoir;
        float choirShade = 1f;
        float choirLevel;
        float choirFlash;
        bool choirHinted;
        bool bellLanded;
        Vector3 bellRest;

        void Show(byte state, double now, float phase, float dt, bool counted)
        {
            float distance = ViewDistance();
            if (counted && distance < 75f && !isIntro) BossFx.Sound(SfxId.MedusaFloat, center, Mathf.Lerp(0.55f, 0.3f, gesture.hold), Random.Range(0.94f, 1.06f) * (inPhaseTwo ? 1.12f : 1f), 60f);
            ShowMirrors(state, now, dt);
            if (distance < viewRange) Strands(dt);
            MedusaLook look = Look(phase);
            skin.Paint(look, threads.packed, veils.packed);
            for (int i = 0; i < mirrors.Length; i++)
            {
                if (mirrors[i] == null || !mirrors[i].gameObject.activeSelf) continue;
                MedusaLook copy = look;
                copy.presence = mirrorPresence[i];
                copy.flash = 0f;
                mirrors[i].skin.Copy(skin);
                mirrors[i].skin.Paint(copy, threads.packed, veils.packed);
            }
            ShowDance(now, dt);
            ShowTide(now, dt);
            ShowChoir(now, dt);
            ShowRose(now, distance);
            ShowLinks();
        }

        void ShowRose(double now, float distance)
        {
            if (rose == null) return;
            if (distance > 190f || presence < 0.02f)
            {
                rose.Hide();
                for (int i = 0; i < mirrorRoses.Length; i++) if (mirrorRoses[i] != null) mirrorRoses[i].Hide();
                return;
            }
            float grown = 0f;
            float level = 0.62f * gesture.glow;
            if (shownTide.isSet && now < shownTide.pulse)
            {
                grown = MedusaShape.Ease(0f, 1f, (float)((now - shownTide.warn) / Mathf.Max(0.1f, (float)(shownTide.pulse - shownTide.warn))));
                level += 0.5f * grown;
            }
            Vector3 under = Under(transform.position);
            float radius = Mathf.Lerp(roseRadius * (1f + gesture.lift * 0.05f + 0.05f * squeezeNow), tideRadius, grown);
            float turn = -spinAngle * Mathf.Deg2Rad;
            roseSpread = radius;
            roseDrop = skin.bulk.position.y - under.y;
            beam = level + 0.35f;
            rose.Place(under, radius, 5f);
            rose.Light(level * presence, 0.8f * presence * choirShade * (1f - grown * 0.6f), turn);
            for (int i = 0; i < mirrorRoses.Length; i++)
            {
                if (mirrorRoses[i] == null) continue;
                if (mirrors[i] == null || !mirrors[i].gameObject.activeSelf || mirrorPresence[i] < 0.02f)
                {
                    mirrorRoses[i].Hide();
                    continue;
                }
                mirrorRoses[i].Place(Under(mirrors[i].transform.position), radius, 5f);
                mirrorRoses[i].Light(level * mirrorPresence[i], 0f, turn);
            }
        }

        Vector3 Under(Vector3 spot)
        {
            spot.y = GroundHeight(spot);
            return spot;
        }

        void ShowDance(double now, float dt)
        {
            MedusaDance plan = dance.Value;
            if (plan.isSet && !plan.Equals(shownDance))
            {
                shownDance = plan;
                carousel.Load(plan);
                if (field != null) field.Use(LumeFloor.Kind.Spokes, Ink(1f, 0.18f, 0.58f), Ink(1.15f, 0.55f, 1.05f), Color.white);
            }
            if (!shownDance.isSet || arms == null) return;
            float elapsed = (float)(now - shownDance.start);
            if (elapsed > shownDance.seconds + 0.6f || !plan.isSet && elapsed < shownDance.seconds - 0.5f)
            {
                shownDance = default;
                arms.Hide();
                if (field != null) field.Hide();
                return;
            }
            arms.Draw(shownDance, carousel, elapsed, rims, spinAngle + transform.eulerAngles.y, fury01, dt);
            if (field == null) return;
            float level = MedusaShape.Ease(-1.9f, -0.5f, elapsed);
            float strength = Mathf.Lerp(1f, 0.6f, MedusaShape.Ease(-0.1f, 0.5f, elapsed)) * (1f - MedusaShape.Ease(shownDance.seconds - 0.2f, shownDance.seconds + 0.2f, elapsed));
            field.Place(shownDance.center, MedusaCarousel.reach + 2f, 5f);
            field.Reach(MedusaCarousel.hub, MedusaCarousel.reach, 0.8f, carousel.Heading(elapsed));
            for (int i = 0; i < 6; i++) field.Arm(i, carousel.Angle(i, elapsed) * Mathf.Deg2Rad, carousel.Gap(i, elapsed), 2.5f, i < shownDance.arms ? strength : 0f);
            field.Light(level, 0f, 0f);
        }

        void ShowTide(double now, float dt)
        {
            MedusaTide plan = tide.Value;
            if (plan.isSet && plan.serial != shownTide.serial && plan.serial != endedTide)
            {
                shownTide = plan;
                if (field != null) field.Hide();
                if (sheet != null) sheet.Hide();
            }
            fieldFlash = Mathf.MoveTowards(fieldFlash, 0f, dt * 2.6f);
            sheetFlash = Mathf.MoveTowards(sheetFlash, 0f, dt * 2.6f);
            if (!shownTide.isSet) return;
            if (warnedTide != shownTide.serial)
            {
                warnedTide = shownTide.serial;
                BossFx.Sound(SfxId.MedusaPulse, center, 1f, 1f, 160f);
            }
            if (now < shownTide.pulse) return;
            LumeFloor layer = shownTide.air ? sheet : field;
            if (pulsedTide != shownTide.serial)
            {
                pulsedTide = shownTide.serial;
                Pulse(shownTide);
                if (layer != null)
                {
                    if (shownTide.air) layer.Use(LumeFloor.Kind.Web, Ink(0.6f, 0.06f, 0.5f), Ink(1.25f, 0.5f, 1.05f), Color.white);
                    else layer.Use(LumeFloor.Kind.Web, Ink(0.04f, 0.24f, 0.85f), Ink(0.5f, 1.05f, 1.2f), Color.white);
                }
            }
            float after = (float)(now - shownTide.strike);
            if (after >= 0f && struckTide != shownTide.serial)
            {
                struckTide = shownTide.serial;
                Storm(shownTide);
                if (shownTide.air) sheetFlash = 1f;
                else fieldFlash = 1f;
            }
            if (layer == null) return;
            if (after > 0.75f)
            {
                layer.Hide();
                endedTide = shownTide.serial;
                shownTide = default;
                return;
            }
            float level = after < 0f ? MedusaShape.Ease(0.2f, tideHang, (float)(now - shownTide.pulse)) : Mathf.Clamp01(1f - after * 2.4f);
            layer.Place(shownTide.air ? shownTide.center + Vector3.up * 3.3f : shownTide.center, shownTide.radius, shownTide.air ? 40f : 4.5f);
            layer.Light(level, 0f, 0f, shownTide.air ? sheetFlash : fieldFlash);
        }

        void Pulse(MedusaTide plan)
        {
            Vector3 middle = skin.heart;
            BossFx.Spawn(Effect(fxPulse), plan.center + Vector3.up * 0.2f, Quaternion.identity, 1f);
            BossFx.Spawn(Effect(fxToll), middle, Quaternion.identity, 1f);
            BossFx.Sound(SfxId.CastleBell, middle, 0.9f, 0.85f, 200f);
            BossFx.Shake(plan.center, 55f, 0.45f);
            Toll(Random.insideUnitCircle.normalized * 60f, 0.8f);
            PlayerAgent local = Game.localPlayer;
            if (local == null || !local.isAlive || PlanarDistance(local.transform.position, plan.center) > plan.radius) return;
            string key = GameInput.KeyLabel(GameButton.Jump);
            if (plan.air) Warn("O AR VAI VIRAR RAIO", "Solte " + key + " e desça", new Color(1f, 0.55f, 0.95f));
            else Warn("O CHÃO VAI VIRAR RAIO", "Segure " + key + " e flutue", new Color(0.55f, 0.95f, 1f));
        }

        void Storm(MedusaTide plan)
        {
            BossFx.Sound(SfxId.MedusaBolt, plan.center + Vector3.up * 2f, 1f, plan.air ? 1.15f : 0.8f, 170f);
            BossFx.Shake(plan.center, 60f, 0.6f);
            Color color = plan.air ? veilColor : lumeColor;
            for (int i = 0; i < 9; i++)
            {
                Vector2 spot = Random.insideUnitCircle * (plan.radius * 0.8f);
                Vector3 to = Under(plan.center + new Vector3(spot.x, 0f, spot.y));
                if (plan.air) to += Vector3.up * Random.Range(2.4f, 5.4f);
                ShowArc(rims[Random.Range(0, rims.Length)], to, Random.Range(1.6f, 2.8f), color);
                BossFx.Spawn(Effect(fxBolt), to, Quaternion.identity, 1.1f);
            }
            for (int i = 0; i < 8; i++)
            {
                Vector2 spot = Random.insideUnitCircle * (plan.radius * 0.85f);
                Vector3 from = Under(plan.center + new Vector3(spot.x, 0f, spot.y));
                Vector3 way = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(6f, 13f);
                Vector3 to = Under(from + way);
                float lift = plan.air ? Random.Range(2.2f, 5.6f) : 0.25f;
                ShowArc(from + Vector3.up * lift, to + Vector3.up * (plan.air ? Random.Range(2.2f, 5.6f) : 0.25f), Random.Range(1f, 1.7f), color);
            }
        }

        void ShowMirrors(byte state, double now, float dt)
        {
            MedusaChoir plan = choir.Value;
            if (plan.isSet && (plan.serial != endedChoir || shownChoir.isSet)) shownChoir = plan;
            bool live = shownChoir.isSet && now >= shownChoir.start && isAlive;
            float ended = shownChoir.isSet ? (float)(now - shownChoir.blast) : 9f;
            for (int i = 0; i < mirrors.Length; i++)
            {
                MedusaMirror mirror = mirrors[i];
                if (mirror == null) continue;
                bool broken = (shownChoir.broken & 2 << i) != 0;
                bool wanted = live && !broken && ended < 0.55f;
                mirrorPresence[i] = Mathf.MoveTowards(mirrorPresence[i], wanted ? 1f : 0f, dt * 2.2f);
                bool active = mirrorPresence[i] > 0.01f;
                if (mirror.gameObject.activeSelf != active) mirror.gameObject.SetActive(active);
                mirror.SetSolid(wanted && now >= shownChoir.gather);
                if (!active) continue;
                Vector3 spot = MirrorSpot(shownChoir, transform.position, i);
                spot.y = GroundHeight(spot) + hoverHeight;
                mirror.transform.SetPositionAndRotation(spot, transform.rotation * Quaternion.Euler(0f, i == 0 ? 120f : 240f, 0f));
                if (!BossFx.canRender) mirror.skin.Copy(skin);
            }
            if (!shownChoir.isSet)
            {
                if (state != animDead && !isIntro) presence = Mathf.MoveTowards(presence, 1f, dt * 1.6f);
                choirShade = Mathf.MoveTowards(choirShade, 1f, dt * 1.6f);
                return;
            }
            presence = now < shownChoir.start ? 1f - MedusaShape.Ease(0f, 0.45f, (float)(now - shownChoir.start) + 0.6f) : MedusaShape.Ease(0f, 0.55f, (float)(now - shownChoir.start));
            choirShade = now < shownChoir.start ? 1f : MedusaShape.Ease(0f, 0.7f, (float)(now - shownChoir.gather));
        }

        void ShowChoir(double now, float dt)
        {
            choirFlash = Mathf.MoveTowards(choirFlash, 0f, dt * 1.7f);
            if (!shownChoir.isSet) return;
            if (field != null && openedChoir != shownChoir.serial)
            {
                openedChoir = shownChoir.serial;
                choirTolls = 0;
                brokenShown = 0;
                field.Use(LumeFloor.Kind.Judgement, Ink(0.42f, 0.24f, 1f), Ink(0.12f, 0.62f, 1.1f), Ink(1.15f, 0.82f, 0.42f));
            }
            float total = Mathf.Max(0.1f, (float)(shownChoir.blast - shownChoir.gather));
            float progress = (float)(now - shownChoir.gather) / total;
            if (progress > 0f && progress < 1f) Count(progress);
            for (int i = 0; i < mirrors.Length; i++)
            {
                if ((shownChoir.broken & 2 << i) == 0 || (brokenShown & 2 << i) != 0) continue;
                brokenShown |= (byte)(2 << i);
                Vector3 spot = MirrorSpot(shownChoir, transform.position, i) + Vector3.up * 3f;
                BossFx.Spawn(Effect(fxBreak), spot, Quaternion.identity, 1f);
            }
            float after = (float)(now - shownChoir.blast);
            bool fell = (shownChoir.broken & 1) != 0;
            if (after >= 0f && endedChoir != shownChoir.serial)
            {
                endedChoir = shownChoir.serial;
                if (!fell)
                {
                    choirFlash = 1f;
                    BossFx.Spawn(Effect(fxPulse), shownChoir.center + Vector3.up * 0.2f, Quaternion.identity, 1.15f);
                    for (int i = 0; i < 14; i++)
                    {
                        Vector2 spot = Random.insideUnitCircle * shownChoir.range;
                        Vector3 to = Under(shownChoir.center + new Vector3(spot.x, 0f, spot.y));
                        if (PlanarDistance(to, transform.position) > shadeRadius + 1f) ShowArc(to + Vector3.up * 16f, to, 2f, Color.white);
                    }
                }
            }
            if (after > 1f)
            {
                shownChoir = default;
                if (field != null) field.Hide();
                return;
            }
            if (field == null) return;
            float level = after < 0f ? Mathf.Clamp01(progress) : fell ? 0f : Mathf.Clamp01(1f - after * 1.6f);
            choirLevel = Mathf.Lerp(choirLevel, level, 1f - Mathf.Exp(-10f * dt));
            float fade = MedusaShape.Ease(0f, 0.9f, (float)(now - shownChoir.start) + tollSeconds) * (1f - MedusaShape.Ease(0.35f, 1f, after));
            field.Place(shownChoir.center, shownChoir.range, 6f);
            field.Shelter(Under(transform.position), shadeRadius, choirShade * (now >= shownChoir.gather ? 1f : 0f));
            field.Light(Mathf.Max(choirLevel * fade, 0.003f), 0f, 0f, choirFlash);
        }

        void Count(float progress)
        {
            int toll = 1 + Mathf.FloorToInt(progress * 6f);
            if (toll <= choirTolls) return;
            choirTolls = toll;
            BossFx.Sound(SfxId.CastleBell, center, 0.95f, 0.8f + progress * 0.45f, 220f);
            Toll(Random.insideUnitCircle.normalized * 45f, 0.5f);
            BossFx.Spawn(Effect(fxToll), skin.heart, Quaternion.identity, 0.8f);
            if (choirHinted) return;
            choirHinted = true;
            PlayerAgent local = Game.localPlayer;
            if (local != null && PlanarDistance(local.transform.position, shownChoir.center) < shownChoir.range + 10f) Warn("SÓ A VERDADEIRA FAZ SOMBRA", "Corra para dentro dela", new Color(0.8f, 0.9f, 1f), 3.4f);
        }

        static void Warn(string heading, string detail, Color color, float seconds = 2.1f)
        {
            Hud hud = Game.ui != null ? Game.ui.hud : null;
            if (hud != null && hud.isVisible && hud.banner != null) hud.banner.Show(heading, detail, color, seconds);
            else GameEvents.Notify(heading + ". " + detail + ".", color);
        }

        GameObject Effect(int index) => fx != null && index < fx.Length ? fx[index] : null;

        void ShowArc(Vector3 from, Vector3 to, float size) => ShowArc(from, to, size, lumeColor);

        void ShowArc(Vector3 from, Vector3 to, float size, Color color)
        {
            if (!BossFx.canRender || arcPrefab == null) return;
            GameObject made = Pools.Spawn(arcPrefab, from, Quaternion.identity);
            if (made != null && made.TryGetComponent(out LumeArc arc)) arc.Strike(from, to, color, 0.034f * size, 0.42f, 0.13f);
        }

        void ShowLink(ulong tail, ulong head, float warn)
        {
            if (!BossFx.canRender || arcPrefab == null) return;
            Transform a = Find(tail);
            Transform b = Find(head);
            if (a == null || b == null) return;
            GameObject made = Pools.Spawn(arcPrefab, a.position, Quaternion.identity);
            if (made != null && made.TryGetComponent(out LumeArc arc))
            {
                arc.Tie(a, b);
                arc.Strike(a.position, b.position, warnColor, 0.014f, warn, 0.035f, 1.6f);
            }
            links.Add(new Thread { tail = a, head = b, zapAt = Time.time + warn });
        }

        Transform Find(ulong id)
        {
            NetworkManager manager = NetworkManager;
            if (manager == null || manager.SpawnManager == null || !manager.SpawnManager.SpawnedObjects.TryGetValue(id, out NetworkObject found) || found == null) return null;
            var spawnling = found.GetComponent<MedusaSpawnling>();
            return spawnling != null ? spawnling.bulk : null;
        }

        void ShowLinks()
        {
            for (int i = links.Count - 1; i >= 0; i--)
            {
                Thread link = links[i];
                if (Time.time < link.zapAt) continue;
                links.RemoveAt(i);
                if (link.tail == null || link.head == null) continue;
                GameObject made = Pools.Spawn(arcPrefab, link.tail.position, Quaternion.identity);
                if (made == null || !made.TryGetComponent(out LumeArc arc)) continue;
                arc.Tie(link.tail, link.head);
                arc.Strike(link.tail.position, link.head.position, lumeColor, 0.075f, 0.45f, 0.1f);
                BossFx.Sound(SfxId.MedusaBolt, link.tail.position, 0.6f, Random.Range(1.3f, 1.55f), 60f);
            }
        }

        public static void ShowPop(Vector3 at)
        {
            IReadOnlyList<BossBase> list = all;
            for (int i = 0; i < list.Count; i++)
            {
                if (!(list[i] is MedusaLume medusa)) continue;
                BossFx.Spawn(medusa.Effect(fxPop), at, Quaternion.identity, 1f);
                BossFx.Sound(SfxId.LumeHit, at, 0.7f, Random.Range(1.1f, 1.35f), 45f);
                return;
            }
        }

        protected override void AnimateIntro(float progress)
        {
            if (rig == null) return;
            float fall = 1f - MedusaShape.Ease(0f, 0.82f, progress);
            rig.localPosition = Vector3.up * (introHeight * fall * (0.35f + 0.65f * fall));
            rig.localRotation = Quaternion.identity;
            presence = MedusaShape.Ease(0.02f, 0.34f, progress);
            int toll = progress > 0.66f ? 3 : progress > 0.38f ? 2 : progress > 0.1f ? 1 : 0;
            if (toll <= introTolls || skin == null) return;
            introTolls = toll;
            BossFx.Sound(SfxId.CastleBell, skin.heart, 1f, 0.62f + 0.06f * toll, 320f);
            Toll(new Vector2(toll % 2 == 0 ? 50f : -50f, 18f), 0.9f);
            BossFx.Spawn(Effect(fxToll), skin.heart, Quaternion.identity, 1.1f);
            if (toll == 3) BossFx.Sound(SfxId.MedusaCall, center, 1f, 1f, 260f);
        }

        protected override void AnimateDeath(float progress)
        {
            if (rig == null || skin == null) return;
            rig.localPosition = Vector3.zero;
            rig.localRotation = Quaternion.identity;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            float swell = MedusaShape.Ease(0f, deathRelease, progress);
            float gone = MedusaShape.Ease(deathRelease, deathRelease + 0.2f, progress);
            gesture.hold = 1f;
            gesture.squeeze = Mathf.Lerp(0.8f, -0.75f, MedusaShape.Ease(deathRelease - 0.05f, deathRelease + 0.04f, progress)) + 0.12f * Mathf.Sin(clock * 24f) * swell;
            gesture.lift = Mathf.Lerp(gesture.lift, 2.4f * swell + 1.4f * gone, 1f - Mathf.Exp(-3f * dt));
            gesture.glow = Mathf.Lerp(1f, 3f, swell) * (1f - 0.6f * gone);
            gesture.ember = 1.5f + swell;
            gesture.guide = 6f * gone;
            gesture.angle = 88f;
            gesture.curl = 44f;
            gesture.veilGuide = 4f * gone;
            gesture.veilAngle = 70f;
            gesture.spin = Mathf.Lerp(8f, 150f, swell);
            gesture.tremble = 1f - gone;
            gesture.slump = 0f;
            presence = 1f - gone;
            float left = Mathf.Clamp01(1f - gone * 1.72f);
            skin.tower.localScale = new Vector3(left, Mathf.Lerp(1.6f, 1f, left) * Mathf.Sqrt(left), left);
            float phase = Phase(NetTime());
            Spring(ref squeezeNow, ref squeezeSpeed, gesture.squeeze, 420f, 30f, dt);
            squeezes = Vector4.Lerp(squeezes, Vector4.one * squeezeNow, 1f - Mathf.Exp(-12f * dt));
            Move(phase, dt);
            Pose(dt);
            int step = progress > deathRelease ? 4 : progress > 0.21f ? 3 : progress > 0.12f ? 2 : progress > 0.02f ? 1 : 0;
            if (step > deathStep)
            {
                deathStep = step;
                if (step < 4)
                {
                    BossFx.Sound(SfxId.CastleBell, skin.heart, 1f, 0.7f + 0.1f * step, 260f);
                    BossFx.Spawn(Effect(fxToll), skin.heart, Quaternion.identity, 1f);
                    Toll(Random.insideUnitCircle.normalized * 50f, 0.5f);
                }
                else
                {
                    BossFx.Spawn(Effect(fxBreak), center, Quaternion.identity, 1.2f);
                    BossFx.Sound(SfxId.MedusaPulse, center, 1f, 0.7f, 220f);
                    bellRest = skin.bell.position;
                }
            }
            if (!BossFx.canRender)
            {
                ShowMirrors(animDead, NetTime(), dt);
                return;
            }
            Strands(dt);
            skin.Paint(Look(phase), threads.packed, veils.packed);
            if (arms != null) arms.Hide();
            if (field != null) field.Hide();
            if (sheet != null) sheet.Hide();
            shownTide = default;
            shownDance = default;
            shownChoir = default;
            ShowMirrors(animDead, NetTime(), dt);
            ShowRose(NetTime(), ViewDistance());
            if (progress > deathRelease) DropBell((progress - deathRelease) * deathDuration, progress);
        }

        void DropBell(float time, float progress)
        {
            skin.ShowBell(true);
            Vector3 aside = transform.right * 3.6f;
            Vector3 ground = Under(transform.position + aside);
            float lipToPivot = 2.85f;
            float drop = bellRest.y - (ground.y + lipToPivot);
            float reach = Mathf.Sqrt(2f * Mathf.Max(0.5f, drop) / bellGravity);
            float fallen = Mathf.Min(time, reach);
            Vector3 place = Vector3.Lerp(bellRest, new Vector3(ground.x, bellRest.y, ground.z), fallen / reach);
            place.y = bellRest.y - 0.5f * bellGravity * fallen * fallen;
            float after = time - reach;
            Quaternion lean = Quaternion.Euler(Mathf.Sin(fallen * 5f) * 8f, 0f, Mathf.Cos(fallen * 4f) * 6f);
            if (after > 0f)
            {
                if (!bellLanded)
                {
                    bellLanded = true;
                    BossFx.Sound(SfxId.CastleBell, ground, 1f, 0.42f, 420f);
                    BossFx.Sound(SfxId.BossSlam, ground, 0.8f, 0.9f, 160f);
                    BossFx.Shake(ground, 70f, 0.75f);
                    BossFx library = BossFx.instance;
                    if (library != null) BossFx.Spawn(library.dust, ground, Quaternion.identity, 2.4f);
                    BossFx.Spawn(Effect(fxToll), ground + Vector3.up, Quaternion.identity, 1.2f);
                }
                float hop = after < 0.42f ? Mathf.Sin(after / 0.42f * Mathf.PI) * 0.55f : 0f;
                float roll = MedusaShape.Ease(0.3f, 1.05f, after);
                float settle = roll + Mathf.Exp(-Mathf.Max(0f, after - 1f) * 3f) * Mathf.Sin(Mathf.Max(0f, after - 1f) * 9f) * 0.05f;
                lean = Quaternion.AngleAxis(-78f * settle, transform.forward);
                place = ground + lean * new Vector3(0f, lipToPivot, 0f) + Vector3.up * (hop + 1.1f * settle) + transform.right * (1.2f * roll);
            }
            float sink = MedusaShape.Ease(0.94f, 1f, progress);
            skin.bell.SetPositionAndRotation(place + Vector3.down * (sink * 3f), lean * transform.rotation);
        }
    }
}
