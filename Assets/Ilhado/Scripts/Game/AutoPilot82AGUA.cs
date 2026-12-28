using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot82AGUA
    {
        struct View
        {
            public string place;
            public string name;
            public Vector3 eye;
            public Vector3 look;
            public float fov;
        }

        const float eyeHeight = 1.65f;

        static readonly View[] views =
        {
            Shot("moinho", "roda", 10.5f, 1.75f, 8f, 1.2f, 3.2f, 0f, 62f),
            Shot("moinho", "pas", 6.4f, 2.6f, 4.4f, 1.95f, 2.6f, 0.7f, 62f),
            Shot("moinho", "tanque", 5.6f, 1.5f, 4.6f, 1.95f, 0.2f, 1.6f, 62f),
            Shot("moinho", "topo", 6f, 6.6f, 2.6f, 1.95f, 5f, 0.3f, 56f),
            Shot("moinho", "mo", -4.4f, 2.1f, 2.6f, -1.5f, 1.7f, 0f, 66f),
            Shot("vila", "chafariz", 3.2f, 1.9f, 3.6f, 0f, 1.05f, 0f, 56f),
            Shot("vila", "bacia", 1.7f, 1.75f, 1.9f, 0f, 0.6f, 0f, 62f),
            Shot("vila", "roda", 41f, 2.4f, -39.6f, 34.9f, 1.9f, -45.4f, 58f),
            Shot("vila", "roda_perto", 38.4f, 2.4f, -42.6f, 35f, 1.6f, -45.2f, 62f),
            Shot("vila", "alto", 52f, 13f, -30f, 35f, 0f, -47f, 60f),
            Shot("aqueduto_2", "queda", 5.5f, 1.8f, -10f, 0.4f, 3.6f, -1f, 66f),
            Shot("aqueduto_2", "poca", 2.6f, 1.8f, -4.4f, 0.4f, 0.4f, -1f, 62f)
        };

        static Vector2 walk;
        static bool fire;

        static View Shot(string place, string name, float x, float y, float z, float u, float v, float w, float fov) => new View { place = place, name = name, eye = new Vector3(x, y, z), look = new Vector3(u, v, w), fov = fov };

        public static void Register()
        {
            AutoPilot.RegisterMode("agua", (pilot, player, t) =>
            {
                GameInput.simulatedMove = walk;
                GameInput.simulatedFire = fire;
                if (t > 1.5f && pilot.Once("agua")) pilot.StartCoroutine(Tour(pilot, player));
            });
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static bool Asked(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static bool Stand(AutoPilot pilot, string id, out AbismoStand stand)
        {
            if (AbismoPlaces.TryStand(id, out stand)) return true;
            GameObject prefab = AbismoLibrary.PieceFor(id);
            if (prefab == null) return false;
            AutoPilot80ALICERCE.Flat(Mathf.Clamp(prefab.GetComponent<AbismoSet>().reach * 0.8f, 5f, 60f), out Vector3 spot);
            Game.pois.BuildExtra("Agua " + id, spot, 77, b => LoadRun.Finish(PoiAbismo.Furnish(b, Game.pois, prefab, spot, 0f, 0)));
            pilot.Note(id + " solta em " + spot);
            return AbismoPlaces.TryStand(id, out stand);
        }

        static Vector3 Place(AbismoStand stand, Vector3 point)
        {
            if (stand.set.name.Contains(AbismoLibrary.mirrorSuffix)) point.x = -point.x;
            return stand.World(point);
        }

        static void Hide()
        {
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                foreach (Renderer item in enemy.GetComponentsInChildren<Renderer>()) item.enabled = false;
        }

        static IEnumerator Tour(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            foreach (string note in AbismoPreview.notes) pilot.Note(note);
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            string named = string.Empty;
            foreach (AbismoStand stand in AbismoPlaces.stands) if (stand.set.falls.Length + stand.set.wheels.Length > 0) named += " " + stand.set.name;
            pilot.Note("com água:" + named);
            var only = new HashSet<string>(Option("-agua", "moinho,vila,aqueduto_2,queda").Split(','));
            string part = Option("-aguaSo", string.Empty);
            int shots = int.Parse(Option("-aguaQuadros", "1"), CultureInfo.InvariantCulture);
            if (!Asked("-aguaSemFoto"))
            {
                foreach (View view in views)
                {
                    if (!only.Contains(view.place) || part.Length > 0 && !part.Contains(view.name) || !Stand(pilot, view.place, out AbismoStand stand)) continue;
                    yield return Frames(pilot, player, $"{view.place}_{view.name}", Place(stand, view.eye), Place(stand, view.look), view.fov, shots);
                }
                if (only.Contains("queda")) yield return Falls(pilot, player, shots);
            }
            if (Asked("-aguaVideo")) yield return Films(pilot, player, only);
            if (Asked("-aguaToque")) yield return Touch(pilot, player);
            if (Asked("-aguaFps")) yield return Paces(pilot, player, only);
            pilot.Note("OK agua");
            pilot.Leave();
        }

        static IEnumerator Falls(AutoPilot pilot, PlayerAgent player, int shots)
        {
            IReadOnlyList<CavernCascade> falls = Game.terrain.cavernFalls;
            for (int i = 0; i < Mathf.Min(falls.Count, 2); i++)
            {
                var inward = new Vector3(falls[i].inward.x, 0f, falls[i].inward.y);
                var side = new Vector3(-inward.z, 0f, inward.x);
                foreach (float away in new[] { 22f, 11f })
                {
                    Vector3 eye = falls[i].foot + inward * away + side * (away * 0.35f);
                    eye.y = Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z), falls[i].foot.y) + 1.8f;
                    yield return Frames(pilot, player, $"queda{i}_{away:00}", eye, falls[i].foot + Vector3.up * (away * 0.22f), 66f, shots);
                }
            }
        }

        static void Aim(PlayerAgent player, Vector3 target, float share)
        {
            Transform view = player.cameraRig.worldCamera.transform;
            Vector3 direction = (target - view.position).normalized;
            Vector3 forward = view.forward;
            float yaw = Mathf.DeltaAngle(Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg);
            float pitch = (Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) - Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f))) * Mathf.Rad2Deg;
            player.motor.AddRecoil(pitch * share, yaw * share);
        }

        static IEnumerator Hold(PlayerAgent player, Vector3 target, float seconds, Vector2 move)
        {
            for (float time = 0f; time < seconds; time += Time.deltaTime)
            {
                walk = move;
                Aim(player, target, 1f - Mathf.Exp(-9f * Time.deltaTime));
                yield return null;
            }
            walk = Vector2.zero;
        }

        static IEnumerator Films(AutoPilot pilot, PlayerAgent player, HashSet<string> only)
        {
            if (only.Contains("moinho") && Stand(pilot, "moinho", out AbismoStand mill)) yield return Film(pilot, player, "video_moinho", Place(mill, new Vector3(6.8f, 1.7f, 4.6f)), Place(mill, new Vector3(1.95f, 2.6f, 0.6f)), 5f);
            if (only.Contains("vila") && Stand(pilot, "vila", out AbismoStand town)) yield return Film(pilot, player, "video_chafariz", Place(town, new Vector3(2.6f, 1.7f, 2.6f)), Place(town, new Vector3(0f, 1f, 0f)), 5f);
            if (only.Contains("queda") && Game.terrain.cavernFalls.Count > 1)
            {
                CavernCascade fall = Game.terrain.cavernFalls[1];
                var inward = new Vector3(fall.inward.x, 0f, fall.inward.y);
                Vector3 eye = fall.foot + inward * 17f + new Vector3(-inward.z, 0f, inward.x) * 5f;
                eye.y = Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z), fall.foot.y) + 1.7f;
                yield return Film(pilot, player, "video_cachoeira", eye, fall.foot + Vector3.up * 2.4f, 5f);
            }
        }

        static IEnumerator Film(AutoPilot pilot, PlayerAgent player, string name, Vector3 eye, Vector3 look, float seconds)
        {
            Vector3 way = look - eye;
            player.ServerTeleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
            yield return Hold(player, look, 2f, Vector2.zero);
            Hide();
            AutoPilotFilme film = AutoPilotFilme.Begin(pilot, name, 30, true, 1280, 720);
            film.clean = true;
            yield return film.Ready();
            yield return Hold(player, look, seconds, Vector2.zero);
            film.End();
        }

        static IEnumerator Touch(AutoPilot pilot, PlayerAgent player)
        {
            if (!AbismoPlaces.TryStand("aqueduto", out AbismoStand stand) && !Stand(pilot, "aqueduto_2", out stand)) yield break;
            float shift = stand.set.id == "aqueduto_2" ? 0.7f : 8.7f;
            pilot.GiveKit(player);
            yield return new WaitForSeconds(1.5f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.6f);
            Game.ui.CloseAll();
            player.inventory.RequestSelectRpc(1);
            yield return new WaitForSeconds(1.2f);
            Vector3 pool = Place(stand, new Vector3(shift, 0f, -1f));
            Vector3 start = Place(stand, new Vector3(shift - 0.4f, 0.4f, -7f));
            Vector3 beyond = Place(stand, new Vector3(shift - 0.4f, 1.6f, -1f));
            player.ServerTeleport(start, Mathf.Atan2(pool.x - start.x, pool.z - start.z) * Mathf.Rad2Deg);
            yield return Hold(player, beyond, 2.5f, Vector2.zero);
            AutoPilotFilme film = AutoPilotFilme.Begin(pilot, "video_toque", 30, true, 1280, 720);
            yield return film.Ready();
            int struck = WaterTouch.struck;
            for (int i = 0; i < 4; i++)
            {
                fire = true;
                yield return Hold(player, i < 2 ? pool : beyond + Vector3.up * 1.2f, 0.12f, Vector2.zero);
                fire = false;
                yield return Hold(player, i < 1 ? pool : beyond + Vector3.up * 1.2f, 0.45f, Vector2.zero);
            }
            pilot.Note($"{(WaterTouch.struck > struck ? "OK" : "FALHA")} tiros na água: {WaterTouch.struck - struck}");
            WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf("madeira"), 3), pool + Vector3.up * 0.4f);
            yield return Hold(player, pool, 0.8f, Vector2.zero);
            float most = 0f;
            bool waded = false;
            int guests = 0;
            for (float time = 0f; time < 4.2f; time += Time.deltaTime)
            {
                Vector3 to = beyond - player.transform.position;
                to.y = 0f;
                walk = to.magnitude > 0.35f ? new Vector2(0f, 0.6f) : Vector2.zero;
                Aim(player, time < 2.6f ? beyond : beyond + Vector3.up * 2f + (start - beyond).normalized * 3f, 1f - Mathf.Exp(-7f * Time.deltaTime));
                most = Mathf.Max(most, WaterTouch.shower);
                guests = Mathf.Max(guests, WaterTouch.guestsUnder);
                waded |= WaterSpots.Wets(player.transform.position);
                yield return null;
            }
            pilot.Note($"{(most > 0.9f && guests > 0 ? "OK" : "FALHA")} debaixo da queda: abafado {most:0.00}, cortando {guests}, lente {WaterTouch.wetness:0.00}, na bacia {waded}, a {Vector3.Distance(player.transform.position, beyond):0.0} m");
            Vector3 body = player.transform.position;
            pilot.DroneShot("toque_fora", Place(stand, new Vector3(shift + 2.4f, 1.9f, -4.2f)), body + Vector3.up * 1.2f, 56f, 900f);
            yield return Hold(player, start + Vector3.up * 1.5f, 1.4f, Vector2.zero);
            yield return Hold(player, start + Vector3.up * 1.5f, 2.4f, new Vector2(0f, 1f));
            film.End();
            yield return new WaitForSeconds(0.5f);
            yield return Drive(pilot, player);
        }

        static IEnumerator Drive(AutoPilot pilot, PlayerAgent player)
        {
            CavernRiver river = Game.terrain.shape.cavernRivers[1];
            int at = Mathf.Min(river.first + 14, river.last - 3);
            Vector2 way = (river.line[at + 1] - river.line[at]).normalized;
            var side = new Vector3(-way.y, 0f, way.x);
            var middle = new Vector3(river.line[at].x, river.levels[at], river.line[at].y);
            Vector3 from = middle - side * 9f;
            from.y = Game.terrain.GetHeight(from.x, from.z) + 0.7f;
            player.ServerTeleport(middle - side * 4f + new Vector3(way.x, 0f, way.y) * 8f + Vector3.up * 1.6f, 0f);
            yield return new WaitForSeconds(1.5f);
            Vehicle car = VehicleSystem.instance.Spawn("jipe", from, Quaternion.LookRotation(side), Swatch.ClothOlive);
            if (car == null) yield break;
            car.ServerSetup(car.maxHealth, car.tankLiters);
            yield return new WaitForSeconds(0.8f);
            var body = car.GetComponent<Rigidbody>();
            int shots = 0;
            for (float time = 0f; time < 2.4f; time += Time.deltaTime)
            {
                body.linearVelocity = new Vector3(side.x * 8f, body.linearVelocity.y, side.z * 8f);
                float across = Vector3.Dot(car.transform.position - middle, side);
                if (across > -1.6f + shots * 1.6f && shots < 3)
                {
                    pilot.DroneShot("jipe_" + shots, middle + new Vector3(way.x, 0f, way.y) * 6f + Vector3.up * 2.4f + side * 1.5f, middle + Vector3.up * 0.5f, 62f, 900f);
                    shots++;
                }
                yield return null;
            }
            pilot.Note($"jipe no riacho: {shots} fotos");
            car.NetworkObject.Despawn(true);
        }

        static IEnumerator Paces(AutoPilot pilot, PlayerAgent player, HashSet<string> only)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            foreach (string key in new[] { "moinho.pas", "vila.chafariz", "aqueduto_2.poca" })
            {
                string[] parts = key.Split('.');
                View view = System.Array.Find(views, item => item.place == parts[0] && item.name == parts[1]);
                if (!only.Contains(view.place) || !Stand(pilot, view.place, out AbismoStand stand)) continue;
                Vector3 eye = Place(stand, view.eye);
                Vector3 look = Place(stand, view.look);
                Vector3 way = look - eye;
                player.ServerTeleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                yield return Hold(player, look, 3f, Vector2.zero);
                var spent = new float[2];
                var frames = new int[2];
                for (int round = 0; round < 10; round++)
                {
                    bool off = round % 2 == 1;
                    WaterTouch.muted = off;
                    foreach (AbismoWaters water in Object.FindObjectsByType<AbismoWaters>(FindObjectsInactive.Include, FindObjectsSortMode.None)) water.gameObject.SetActive(!off);
                    yield return Hold(player, look, 0.6f, Vector2.zero);
                    for (float time = 0f; time < 2f; time += Time.unscaledDeltaTime)
                    {
                        spent[off ? 1 : 0] += Time.unscaledDeltaTime;
                        frames[off ? 1 : 0]++;
                        Aim(player, look, 0.2f);
                        yield return null;
                    }
                }
                WaterTouch.muted = false;
                foreach (AbismoWaters water in Object.FindObjectsByType<AbismoWaters>(FindObjectsInactive.Include, FindObjectsSortMode.None)) water.gameObject.SetActive(true);
                float with = spent[0] / frames[0] * 1000f;
                float without = spent[1] / frames[1] * 1000f;
                pilot.Note($"FPS {key}: com água {1000f / with:0} ({with:0.00} ms), sem {1000f / without:0} ({without:0.00} ms), custo {with - without:0.00} ms");
            }
        }

        static IEnumerator Frames(AutoPilot pilot, PlayerAgent player, string name, Vector3 eye, Vector3 look, float fov, int shots)
        {
            Vector3 way = look - eye;
            Vector3 back = eye - new Vector3(way.x, 0f, way.z).normalized * 0.8f;
            player.ServerTeleport(back - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(2.2f);
            Hide();
            for (int i = 0; i < shots; i++)
            {
                pilot.DroneShot(shots > 1 ? $"{name}_{i:00}" : name, eye, look, fov, 990f);
                yield return new WaitForSeconds(0.12f);
            }
        }
    }
}
