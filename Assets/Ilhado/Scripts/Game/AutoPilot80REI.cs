using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot80REI
    {
        delegate void View(out Vector3 eye, out Vector3 look, out float fov);

        static readonly string[] args = System.Environment.GetCommandLineArgs();
        static bool batch;
        static string prefix = string.Empty;

        public static void Register()
        {
            Add("reiFotos", (pilot, player) => Photos(pilot, player));
            Add("reiTiras", (pilot, player) => Strips(pilot, player));
            Add("reiCenas", (pilot, player) => Scenes(pilot, player));
            Add("reiCoroa", (pilot, player) => Relic(pilot, player));
            Add("reiProva", (pilot, player) => Proof(pilot, player));
            Add("reiTudo", (pilot, player) => Everything(pilot, player));
            AutoPilot.RegisterMode("reiRede", (pilot, player, t) => Share(pilot, player, t));
            AutoPilot.ShareMode("reiRede");
        }

        static void Add(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (t < 3f || !pilot.Once(flag)) return;
                pilot.Once("timeout");
                pilot.StartCoroutine(run(pilot, player));
            });
        }

        static void Done(AutoPilot pilot)
        {
            Time.captureDeltaTime = 0f;
            if (!batch) pilot.Leave();
        }

        static void Day()
        {
            Game.world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - 0.42f * Game.world.dayLength.Value;
        }

        static IEnumerator Everything(AutoPilot pilot, PlayerAgent player)
        {
            batch = true;
            foreach (string part in Arg("-reiTudo", "fotos,noite,tiras,lado,cenas,coroa").Split(','))
            {
                prefix = part + "_";
                pilot.Note("parte " + part);
                if (part == "noite") Night();
                else Day();
                yield return new WaitForSeconds(0.4f);
                switch (part)
                {
                    case "fotos":
                    case "noite":
                        yield return Photos(pilot, player);
                        break;
                    case "tiras":
                        yield return Strips(pilot, player);
                        break;
                    case "cenas":
                    case "lado":
                        yield return Scenes(pilot, player);
                        break;
                    case "coroa":
                        yield return Relic(pilot, player);
                        break;
                    case "prova":
                        yield return Proof(pilot, player);
                        break;
                }
                yield return new WaitForSeconds(0.5f);
            }
            batch = false;
            pilot.Note("fim reiTudo");
            pilot.Leave();
        }

        static string Arg(string key, string fallback)
        {
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length && !args[index + 1].StartsWith("-") ? args[index + 1] : fallback;
        }

        static bool Has(string key) => System.Array.IndexOf(args, key) >= 0;

        static void SyncClock()
        {
            float missing = Time.deltaTime - Time.unscaledDeltaTime;
            Unity.Netcode.NetworkManager network = Unity.Netcode.NetworkManager.Singleton;
            if (Time.captureDeltaTime > 0f && network != null && network.NetworkTimeSystem != null) network.NetworkTimeSystem.Advance(missing);
        }

        static void Night()
        {
            Game.world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - Game.world.dayLength.Value - 0.3f * Game.world.nightLength.Value;
        }

        static ReiOco Raise(AutoPilot pilot, Vector3 place, bool frozen)
        {
            var boss = Game.bosses.ServerSpawnDebug("rei_oco", place) as ReiOco;
            if (boss == null)
            {
                pilot.Note("FALHA o Rei Oco não nasceu");
                return null;
            }
            string path = Arg("-reiClips", null);
            if (path != null && File.Exists(path)) boss.OverrideClips(File.ReadAllBytes(path));
            if (frozen) boss.StopAllCoroutines();
            return boss;
        }

        static IEnumerator Steps(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                SyncClock();
                yield return null;
            }
        }

        sealed class Film
        {
            readonly Camera drone;
            readonly RenderTexture target;
            readonly int width;
            readonly int height;

            public Film(int width, int height)
            {
                this.width = width;
                this.height = height;
                Camera source = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : Camera.main;
                var holder = new GameObject("FilmeDoRei");
                drone = holder.AddComponent<Camera>();
                if (source != null) drone.CopyFrom(source);
                drone.nearClipPlane = 0.1f;
                drone.farClipPlane = 900f;
                drone.enabled = false;
                holder.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
                target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            }

            void Shoot(Texture2D sheet, int x, int y, View view)
            {
                view(out Vector3 eye, out Vector3 look, out float fov);
                float floor = BossWorld.TerrainHeight(eye) + 0.5f;
                if (eye.y < floor) eye.y = floor;
                drone.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye));
                drone.fieldOfView = fov;
                drone.targetTexture = target;
                drone.Render();
                RenderTexture active = RenderTexture.active;
                RenderTexture.active = target;
                sheet.ReadPixels(new Rect(0, 0, width, height), x, y);
                RenderTexture.active = active;
            }

            public IEnumerator Roll(AutoPilot pilot, string name, View view, float seconds, int frames, int columns)
            {
                int rows = Mathf.CeilToInt(frames / (float)columns);
                var sheet = new Texture2D(columns * width, rows * height, TextureFormat.RGB24, false);
                float elapsed = 0f;
                int shot = 0;
                while (shot < frames)
                {
                    if (elapsed >= seconds * shot / Mathf.Max(1, frames - 1) - 0.001f)
                    {
                        yield return new WaitForEndOfFrame();
                        Shoot(sheet, shot % columns * width, (rows - 1 - shot / columns) * height, view);
                        shot++;
                        if (shot >= frames) break;
                        continue;
                    }
                    SyncClock();
                    yield return null;
                    elapsed += Time.deltaTime;
                }
                File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".jpg"), sheet.EncodeToJPG(88));
                Object.Destroy(sheet);
            }

            public void Close()
            {
                drone.targetTexture = null;
                target.Release();
                Object.Destroy(target);
                Object.Destroy(drone.gameObject);
            }
        }

        static View Around(BossBase boss, float angle, float distance, float height, float look, float fov)
        {
            return (out Vector3 eye, out Vector3 aim, out float lens) =>
            {
                Vector3 way = Quaternion.Euler(0f, angle, 0f) * boss.transform.forward;
                eye = boss.transform.position + way * distance + Vector3.up * height;
                aim = boss.transform.position + Vector3.up * look;
                lens = fov;
            };
        }

        static View Fixed(Vector3 from, Vector3 at, float fov)
        {
            return (out Vector3 eye, out Vector3 aim, out float lens) =>
            {
                eye = from;
                aim = at;
                lens = fov;
            };
        }

        static Vector3 Stage(PlayerAgent player, float away)
        {
            Vector3 arena = Game.pois.bossArena;
            Vector3 spot = arena + new Vector3(0f, 0f, -away);
            spot.y = BossWorld.TerrainHeight(spot) + 0.4f;
            player.ServerTeleport(spot, 0f);
            player.vitals.godMode = true;
            return arena;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            if (Has("-reiEscuro")) Night();
            Vector3 arena = Stage(player, 24f);
            ReiOco boss = Raise(pilot, arena, false);
            if (boss == null) yield break;
            float limit = Time.time + 9f;
            while (boss.isIntro && Time.time < limit) yield return null;
            boss.StopAllCoroutines();
            boss.animState.Value = BossBase.animIdle;
            boss.SetTarget(null);
            boss.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            yield return new WaitForSeconds(3.4f);
            Shot(pilot, "a_frente", Around(boss, 14f, 21f, 7f, 5.8f, 40f));
            Shot(pilot, "a_lado", Around(boss, 78f, 21f, 7f, 5.8f, 40f));
            Shot(pilot, "a_costas", Around(boss, 200f, 21f, 9f, 5.8f, 40f));
            Shot(pilot, "a_tres", Around(boss, -42f, 20f, 5f, 5.8f, 40f));
            Shot(pilot, "a_olho", Around(boss, 6f, 13f, 1.75f, 6.6f, 62f));
            Shot(pilot, "a_rosto", Around(boss, 18f, 7.2f, 9.2f, 9.4f, 46f));
            Shot(pilot, "a_peito", Around(boss, -24f, 6.6f, 7.4f, 7f, 50f));
            foreach (HollowAct act in new[] { HollowAct.ThrowWindup, HollowAct.Decree, HollowAct.KneelWindup, HollowAct.Roar, HollowAct.Full })
            {
                boss.animState.Value = (byte)act;
                yield return new WaitForSeconds(act == HollowAct.Roar ? 0.85f : 1.2f);
                Shot(pilot, "b_" + act, Around(boss, 24f, 21f, 5.4f, 5.6f, 42f));
                boss.animState.Value = BossBase.animIdle;
                yield return new WaitForSeconds(0.7f);
            }
            pilot.Note("OK fotos do Rei Oco");
            boss.ServerVanish();
            yield return new WaitForSeconds(0.6f);
            Done(pilot);
        }

        static void Shot(AutoPilot pilot, string name, View view)
        {
            view(out Vector3 eye, out Vector3 look, out float fov);
            eye.y = Mathf.Max(eye.y, BossWorld.TerrainHeight(eye) + 0.6f);
            pilot.DroneShot(prefix + name, eye, look, fov, 900f);
        }

        static IEnumerator Strips(AutoPilot pilot, PlayerAgent player)
        {
            if (Has("-reiEscuro")) Night();
            Vector3 arena = Stage(player, 24f);
            Time.captureDeltaTime = 1f / 30f;
            var film = new Film(400, 400);
            string wanted = Arg("-tiras", "Intro,Walk,Throw,Decree,Kneel,Morte");
            foreach (string name in wanted.Split(','))
            {
                ReiOco boss = Raise(pilot, arena, true);
                if (boss == null) break;
                boss.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                float angle = float.Parse(Arg("-reiGiro", "28"));
                View view = Around(boss, angle, 21f, 4.6f, 5.8f, 44f);
                if (name == "Intro")
                {
                    yield return film.Roll(pilot, "t_Intro", Around(boss, angle, 25f, 5.5f, 5f, 48f), 7f, 24, 8);
                    boss.ServerVanish();
                    yield return Steps(0.5f);
                    continue;
                }
                yield return Steps(6.6f);
                if (name == "Morte")
                {
                    boss.ServerKill();
                    yield return film.Roll(pilot, "t_Morte", Around(boss, angle, 25f, 6f, 4.6f, 48f), 9f, 32, 8);
                    yield return Steps(1f);
                    continue;
                }
                if (!System.Enum.TryParse(name, out HollowAct act)) continue;
                if (act == HollowAct.Walk)
                {
                    Vector3 home = boss.transform.position;
                    boss.animState.Value = BossBase.animMove;
                    float t = 0f;
                    bool rolling = true;
                    pilot.StartCoroutine(Stroll(boss, () => rolling));
                    yield return film.Roll(pilot, "t_Walk", Around(boss, 84f, 21f, 4.6f, 5.4f, 44f), 3.2f, 16, 8);
                    rolling = false;
                    boss.transform.position = home + Vector3.up * t;
                }
                else
                {
                    boss.animState.Value = (byte)act;
                    float seconds = Mathf.Max(0.5f, boss.ClipSeconds(act));
                    yield return film.Roll(pilot, "t_" + name, view, seconds, 16, 8);
                }
                boss.ServerVanish();
                yield return Steps(0.5f);
            }
            film.Close();
            Time.captureDeltaTime = 0f;
            pilot.Note("OK tiras do Rei Oco");
            Done(pilot);
        }

        static IEnumerator Stroll(BossBase boss, System.Func<bool> going)
        {
            while (going() && boss != null)
            {
                Vector3 next = boss.transform.position + boss.transform.forward * (boss.moveSpeed * Time.deltaTime);
                next.y = BossWorld.TerrainHeight(next);
                boss.transform.position = next;
                yield return null;
            }
        }

        static IEnumerator Scenes(AutoPilot pilot, PlayerAgent player)
        {
            if (Has("-reiEscuro")) Night();
            Vector3 arena = Stage(player, 19f);
            var film = new Film(640, 400);
            string wanted = Arg("-cenas", "espada,mao,decreto,correntes,desmonte");
            foreach (string name in wanted.Split(','))
            {
                Stage(player, name == "correntes" ? 22f : 17f);
                Time.captureDeltaTime = 1f / 30f;
                ReiOco boss = Raise(pilot, arena, false);
                if (boss == null) break;
                boss.scripted = name == "mao" ? "espada" : name;
                boss.testFumble = name == "mao";
                yield return Steps(boss.introDuration + 0.05f);
                boss.SetTarget(player);
                float wait = 0f;
                while (boss.currentMove == null && wait < 6f)
                {
                    wait += Time.deltaTime;
                    SyncClock();
                    yield return null;
                }
                View side = Around(boss, 62f, 34f, 13f, 3.4f, 50f);
                View eye = (out Vector3 from, out Vector3 look, out float fov) =>
                {
                    Vector3 back = player.transform.position - boss.transform.position;
                    back.y = 0f;
                    from = player.transform.position + back.normalized * 3.2f + Vector3.up * 2.3f + Vector3.Cross(Vector3.up, back.normalized) * 0.9f;
                    look = Vector3.Lerp(player.transform.position, boss.transform.position, 0.55f) + Vector3.up * 4.4f;
                    fov = 66f;
                };
                float length = name == "desmonte" ? 34f : name == "decreto" ? 9.5f : name == "correntes" ? 7f : name == "mao" ? 8.5f : 7f;
                int shots = name == "desmonte" ? 60 : 30;
                bool aside = Has("-reiLado") || prefix == "lado_";
                yield return film.Roll(pilot, "c_" + name + (aside ? "_lado" : "_olho"), aside ? side : eye, length, shots, 6);
                pilot.Note($"cena {name}: estado={boss.animState.Value} golpe={boss.currentMove} vida={boss.health01:0.00}");
                boss.ServerVanish();
                yield return Steps(1f);
            }
            film.Close();
            Time.captureDeltaTime = 0f;
            pilot.Note("OK cenas do Rei Oco");
            Done(pilot);
        }
    }
}
