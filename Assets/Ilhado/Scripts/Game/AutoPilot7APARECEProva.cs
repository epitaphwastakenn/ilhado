using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    public static partial class AutoPilot7APARECE
    {
        sealed class Outcome
        {
            public VultoKind kind;
            public string label;
            public string ending = string.Empty;
            public int placed = -1;
            public int removed = -1;
            public int strongest;
            public int seenFrames;
            public int firstFrame = -1;
            public int lastFrame = -1;
            public int most;
            public int vivid;
            public float gleam;
            public float regard;
            public float share;
            public int pixels;
            public int beganFrame;
            public int gaps;
            public float distance;
            public float nearest = 999f;
            public float speed;
            public float length;
            public bool happened;
            public readonly List<float> times = new List<float>();
            public readonly List<string> endings = new List<string>();
            public int dirty;
            public bool caught;
        }

        [DefaultExecutionOrder(2000)]
        sealed class Judge : MonoBehaviour
        {
            const int wide = 960;

            RenderTexture sheet;
            Texture2D with;
            Texture2D without;
            int width;
            int height;
            bool placedNow;
            Vector3 lastPort;
            int filmed;
            internal Outcome outcome;
            public bool filming;
            public int filmEvery = 3;
            public string title;
            public int tailShots;
            public float quality = 1f;

            void OnEnable() => VultoDirector.traced = Hear;

            void OnDisable() => VultoDirector.traced = null;

            void Hear(string text, VultoActor actor)
            {
                if (outcome == null) return;
                if (text == "posto")
                {
                    placedNow = true;
                    if (outcome.beganFrame > 0) return;
                    outcome.beganFrame = Time.frameCount;
                    outcome.distance = Vector3.Distance(actor.transform.position, player.cameraRig.worldCamera.transform.position);
                    outcome.speed = VultoDirector.current.act.speed;
                    outcome.length = VultoDirector.current.act.hiddenFrom - VultoDirector.current.act.seenFrom;
                    filmed = 0;
                }
                else if (text == "achado") outcome.caught = true;
                else if (text == "quebra")
                {
                    outcome.ending = text;
                    outcome.removed = 0;
                    outcome.endings.Add(text);
                    outcome.firstFrame = -1;
                }
                else if (text.StartsWith("saiu"))
                {
                    outcome.ending = text.Substring(5);
                    outcome.removed = Differ(actor, out int strongest);
                    outcome.endings.Add(outcome.ending);
                    if (outcome.removed > 0 && outcome.ending != "recuo" && outcome.ending != "clarao" && outcome.ending != "explosao") outcome.dirty++;
                    if (outcome.firstFrame >= 0) outcome.times.Add((outcome.lastFrame - outcome.firstFrame + 1) / 60f);
                    outcome.firstFrame = -1;
                    outcome.strongest = strongest;
                    if (filming) Keep("z_saiu_" + outcome.ending);
                    tailShots = filming ? 2 : 0;
                }
            }

            void LateUpdate()
            {
                VultoActor actor = VultoDirector.current != null ? VultoDirector.current.figure : null;
                if (tailShots > 0 && actor == null)
                {
                    tailShots--;
                    Render(with);
                    Keep("zz_depois_" + tailShots);
                }
                if (outcome == null || actor == null || !VultoDirector.current.isBusy) return;
                bool measured = placedNow || Time.frameCount % 1 == 0;
                if (!measured) return;
                int count = Differ(actor, out int vivid);
                if (placedNow)
                {
                    outcome.placed = Mathf.Max(outcome.placed, count);
                    placedNow = false;
                    if (filming) Keep("a_posto");
                }
                if (count > 6)
                {
                    if (outcome.firstFrame < 0)
                    {
                        outcome.firstFrame = Time.frameCount;
                        filmed = 0;
                    }
                    else if (Time.frameCount - outcome.lastFrame > 1) outcome.gaps++;
                    outcome.lastFrame = Time.frameCount;
                    outcome.seenFrames++;
                    outcome.nearest = Mathf.Min(outcome.nearest, Vector3.Distance(actor.transform.position, Eye().transform.position));
                    outcome.most = Mathf.Max(outcome.most, count);
                    outcome.vivid = Mathf.Max(outcome.vivid, vivid);
                    outcome.gleam = Mathf.Max(outcome.gleam, VultoDirector.current.gleaming);
                    outcome.regard = Mathf.Max(outcome.regard, VultoDirector.current.regarded);
                    outcome.share = Mathf.Max(outcome.share, VultoDirector.current.lastShare);
                    outcome.pixels = Mathf.Max(outcome.pixels, VultoDirector.current.lastPixels);
                }
                if (filming && outcome.firstFrame >= 0 && (Time.frameCount - outcome.firstFrame) % filmEvery == 0 && filmed < 48)
                {
                    filmed++;
                    Keep($"m_{Time.frameCount - outcome.firstFrame:0000}");
                }
            }

            void Prepare(Camera view)
            {
                width = Has("-vultoLargura") ? (int)Number("-vultoLargura", wide) : Mathf.Min(wide, view.pixelWidth);
                height = Mathf.RoundToInt(width / view.aspect);
                if (sheet != null && sheet.width == width && sheet.height == height) return;
                sheet = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
                sheet.Create();
                with = new Texture2D(width, height, TextureFormat.RGBA32, false);
                without = new Texture2D(width, height, TextureFormat.RGBA32, false);
            }

            void Render(Texture2D into)
            {
                Camera view = Eye();
                Prepare(view);
                RenderTexture before = view.targetTexture;
                view.targetTexture = sheet;
                view.Render();
                view.targetTexture = before;
                RenderTexture active = RenderTexture.active;
                RenderTexture.active = sheet;
                into.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                RenderTexture.active = active;
            }

            internal int Differ(VultoActor actor, out int strongest)
            {
                Prepare(Eye());
                Render(with);
                var states = new bool[actor.skins.Length + 2];
                for (int i = 0; i < actor.skins.Length; i++)
                {
                    states[i] = actor.skins[i].enabled;
                    actor.skins[i].enabled = false;
                }
                states[actor.skins.Length] = actor.shadeSkin.enabled;
                states[actor.skins.Length + 1] = actor.rainSkin.enabled;
                actor.shadeSkin.enabled = false;
                actor.rainSkin.enabled = false;
                Render(without);
                for (int i = 0; i < actor.skins.Length; i++) actor.skins[i].enabled = states[i];
                actor.shadeSkin.enabled = states[actor.skins.Length];
                actor.rainSkin.enabled = states[actor.skins.Length + 1];
                Unity.Collections.NativeArray<Color32> a = with.GetRawTextureData<Color32>();
                Unity.Collections.NativeArray<Color32> b = without.GetRawTextureData<Color32>();
                int count = 0;
                strongest = 0;
                long across = 0;
                long upward = 0;
                for (int i = 0; i < a.Length; i++)
                {
                    Color32 p = a[i];
                    Color32 q = b[i];
                    int gap = Mathf.Max(Mathf.Abs(p.r - q.r), Mathf.Max(Mathf.Abs(p.g - q.g), Mathf.Abs(p.b - q.b)));
                    if (gap <= 3) continue;
                    count++;
                    across += i % width;
                    upward += i / width;
                    if (gap > strongest) strongest = gap;
                }
                if (count > 0) middle = new Vector2(across / (float)count / width, upward / (float)count / height);
                return count;
            }

            Vector2 middle;

            internal void Keep(string name)
            {
                with.Apply(false);
                VultoActor actor = VultoDirector.current != null ? VultoDirector.current.figure : null;
                if (actor == null && VultoDirector.current != null && VultoDirector.current.TryGetComponent(out VultoMenu menu)) actor = menu.figure;
                Vector3 port = actor != null ? Eye().WorldToViewportPoint((actor.rig.head.position + actor.rig.footL.position) * 0.5f) : lastPort;
                if (actor != null && actor.transform.localScale.x > 1.5f) port = new Vector3(middle.x, middle.y, port.z);
                lastPort = port;
                float tall = height / (2f * Mathf.Tan(Eye().fieldOfView * 0.5f * Mathf.Deg2Rad) * Mathf.Max(1f, port.z)) * 2.1f * (actor != null ? actor.transform.localScale.x : 1f);
                File.AppendAllText(Path.Combine(pilot != null ? pilot.shotFolder : Text("-shots", "."), "filme.txt"), $"{title}_{name} {Mathf.RoundToInt(port.x * width)} {Mathf.RoundToInt((1f - port.y) * height)} {Mathf.RoundToInt(tall)}\n");
                File.WriteAllBytes(Path.Combine(pilot != null ? pilot.shotFolder : Text("-shots", "."), title + "_" + name + ".jpg"), with.EncodeToJPG(92));
            }
        }

        static Judge judge;

        static IEnumerator Watch(VultoKind kind, Seat seat, float limit, Outcome outcome, bool follow, System.Action<VultoActor, float> meddle = null)
        {
            outcome.kind = kind;
            outcome.label = seat.label;
            VultoState state = VultoState.None;
            yield return Sit(seat);
            judge.outcome = outcome;
            VultoDirector.Force(kind, value => state = value);
            float began = Time.time;
            float nextTurn = 0f;
            float speed = 120f;
            float react = -1f;
            bool scoped = kind == VultoKind.Scope && !VultoDirector.plain;
            VultoDirector director = VultoDirector.current;
            while (state == VultoState.Waiting && Time.time < began + limit || director.isBusy)
            {
                VultoActor actor = director.figure;
                bool acting = director.isBusy && actor != null;
                bool armed = director.phase == "Armed";
                if (armed && kind == VultoKind.Cave && !director.isDark)
                {
                    goalYaw = Yaw(player.transform.position - director.act.start);
                    goalPitch = 0f;
                    speed = 150f;
                }
                else if ((acting || armed) && follow)
                {
                    if (react < 0f) react = Time.time + Between(0.15f, 0.9f);
                    if (Time.time > react)
                    {
                        Vector3 target = acting ? actor.transform.position : director.act.start;
                        LookAt(target + Vector3.up * 1.1f);
                        speed = scoped ? 14f : Mathf.Max(speed, 110f);
                    }
                }
                else
                {
                    react = -1f;
                    if (Time.time > nextTurn)
                    {
                        nextTurn = Time.time + Between(0.8f, 2f);
                        goalYaw = scoped ? seat.yaw + Between(-35f, 35f) : yaw + Between(-130f, 130f);
                        goalPitch = scoped ? Between(0f, 12f) : Between(-4f, 6f);
                        speed = scoped ? Between(6f, 22f) : Between(60f, 190f);
                    }
                }
                if (acting && outcome.firstFrame >= 0) meddle?.Invoke(actor, (Time.frameCount - outcome.firstFrame) / 60f);
                Aim(speedOver > 0f && acting ? speedOver : speed);
                yield return null;
                if (Time.time > began + limit + 60f) break;
            }
            outcome.happened = state == VultoState.Happened;
            VultoDirector.Cancel();
            yield return null;
            yield return null;
            yield return null;
            judge.outcome = null;
        }

        static readonly List<Outcome> outcomes = new List<Outcome>();

        static IEnumerator Prove()
        {
            judge = new GameObject("[Juiz]").AddComponent<Judge>();
            judge.filming = Has("-vultoGrava");
            float limit = Number("-vultoLimite", 14f);
            int most = (int)Number("-vultoLugares", 12);
            int skip = (int)Number("-vultoPulo", 0);
            VultoDirector.plain = Has("-vultoNu");
            VultoDirector.current.places.telling = Has("-vultoConta");
            foreach (VultoKind kind in Chosen())
            {
                outcomes.Clear();
                if (Has("-vultoNoite")) Clock(true, 0.4f);
                if (kind == VultoKind.Scope && !VultoDirector.plain) yield return Scope(6f);
                if (kind == VultoKind.Lightning)
                {
                    Clock(true, 0.4f);
                    AutoPilot6CLIMA.Force(WeatherKind.Storm, 60f);
                    yield return new WaitForSeconds(2f);
                }
                List<Seat> list = SeatsFor(kind);
                for (int i = 0; i < most && list.Count > 0; i++)
                {
                    var outcome = new Outcome();
                    judge.title = $"{kind}_{i:00}";
                    judge.filmEvery = (int)Number("-vultoPasso", kind == VultoKind.Glimpse || kind == VultoKind.Window ? 2 : kind == VultoKind.Lightning ? 1 : 15);
                    yield return Watch(kind, list[(i + skip) % list.Count], limit, outcome, true);
                    outcomes.Add(outcome);
                    if (outcome.placed >= 0) Say($"  {kind} {i:00} {outcome.label}: a {outcome.distance:0} m, posto {outcome.placed} px, visto {outcome.seenFrames} quadros ({outcome.gaps} falhas), maximo {outcome.most} px de forca {outcome.vivid} com luz {outcome.gleam:0.000}, somado {outcome.regard:0.00} s com {outcome.share:0.00} e {outcome.pixels} px, saiu por {outcome.ending} com {outcome.removed} px (forca {outcome.strongest}), vel {outcome.speed:0.0}, trecho {outcome.length:0.0} m, aconteceu {outcome.happened}, tempos {string.Join(" ", outcome.times.ConvertAll(time => time.ToString("0.00")))}");
                    else Say($"  {kind} {i:00} {outcome.label}: nada ({VultoDirector.current.places.refusal}; contas {string.Join(" ", VultoDirector.current.places.tally)})");
                    System.Array.Clear(VultoDirector.current.places.tally, 0, 8);
                    if (outcome.placed < 0 && Has("-vultoConta"))
                    {
                        Say(VultoDirector.current.places.story);
                        float best = float.MaxValue;
                        Vector3 target = player.transform.position;
                        foreach (CaveLayout cave in Game.terrain.caves)
                        {
                            foreach (CaveMouth mouth in cave.mouths)
                            {
                                float away = Vector3.Distance(mouth.position, player.transform.position);
                                if (away >= best) continue;
                                best = away;
                                target = mouth.position + Vector3.up * 1.2f;
                            }
                        }
                        for (int k = 0; k < 90; k++)
                        {
                            LookAt(target);
                            Aim(400f);
                            yield return null;
                        }
                        pilot.Shot("boca_" + i);
                    }
                }
                Judged(kind);
                wantAim = false;
                AutoPilot6CLIMA.Force(WeatherKind.Clear, 0f);
                Clock(false, 0.4f);
            }
        }

        static void Put(string id, Vector3 position, float turn) => Game.building.ServerSpawnFor(Game.data.buildCatalog.Find(id), position, Quaternion.Euler(0f, turn, 0f), player);

        static List<Seat> HomeSeats()
        {
            var list = new List<Seat>();
            Vector3 site = Vector3.zero;
            float flattest = float.MaxValue;
            for (int i = 0; i < 1500; i++)
            {
                Vector2 spot = Circle() * Game.terrain.islandRadius * 0.7f;
                if (!Stand(new Vector3(spot.x, 0f, spot.y), out Vector3 feet) || Game.pois.IsInsidePoi(feet, 30f)) continue;
                float rough = Game.terrain.ForestAt(feet.x, feet.z) * 4f;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 side = feet + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 9f;
                    rough += Mathf.Abs(Game.terrain.SurfaceHeight(side.x, side.z) - feet.y);
                }
                if (rough >= flattest) continue;
                flattest = rough;
                site = feet + Vector3.up * 0.45f;
            }
            const float cell = BuildingSystem.cellSize;
            const float half = BuildingSystem.halfCell;
            for (int x = 0; x < 3; x++)
            {
                for (int z = 0; z < 3; z++)
                {
                    Put("fundacao_madeira", site + new Vector3(x * cell, 0f, z * cell), 0f);
                    Put("piso_madeira", site + new Vector3(x * cell, BuildingSystem.storeyHeight, z * cell), 0f);
                }
                string kind = x == 1 ? "janela_madeira" : "parede_madeira";
                Put(kind, site + new Vector3(x * cell, 0f, -half), 180f);
                Put(kind, site + new Vector3(x * cell, 0f, cell * 2f + half), 0f);
                Put(kind, site + new Vector3(-half, 0f, x * cell), 270f);
                Put(x == 0 ? "batente_madeira" : "parede_madeira", site + new Vector3(cell * 2f + half, 0f, x * cell), 90f);
            }
            Put("porta_madeira", site + new Vector3(cell * 2f + half, 0f, 0f), 90f);
            Physics.SyncTransforms();
            Vector3 middle = site + new Vector3(cell, 0f, cell);
            for (int guard = 0; guard < 500 && list.Count < 16; guard++)
            {
                Vector3 place = middle + Quaternion.Euler(0f, 90f * (1 + random.Next(3)) + Between(-32f, 32f), 0f) * Vector3.forward * Between(11f, 22f);
                if (Stand(place, out Vector3 feet)) list.Add(new Seat { label = "base", feet = feet, yaw = Yaw(middle - feet) + Between(-50f, 50f) });
            }
            return list;
        }

        static List<Seat> SeatsFor(VultoKind kind)
        {
            if (kind == VultoKind.Window && Has("-vultoBase")) return HomeSeats();
            var list = new List<Seat>();
            foreach (Seat seat in seats)
            {
                bool good = kind == VultoKind.Window ? seat.label.StartsWith("lugar") : kind == VultoKind.Cave ? seat.label == "caverna" : kind == VultoKind.Scope ? seat.label == "alto" || seat.label == "mato" : true;
                if (kind == VultoKind.Balcony) good = false;
                if (good) list.Add(seat);
            }
            if (kind == VultoKind.Cave)
            {
                for (int guard = 0; guard < 900 && list.Count < 24 && Game.terrain.caves.Count > 0; guard++)
                {
                    CaveLayout cave = Game.terrain.caves[guard % Game.terrain.caves.Count];
                    CaveMouth mouth = cave.mouths[random.Next(cave.mouths.Count)];
                    Vector3 way = Quaternion.Euler(0f, Between(-30f, 30f), 0f) * new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                    if (!Stand(mouth.position + way * Between(23.5f, 38f), out Vector3 feet) || Physics.Linecast(feet + Vector3.up * 1.6f, mouth.position + Vector3.up * 1.4f, VultoViewer.sightMask, QueryTriggerInteraction.Ignore)) continue;
                    list.Add(new Seat { label = "caverna", feet = feet, yaw = Yaw(mouth.position - feet) + Between(-70f, 70f) });
                }
                list.RemoveRange(0, Mathf.Min(5, Mathf.Max(0, list.Count - 5)));
            }
            if (kind == VultoKind.Scope) list.Sort((a, b) => b.feet.y.CompareTo(a.feet.y));
            if (kind != VultoKind.Balcony) return list;
            IReadOnlyList<PoiDoorway> doorways = Game.pois.doorways;
            for (int guard = 0; guard < 600 && list.Count < 24 && doorways.Count > 0; guard++)
            {
                PoiDoorway doorway = doorways[random.Next(doorways.Count)];
                Vector3 outward = doorway.rotation * Vector3.forward;
                Vector3 front = doorway.position + outward * 3f;
                if (doorway.interior || doorway.position.y - Game.terrain.SurfaceHeight(front.x, front.z) < 2.2f) continue;
                Vector3 place = doorway.position + Quaternion.Euler(0f, Between(-40f, 40f), 0f) * outward * Between(26f, 60f);
                if (Stand(place, out Vector3 feet)) list.Add(new Seat { label = "predio", feet = feet, yaw = Yaw(doorway.position - feet) + Between(-120f, 120f) });
            }
            return list;
        }

        static void Judged(VultoKind kind)
        {
            int placed = 0;
            int happened = 0;
            int dirtyIn = 0;
            int dirtyOut = 0;
            int early = 0;
            int late = 0;
            int timed = 0;
            float total = 0f;
            var endings = new Dictionary<string, int>();
            foreach (Outcome one in outcomes)
            {
                if (one.placed < 0) continue;
                placed++;
                if (one.happened) happened++;
                bool flash = kind == VultoKind.Lightning;
                if (one.placed > 0 && !flash) dirtyIn++;
                dirtyOut += one.dirty;
                endings.TryGetValue(one.ending, out int count);
                endings[one.ending] = count + 1;
                for (int i = 0; i < one.times.Count; i++)
                {
                    float seconds = one.times[i];
                    timed++;
                    total += seconds;
                    if (seconds < 0.29f) early++;
                    if (seconds > 0.66f) late++;
                }
            }
            var text = new System.Text.StringBuilder();
            foreach (KeyValuePair<string, int> pair in endings) text.Append(' ').Append(pair.Key).Append('=').Append(pair.Value);
            Say($"RESUMO {kind}: posto {placed}/{outcomes.Count}, aconteceu {happened}, tempo medio {(timed > 0 ? total / timed : 0f):0.00} s, finais{text}");
            Check(placed > 0, $"{kind}: aparece em pelo menos um lugar");
            Check(dirtyIn == 0, $"{kind}: colocado sem nenhum pixel visivel ({dirtyIn} de {placed} com pixel)");
            Check(dirtyOut == 0, $"{kind}: retirado sem nenhum pixel visivel ({dirtyOut} de {placed} com pixel)");
            if (kind == VultoKind.Glimpse || kind == VultoKind.Window) Check(early + late == 0, $"{kind}: na tela entre 0,35 e 0,65 s (curtos {early}, longos {late}, de {timed})");
        }

        static IEnumerator Film()
        {
            yield return Prove();
        }

        static float speedOver;

        sealed class Trial
        {
            public string name;
            public string gun = "awp";
            public string part;
            public System.Action<VultoActor, float> meddle;
        }

        static IEnumerator React()
        {
            judge = new GameObject("[Juiz]").AddComponent<Judge>();
            judge.filming = Has("-vultoGrava");
            judge.filmEvery = 6;
            float limit = Number("-vultoLimite", 14f);
            int most = (int)Number("-vultoLugares", 3);
            bool fired = false;
            var trials = new List<Trial>
            {
                new Trial { name = "tiro", meddle = (actor, age) => fired = Shoot(fired, age, 1f) },
                new Trial { name = "auto", gun = "fuzil_ak", meddle = (actor, age) => fired = Shoot(fired, age, 1f) },
                new Trial { name = "corre", meddle = (actor, age) => wantMove = age > 0.4f ? Vector2.up : Vector2.zero },
                new Trial { name = "vira", meddle = Flick },
                new Trial { name = "solta", meddle = (actor, age) => wantAim = age < 1.2f },
                new Trial { name = "mudo", gun = "fuzil_m4", part = "supressor", meddle = (actor, age) => fired = Shoot(fired, age, 1f) },
                new Trial { name = "carro", meddle = (actor, age) => fired = Drive(fired, age) },
                new Trial { name = "sai", meddle = (actor, age) => fired = Quit(fired, age, kindNow) },
                new Trial { name = "explode", meddle = (actor, age) => fired = Burst(fired, actor, age) }
            };
            VultoDirector.current.chatty = true;
            string chosen = Text("-vultoCasos", null);
            VultoDirector.plain = Has("-vultoNu");
            foreach (VultoKind kind in Chosen())
            {
                List<Seat> list = SeatsFor(kind);
                foreach (Trial trial in trials)
                {
                    if (chosen == null ? trial.name == "sai" : System.Array.IndexOf(chosen.Split(','), trial.name) < 0) continue;
                    if (kind == VultoKind.Scope && !VultoDirector.plain && trial.gun != "awp" || (kind != VultoKind.Scope || VultoDirector.plain) && trial.name == "solta") continue;
                    outcomes.Clear();
                    wantAim = false;
                    yield return Equip(trial.gun);
                    if (trial.part != null) player.inventory.model.TrySetExtra(player.inventory.heldLocation, Attachments.Install(Game.items.Find(trial.gun), 0, Attachments.Find(trial.part)));
                    yield return new WaitForSeconds(trial.part != null ? 1.5f : 0f);
                    kindNow = kind;
                    int got = 0;
                    for (int i = 0; i < list.Count && got < most; i++)
                    {
                        if (kind == VultoKind.Scope && !VultoDirector.plain) yield return Scope(6f);
                        fired = false;
                        var outcome = new Outcome();
                        judge.title = $"{kind}_{trial.name}_{i:00}";
                        yield return Watch(kind, list[i], limit, outcome, true, trial.meddle);
                        speedOver = 0f;
                        wantMove = Vector2.zero;
                        wantFire = false;
                        if (player != null && player.seat != null && player.seat.isSeated) Object.Destroy(player.seat.vehicle.gameObject);
                        if (outcome.placed < 0) continue;
                        got++;
                        outcomes.Add(outcome);
                        if (outcome.nearest < 9f) Say("  diario:" + VultoDirector.current.diary);
                        VultoDirector.current.diary = string.Empty;
                        Say($"  {kind} {trial.name} {i:00}: a {outcome.distance:0} m, posto {outcome.placed}, visto {outcome.seenFrames} quadros, maximo {outcome.most}, mais perto {outcome.nearest:0.0} m, saiu por {outcome.ending} com {outcome.removed} px (forca {outcome.strongest}), aconteceu {outcome.happened}");
                        yield return new WaitForSeconds(0.6f);
                    }
                    Judged(kind);
                }
            }
            wantAim = false;
        }

        static VultoKind kindNow;

        static bool Drive(bool done, float age)
        {
            if (done || VultoDirector.current.shownSeconds < 0.3f) return done;
            Vehicle car = Object.FindAnyObjectByType<VehicleSystem>().ServerSpawnAdmin("carro", player.transform);
            if (car != null) player.seat.RequestEnterRpc(car.NetworkObjectId);
            return true;
        }

        sealed class Witness : MonoBehaviour
        {
            internal int before;
            internal VultoKind kind;
            float age;

            void Update()
            {
                age += Time.unscaledDeltaTime;
                if (age < 4f) return;
                int figures = FindObjectsByType<VultoActor>().Length + FindObjectsByType<VultoDark>().Length;
                Check(figures == 0 && VultoDirector.current.phase == "Idle" && VultoMemory.sightings == before + 1 && VultoMemory.lastKind == kind, $"{kind} sai do mundo no meio: sobraram {figures}, fase {VultoDirector.current.phase}, lembrou {VultoMemory.sightings - before} {VultoMemory.lastKind}, estado {Game.session.state}");
                Application.Quit();
                enabled = false;
            }
        }

        static bool Quit(bool done, float age, VultoKind kind)
        {
            if (done || !VultoDirector.current.isNoticed) return done;
            var witness = new GameObject("[Testemunha]").AddComponent<Witness>();
            Object.DontDestroyOnLoad(witness.gameObject);
            witness.before = VultoMemory.sightings;
            witness.kind = kind;
            Game.session.Leave();
            return true;
        }

        static bool Shoot(bool fired, float age, float at)
        {
            wantFire = age > at && age < at + 0.25f;
            if (!fired && age > at) GameInput.simulatedFireFrame = Time.frameCount;
            return fired || age > at;
        }

        static void Flick(VultoActor actor, float age)
        {
            speedOver = 900f;
            if (Mathf.Repeat(age, 0.7f) < 0.3f) goalYaw = yaw + 150f;
        }

        static bool Burst(bool fired, VultoActor actor, float age)
        {
            if (fired || age < 0.8f) return fired;
            Say("  explosao no lugar dele aos " + age.ToString("0.00") + " s");
            Explosions.Show(actor.transform.position + Vector3.up * 0.3f, 4f, true, false);
            return true;
        }
    }
}
