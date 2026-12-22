using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class SettingsScreen
    {
        const float presetHeight = 52f;
        const float applyDelay = 0.7f;

        class VideoRow
        {
            public GraphicsOption option;
            public OptionRow row;
            public MenuChoice choice;
            public MenuSelector selector;
            public int waiting = -1;
        }

        readonly List<VideoRow> videoRows = new List<VideoRow>();
        MenuChoice presetChoice;
        TextMeshProUGUI presetNote;
        float applyAt;

        void BuildVideo(OptionPage target)
        {
            foreach (string section in GraphicsOptions.sections)
            {
                bool opened = false;
                foreach (GraphicsOption option in GraphicsOptions.all)
                {
                    if (option.section != section) continue;
                    if (!opened) target.Section(option == GraphicsOptions.preset ? option.label : section);
                    opened = true;
                    if (option == GraphicsOptions.preset) BuildPreset(target);
                    else BuildOption(target, option);
                }
            }
            GraphicsOptions.changed += SyncVideo;
            SyncVideo();
        }

        void BuildPreset(OptionPage target)
        {
            presetNote = target.SectionNote();
            OptionRow row = target.Wide(presetHeight, GraphicsOptions.preset.help);
            string[] names = GraphicsOptions.preset.choices;
            var shown = new string[(int)GraphicsPreset.Custom];
            System.Array.Copy(names, shown, shown.Length);
            presetChoice = MenuWidgets.ChoiceIn(row.control, shown, value => GraphicsOptions.preset.Set(value), 0f, presetHeight, UiTheme.bodySize);
        }

        void BuildOption(OptionPage target, GraphicsOption option)
        {
            var view = new VideoRow { option = option, row = target.Row(option.label, option.help) };
            if (Fits(option.choices)) view.choice = MenuWidgets.ChoiceIn(view.row.control, option.choices, value => option.Set(value), OptionPage.controlWidth);
            else view.selector = MenuWidgets.SelectorIn(view.row.control, step => StepVideo(view, step));
            videoRows.Add(view);
        }

        static bool Fits(string[] names) => names.Length > 0 && names.Length <= 5 && MenuWidgets.WidthOf(names) <= OptionPage.controlWidth;

        void StepVideo(VideoRow view, int step)
        {
            int count = view.option.choices.Length;
            if (count == 0) return;
            int current = view.waiting >= 0 ? view.waiting : view.option.value;
            view.waiting = Mathf.Clamp(current + step, 0, count - 1);
            applyAt = Time.unscaledTime + applyDelay;
            Paint(view);
        }

        void ApplyWaiting(bool now)
        {
            if (!now && Time.unscaledTime < applyAt) return;
            for (int i = 0; i < videoRows.Count; i++)
            {
                VideoRow view = videoRows[i];
                if (view.waiting < 0) continue;
                int value = view.waiting;
                view.waiting = -1;
                if (value != view.option.value) view.option.Set(value);
            }
        }

        void SyncVideo()
        {
            if (presetChoice == null) return;
            bool custom = GraphicsOptions.current == GraphicsPreset.Custom;
            presetChoice.Set(custom ? -1 : (int)GraphicsOptions.current);
            presetNote.text = custom ? GraphicsOptions.preset.choice : string.Empty;
            for (int i = 0; i < videoRows.Count; i++) Paint(videoRows[i]);
        }

        static void Paint(VideoRow view)
        {
            bool usable = view.option.available;
            view.row.label.color = usable ? UiTheme.text : UiTheme.textDim;
            if (view.choice != null)
            {
                view.choice.Set(view.option.value);
                foreach (Button button in view.choice.buttons) button.interactable = usable;
                return;
            }
            int index = view.waiting >= 0 ? view.waiting : view.option.value;
            string[] names = view.option.choices;
            view.selector.SetValue(index < names.Length ? names[index] : string.Empty);
            view.selector.valueLabel.color = usable ? UiTheme.text : UiTheme.textDim;
            view.selector.previous.interactable = usable && index > 0;
            view.selector.next.interactable = usable && index < names.Length - 1;
        }

        static void ResetVideo()
        {
            GraphicsOptions.ResetDefaults();
            GraphicsOptions.pixels.Set(0);
        }
    }
}
