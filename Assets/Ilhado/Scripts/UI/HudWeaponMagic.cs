using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class HudWeapon
    {
        const int maxNotches = 40;
        const float energyWidth = 308f;
        const float energyHeight = 14f;

        static readonly Color lumeTone = new Color(0.36f, 0.84f, 1f, 1f);
        static readonly Color fallTone = new Color(0.5f, 0.76f, 1f, 1f);
        static readonly Color voidTone = new Color(0.72f, 0.5f, 1f, 1f);

        Image energyBack;
        Image energyFill;
        Image energyGhost;
        Image energyCast;
        Image energyShine;
        Image[] notches;
        WeaponDefinition notchedFor;
        float notchedCost;
        float ghost = 1f;
        float shine;
        float shownEnergy = 1f;
        float energyFlash;
        int shownCasts = int.MinValue;
        int shownWait = -1;

        public static Color ToneOf(MagicKind kind) => kind == MagicKind.Void ? voidTone : kind == MagicKind.Fall ? fallTone : lumeTone;

        void BuildEnergy()
        {
            energyBack = UiKit.Panel(panel, "Energia", UiTheme.barBackground, false);
            UiKit.Place(energyBack.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(16f, 8f), new Vector2(energyWidth, energyHeight));
            energyGhost = Slice("Rastro", new Color(1f, 1f, 1f, 0.5f));
            energyFill = Slice("Carga", lumeTone);
            energyCast = Slice("Gasto", Color.white);
            energyShine = Slice("Brilho", new Color(1f, 1f, 1f, 0f));
            notches = new Image[maxNotches];
            for (int i = 0; i < maxNotches; i++)
            {
                notches[i] = UiKit.Panel(energyBack.transform, "Marca" + i, new Color(0.03f, 0.05f, 0.09f, 0.9f), false);
                notches[i].enabled = false;
            }
            energyBack.gameObject.SetActive(false);
        }

        Image Slice(string name, Color color)
        {
            Image slice = UiKit.Panel(energyBack.transform, name, color, false);
            Stretch(slice, 0f, 1f);
            return slice;
        }

        static void Stretch(Image slice, float from, float to)
        {
            float inside = energyWidth - 4f;
            UiKit.Place(slice.rectTransform, Vector2.zero, Vector2.zero, new Vector2(2f + inside * Mathf.Clamp01(from), 2f), new Vector2(inside * Mathf.Max(0f, Mathf.Clamp01(to) - Mathf.Clamp01(from)), energyHeight - 4f));
        }

        void HideEnergy()
        {
            if (energyBack != null && energyBack.gameObject.activeSelf) energyBack.gameObject.SetActive(false);
        }

        void Notch(WeaponDefinition definition, float castCost)
        {
            notchedFor = definition;
            notchedCost = castCost;
            float cost = Mathf.Max(0.024f, castCost);
            float inside = energyWidth - 4f;
            for (int i = 0; i < maxNotches; i++)
            {
                float at = cost * (i + 1);
                notches[i].enabled = at < 0.995f;
                if (notches[i].enabled) UiKit.Place(notches[i].rectTransform, Vector2.zero, new Vector2(0.5f, 0f), new Vector2(2f + inside * at, 2f), new Vector2(2f, energyHeight - 4f));
            }
            Color tone = ToneOf(definition.magic);
            energyFill.color = tone;
            energyCast.color = Color.Lerp(tone, Color.white, 0.7f);
        }

        void UpdateMagic(WeaponController weapon, WeaponDefinition definition, float dt)
        {
            if (!energyBack.gameObject.activeSelf) energyBack.gameObject.SetActive(true);
            if (notchedFor != definition)
            {
                Notch(definition, weapon.castCost);
                ghost = weapon.energy01;
                shownEnergy = ghost;
                shownCasts = int.MinValue;
                shownWait = -1;
                shine = 0f;
            }
            else if (!Mathf.Approximately(notchedCost, weapon.castCost)) Notch(definition, weapon.castCost);
            bool free = AdminSystem.endlessAmmo;
            float energy = weapon.energy01;
            float cost = Mathf.Max(0.005f, weapon.castCost);
            int casts = weapon.castsLeft;
            Color tone = ToneOf(definition.magic);
            if (energy < shownEnergy - 0.01f) ghost = Mathf.Max(ghost, shownEnergy);
            if (energy >= 1f && shownEnergy < 1f) shine = 1f;
            shownEnergy = energy;
            ghost = Mathf.MoveTowards(ghost, energy, dt * (ghost > energy ? 0.55f : 10f));
            shine = Mathf.MoveTowards(shine, 0f, dt * 1.8f);
            energyFlash = weapon.fizzleAge < 0.35f ? 1f - weapon.fizzleAge / 0.35f : 0f;
            bool dry = !free && energy < cost;
            Stretch(energyFill, 0f, energy);
            Stretch(energyGhost, energy, ghost);
            energyFill.color = Color.Lerp(dry ? Color.Lerp(tone, UiTheme.barBackground, 0.45f) : tone, UiTheme.bad, energyFlash);
            float spend = weapon.isWeaving ? definition.magic == MagicKind.Lume ? weapon.orbCost * weapon.magicOrbsShown : cost : 0f;
            energyCast.enabled = spend > 0f && !free;
            if (energyCast.enabled)
            {
                Stretch(energyCast, energy - spend, energy);
                Color hot = Color.Lerp(tone, Color.white, 0.72f);
                hot.a = 0.62f + 0.38f * Mathf.Sin(Time.unscaledTime * 14f);
                energyCast.color = hot;
            }
            energyShine.color = new Color(1f, 1f, 1f, shine * shine * 0.75f);
            if (casts != shownCasts || shownFree != free)
            {
                if (shownCasts != int.MinValue && casts != shownCasts) punch = casts > shownCasts ? 0.6f : 1f;
                shownCasts = casts;
                shownFree = free;
                if (free) ammoLabel.text = "∞";
                else ammoLabel.SetText("{0}", casts);
                reserveLabel.text = free ? string.Empty : NounOf(definition.magic, casts);
                PlaceReserve();
            }
            Color number = dry ? UiTheme.bad : Color.Lerp(UiTheme.text, tone, 0.55f);
            if (ammoLabel.color != number) ammoLabel.color = number;
            if (reserveLabel.color != UiTheme.textDim) reserveLabel.color = UiTheme.textDim;
            Speak(weapon, definition, dry, energy, cost);
            Punch(dt);
        }

        void Speak(WeaponController weapon, WeaponDefinition definition, bool dry, float energy, float cost)
        {
            int orbs = weapon.magicOrbsShown;
            int state = 100;
            int wait = 0;
            if (weapon.voidFlies) state = 101;
            else if (weapon.isWeaving) state = definition.magic == MagicKind.Lume ? 110 + orbs : definition.magic == MagicKind.Fall ? weapon.fallAims ? 120 : 121 : weapon.magic01 >= 1f ? 131 : 130;
            else if (dry)
            {
                state = 102;
                wait = Mathf.CeilToInt((cost - energy) / Mathf.Max(0.001f, weapon.energyPerSecond) * 10f);
            }
            if (state == shownState && wait == shownWait) return;
            shownState = state;
            shownWait = wait;
            switch (state)
            {
                case 101:
                    Say("TOQUE PARA ABRIR", voidTone);
                    break;
                case 102:
                    modeLabel.SetText("VOLTA EM {0:1} s", wait * 0.1f);
                    modeLabel.color = UiTheme.bad;
                    break;
                case 110:
                    Say("SEGURE", UiTheme.textDim);
                    break;
                case 111:
                    Say("1 LUME", lumeTone);
                    break;
                case 112:
                    Say("2 LUMES", lumeTone);
                    break;
                case 113:
                    Say("3 LUMES", Color.white);
                    break;
                case 120:
                    Say("SOLTE", Color.white);
                    break;
                case 121:
                    Say("LONGE DEMAIS", UiTheme.bad);
                    break;
                case 130:
                    Say("ABRINDO", voidTone);
                    break;
                case 131:
                    Say("SOLTE", Color.white);
                    break;
                default:
                    Say(definition.magic == MagicKind.Lume ? "SEGURE PARA TRÊS" : definition.magic == MagicKind.Fall ? "SEGURE E MARQUE" : "SEGURE E SOLTE", UiTheme.textDim);
                    break;
            }
        }

        void Say(string text, Color color)
        {
            modeLabel.text = text;
            modeLabel.color = color;
        }

        static string NounOf(MagicKind kind, int count)
        {
            switch (kind)
            {
                case MagicKind.Lume: return count == 1 ? "lume" : "lumes";
                case MagicKind.Fall: return count == 1 ? "queda" : "quedas";
                default: return count == 1 ? "esfera" : "esferas";
            }
        }
    }
}
