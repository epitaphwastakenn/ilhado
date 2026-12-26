using System;
using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot76COSMBASE
    {
        static readonly string[] gear = { "capacete", "jaqueta", "calca_cargo", "colete_tatico", "mochila_viagem", "mascara_gas" };

        public static void Register()
        {
            AutoPilot.RegisterMode("cosmeticosRegras", (pilot, player, t) => { if (t > 1f && pilot.Once("cosmeticosRegras")) pilot.StartCoroutine(Rules(pilot, player)); });
            AutoPilot.RegisterMode("cosmeticosFotos", (pilot, player, t) => { if (t > 1f && pilot.Once("cosmeticosFotos")) pilot.StartCoroutine(Photos(pilot, player)); });
            AutoPilot.RegisterMode("cosmeticosJuntos", (pilot, player, t) => { if (t > 1f && pilot.Once("cosmeticosJuntos")) pilot.StartCoroutine(Together(pilot, player)); });
            AutoPilot.RegisterMode("cosmeticosDupla", (pilot, player, t) => { if (t > 1f && pilot.Once("cosmeticosDupla")) pilot.StartCoroutine(Pair(pilot, player)); });
            AutoPilot.ShareMode("cosmeticosDupla");
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static CharacterProfile Dressed(int variant, int effect, int body = 0)
        {
            CharacterProfile profile = CharacterProfile.Default();
            profile[Trait.Body] = (byte)body;
            foreach (CosmeticSlot slot in Cosmetics.shown) profile[Cosmetics.TraitOf(slot)] = (byte)variant;
            foreach (CosmeticSlot slot in Cosmetics.rigid) profile[Cosmetics.EffectOf(slot)] = (byte)effect;
            return profile;
        }

        static void WearGear(PlayerAgent player)
        {
            foreach (string id in gear)
            {
                ItemDefinition item = Game.items.Find(id);
                player.inventory.model.equipment[(int)ItemRules.SlotFor(item.clothingSlot)] = Game.items.Create(id, 1);
            }
            player.inventory.ServerRestore(player.inventory.ServerCapture());
        }

        static string Worth(PlayerAgent player)
        {
            InventoryModel model = player.inventory.model;
            string text = "proteção " + model.armor;
            for (InventoryPage page = InventoryPage.Shirt; page <= InventoryPage.Backpack; page++) text += " " + page + " " + model.Page(page).width + "x" + model.Page(page).height;
            return text + (GasMask.TryWorn(player, out _) ? " com máscara de gás" : " sem máscara de gás");
        }

        static IEnumerator Settle(PlayerAgent player, CharacterProfile wanted)
        {
            float until = Time.realtimeSinceStartup + 8f;
            while (Time.realtimeSinceStartup < until && !(player.model.profile.Equals(wanted) && player.model.lookReady && !player.model.lookBusy)) yield return null;
            yield return null;
        }

        static IEnumerator Send(PlayerAgent player, CharacterProfile wanted)
        {
            GameSettings.profile = wanted;
            player.SubmitProfile();
            yield return Settle(player, wanted);
        }

        static void CheckFormat(AutoPilot pilot)
        {
            var random = new System.Random(76);
            int wrong = 0;
            int turned = 0;
            int longest = 0;
            for (int i = 0; i < 3000; i++)
            {
                CharacterProfile old = CharacterProfile.RandomStyle(random);
                old[Trait.Silhouette] = CharacterSilhouette.masculine;
                var bytes = new byte[(int)Trait.Voice + 2];
                bytes[0] = CharacterProfile.outfitVersion;
                for (int k = 0; k <= (int)Trait.Voice; k++) bytes[k + 1] = old[(Trait)k];
                if (!CharacterProfile.TryDecode(Convert.ToBase64String(bytes), out CharacterProfile read) || !read.Equals(old) || Cosmetics.Any(read) || read[Trait.CosmeticsOff] != 0) wrong++;
                CharacterProfile full = CharacterCatalog.KeepCosmetics(Dressed(1 + random.Next(10), random.Next(7)), old);
                full[Trait.CosmeticsOff] = (byte)random.Next(256);
                foreach (CosmeticSlot slot in Cosmetics.shown) if (Cosmetics.IsCloth(slot)) full[Cosmetics.ColorOf(slot)] = (byte)random.Next(23);
                longest = Mathf.Max(longest, full.Encode().Length);
                if (!CharacterProfile.TryDecode(full.Encode(), out CharacterProfile back) || !back.Equals(full)) turned++;
            }
            Check(pilot, wrong == 0, $"3000 perfis no texto da 0.7.5 abrem iguais e sem cosmético ({wrong} errados)");
            Check(pilot, turned == 0, $"3000 perfis com cosméticos salvos e lidos iguais ({turned} errados)");
            Check(pilot, longest <= 128, $"texto do perfil cabe no limite ({longest} de 128)");
            CheckMigration(pilot);
        }

        static CharacterProfile Old(int outfit, int hair, int off)
        {
            CharacterProfile old = CharacterProfile.Default();
            old[Trait.CosmeticTop] = (byte)outfit;
            old[Trait.CosmeticHair] = (byte)hair;
            old[Trait.CosmeticHat] = 3;
            old[Trait.CosmeticsOff] = (byte)off;
            var bytes = new byte[(int)Trait.CosmeticsOff + 2];
            bytes[0] = CharacterProfile.outfitVersion;
            for (int k = 0; k <= (int)Trait.CosmeticsOff; k++) bytes[k + 1] = old[(Trait)k];
            return CharacterProfile.TryDecode(Convert.ToBase64String(bytes), out CharacterProfile read) ? read : default;
        }

        static void CheckMigration(AutoPilot pilot)
        {
            int[] expected = { 0, 1011, 2022, 3033, 144, 4055, 5266, 377, 6080, 7498, 8509 };
            int wrong = 0;
            for (int i = 1; i <= 10; i++)
            {
                CharacterProfile on = Old(i, i, 0);
                CharacterProfile off = Old(i, i, 3);
                int pants = on[Trait.CosmeticPants];
                int code = on[Trait.CosmeticTop] * 1000 + on[Trait.CosmeticJacket] * 100 + (pants % 10) * 10 + on[Trait.CosmeticShoes];
                bool ok = code == expected[i] && on[Trait.CosmeticHat] == 3 && on[Trait.Hair] == 31 + i && on[Trait.CosmeticHair] == 0 && on[Trait.CosmeticsOff] == 0;
                foreach (CosmeticSlot slot in Cosmetics.shown) ok &= !Cosmetics.IsCloth(slot) || Cosmetics.Worn(off, slot) == 0;
                ok &= off[Trait.CosmeticPants] == pants && off[Trait.Hair] == 1 && Cosmetics.Worn(off, CosmeticSlot.Hat) == 3;
                if (!ok) wrong++;
            }
            Check(pilot, wrong == 0 && Old(10, 0, 0)[Trait.CosmeticPants] == 10, $"trajes e cabelos especiais da 0.7.6 viram peças e cortes, ligados e desligados ({wrong} errados)");
        }

        static bool There(CosmeticSlot slot, int i) => Cosmetics.IsCloth(slot) ? CharacterLibrary.Has(CharacterCover.GroupOf(slot), i) : CosmeticLibrary.Has(slot, i);

        static void CheckCover(AutoPilot pilot)
        {
            CharacterWear real = CharacterWear.None();
            real.shirt = 2;
            real.pants = 2;
            real.vest = 1;
            real.hat = 3;
            real.backpack = 2;
            real.mask = 1;
            real.glasses = 1;
            int wrong = 0;
            int missing = 0;
            for (int i = 1; i <= 10; i++)
            {
                foreach (CosmeticSlot slot in Cosmetics.shown)
                {
                    CharacterProfile profile = CharacterProfile.Default();
                    profile[Cosmetics.TraitOf(slot)] = (byte)i;
                    CharacterWear seen = CharacterCover.Over(profile, real);
                    bool there = There(slot, i);
                    if (!there) missing++;
                    bool ok = seen.mask == 1 && seen.glasses == 1;
                    ok &= (seen.vest == -1) == (there && (slot == CosmeticSlot.Top || slot == CosmeticSlot.Jacket));
                    ok &= (seen.shirt == -1) == (there && slot == CosmeticSlot.Top);
                    ok &= (seen.pants == -1) == (there && slot == CosmeticSlot.Pants);
                    ok &= (seen.shoes == -1) == (there && slot == CosmeticSlot.Shoes);
                    ok &= seen.hat == (there && slot == CosmeticSlot.Hat ? -1 : 3);
                    ok &= seen.backpack == (there && slot == CosmeticSlot.Back ? -1 : 2);
                    CharacterWear off = CharacterCover.Over(Cosmetics.Switched(profile, slot, false), real);
                    ok &= off.hat == 3 && off.backpack == 2 && off.shirt == 2 && off.pants == 2 && off.shoes == 2 && off.vest == 1;
                    if (!ok) wrong++;
                }
            }
            Check(pilot, wrong == 0, $"cada cosmético cobre só o próprio espaço e desligado volta a roupa real ({wrong} errados, {missing} peças ainda sem malha)");
        }

        static IEnumerator Rules(AutoPilot pilot, PlayerAgent player)
        {
            AutoPilot77SISTEMA.LoadPieces();
            _ = CosmeticLibrary.instance;
            CheckFormat(pilot);
            CheckCover(pilot);
            WearGear(player);
            yield return new WaitForSeconds(1f);
            string before = Worth(player);
            pilot.Note("      equipado: " + before);
            Check(pilot, player.inventory.model.armor > 0f && player.inventory.model.Page(InventoryPage.Backpack).width > 0 && player.inventory.model.Page(InventoryPage.Vest).width > 0, "itens reais dão proteção e espaço");
            Check(pilot, player.model.CurrentWear().hat >= 0 && player.model.CurrentWear().mask == 1, "boneco veste os itens reais");
            for (int i = 1; i <= 10; i++)
            {
                CharacterProfile wanted = Dressed(i, 1 + i % 6, i % 7);
                yield return Send(player, wanted);
                bool same = Worth(player) == before;
                bool bodies = true;
                int draws = 0;
                foreach (CosmeticSlot slot in Cosmetics.rigid)
                {
                    MeshRenderer body = player.model.CosmeticBody(slot);
                    bodies &= There(slot, i) == (body != null && body.enabled);
                    if (body != null) draws += body.sharedMaterials.Length;
                }
                Check(pilot, same && bodies && draws <= 4 && player.model.profile.Equals(wanted) && player.model.CurrentWear().mask == 1, $"combinação {i}: item real continua valendo, {draws} desenhos a mais");
            }
            player.model.SetFirstPersonMode(true);
            yield return new WaitForSeconds(0.4f);
            MeshRenderer hat = player.model.CosmeticBody(CosmeticSlot.Hat);
            if (hat != null) Check(pilot, !player.model.glowShown && hat.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly, "primeira pessoa: só sombra e sem efeito");
            player.model.SetFirstPersonMode(false);
            yield return new WaitForSeconds(0.4f);
            GameObject glow = player.model.CosmeticGlow(CosmeticSlot.Hat);
            if (glow != null) Check(pilot, player.model.glowShown && glow.activeSelf, "terceira pessoa: efeito aparece");
            player.model.SetDead(true);
            yield return new WaitForSeconds(0.8f);
            Check(pilot, !player.model.glowShown && (hat == null || hat.enabled), "morto: peça fica no corpo e o efeito apaga");
            player.model.SetDead(false);
            yield return Reach(pilot, player);
            foreach (CosmeticSlot slot in Cosmetics.shown)
            {
                player.SwitchCosmetic(slot, false);
                bool guess = Cosmetics.IsOff(player.shownProfile, slot);
                yield return new WaitForSeconds(0.5f);
                Check(pilot, guess && Cosmetics.IsOff(player.profile.Value, slot) && Cosmetics.IsOff(GameSettings.profile, slot) && player.profile.Value[Cosmetics.TraitOf(slot)] == 10, $"desligar {slot} vale na hora, no anfitrião e fica salvo");
            }
            yield return Settle(player, player.profile.Value);
            bool clean = true;
            foreach (CosmeticSlot slot in Cosmetics.rigid) clean &= player.model.CosmeticBody(slot) == null;
            Check(pilot, clean && Worth(player) == before, "tudo desligado: nenhuma peça no boneco e item real igual");
            for (int i = 0; i < 12; i++) player.SwitchCosmetic(CosmeticSlot.Hat, i % 2 == 0);
            player.SwitchCosmetic(CosmeticSlot.Hat, true);
            yield return new WaitForSeconds(1f);
            Check(pilot, !Cosmetics.IsOff(player.profile.Value, CosmeticSlot.Hat), "cliques rápidos terminam no último pedido");
            CharacterProfile.TryDecode(GameSettings.profile.Encode(), out CharacterProfile again);
            yield return Send(player, again);
            Check(pilot, player.profile.Value.Equals(again) && again[Trait.CosmeticsOff] == 251, "o perfil salvo, enviado de novo, mantém ligados e desligados");
            pilot.Leave();
        }

        static IEnumerator Reach(AutoPilot pilot, PlayerAgent player)
        {
            Transform eye = player.cameraRig.worldCamera.transform;
            GameObject doll = UnityEngine.Object.Instantiate(Game.ui.previewPrefab, eye.position + eye.forward * 20f, Quaternion.identity);
            CharacterModel model = doll.GetComponentInChildren<CharacterModel>(true);
            model.ApplyProfile(Dressed(2, 1));
            yield return new WaitForSeconds(2f);
            bool near = model.glowShown;
            doll.transform.position = eye.position + eye.forward * 60f;
            yield return new WaitForSeconds(1.5f);
            Check(pilot, near && !model.glowShown, "efeito aparece a 20 m e apaga a 60 m");
            UnityEngine.Object.Destroy(doll);
        }

        static IEnumerator Ready(CharacterCreator creator)
        {
            float until = Time.realtimeSinceStartup + 12f;
            yield return null;
            while (Time.realtimeSinceStartup < until && (creator.isBusy || !creator.CardFor(1).hasPicture)) yield return null;
            yield return new WaitForSeconds(0.9f);
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            AutoPilot77SISTEMA.LoadPieces();
            CharacterCreator creator = Game.ui.creator;
            creator.Open();
            creator.ShowSection(creator.sections.Length - 1);
            CatalogTab[] tabs = creator.sections[creator.sections.Length - 1].tabs;
            for (int i = 0; i < tabs.Length; i++)
            {
                creator.OpenTab(i);
                creator.Choose(tabs[i].main, 1 + i);
                if (tabs[i].colors.Length > 0 && i != 1) creator.Choose(tabs[i].colors[0], 5 + i * 3);
                if (tabs[i].hasExtra) creator.Choose(tabs[i].extra, 1 + i);
                yield return Ready(creator);
                pilot.Shot("editor_" + i);
            }
            creator.Combine();
            yield return Ready(creator);
            pilot.Shot("editor_combinar");
            CharacterProfile chosen = creator.current;
            creator.Randomize();
            Check(pilot, CharacterCatalog.KeepCosmetics(creator.current, chosen).Equals(chosen), "aleatório não mexe nos cosméticos");
            creator.Undo();
            creator.ShowSection(3);
            yield return Ready(creator);
            pilot.Shot("editor_cabelo_comum");
            creator.Save();
            WearGear(player);
            player.SubmitProfile();
            yield return Settle(player, GameSettings.profile);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(1f);
            pilot.Shot("inventario_fechado");
            CosmeticsPanel panel = UnityEngine.Object.FindAnyObjectByType<CosmeticsPanel>();
            panel.Open(true);
            yield return new WaitForSeconds(1f);
            pilot.Shot("inventario_aberto");
            panel.RowFor(CosmeticSlot.Top).onClick.Invoke();
            panel.RowFor(CosmeticSlot.Hat).onClick.Invoke();
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("inventario_desligado");
            Check(pilot, Cosmetics.Worn(player.profile.Value, CosmeticSlot.Hat) == 0 && Cosmetics.Worn(player.profile.Value, CosmeticSlot.Top) == 0, "botões do inventário desligam camisa e chapéu");
            Game.ui.CloseAll();
            pilot.Leave();
        }

        static CharacterProfile Mixed(int outfit, int hair, int hat, int back, int waist, int effect, int body = 0)
        {
            CharacterProfile look = Dressed(0, effect, body);
            look[Trait.CosmeticTop] = (byte)outfit;
            look[Trait.CosmeticHair] = (byte)hair;
            look[Trait.CosmeticHat] = (byte)hat;
            look[Trait.CosmeticBack] = (byte)back;
            look[Trait.CosmeticWaist] = (byte)waist;
            CosmeticMigration.Apply(ref look);
            return look;
        }

        static int Step(int value) => value % 10 + 1;

        static CharacterProfile Complete(int i) => Mixed(1 + i, Step(i * 3), i % 3 == 2 ? 0 : Step(i * 7), Step(i + 4), Step(i * 3 + 6), 1 + i % 6, i % 7);

        static IEnumerator Together(AutoPilot pilot, PlayerAgent player)
        {
            yield return Lineup(pilot, player, "completos", 0f, Complete);
            yield return Lineup(pilot, player, "completos_correndo", 6f, Complete);
            yield return Lineup(pilot, player, "completos_deitados", 0f, Complete, true);
            yield return Lineup(pilot, player, "sobretudo", 0f, i => Mixed(6, 10, 0, 1 + i, 0, 0));
            yield return Lineup(pilot, player, "samurai", 0f, i => Mixed(0, i % 2 == 0 ? 0 : 1 + i, 9, 1 + i, 0, 0));
            yield return Lineup(pilot, player, "samurai_deitado", 0f, i => Mixed(0, 0, 9, 1 + i, 0, 0), true);
            yield return Lineup(pilot, player, "cabelos", 0f, i => Mixed(0, 1 + i, 0, Step(i * 3 + 1), 0, 0));
            yield return Lineup(pilot, player, "cabelos_correndo", 6f, i => Mixed(0, 1 + i, 0, Step(i * 3 + 1), 0, 0));
            yield return Lineup(pilot, player, "raios_cintura", 0f, i => Mixed(0, 0, 0, 0, 1 + i, 4));
            yield return Lineup(pilot, player, "sombras_cintura", 0f, i => Mixed(0, 0, 0, 0, 1 + i, 5));
            foreach (CosmeticSlot slot in new[] { CosmeticSlot.Hat, CosmeticSlot.Back })
            {
                for (int i = 0; i < 2; i++)
                {
                    int shift = i * 5;
                    yield return Lineup(pilot, player, "gola_" + slot + i, 0f, k => Mixed(6, 1 + (k + shift) % 10, slot == CosmeticSlot.Hat ? 1 + k : 0, slot == CosmeticSlot.Back ? 1 + k : 0, 0, 0));
                }
            }
            yield return Drive(pilot, player);
            pilot.Leave();
        }

        static IEnumerator Drive(AutoPilot pilot, PlayerAgent player)
        {
            player.cameraRig.SetThirdPerson(false);
            player.inventory.model.equipment[(int)EquipSlot.Primary] = Game.items.Create("fuzil_ak", 1);
            player.inventory.ServerRestore(player.inventory.ServerCapture());
            player.inventory.ServerSelect(1);
            yield return new WaitForSeconds(0.6f);
            foreach (int outfit in new[] { 5, 6, 9 })
            {
                yield return Send(player, Mixed(outfit, 0, 1, 2, 1, 1));
                yield return new WaitForSeconds(0.8f);
                pilot.Shot("primeira_pessoa_" + outfit);
            }
            player.vitals.godMode = true;
            Vector3 spot = player.transform.position + player.transform.forward * 5f;
            spot.y = Mathf.Max(Game.terrain.GetHeight(spot.x, spot.z), 0f) + 0.3f;
            foreach (string kind in new[] { "jipe", "carro" })
            {
                Vehicle vehicle = VehicleSystem.instance.Spawn(kind, spot, Quaternion.identity, Swatch.ClothRed);
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                yield return new WaitForSeconds(1.5f);
                player.seat.ServerEnter(vehicle, 0);
                yield return new WaitForSeconds(1.2f);
                Check(pilot, player.seat.isSeated, "sentado em " + kind);
                foreach (int back in new[] { 2, 7, 9 })
                {
                    yield return Send(player, Mixed(3, 6, 0, back, 1, 1));
                    yield return new WaitForSeconds(0.6f);
                    if (back == 9) pilot.Shot(kind + "_dentro");
                    player.model.SetFirstPersonMode(false);
                    player.model.SetHeadless(false);
                    yield return new WaitForSeconds(0.3f);
                    Transform body = vehicle.transform;
                    pilot.DroneShot(kind + "_" + back, body.TransformPoint(new Vector3(-3f, 2.3f, -1.8f)), body.TransformPoint(new Vector3(0f, 1.1f, 0f)), 45f, 400f);
                }
                player.seat.ServerLeaveTo(spot + Vector3.right * 4f, 0f);
                yield return new WaitForSeconds(1f);
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
        }

        static IEnumerator Lineup(AutoPilot pilot, PlayerAgent player, string name, float speed, Func<int, CharacterProfile> look, bool prone = false)
        {
            const int count = 10;
            Vector3 middle = player.transform.position + Vector3.up * 40f;
            var stands = new Transform[count];
            var dolls = new CharacterModel[count];
            for (int i = 0; i < count; i++)
            {
                stands[i] = new GameObject("Boneco" + i).transform;
                stands[i].position = middle + new Vector3((i % 5 - 2f) * 1.35f, i < 5 ? 0f : 20f, 0f);
                dolls[i] = UnityEngine.Object.Instantiate(Game.ui.previewPrefab, stands[i]).GetComponentInChildren<CharacterModel>(true);
                dolls[i].closeUp = true;
                dolls[i].autoAnimate = false;
                dolls[i].rushLook = true;
                dolls[i].prone = prone;
                dolls[i].groundNormal = Vector3.up;
                dolls[i].ApplyProfile(look(i));
                CharacterStage.Dress(dolls[i], new[] { "camiseta", "calca_jeans" });
            }
            float least = Time.time + 1.8f;
            for (float until = Time.time + 8f; Time.time < until && (Time.time < least || Array.Exists(dolls, doll => !doll.lookReady || doll.lookBusy));)
            {
                for (int i = 0; i < count; i++) dolls[i].Animate(Vector3.forward * speed, true, false, speed > 5f, false, 0f, Time.deltaTime);
                yield return null;
            }
            for (int row = 0; row < 2; row++)
            {
                Vector3 center = middle + Vector3.up * (row * 20f + (prone ? 0.3f : 1f));
                float up = prone ? 2.2f : 0.5f;
                pilot.DroneShot(name + "_frente" + row, center + new Vector3(1.5f, up, 5.6f), center, 42f, 400f);
                pilot.DroneShot(name + "_costas" + row, center + new Vector3(1.5f, up, -5.6f), center, 42f, 400f);
            }
            for (int i = 0; i < count; i++) UnityEngine.Object.Destroy(stands[i].gameObject);
            yield return null;
        }

        static IEnumerator Pair(AutoPilot pilot, PlayerAgent player)
        {
            bool host = Game.isServer;
            CharacterProfile mine = Dressed(host ? 3 : 7, host ? 2 : 5);
            mine[Trait.JacketColor] = (byte)(host ? 5 : 9);
            mine[Trait.Hair] = (byte)(host ? 38 : 40);
            GameSettings.profile = mine;
            player.SubmitProfile();
            PlayerAgent other = null;
            float until = Time.realtimeSinceStartup + 50f;
            while (Time.realtimeSinceStartup < until && other == null)
            {
                foreach (PlayerAgent one in Game.players) if (one != player && Cosmetics.Any(one.profile.Value)) other = one;
                yield return new WaitForSeconds(0.2f);
            }
            Check(pilot, other != null, "outro jogador chegou de cosmético");
            if (other == null) yield break;
            int theirs = host ? 7 : 3;
            yield return new WaitForSeconds(3f);
            Check(pilot, other.profile.Value[Trait.CosmeticHat] == theirs && other.profile.Value[Trait.HatEffect] == (host ? 5 : 2) && other.profile.Value[Trait.JacketColor] == (host ? 9 : 5) && other.profile.Value[Trait.CosmeticChest] == theirs && other.profile.Value[Trait.Hair] == (host ? 40 : 38) && player.profile.Value.Equals(mine), "vejo as peças e o efeito do outro");
            yield return new WaitForSeconds(2f);
            player.SwitchCosmetic(CosmeticSlot.Hat, false);
            player.SwitchCosmetic(CosmeticSlot.Back, false);
            player.SwitchCosmetic(CosmeticSlot.Chest, false);
            yield return new WaitForSeconds(5f);
            CharacterProfile seen = other.model.profile;
            Check(pilot, Cosmetics.Worn(seen, CosmeticSlot.Hat) == 0 && Cosmetics.Worn(seen, CosmeticSlot.Back) == 0 && Cosmetics.Worn(seen, CosmeticSlot.Chest) == 0 && Cosmetics.Worn(seen, CosmeticSlot.Jacket) == theirs && Cosmetics.Worn(seen, CosmeticSlot.Waist) == theirs, "chapéu, costas e peito do outro sumiram para mim, cintura e jaqueta ficaram");
            Check(pilot, player.profile.Value[Trait.CosmeticsOff] == 14, "o anfitrião aceitou o meu desligar");
            yield return new WaitForSeconds(5f);
            player.SwitchCosmetic(CosmeticSlot.Hat, true);
            yield return new WaitForSeconds(4f);
            Check(pilot, Cosmetics.Worn(other.model.profile, CosmeticSlot.Hat) == theirs, "ligar de novo aparece para o outro");
            yield return new WaitForSeconds(host ? 8f : 2f);
            pilot.Leave();
        }
    }
}
