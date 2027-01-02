using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string faunaFolder = "FAUNA";
        const string faunaMeshes = meshFolder + "/Fauna";

        sealed class Tweaks
        {
            readonly List<string[]> entries = new List<string[]>();

            public void Add(string text)
            {
                foreach (string piece in text.Split(';'))
                {
                    string[] words = piece.Split(new[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries);
                    if (words.Length > 1) entries.Add(words);
                }
            }

            public List<string[]> All(string key) => entries.FindAll(entry => entry[0] == key);

            public bool Has(string key) => entries.Exists(entry => entry[0] == key);

            public string[] Get(string key) => entries.Find(entry => entry[0] == key);

            public float[] Numbers(string key, float[] fallback)
            {
                string[] entry = Get(key);
                return entry != null ? ReadNumbers(entry, 1) : fallback;
            }
        }

        static float[] ReadNumbers(string[] words, int from)
        {
            var values = new float[words.Length - from];
            for (int i = 0; i < values.Length; i++) values[i] = float.Parse(words[i + from], CultureInfo.InvariantCulture);
            return values;
        }

        static bool TrySound(string[] entry, int at, out SfxId sound)
        {
            sound = SfxId.Kill;
            if (entry == null || entry.Length <= at) return false;
            if (System.Enum.TryParse(entry[at], out sound)) return true;
            Debug.LogWarning("[Bichos] Som desconhecido: " + entry[at]);
            return false;
        }

        public static void RunFauna()
        {
            joints.Clear();
            limbs.Clear();
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            eyeMaterial = BuildKit.Load<Material>(AssetPaths.eyeMaterial);
            eyeShine = null;
            flash = BuildKit.Load<Material>(AssetPaths.flashMaterial);
            particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            foreach (string folder in new[] { meshFolder, vfxFolder, enemyFolder }) BuildKit.EnsureFolder(folder);
            ScanItems();
            BuildSharedVfx();
            BuildFauna();
            AssetDatabase.SaveAssets();
        }

        static void BuildFauna()
        {
            BuildKit.EnsureFolder(faunaMeshes);
            BuildKit.EnsureFolder(faunaMeshes + "/Filhote");
            BuildKit.EnsureFolder(motionFolder);
            Dictionary<string, Tweaks> tweaks = LoadTweaks();
            GameObject hit = HitVfx("BichoAcerto", Swatch.Leather, Swatch.BarkDark);
            GameObject puff = SaveVfx(Burst("BichoMorte", 0.5f, 7, 1.6f, 0.12f, Swatch.StoneDust, Swatch.Gravel, 0.5f, 70f, 0.25f), 0.7f);
            int ready = 0;
            int standIns = 0;
            foreach (AnimalKind kind in AnimalBook.all)
            {
                Build(kind.id, kind, false);
                if (!string.IsNullOrEmpty(kind.young) && AnimalRoster.KindOf(kind.young, out _) == kind) Build(kind.young, kind, true);
            }
            foreach (KeyValuePair<string, string> look in AnimalRoster.variants) if (HasModel(look.Key)) Build(look.Key, AnimalRoster.KindOf(look.Key, out bool cub), cub);
            Debug.Log($"[Bichos] {ready} com modelo, {standIns} substitutos");

            void Build(string id, AnimalKind kind, bool young)
            {
                try
                {
                    if (BuildAnimal(id, kind, young, tweaks.TryGetValue(id, out Tweaks own) ? own : new Tweaks(), hit, puff)) ready++;
                    else standIns++;
                }
                catch (System.Exception error)
                {
                    Debug.LogException(new System.Exception("[Bichos] " + id, error));
                }
            }
        }

        static Dictionary<string, Tweaks> LoadTweaks()
        {
            var all = new Dictionary<string, Tweaks>();
            string path = BlenderModel.folder + "/" + faunaFolder + "/ajustes.txt";
            if (!File.Exists(path)) return all;
            foreach (string line in File.ReadAllLines(path))
            {
                int bar = line.IndexOf('|');
                if (bar <= 0 || line.TrimStart().StartsWith("#")) continue;
                string id = line.Substring(0, bar).Trim();
                if (!all.TryGetValue(id, out Tweaks own)) all[id] = own = new Tweaks();
                own.Add(line.Substring(bar + 1));
            }
            return all;
        }

        static bool HasModel(string id) => File.Exists(BlenderModel.folder + "/" + faunaFolder + "/" + id + ".bytes") && File.Exists(BlenderModel.folder + "/" + faunaFolder + "/" + id + "_mov.bytes");

        static bool BuildAnimal(string id, AnimalKind kind, bool young, Tweaks tweaks, GameObject hit, GameObject puff)
        {
            float size = young ? 0.55f : 1f;
            float tall = kind.height * size;
            float length = kind.length * size;
            Enemy enemy = NewEnemy("Fauna_" + id, Mathf.Clamp(Mathf.Min(length * 0.22f, tall * 0.48f), 0.08f, 0.42f), Mathf.Max(0.18f, tall * 0.92f));
            bool borrowed = young && !HasModel(id) && HasModel(kind.id);
            bool modelled = borrowed || HasModel(id);
            string file = borrowed ? kind.id : id;
            Beast beast = modelled ? AddBeast(enemy, file, true, faunaFolder, borrowed ? faunaMeshes + "/Filhote" : faunaMeshes) : null;
            if (beast == null) AddDummy(enemy, id, tall, length);
            if (beast != null) foreach (string part in new[] { "Sela", "Cabresto" }) if (beast.skins.TryGetValue(part, out Renderer gear)) gear.gameObject.SetActive(false);
            if (borrowed) beast.visual.localScale = Vector3.one * size;
            Body(enemy, id, AnimalRoster.NameOf(id), kind.health * (young ? 0.45f : 1f), kind.run * (young ? 0.85f : 1f), young ? 0f : kind.damage);
            Melee(enemy, length * 0.5f + 0.75f, 0.42f, 1.1f, 0f, Mathf.Clamp(length * 1.6f, 0.5f, 5f));
            enemy.coinMin = enemy.coinMax = 0;
            enemy.lootTableId = null;
            enemy.drops = AnimalDrops(kind, young);
            enemy.aggroRange = 0f;
            enemy.leashRange = 0f;
            enemy.moveStyle = MoveStyle.Walk;
            enemy.acceleration = Mathf.Max(9f, kind.run * 2.4f);
            enemy.turnSharpness = Mathf.Lerp(10f, 4.5f, Mathf.InverseLerp(0.4f, 2.6f, length));
            enemy.knockbackScale = Mathf.Clamp(1.2f - tall * 0.7f, 0.1f, 1f);
            enemy.jumpSpeed = length < 2.1f && kind.run > 4f && !kind.flies ? 4.5f : 0f;
            enemy.corpseTime = 7f;
            if (kind.id == "cascavel") Poison(enemy, 3f, 6f);
            if (kind.id == "arraia") Poison(enemy, 2f, 5f);
            if (kind.id == "agua_viva") Poison(enemy, 1.5f, 4f);
            EnemyAnimator look = Look(enemy, 0f, Mathf.Max(0.3f, length * 0.7f), 0f, Mathf.Clamp(tall, 0.25f, 1.6f));
            Sounds(look, AnimalVoice.SoundOf(id, AnimalMood.Calm, young) ?? SfxId.EnemyGrowl, 1f, 30f, SfxId.EnemyAttack, SfxId.Kill);
            look.idleVoice = false;
            look.ownDeath = beast != null;
            Effects(enemy, hit, puff);
            Shape(enemy, beast, kind, tall, length, tweaks);
            if (beast != null) Tune(beast, kind, tall, length, tweaks, borrowed ? size : 1f);
            var animal = (AnimalBehaviour)enemy.gameObject.AddComponent(AnimalRoster.TypeOf(kind));
            animal.standIn = beast == null;
            if (beast != null) typeof(AnimalBehaviour).GetField("coats")?.SetValue(animal, Coats(beast, file));
            SaveEnemy(enemy, "Fauna_" + id);
            return beast != null;
        }

        static Material[] Coats(Beast beast, string file)
        {
            Material plain = beast.skins["Corpo"].sharedMaterial;
            var coats = new List<Material> { plain };
            for (int i = 2; i < 6; i++)
            {
                string path = BlenderModel.folder + "/" + faunaFolder + "/" + file + "_v" + i + ".png";
                if (!File.Exists(path)) continue;
                var coat = new Material(plain) { name = file + "_Pele" + i };
                coat.SetTexture("_BaseMap", SkinPicture(path, false));
                coats.Add(BuildKit.SaveAsset(coat, paintedSkins + "/" + coat.name + ".mat"));
            }
            return coats.Count > 1 ? coats.ToArray() : new Material[0];
        }

        static void Poison(Enemy enemy, float dps, float seconds)
        {
            enemy.poisonDps = dps;
            enemy.poisonSeconds = seconds;
        }

        static EnemyDrop[] AnimalDrops(AnimalKind kind, bool young)
        {
            var drops = new List<EnemyDrop>();
            int meat = young ? Mathf.Min(1, kind.meat) : kind.meat;
            int hide = young ? 0 : kind.hide;
            if (meat > 0) drops.Add(DropOf(AnimalBook.meatId, Mathf.Max(1, meat - 1), meat, 1f));
            if (hide > 0) drops.Add(DropOf(AnimalBook.hideId, Mathf.Max(1, hide - 1), hide, 1f));
            if (!string.IsNullOrEmpty(kind.extra) && !young) drops.Add(DropOf(kind.extra, 1, kind.extra == "pena" ? 3 : 2, 1f));
            return drops.ToArray();
        }

        static void AddDummy(Enemy enemy, string id, float tall, float length)
        {
            var mesh = new MeshKit();
            mesh.Box(new Vector3(0f, tall * 0.6f, 0f), new Vector3(tall * 0.45f, tall * 0.45f, length * 0.75f), Swatch.Leather);
            mesh.Box(new Vector3(0f, tall * 0.85f, length * 0.42f), new Vector3(tall * 0.28f, tall * 0.28f, length * 0.25f), Swatch.BarkDark);
            for (int i = 0; i < 4; i++) mesh.Box(new Vector3((i % 2 == 0 ? -1f : 1f) * tall * 0.15f, tall * 0.2f, (i < 2 ? -1f : 1f) * length * 0.28f), new Vector3(tall * 0.1f, tall * 0.4f, tall * 0.1f), Swatch.BarkDark);
            eyeShine = null;
            AddVisual(enemy, SaveMesh(mesh, "FaunaMolde_" + id), null);
            enemy.headCenter = new Vector3(0f, tall * 0.85f, length * 0.42f);
            enemy.headRadius = Mathf.Max(0.05f, tall * 0.16f);
        }

        static void Shape(Enemy enemy, Beast beast, AnimalKind kind, float tall, float length, Tweaks tweaks)
        {
            float wide = tall * 0.5f;
            if (beast != null)
            {
                Bounds bounds = ((SkinnedMeshRenderer)beast.skins["Corpo"]).sharedMesh.bounds;
                wide = Mathf.Clamp(bounds.size.x * beast.visual.localScale.x, 0.06f, kind.flies ? tall * 0.6f : Mathf.Max(tall, length * 0.6f));
                string crown = beast.bones.ContainsKey("cabeca") ? "cabeca" : null;
                Vector3 head = crown != null ? beast.pivots[crown] * beast.visual.localScale.x : new Vector3(0f, tall * 0.8f, length * 0.4f);
                enemy.headCenter = head + new Vector3(0f, 0f, tall * 0.06f);
                enemy.headRadius = Mathf.Clamp(tall * 0.17f, 0.05f, 0.45f);
            }
            float[] skull = tweaks.Numbers("cabeca", null);
            if (skull != null)
            {
                enemy.headCenter = new Vector3(skull[0], skull[1], skull[2]);
                enemy.headRadius = skull[3];
            }
            List<string[]> capsules = tweaks.All("capsula");
            List<string[]> boxes = tweaks.All("caixa");
            foreach (string[] entry in capsules)
            {
                float[] v = ReadNumbers(entry, 1);
                AddHitCapsule(enemy, new Vector3(v[0], v[1], v[2]), v[3], v[4], v.Length > 5 ? (int)v[5] : 2);
            }
            foreach (string[] entry in boxes)
            {
                float[] v = ReadNumbers(entry, 1);
                AddHitBox(enemy, new Vector3(v[0], v[1], v[2]), new Vector3(v[3], v[4], v[5]));
            }
            if (capsules.Count + boxes.Count > 0) return;
            if (tall < length * 0.38f)
            {
                AddHitBox(enemy, new Vector3(0f, tall * 0.5f, 0f), new Vector3(wide, Mathf.Max(0.16f, tall), length * 0.95f));
                return;
            }
            float girth = Mathf.Clamp(wide * 0.5f, 0.06f, tall * 0.32f);
            AddHitCapsule(enemy, new Vector3(0f, tall * 0.62f, 0f), girth, Mathf.Max(girth * 2f, length * 0.82f), 2);
            AddHitBox(enemy, new Vector3(0f, tall * 0.25f, 0f), new Vector3(wide * 0.8f, tall * 0.5f, length * 0.6f));
        }

        static void Tune(Beast beast, AnimalKind kind, float tall, float length, Tweaks tweaks, float scale)
        {
            BeastBody body = beast.body;
            float[] pace = tweaks.Numbers("velocidade", new[] { kind.walk, kind.run });
            body.walkSpeed = pace[0];
            body.runSpeed = pace.Length > 1 ? pace[1] : kind.run;
            body.gazeRange = Mathf.Clamp(kind.alert * 1.5f, 9f, 34f);
            body.variety = 0.06f;
            body.slopeFollow = tweaks.Numbers("inclina", new[] { kind.flies ? 0.3f : 0.8f })[0];
            bool legless = kind.flies || AnimalRoster.IsSea(kind) || kind.id == "cascavel" || kind.id == "caracol_musgo";
            bool hoofed = kind.id == "vaca" || kind.id == "cavalo" || kind.id == "camelo" || kind.id == "rena" || kind.id == "orix" || kind.id == "ovelha" || kind.id == "porco" || kind.id == "javali";
            string[] foot = tweaks.Get("pisada");
            AnimalVoiceSet voice = AnimalVoice.Find(kind.id);
            SfxId sound = TrySound(foot, 1, out SfxId named) ? named : voice != null && voice.step.HasValue ? voice.step.Value : hoofed ? SfxId.StepHard : SfxId.StepPaw;
            float volume = foot != null && foot.Length > 2 ? ReadNumbers(foot, 2)[0] : (voice != null ? voice.stepVolume : 1f) * Mathf.Lerp(0.2f, 0.55f, Mathf.InverseLerp(0.3f, 1.8f, tall));
            float pitch = foot != null && foot.Length > 3 ? ReadNumbers(foot, 3)[0] : voice != null ? voice.stepTone * (tall < kind.height * 0.8f ? 1.3f : 1f) : Mathf.Lerp(1.4f, 0.8f, Mathf.InverseLerp(0.3f, 1.8f, tall));
            Steps(body, sound, volume, pitch, 0f, tweaks.Numbers("passos", legless ? new float[0] : new[] { 0f, 0.25f, 0.5f, 0.75f }), tweaks.Numbers("passosCorrida", legless ? new float[0] : new[] { 0f, 0.12f, 0.5f, 0.62f }));
            var sways = new List<BeastBody.Sway>();
            foreach (string[] entry in tweaks.All("balanco"))
            {
                float[] v = ReadNumbers(entry, 2);
                if (beast.bones.ContainsKey(entry[1])) sways.Add(beast.Sway(entry[1], v[0], v[1], v[2], v[3], v[4]));
                else Debug.LogWarning("[Bichos] Osso ausente em " + kind.id + ": " + entry[1]);
            }
            body.sways = sways.ToArray();
            var gazes = new List<BeastBody.Gaze>();
            foreach (string[] entry in tweaks.All("olhar")) if (beast.bones.ContainsKey(entry[1])) gazes.Add(beast.Gaze(entry[1], ReadNumbers(entry, 2)[0]));
            if (!tweaks.Has("olhar"))
            {
                if (beast.bones.ContainsKey("pescoco")) gazes.Add(beast.Gaze("pescoco", 0.35f));
                if (beast.bones.ContainsKey("cabeca")) gazes.Add(beast.Gaze("cabeca", 0.4f));
            }
            body.gazes = gazes.ToArray();
            float[] limit = tweaks.Numbers("limite", new[] { 55f, 28f });
            body.gazeLimit = new Vector2(limit[0], limit[1]);
            body.flinch = new Vector3(4f, 7f, 4f);
            var shines = new List<Renderer>();
            foreach (KeyValuePair<string, Renderer> skin in beast.skins) if (skin.Key.StartsWith("Brilho")) shines.Add(skin.Value);
            body.glows = shines.ToArray();
        }
    }
}
