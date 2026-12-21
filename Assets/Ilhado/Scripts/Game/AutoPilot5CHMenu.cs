using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5CHMenu
    {
        static CharacterCreator creator;
        static readonly List<Vector2Int> stops = new List<Vector2Int>();
        static int stop;
        static int phase;
        static float since;
        static float slowestFill;
        static float totalFill;
        static int passed;
        static int failed;
        static CharacterProfile started;
        static CharacterProfile before;
        static System.Random random;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            creator = null;
            stops.Clear();
            stop = 0;
            phase = 0;
            since = 0f;
            slowestFill = 0f;
            totalFill = 0f;
            passed = 0;
            failed = 0;
            random = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-autopilot") >= 0) GameSettings.KeepLooksInSession();
            AutoPilot.RegisterMode("lookMenu", RunMenu);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BootSolo()
        {
            if (!Has("-creatorSolo") || Has("-autopilot")) return;
            GameSettings.KeepLooksInSession();
            new GameObject("[CreatorSolo]").AddComponent<CreatorSolo>();
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + text);
        }

        static bool Click(Component target)
        {
            if (target == null || !target.gameObject.activeInHierarchy) return false;
            var pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            return ExecuteEvents.Execute(target.gameObject, pointer, ExecuteEvents.pointerClickHandler);
        }

        static bool Has(string flag) => Array.IndexOf(Environment.GetCommandLineArgs(), flag) >= 0;

        static bool filled
        {
            get
            {
                TraitOptions options = CharacterTraits.Of(creator.tab.main);
                for (int i = 0; i < options.count; i++)
                {
                    CreatorCard card = creator.CardFor(i);
                    if (card == null || !card.hasPicture) return false;
                }
                return true;
            }
        }

        static void RunMenu(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.Once("menuOpen"))
            {
                random = new System.Random(5);
                creator = Game.ui.creator;
                float before = Time.realtimeSinceStartup;
                creator.Open();
                pilot.Note($"abrir a tela: {(Time.realtimeSinceStartup - before) * 1000f:0} ms");
                started = creator.current;
                for (int s = 0; s < creator.sections.Length; s++)
                {
                    int tabs = Has("-quick") ? 1 : creator.sections[s].tabs.Length;
                    for (int i = 0; i < tabs; i++) stops.Add(new Vector2Int(s, i));
                }
                stop = -1;
                phase = 3;
                since = t;
            }
            if (creator == null) return;
            if (stop < stops.Count)
            {
                Tour(pilot, t);
                return;
            }
            Finish(pilot, t);
        }

        static void Tour(AutoPilot pilot, float t)
        {
            if (phase == 3)
            {
                stop++;
                if (stop >= stops.Count)
                {
                    phase = 0;
                    since = t;
                    return;
                }
                Vector2Int at = stops[stop];
                if (at.y == 0) Click(creator.SectionCard(at.x));
                if (at.y > 0 && !Click(creator.TabButton(at.y))) Check(pilot, false, "aba sem botão: " + creator.sections[at.x].tabs[at.y].title);
                phase = 0;
                since = t;
                return;
            }
            CatalogTab tab = creator.tab;
            string label = creator.sections[stops[stop].x].title + " / " + tab.title;
            if (phase == 0)
            {
                bool ready = filled && !creator.isBusy;
                if (!ready && t - since < 14f) return;
                float took = t - since;
                slowestFill = Mathf.Max(slowestFill, took);
                totalFill += took;
                Check(pilot, ready, $"{label}: {CharacterTraits.CountOf(tab.main)} miniaturas em {took:0.00} s");
                phase = 1;
                since = t;
                return;
            }
            if (phase == 1)
            {
                if (t - since < 0.55f) return;
                pilot.Shot($"criador_{stops[stop].x:00}_{stops[stop].y}");
                Press(pilot, tab, label);
                phase = 2;
                since = t;
                return;
            }
            if (t - since < 0.25f) return;
            bool follows = creator.preview == null || creator.preview.model.profile.Equals(creator.current);
            if (!follows) Check(pilot, false, label + ": prévia diferente da escolha");
            phase = 3;
        }

        static void Press(AutoPilot pilot, CatalogTab tab, string label)
        {
            int count = CharacterTraits.CountOf(tab.main);
            int option = 1 + random.Next(count - 1);
            before = creator.current;
            bool clicked = Click(creator.CardFor(option));
            if (!clicked || creator.current[tab.main] != option) Check(pilot, false, $"{label}: clicar em {CharacterTraits.Of(tab.main).names[option]} não mudou o personagem");
            foreach (Trait color in tab.colors)
            {
                if (CharacterCatalog.Missing(color, tab, creator.current) != null) continue;
                int swatch = random.Next(CharacterTraits.CountOf(color));
                bool painted = Click(creator.SwatchFor(color, swatch)) && creator.current[color] == swatch;
                if (!painted) Check(pilot, false, $"{label}: a cor {CharacterTraits.Of(color).title} não mudou");
            }
            if (!tab.hasExtra) return;
            int position = random.Next(CharacterTraits.CountOf(tab.extra));
            bool extra = Click(creator.ExtraButton(position)) && creator.current[tab.extra] == CharacterTraits.Of(tab.extra).OptionAt(position);
            Check(pilot, extra, $"{label}: {CharacterTraits.Of(tab.extra).title} pelo botão");
        }

        static void Finish(AutoPilot pilot, float t)
        {
            float after = t - since;
            if (pilot.Once("menuSummary"))
            {
                pilot.Note($"miniaturas: aba mais lenta {slowestFill:0.00} s, média {totalFill / stops.Count:0.00} s; envio mais lento {CharacterTailor.slowestUpload * 1000f:0.0} ms, montagem mais lenta {CharacterTailor.slowestWork * 1000f:0.0} ms");
                CharacterProfile made = creator.current;
                for (int i = 0; i < 200 && creator.current.Equals(started) == false; i++) creator.Undo();
                Check(pilot, creator.current.Equals(started), "desfazer volta até o personagem do começo");
                creator.Choose(Trait.Hair, 3);
                creator.KeepPreset(0);
                creator.Randomize();
                Check(pilot, !creator.current.Equals(made), "aleatório muda o personagem");
                creator.KeepPreset(1);
                creator.Randomize();
                creator.KeepPreset(2);
                CharacterProfile third = creator.current;
                creator.UsePreset(0);
                Check(pilot, creator.current[Trait.Hair] == 3 && creator.current.Equals(PresetAt(0)), "modelo 1 volta igual");
                creator.UsePreset(2);
                Check(pilot, creator.current.Equals(third) && creator.current.Equals(PresetAt(2)), "modelo 3 volta igual");
                creator.KeepPreset(0);
                Check(pilot, Game.ui.dialog.isOpen, "trocar um modelo ocupado pede confirmação");
                Game.ui.dialog.Close();
                Check(pilot, PresetAt(0)[Trait.Hair] == 3, "cancelar mantém o modelo guardado");
                before = creator.current;
            }
            if (after > 3.4f && pilot.Once("menuEscape"))
            {
                pilot.Shot("criador_modelos");
                Check(pilot, creator.hasChanges && !creator.closeOnEscape, "sair com mudanças não fecha direto");
            }
            if (after > 3.8f && pilot.Once("menuSave"))
            {
                creator.Save();
                Check(pilot, !creator.isOpen && GameSettings.profile.Equals(before), "salvar guarda o personagem e fecha a tela");
                float began = Time.realtimeSinceStartup;
                creator.Open();
                pilot.Note($"abrir de novo: {(Time.realtimeSinceStartup - began) * 1000f:0} ms");
                Check(pilot, creator.current.Equals(before) && !creator.hasChanges, "reabrir mostra o personagem salvo");
            }
            if (after < 6.5f || !pilot.Once("menuDone")) return;
            pilot.Shot("criador_reaberto");
            creator.Close();
            pilot.Note($"criador: {passed} OK, {failed} FALHA");
            pilot.Leave();
        }

        static CharacterProfile PresetAt(int slot) => GameSettings.TryGetLookPreset(slot, out CharacterProfile saved) ? saved : default;
    }

    public sealed class CreatorSolo : MonoBehaviour
    {
        IEnumerator Start()
        {
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, "-shots");
            string folder = at >= 0 && at + 1 < args.Length ? args[at + 1] : Application.persistentDataPath;
            Directory.CreateDirectory(folder);
            yield return new WaitUntil(() => Game.ui != null && Game.pixels != null && Time.timeSinceLevelLoad > 2f);
            AudioListener.volume = 0f;
            Camera view = Game.pixels.screenCamera;
            var target = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
            view.targetTexture = target;
            view.cullingMask = 1 << Layers.ui;
            foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = view;
                canvas.planeDistance = 5f;
            }
            Game.ui.OpenCreator();
            CharacterCreator creator = Game.ui.creator;
            for (int section = 0; section < creator.sections.Length; section++)
            {
                creator.ShowSection(section);
                if (section == 3) creator.Randomize();
                float began = Time.realtimeSinceStartup;
                yield return null;
                yield return new WaitUntil(() => !creator.isBusy || Time.realtimeSinceStartup - began > 15f);
                yield return new WaitForSecondsRealtime(0.7f);
                Canvas.ForceUpdateCanvases();
                foreach (Camera other in Camera.allCameras)
                {
                    if (other.enabled && other.targetTexture != null && other != view) other.Render();
                }
                view.Render();
                RenderTexture active = RenderTexture.active;
                RenderTexture.active = target;
                var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0f, 0f, target.width, target.height), 0, 0);
                RenderTexture.active = active;
                File.WriteAllBytes(Path.Combine(folder, $"menu_{section:00}.png"), image.EncodeToPNG());
                Destroy(image);
            }
            Application.Quit();
        }
    }
}
