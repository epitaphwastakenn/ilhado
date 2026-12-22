using System;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6CORPO
    {
        sealed class Page
        {
            public string name;
            public int width;
            public int height;
            public int columns;
            public readonly List<CharacterPortraits.Request> cells = new List<CharacterPortraits.Request>();
        }

        const string shelterName = "[Abrigo do boneco]";

        static readonly List<Page> pages = new List<Page>();
        static readonly EquipSlot[] slots = { EquipSlot.Hat, EquipSlot.Glasses, EquipSlot.Mask, EquipSlot.Shirt, EquipSlot.Vest, EquipSlot.Backpack, EquipSlot.Pants };
        static CharacterPortraits studio;
        static int current;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pages.Clear();
            studio = null;
            current = -1;
            passed = 0;
            failed = 0;
            AutoPilot6CORPOWorld.ResetStatics();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("corpo", Run);
            AutoPilot6CORPOWorld.Register();
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + text);
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.Once("corpoPlan"))
            {
                UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
                Measure(pilot, ui != null ? ui.previewPrefab : null);
                studio = CharacterPortraits.Create(ui != null ? ui.previewPrefab : null);
                PlanPoses();
                PlanGrips();
                PlanClothes();
                current = -1;
            }
            if (studio != null && studio.isBusy) return;
            if (studio != null && current >= 0 && current < pages.Count) Save(pilot, pages[current]);
            current++;
            if (studio == null || current >= pages.Count)
            {
                if (!pilot.Once("corpoDone")) return;
                pilot.Note($"corpo: {passed} OK, {failed} FALHA");
                if (studio != null) UnityEngine.Object.Destroy(studio.gameObject);
                studio = null;
                pilot.Leave();
                return;
            }
            foreach (CharacterPortraits.Request cell in pages[current].cells)
            {
                cell.target = new RenderTexture(pages[current].width, pages[current].height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                studio.Ask(cell);
            }
        }

        static Page Add(string name, int width, int height, int columns)
        {
            var page = new Page { name = name, width = width, height = height, columns = columns };
            pages.Add(page);
            return page;
        }

        static CharacterProfile Person(int body, int underwear = 0, int skin = 2)
        {
            CharacterProfile profile = CharacterProfile.Default();
            profile[Trait.Body] = (byte)body;
            profile[Trait.Underwear] = (byte)underwear;
            profile[Trait.UnderwearPattern] = (byte)(underwear == 1 ? 4 : 0);
            profile[Trait.Skin] = (byte)skin;
            return profile;
        }

        static void Step(CharacterModel model, float time, Vector3 velocity, bool crouch = false, bool sprint = false, bool aim = false)
        {
            for (float t = 0f; t < time; t += 0.04f) model.Animate(model.transform.rotation * velocity, true, crouch, sprint, aim, 0f, 0.04f);
        }

        static void Shelter(CharacterModel model)
        {
            Transform parent = model.transform.parent;
            if (parent != null && parent.name == shelterName) return;
            var shelter = new GameObject(shelterName).transform;
            shelter.SetParent(parent, false);
            shelter.position = model.transform.position;
            model.transform.SetParent(shelter, true);
        }

        static void Clean(CharacterModel model)
        {
            Shelter(model);
            foreach (EquipSlot slot in slots) model.SetClothing(slot, null);
            model.SetHeldItem(null);
            model.prone = false;
            model.sliding = false;
            model.swimming = false;
            model.diving = false;
            Step(model, 1.6f, Vector3.zero);
        }

        static void Cell(Page page, CharacterProfile profile, PortraitFrame frame, Action<CharacterModel> dress)
        {
            page.cells.Add(new CharacterPortraits.Request { profile = profile, frame = frame, dress = model => { Clean(model); dress(model); } });
        }

        static void PlanPoses()
        {
            Page page = Add("poses", 420, 420, 8);
            var whole = new PortraitFrame(24f, 6f, 0f, 0.98f, 2.35f);
            var back = new PortraitFrame(205f, 8f, 0f, 0.98f, 2.35f);
            var ground = new PortraitFrame(180f, 24f, 0f, 0.2f, 1.7f, 0.3f);
            var low = new PortraitFrame(205f, 12f, 0f, 0.2f, 1.1f, 0.45f);
            for (int body = 0; body < 7; body += 2)
            {
                Cell(page, Person(body, body, body), whole, model => Step(model, 0.5f, Vector3.zero));
                Cell(page, Person(body, body, body), back, model => Step(model, 0.7f, new Vector3(0f, 0f, 3f)));
            }
            Cell(page, Person(0), whole, model => Step(model, 0.62f, new Vector3(0f, 0f, 6f), false, true));
            Cell(page, Person(0), whole, model => Step(model, 1f, Vector3.zero, true));
            for (int cut = 0; cut < 7; cut++)
            {
                int kind = cut;
                Cell(page, Person(kind, kind, 6 - kind), kind % 2 == 0 ? ground : low, model =>
                {
                    model.prone = true;
                    Step(model, 1.6f, kind > 4 ? new Vector3(0f, 0f, 1f) : Vector3.zero);
                });
            }
            Cell(page, Person(0, 1), whole, model =>
            {
                model.sliding = true;
                Step(model, 1f, new Vector3(0f, 0f, 5f));
            });
            Page parts = Add("partes", 640, 640, 4);
            Cell(parts, Person(0, 0, 1), new PortraitFrame(90f, 4f, 0f, 0.72f, 0.34f), model => Step(model, 0.5f, Vector3.zero));
            Cell(parts, Person(0, 0, 1), new PortraitFrame(28f, 6f, 0.24f, 0.72f, 0.34f), model => Step(model, 0.5f, Vector3.zero));
            Cell(parts, Person(0, 0, 1), new PortraitFrame(30f, 32f, 0f, 0.06f, 0.6f), model => Step(model, 0.5f, Vector3.zero));
            Cell(parts, Person(0, 0, 1), new PortraitFrame(92f, 8f, 0f, 0.08f, 0.5f), model => Step(model, 0.5f, Vector3.zero));
            Cell(parts, Person(2, 0, 3), new PortraitFrame(0f, 6f, 0f, 1.24f, 0.95f), model => Step(model, 0.5f, Vector3.zero));
            Cell(parts, Person(2, 0, 3), new PortraitFrame(150f, 12f, 0f, 1.24f, 0.95f), model => Step(model, 0.5f, Vector3.zero));
            Cell(parts, Person(0, 1, 5), new PortraitFrame(196f, 0f, 0f, 0.8f, 0.66f), model => Step(model, 0.5f, Vector3.zero));
            Cell(parts, Person(0, 1, 5), new PortraitFrame(200f, 14f, 0f, 0.22f, 0.9f, 0.42f), model =>
            {
                model.prone = true;
                Step(model, 1.6f, Vector3.zero);
            });
        }

        static void PlanGrips()
        {
            Page page = Add("pegadas", 420, 420, 8);
            foreach (ItemDefinition item in Game.items.items)
            {
                if (item == null || item.mesh == null || item.weapon == null && item.category != ItemCategory.Food && item.category != ItemCategory.Medical && item.category != ItemCategory.Drink) continue;
                if (item.weapon == null && page.cells.Count % 3 != 0) continue;
                ItemDefinition held = item;
                bool aimed = page.cells.Count % 4 == 2;
                Cell(page, Person(0, 0, 1 + page.cells.Count % 5), new PortraitFrame(page.cells.Count % 2 == 0 ? 32f : -46f, 8f, 0f, 1.12f, 1.15f), model =>
                {
                    model.SetHeldItem(held);
                    Step(model, 1.2f, Vector3.zero, false, false, aimed);
                });
            }
        }

        static void PlanClothes()
        {
            Page page = Add("roupas", 400, 660, 12);
            string[][] sets =
            {
                new[] { "camiseta", "calca_jeans" }, new[] { "jaqueta", "bermuda" }, new[] { "moletom", "calca_cargo" },
                new[] { "camiseta", "bermuda", "colete_tatico", "mochila_pequena" }, new[] { "bermuda", "colete_policia", "mochila_viagem" }, new[] { "jaqueta", "calca_cargo", "colete_tatico", "mochila_militar" }
            };
            for (int i = 0; i < sets.Length; i++)
            {
                string[] set = sets[i];
                for (int side = 0; side < 2; side++)
                {
                    CharacterProfile profile = Person(i, 0, i);
                    profile[Trait.WristLeft] = (byte)(1 + i);
                    profile[Trait.Ring] = (byte)(1 + i % 5);
                    Cell(page, profile, new PortraitFrame(side == 0 ? 26f : 206f, 7f, 0f, 0.98f, 2.35f), model =>
                    {
                        foreach (string id in set)
                        {
                            ItemDefinition item = Game.items.Find(id);
                            if (item != null && item.isClothing) model.SetClothing(ItemRules.SlotFor(item.clothingSlot), item);
                        }
                        Step(model, 0.5f, Vector3.zero);
                    });
                }
            }
        }

        static void Measure(AutoPilot pilot, GameObject prefab)
        {
            if (prefab == null) return;
            GameObject body = UnityEngine.Object.Instantiate(prefab, new Vector3(40f, -640f, 0f), Quaternion.identity);
            var model = body.GetComponentInChildren<CharacterModel>(true);
            model.autoAnimate = false;
            Check(pilot, model.joints != null && model.joints.Length == 16 && Array.TrueForAll(model.joints, joint => joint != null), $"{model.joints.Length} juntas novas ligadas no prefab");
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            int guns = 0;
            int touching = 0;
            int propped = 0;
            foreach (ItemDefinition item in Game.items.items)
            {
                if (item == null || item.weapon == null || item.mesh == null) continue;
                model.SetHeldItem(item);
                Step(model, 1.2f, Vector3.zero);
                guns++;
                if (model.gripGap < 0.02f) touching++;
                else pilot.Note($"mão direita longe em {item.id}: {model.gripGap * 100f:0.0} cm");
                if (model.supportGap < 0.025f) propped++;
                else pilot.Note($"mão de apoio longe em {item.id}: {model.supportGap * 100f:0.0} cm");
            }
            Check(pilot, touching == guns, $"{touching} de {guns} armas com a palma direita no cabo");
            Check(pilot, propped == guns, $"{propped} de {guns} armas com a mão de apoio encostada");
            Clean(model);
            model.prone = true;
            Step(model, 2f, Vector3.zero);
            float left = Vector3.Angle(model.legLeft.rotation * Vector3.down, Vector3.ProjectOnPlane(model.legLeft.rotation * Vector3.down, model.transform.right));
            Check(pilot, left < 14f, $"coxa abre {left:0.0} graus deitado (antes passava de 30)");
            UnityEngine.Object.Destroy(body);
        }

        static void Save(AutoPilot pilot, Page page)
        {
            int rows = (page.cells.Count + page.columns - 1) / page.columns;
            var image = new Texture2D(page.width * page.columns, page.height * rows, TextureFormat.RGB24, false);
            RenderTexture active = RenderTexture.active;
            for (int i = 0; i < page.cells.Count; i++)
            {
                RenderTexture.active = page.cells[i].target;
                image.ReadPixels(new Rect(0, 0, page.width, page.height), i % page.columns * page.width, (rows - 1 - i / page.columns) * page.height);
                RenderTexture.active = null;
                page.cells[i].target.Release();
                UnityEngine.Object.Destroy(page.cells[i].target);
            }
            RenderTexture.active = active;
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, page.name + ".png"), image.EncodeToPNG());
            UnityEngine.Object.Destroy(image);
        }
    }
}
