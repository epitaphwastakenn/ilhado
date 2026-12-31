using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoScene
    {
        static readonly Vector2[] refusal = { new Vector2(0f, 0f), new Vector2(0.42f, -15f), new Vector2(1.05f, 14f), new Vector2(1.66f, -11.5f), new Vector2(2.2f, 5.5f), new Vector2(2.75f, 0f) };

        Vector3 ahead;
        Vector3 aside;
        Vector3 home;
        float floor;
        float viewShare;
        Vector3 viewEye;
        Quaternion viewLook;
        float viewFov;
        float lampPower;
        Vector3 lampPlace;
        float rimPower;
        float fillPower;
        float hum;
        float drops;
        float wet;
        float doorHum;
        float wind;
        float rainTime;
        float rainPace;
        float hush;

        float step => Mathf.Min(Time.deltaTime, 0.1f);

        static float Ease(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * t * (t * (t * 6f - 15f) + 10f);
        }

        static float Soft(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        static float Yaw(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        static Vector3 Flat(Vector3 way) => new Vector3(way.x, 0f, way.z);

        Vector3 Spot(float x, float z) => home + aside * x + ahead * z;

        Vector2 Local(Vector3 point) => new Vector2(Vector3.Dot(point - home, aside), Vector3.Dot(point - home, ahead));

        IEnumerator Play()
        {
            Prepare();
            Mark("parado");
            for (float t = 0f; t < tune.stillSeconds; t += step)
            {
                stage.Fade(1f - Soft((t - 0.1f) / (tune.stillSeconds - 0.15f)));
                yield return null;
            }
            stage.Fade(0f);
            Mark("quebra");
            sound.Play("quebra");
            actor.Stand();
            bool turned = false;
            bool gone = false;
            for (float t = 0f; t < tune.breakSeconds; t += step)
            {
                stage.breakAge = t;
                if (t < tune.dollyFrom) Anchor();
                actor.tempo = Soft((t - 0.2f) / 0.8f);
                viewShare = Ease((t - tune.dollyFrom) / tune.dollySeconds);
                actor.stageBlend = Mathf.Max(0.0001f, Soft((t - tune.dimFrom) / tune.dimSeconds));
                hum = Soft((t - 3.4f) / 2f);
                drops = Soft((t - tune.rainFrom) / 1.7f);
                wet = tune.rainLight;
                if (!turned && t > 1.1f)
                {
                    turned = true;
                    actor.turnTime = 0.55f;
                    actor.turnRate = 70f;
                    actor.Turn(Yaw(-ahead));
                }
                if (!gone && t > tune.goneFrom)
                {
                    gone = true;
                    sound.Play("sumiu");
                }
                Watch();
                yield return null;
            }
            viewShare = 1f;
            actor.stageBlend = 1f;
            Mark("vazio");
            for (float t = 0f; t < tune.emptySeconds; t += step)
            {
                stage.breakAge += step;
                Watch();
                yield return null;
            }
            IEnumerator part = Come();
            while (part.MoveNext()) yield return null;
            part = Refuse();
            while (part.MoveNext()) yield return null;
            part = Leave();
            while (part.MoveNext()) yield return null;
            part = Door();
            while (part.MoveNext()) yield return null;
            part = Sky();
            while (part.MoveNext()) yield return null;
            Mark("fim");
        }

        void Prepare()
        {
            Vector3 start = actor.transform.position;
            floor = start.y;
            Vector3 way = Flat(start - stage.captureEye);
            ahead = way.magnitude > 0.25f ? way.normalized : Flat(stage.captureLook * Vector3.forward).normalized;
            aside = Vector3.Cross(Vector3.up, ahead);
            stage.floor = floor;
            viewShare = 0f;
            Anchor();
            viewLook = Quaternion.LookRotation(ahead);
            viewFov = tune.stageFov;
            lampPower = tune.lampFar;
            rimPower = tune.rimPower;
            fillPower = tune.fillPower;
            stage.pool = tune.pool;
            actor.gazes = true;
            hum = drops = wet = doorHum = wind = hush = 0f;
            rainTime = 40f;
            rainPace = 1f;
        }

        void Anchor()
        {
            home = Flat(actor.transform.position) + Vector3.up * floor - ahead * tune.standoff;
            viewEye = home + Vector3.up * tune.eyeHeight;
            lampPlace = Spot(tune.lampPlace.x, tune.lampPlace.z) + Vector3.up * tune.lampPlace.y;
        }

        void Watch() => actor.gazePoint = stage.lens.position;

        IEnumerator Come()
        {
            Mark("vem");
            actor.turnTime = 0.3f;
            actor.turnRate = 90f;
            Vector3 goal = Spot(0f, tune.faceDistance);
            while (true)
            {
                Watch();
                Vector3 way = Flat(goal - actor.transform.position);
                float left = way.magnitude;
                if (left < 0.025f) break;
                actor.Walk(way / left * Mathf.Min(tune.comePace, Mathf.Sqrt(1.1f * left)), Yaw(-ahead));
                Expose();
                yield return null;
            }
            actor.Stand();
            Mark("encara");
            for (float t = 0f; t < tune.stareSeconds; t += step)
            {
                Hold(t / tune.hushSeconds);
                viewFov = Mathf.Lerp(tune.stageFov, tune.faceFov, Soft(t / (tune.stareSeconds + 2.4f)));
                Watch();
                yield return null;
            }
        }

        void Expose() => lampPower = Mathf.Lerp(tune.lampPower, tune.lampFar, Mathf.InverseLerp(tune.faceDistance, tune.standoff, Local(actor.transform.position).y));

        float Near()
        {
            float gap = Vector3.Distance(actor.transform.position, home);
            return 1f / (1f + gap * gap * 1.4f);
        }

        IEnumerator Refuse()
        {
            Mark("nao");
            float last = refusal[refusal.Length - 1].x / tune.shakePace;
            float lens = viewFov;
            for (float t = 0f; t < last; t += step)
            {
                float turn = Swing(t * tune.shakePace) * tune.shakeSize;
                actor.headTurn = new Vector2(turn, 0.9f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / last)));
                actor.headTilt = turn * 0.07f;
                actor.eyeTurn = new Vector2(-turn * tune.eyeLock, 0f);
                viewFov = Mathf.Lerp(lens, tune.faceFov, Soft(t / last));
                Watch();
                yield return null;
            }
            actor.headTurn = Vector2.zero;
            actor.headTilt = 0f;
            actor.eyeTurn = Vector2.zero;
            for (float t = 0f; t < tune.afterShake; t += step)
            {
                Watch();
                yield return null;
            }
        }

        void Hold(float share)
        {
            hush = Soft(share);
            rainPace = 1f - hush;
        }

        static float Swing(float t)
        {
            for (int i = 1; i < refusal.Length; i++)
            {
                if (t > refusal[i].x) continue;
                float share = Mathf.InverseLerp(refusal[i - 1].x, refusal[i].x, t);
                share = 0.5f - 0.5f * Mathf.Cos(share * Mathf.PI);
                return Mathf.Lerp(refusal[i - 1].y, refusal[i].y, share);
            }
            return 0f;
        }

        IEnumerator Leave()
        {
            Mark("vira");
            Vector3 goal = Spot(tune.leaveGoal.x, tune.leaveGoal.y);
            float away = Yaw(goal - actor.transform.position);
            actor.gazePace = 3.2f;
            actor.gazePoint = actor.transform.position - aside * 3f + Vector3.up * 1.6f - ahead * 1.2f;
            for (float t = 0f; t < 0.38f; t += step) yield return null;
            sound.Play("pano", 0.5f);
            Hold(0f);
            actor.turnTime = 0.42f;
            actor.turnRate = 105f;
            actor.Turn(actor.facing + 115f);
            for (float t = 0f; t < 0.62f; t += step) yield return null;
            actor.gazes = false;
            actor.Turn(away);
            while (Mathf.Abs(Mathf.DeltaAngle(actor.facing, away)) > 7f) yield return null;
            for (float t = 0f; t < 0.25f; t += step) yield return null;
            Mark("vai");
            float rim = rimPower;
            float fill = fillPower;
            float whole = Flat(goal - actor.transform.position).magnitude;
            while (true)
            {
                Vector3 way = Flat(goal - actor.transform.position);
                float left = way.magnitude;
                float gone = 1f - left / whole;
                float dim = 1f - Soft(Mathf.InverseLerp(tune.leaveDim.x, tune.leaveDim.y, gone));
                viewFov = Mathf.Lerp(tune.faceFov, tune.stageFov, Soft(gone));
                Expose();
                lampPower *= dim * dim;
                rimPower = rim * dim;
                fillPower = fill * dim;
                wet = tune.rainLight * dim;
                if (left < 0.03f) break;
                actor.Walk(way / left * Mathf.Min(tune.leavePace, Mathf.Sqrt(1.6f * left)), Yaw(way));
                yield return null;
            }
            lampPower = rimPower = fillPower = wet = 0f;
            actor.Stand();
            Mark("some");
            for (float t = 0f; t < tune.darkSeconds; t += step) yield return null;
        }

        IEnumerator Door()
        {
            Vector3 spot = Spot(tune.doorMan.x, tune.doorMan.y);
            Vector3 middle = Spot(tune.doorPlace.x, tune.doorPlace.y);
            Vector3 enter = Flat(middle - spot).normalized;
            Vector3 normal = Quaternion.AngleAxis(tune.doorSkew, Vector3.up) * -enter;
            Vector3 along = Vector3.Cross(Vector3.up, normal);
            if (Vector3.Dot(along, ahead) > 0f) along = -along;
            stage.door = new VultoStage.Doorway { corner = middle - along * (tune.doorWidth * 0.5f), along = along, normal = normal, width = tune.doorWidth, height = tune.doorHeight };
            Vector3 source = middle - normal * tune.source.x + Vector3.up * tune.source.y;
            stage.source = new Vector4(source.x, source.y, source.z, tune.source.z);
            stage.beam = tune.beam;
            stage.mirror = tune.mirror;
            stage.glare = tune.glare;
            stage.mist = tune.mist;
            if (QualitySettings.GetQualityLevel() == 0) stage.mist.y = 7f;
            viewLook = Quaternion.LookRotation(ahead) * Quaternion.Euler(tune.doorPitch, 0f, 0f);
            viewFov = tune.doorFov;
            float back = Yaw(Quaternion.AngleAxis(tune.doorBack, Vector3.up) * ahead);
            actor.Set(spot, back);
            actor.gazes = true;
            actor.gazePace = 6f;
            Vector3 seen = middle + Vector3.up * actor.eyeLevel;
            actor.gazePoint = seen;
            for (float t = 0f; t < 0.4f; t += step) yield return null;
            Mark("porta");
            sound.Play("porta_abre", 1f, 0.35f);
            bool turned = false;
            for (float t = 0f; t < tune.openSeconds + 0.5f; t += step)
            {
                float line = Soft(t / 0.18f);
                float open = Mathf.Lerp(0.008f * line, 1f, Ease((t - 0.45f) / (tune.openSeconds - 0.45f)));
                stage.door.open = open;
                stage.door.power = tune.doorPower * Mathf.Pow(open, tune.doorBend);
                doorHum = Mathf.Pow(open, 0.6f);
                wet = tune.rainDoor * Mathf.Pow(open, 0.6f);
                if (!turned && t > tune.turnFrom)
                {
                    turned = true;
                    actor.turnTime = 0.5f;
                    actor.turnRate = 60f;
                    actor.Turn(Yaw(enter));
                }
                yield return null;
            }
            for (float t = 0f; t < tune.glanceFrom; t += step) yield return null;
            Mark("olha");
            actor.gazePace = 3.4f;
            for (float t = 0f; t < tune.glanceSeconds; t += step)
            {
                viewFov = Mathf.Lerp(tune.doorFov, tune.pushFov, Soft(t / tune.glanceSeconds));
                Watch();
                yield return null;
            }
            actor.gazePace = 4.2f;
            for (float t = 0f; t < 0.75f; t += step)
            {
                actor.gazePoint = seen;
                yield return null;
            }
            Mark("entra");
            stage.PartShadow();
            Vector3 goal = middle + enter * tune.enterDepth;
            while (true)
            {
                Vector3 way = Flat(goal - actor.transform.position);
                actor.gazePoint = actor.transform.position + enter * 6f + Vector3.up * actor.eyeLevel;
                if (way.magnitude < 0.25f) break;
                wet = tune.rainDoor * Mathf.Clamp01((Vector3.Dot(actor.transform.position - middle, normal) - 0.45f) / 0.9f);
                actor.Walk(way.normalized * tune.enterPace, Yaw(way));
                yield return null;
            }
            actor.Stand();
            Mark("sobra");
            for (float t = 0f; t < tune.leftSeconds; t += step) yield return null;
            Mark("fecha");
            sound.Play("porta_fecha", 1f, 0.35f);
            for (float t = 0f; t < tune.closeSeconds; t += step)
            {
                float shut = t / (tune.closeSeconds - 0.13f);
                float open = Mathf.Lerp(1f, 0.006f, Mathf.Clamp01(shut * shut * (1.7f - 0.7f * shut)));
                float line = 1f - Soft((t - (tune.closeSeconds - 0.13f)) / 0.13f);
                stage.door.open = open * Mathf.Max(0.02f, line);
                stage.door.power = tune.doorPower * Mathf.Pow(open, tune.doorBend) * line;
                doorHum = Mathf.Pow(open, 0.6f) * line;
                yield return null;
            }
            stage.door.open = 0f;
            stage.door.power = 0f;
            doorHum = 0f;
            hum = 0f;
            drops = wet = 0f;
            actor.Show(false);
        }

        IEnumerator Sky()
        {
            Mark("escuro");
            Vector3 old = player.transform.position;
            player.vitals.AskSkyRpc();
            bool there = false;
            float t = 0f;
            while (t < tune.lastDark || !there && t < skyWait)
            {
                t += step;
                Vector3 now = player.transform.position;
                bool leapt = (now - old).sqrMagnitude > skyLeap * skyLeap;
                old = now;
                if (!there && leapt)
                {
                    there = true;
                    player.motor.pinned = true;
                    player.motor.Face(player.motor.yaw, 28f);
                    player.cameraRig.held = false;
                    player.cameraRig.Snap();
                    stage.Open();
                }
                wind = there ? Soft((t - tune.lastDark + 0.7f) / 0.7f) * 0.5f : 0f;
                yield return null;
            }
            if (there)
            {
                player.vitals.ReturnRpc(true);
                for (t = 0f; t < tossWait && !player.motor.isTossed; t += step) yield return null;
                if (!player.motor.isTossed) player.motor.Spare();
            }
            else
            {
                stage.Open();
                player.vitals.ReturnRpc(false);
                player.motor.detached = false;
                player.cameraRig.held = false;
                player.cameraRig.Snap();
            }
            Mark("queda");
            UiFocus.captive = false;
            stage.DropEye();
            float left = 0f;
            for (t = 0f; t < 9f; t += step)
            {
                stage.Curtain(1f - Soft((t - 0.14f) / 0.4f));
                EarVeil.Shut(1f - Soft(t / 0.6f));
                bool landed = !player.motor.isTossed || player.motor.isGrounded || player.motor.isInWater;
                left = landed ? left + step : 0f;
                wind = there ? Mathf.MoveTowards(wind, landed ? 0f : 1f, step * (landed ? 4f : 1.6f)) : 0f;
                if (t > 0.6f && left > 0.5f) break;
                yield return null;
            }
            wind = 0f;
        }

        void OnStep(bool walking)
        {
            if (sound == null || actor == null) return;
            Vector2 place = Local(actor.transform.position);
            float volume = (walking ? 0.9f : 0.32f) / (1f + place.magnitude * 0.16f);
            sound.Step(volume, Mathf.Clamp(place.x / Mathf.Max(1f, place.y) * 0.8f, -0.6f, 0.6f));
        }

        void Render()
        {
            Transform lens = stage.lens;
            lens.SetPositionAndRotation(Vector3.Lerp(stage.captureEye, viewEye, viewShare), Quaternion.Slerp(stage.captureLook, viewLook, viewShare));
            if (lens.TryGetComponent(out Camera eye)) eye.fieldOfView = Mathf.Lerp(stage.captureFov, viewFov, viewShare);
            Vector3 body = actor.transform.position;
            actor.lighting.lamp = new Vector4(lampPlace.x, lampPlace.y, lampPlace.z, lampPower);
            actor.lighting.lampTint = tune.lampTint;
            Vector3 behind = body + ahead * tune.rimPlace.z + aside * tune.rimPlace.x + Vector3.up * tune.rimPlace.y;
            actor.lighting.back = new Vector4(behind.x, behind.y, behind.z, 1f);
            actor.lighting.backTint = tune.rimTint;
            actor.lighting.rim = rimPower;
            actor.lighting.fill = fillPower;
            actor.lighting.lift = tune.clothLift;
            actor.lighting.tune = tune.look;
            rainTime += step * rainPace;
            actor.rainClock = rainTime;
            actor.rainGlow = tune.rainGlow;
            actor.stageRain = drops * wet;
            stage.puddle = new Vector3(tune.ripple * drops, rainTime, tune.rippleLight);
            stage.Light(ref actor.lighting);
            stage.Show();
            sound.Loop("vazio", hum * 0.42f * (1f - hush * 0.85f));
            sound.Loop("chuva", drops * (0.16f + Near()) * tune.rainSound * (1f - hush));
            sound.Loop("porta_luz", doorHum * 0.5f, 0.35f);
            sound.Loop("queda", wind * 0.95f);
        }
    }
}
