using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public static partial class AutoPilot71REGRAS
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void WatchMenu()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-rgNome") < 0) return;
            var watcher = new GameObject("[Nome REGRAS]");
            Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<MenuWatch>();
        }

        class MenuWatch : MonoBehaviour
        {
            bool holding = true;

            void Update()
            {
                if (pilot == null) pilot = Object.FindAnyObjectByType<AutoPilot>();
                if (holding && pilot != null) typeof(AutoPilot).GetField("menuPace", hidden).SetValue(pilot, 0f);
            }

            IEnumerator Start()
            {
                yield return new WaitUntil(() => pilot != null && Game.ui != null && Game.ui.naming != null);
                yield return new WaitForSecondsRealtime(4f);
                NameScreen screen = Game.ui.naming;
                Check(screen.isOpen && NameScreen.isNeeded, "primeira abertura com o apelido padrão mostra a janela de nome");
                pilot.Shot("nome_vazio");
                yield return new WaitForSeconds(0.6f);
                Game.ui.HandleEscape();
                yield return null;
                Check(screen.isOpen, "Esc não fecha a janela");
                var field = screen.GetComponentInChildren<TMP_InputField>(true);
                Button confirm = screen.transform.Find("Window").GetComponentInChildren<Button>(true);
                foreach (string wrong in new[] { "", "Zé", "  a ", "Sobrevivente", "sobrevivente " })
                {
                    field.text = wrong;
                    bool blocked = !confirm.interactable;
                    field.onSubmit.Invoke(wrong);
                    Check(blocked && screen.isOpen, "recusa \"" + wrong + "\"");
                }
                field.text = string.Empty;
                field.ActivateInputField();
                yield return new WaitForSecondsRealtime(0.3f);
                typeof(TMP_InputField).GetMethod("Append", hidden, null, new[] { typeof(string) }, null).Invoke(field, new object[] { "<b>Zé\n\tda\uD83D\uDE00 Ilha</b> com um nome comprido demais" });
                string pasted = field.text;
                Check(pasted.Length > 3 && pasted.Length <= NetText.maxPlayerNameLength && NetText.CleanPlayerName(pasted) == pasted.Trim() && pasted.IndexOfAny(new[] { '<', '>', '\n', '\t' }) < 0, "texto colado fica limpo: \"" + pasted + "\"");
                field.OnCancel(new UnityEngine.EventSystems.BaseEventData(UnityEngine.EventSystems.EventSystem.current));
                yield return new WaitForSecondsRealtime(0.3f);
                Check(screen.isOpen && field.isFocused && field.text == pasted, "Esc guarda o que foi digitado e o teclado continua no campo");
                field.text = "Coração de Ilhéu";
                yield return new WaitForSeconds(0.3f);
                pilot.Shot("nome_digitado");
                yield return new WaitForSeconds(0.6f);
                bool played = false;
                screen.Close();
                Game.ui.Named(() => played = true);
                yield return null;
                Check(screen.isOpen && !played, "entrar em um jogo sem apelido pede o nome antes");
                field.text = "Coração de Ilhéu";
                confirm.onClick.Invoke();
                yield return null;
                Check(!screen.isOpen && played && GameSettings.playerName == "Coração de Ilhéu", "nome aceito, o jogo segue: " + GameSettings.playerName);
                bool greeted = false;
                foreach (TextMeshProUGUI label in Object.FindObjectsByType<TextMeshProUGUI>()) greeted |= label.name == "Profile" && label.text.Contains("Coração de Ilhéu");
                Check(greeted, "menu mostra o nome novo");
                Game.ui.ShowMainMenu();
                yield return null;
                Check(!screen.isOpen, "voltar ao menu não pergunta de novo");
                yield return new WaitForSeconds(0.5f);
                pilot.Shot("nome_menu");
                yield return new WaitForSeconds(0.5f);
                holding = false;
                typeof(AutoPilot).GetField("menuPace", hidden).SetValue(pilot, 1f);
            }
        }

        static IEnumerator Named()
        {
            Check(player.displayName == "Coração de Ilhéu", "nome no jogo: " + player.displayName);
            Quiet();
            yield return Ready(player, Find(0f, 4f), 0f, 0f);
            yield return Leaned(player);
        }

        static void Steady(PlayerStats stats, InventoryModel model, ItemDefinition mod, string id)
        {
            ItemDefinition relic = Game.items.Find(id);
            foreach (bool both in new[] { false, true })
            {
                model.equipment[(int)EquipSlot.Mod1] = both ? new ItemStack(Game.items.IndexOf(mod), 1, 0) : ItemStack.empty;
                model.equipment[(int)EquipSlot.Relic] = new ItemStack(Game.items.IndexOf(relic), 1, 0);
                stats.Recalculate(model);
                bool right = stats.steadyMagnet;
                string text = string.Empty;
                foreach (string gun in new[] { "pistola", "fuzil_ak", "escopeta_pump", "besta", "bazuca_quadrupla" })
                {
                    ItemDefinition item = Game.items.Find(gun);
                    ProjectileSpec bare = WeaponController.BuildSpec(item.weapon, 1, null, Vector3.zero, Vector3.forward, 0);
                    ProjectileSpec with = WeaponController.BuildSpec(item.weapon, 1, stats, Vector3.zero, Vector3.forward, 0);
                    float share = (with.damage + with.explosionDamage) / Mathf.Max(0.01f, bare.damage + bare.explosionDamage);
                    right &= Mathf.Abs(share - 1f) < 0.01f && (item.weapon.hitscan || with.homingStrength > 0f);
                    text += $" {gun} {share:0.000} força {with.homingStrength:0.#};";
                }
                Check(right, $"{id}{(both ? " com a melhoria" : "")} teleguia sem perder dano:{text}");
            }
            string tip = InventoryText.Stats(relic).Replace("\n", " | ");
            Check(tip.Contains("sem perder dano") && !tip.Contains("% de dano;"), "texto: " + tip);
            model.equipment[(int)EquipSlot.Relic] = ItemStack.empty;
            stats.Recalculate(model);
            Check(!stats.steadyMagnet, "sem a relíquia a melhoria volta a cobrar dano");
        }

        static IEnumerator Magnet()
        {
            ItemDefinition mod = Game.items.Find("mod_balas_magneticas");
            var stats = new GameObject("Contas").AddComponent<PlayerStats>();
            var model = new InventoryModel();
            Check(ItemLevels.MaxLevel(mod) == 5, "imã vai até o nível " + ItemLevels.MaxLevel(mod));
            for (int level = 1; level <= 5; level++)
            {
                model.equipment[(int)EquipSlot.Mod1] = new ItemStack(Game.items.IndexOf(mod), 1, (ushort)(level - 1));
                stats.Recalculate(model);
                float wanted = 0.67f + 0.045f * (level - 1);
                string text = string.Empty;
                bool right = true;
                foreach (string id in new[] { "pistola", "fuzil_ak", "escopeta_pump", "besta", "bazuca_quadrupla", "megabuster", "railgun", "lanca_chamas" })
                {
                    ItemDefinition item = Game.items.Find(id);
                    if (item == null || item.weapon == null) continue;
                    ProjectileSpec bare = WeaponController.BuildSpec(item.weapon, 1, null, Vector3.zero, Vector3.forward, 0);
                    ProjectileSpec with = WeaponController.BuildSpec(item.weapon, 1, stats, Vector3.zero, Vector3.forward, 0);
                    float share = (with.damage + with.explosionDamage) / Mathf.Max(0.01f, bare.damage + bare.explosionDamage);
                    float goal = with.homingStrength > 0f ? wanted : 1f;
                    right &= Mathf.Abs(share - goal) < 0.01f;
                    text += $" {id} {share:0.000}{(with.homingStrength > 0f ? $" alcance {with.homingRange:0.#}" : " não teleguia")};";
                }
                Check(right, $"nível {level} deve dar {wanted:0.000}:{text}");
                pilot.Note(InventoryText.Effect(new ModEffect(StatId.MagneticStrength, stats.Get(StatId.MagneticStrength))) + " | " + InventoryText.Effect(new ModEffect(StatId.MagneticRange, stats.Get(StatId.MagneticRange))));
            }
            pilot.Note(mod.description);
            foreach (string id in new[] { "reliquia_rei_gosma", "super_reliquia_ilha" }) Steady(stats, model, mod, id);
            yield return null;
        }
    }
}
