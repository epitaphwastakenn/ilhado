using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80NADIRBICHOS
    {
        struct Take
        {
            public string clip;
            public float speed;
            public float[] at;
        }

        static Take[] TakesOf(string id)
        {
            if (id == "mineiro_cristal")
                return new[]
                {
                    new Take { clip = "minerar", at = new[] { 0.7f, 1.2f } },
                    new Take { clip = "andar", speed = 0.9f, at = new[] { 0.5f, 1f } },
                    new Take { clip = "correr", speed = 2.9f, at = new[] { 0.35f, 0.6f } },
                    new Take { clip = "golpe", at = new[] { 0.5f, 0.88f } },
                    new Take { clip = "varrida", at = new[] { 0.4f, 0.62f } },
                    new Take { clip = "alerta", at = new[] { 0.5f } }
                };
            return new[]
            {
                new Take { clip = "andar", speed = 1.6f, at = new[] { 0.5f, 1.1f } },
                new Take { clip = "tapa", at = new[] { 0.5f, 0.65f } },
                new Take { clip = "apito", at = new[] { 0.95f, 1.9f } }
            };
        }

        static IEnumerator Photos()
        {
            yield return Open(false, new Vector3(-11f, 0f, -11f), Vector3.zero);
            SetClock(true, 0.4f);
            player.vitals.godMode = true;
            yield return new WaitForSeconds(3f);
            Vector3 spot = Inside(0f, 0f);
            Vector3 ahead = Vector3.back;
            foreach (string id in beasts) if (Wants(id)) yield return Portrait(id, spot, ahead);
        }

        static void Around(string name, Vector3 middle, Vector3 ahead, float back, float rise)
        {
            Vector3 right = Vector3.Cross(Vector3.up, ahead);
            pilot.DroneShot(name + "_1frente", middle + (ahead + right * 0.35f).normalized * back + Vector3.up * rise, middle, 50f, 300f);
            pilot.DroneShot(name + "_2lado", middle + (right + ahead * 0.1f).normalized * back + Vector3.up * rise * 0.6f, middle, 50f, 300f);
            pilot.DroneShot(name + "_3costas", middle - (ahead * 0.9f - right * 0.5f).normalized * back + Vector3.up * rise, middle, 50f, 300f);
        }

        static IEnumerator Portrait(string id, Vector3 spot, Vector3 ahead)
        {
            Vector3 right = Vector3.Cross(Vector3.up, ahead);
            int looks = id == "mineiro_cristal" ? 3 : 1;
            for (int look = 0; look < looks; look++)
            {
                Enemy enemy = Game.enemies.ServerSpawn(id, spot, 1f, true);
                Check(enemy != null, "prefab " + id);
                if (enemy == null) yield break;
                enemy.enabled = false;
                if (id == "mineiro_cristal") enemy.special.ServerStage(0);
                enemy.ServerFace(ahead);
                yield return new WaitForSeconds(0.4f);
                AlienBody body = enemy.GetComponent<AlienBody>();
                if (body != null) body.Dress(look);
                yield return new WaitForSeconds(0.8f);
                float tall = id == "verme_lume" ? 1.8f : enemy.height;
                Vector3 middle = spot + Vector3.up * tall * 0.55f;
                if (id == "eco_nadir" || id == "verme_lume")
                {
                    enemy.enabled = true;
                    yield return new WaitForSeconds(0.5f);
                    enemy.NetworkObject.Despawn(true);
                    yield break;
                }
                Around($"{id}_a{look}", middle, ahead, 0.9f + tall * 1.15f, tall * 0.2f);
                if (look == looks - 1)
                {
                    foreach (Take take in TakesOf(id)) yield return Act(id, enemy, body, take, spot, ahead, right, tall);
                    if (id == "mineiro_cristal")
                    {
                        enemy.special.ServerStage(9);
                        yield return new WaitForSeconds(1.5f);
                        Around(id + "_c_casulo", middle, ahead, 0.9f + tall * 1.15f, tall * 0.2f);
                    }
                }
                enemy.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.3f);
            }
        }

        static IEnumerator Act(string id, Enemy enemy, AlienBody body, Take take, Vector3 spot, Vector3 ahead, Vector3 right, float tall)
        {
            bool walks = take.speed > 0f;
            if (!walks) body.Play(take.clip, 0.05f);
            float clock = 0f;
            int shot = 0;
            Vector3 start = spot - ahead * (walks ? take.speed * 0.6f : 0f);
            while (shot < take.at.Length)
            {
                if (walks) enemy.transform.position = start + ahead * (take.speed * clock);
                yield return null;
                clock += Time.deltaTime;
                if (clock < take.at[shot]) continue;
                Vector3 at = enemy.transform.position + Vector3.up * tall * 0.5f;
                pilot.DroneShot($"{id}_b_{take.clip}_{shot}", at + (right + ahead * 0.55f).normalized * (1.2f + tall * 1.3f) + Vector3.up * tall * 0.15f, at, 50f, 300f);
                shot++;
            }
            enemy.transform.position = spot;
            body.Stop(0.1f);
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Film()
        {
            float seconds = float.TryParse(Option("-nbTempo"), out float asked) ? asked : 20f;
            float step = float.TryParse(Option("-nbPasso"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float gap) ? gap : 0.15f;
            yield return Open(Has("-nbPilares"), new Vector3(0f, 0f, -5f), Vector3.zero);
            SetClock(true, 0.4f);
            foreach (string id in beasts)
            {
                if (!Wants(id)) continue;
                yield return FilmOne(id, seconds, step);
                Clear();
                yield return new WaitForSeconds(1f);
            }
        }

        static IEnumerator FilmOne(string id, float seconds, float step)
        {
            yield return Stand(player, Inside(0f, -5f), Inside(0f, 5f));
            if (id == "eco_nadir") yield return Stroll(3.5f);
            Enemy enemy = Place(id, Inside(0f, id == "capataz" ? 4.5f : 2.5f), Inside(0f, -5f), player);
            if (enemy == null) yield break;
            string stageAsked = Option("-nbFase");
            int shot = 0;
            float next = 0f;
            float began = Time.time;
            byte last = 255;
            if (stageAsked != null)
            {
                yield return new WaitForSeconds(0.3f);
                enemy.special.ServerStage(byte.Parse(stageAsked));
            }
            int frame = 0;
            Time.captureFramerate = Mathf.RoundToInt(1f / step) * 3;
            while (Time.time - began < seconds && enemy != null && enemy.IsSpawned)
            {
                if (id == "eco_nadir") Walk(Time.time - began);
                else GameInput.simulatedMove = Vector2.zero;
                byte now = enemy.special.phase.Value;
                if (now != last)
                {
                    pilot.Note($"{id} fase {now} em {Time.time - began:0.00} s, vida do jogador {player.vitals.health.Value:0}, dano {taken:0}");
                    last = now;
                }
                if (Time.time - began >= next)
                {
                    next += step;
                    float share = id == "capataz" ? 0.3f : 0.18f;
                    Vector3 subject = Vector3.Lerp(enemy.transform.position, player.transform.position, share) + Vector3.up * (id == "capataz" ? 1.75f : 0.95f);
                    Vector3 camera = subject + new Vector3(id == "capataz" ? 7.4f : 3.9f, id == "capataz" ? 1.2f : 0.9f, -1.6f);
                    camera.x = Mathf.Min(camera.x, stage.x + hallSide * 0.5f - 0.6f);
                    yield return new WaitForEndOfFrame();
                    pilot.DroneShot($"{id}_f{shot:000}", camera, subject, 50f, 300f);
                    shot++;
                }
                frame++;
                yield return null;
            }
            Time.captureFramerate = 0;
            GameInput.ClearSimulation();
            pilot.Note($"{id}: {shot} quadros, {frame} passos, dano {taken:0} em {blows} golpes");
        }

        static void Walk(float t)
        {
            Vector3 way = Quaternion.Euler(0f, t * 55f, 0f) * Vector3.forward;
            Vector3 toward = Flat(Inside(0f, 0f) + way * 6f - player.transform.position);
            Aim(player.transform.position + toward.normalized * 4f + Vector3.up * 1.5f);
            GameInput.simulatedMove = Vector2.up;
            GameInput.simulatedSprint = t % 6f > 3f;
            if (t % 4f < 0.05f) GameInput.SimulatePress(GameButton.Jump);
        }

        static IEnumerator Stroll(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                Walk(t);
                yield return null;
            }
        }

        static void Aim(Vector3 point) => AutoPilot4B.LookAt(player, point);

        static IEnumerator ZonePhotos()
        {
            yield return null;
        }
    }
}
