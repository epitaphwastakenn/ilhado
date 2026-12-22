using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6LUZ
    {
        static void RegisterProofs()
        {
            Mode("luzPrende", Grips);
            Mode("luzAberta", Outside);
            Mode("luzVitrine", Showcase);
            Mode("luzCarro", Headlights);
            Mode("luzLonge", Distant);
            Mode("luzVisita", Visit);
            Mode("luzFinal", Final);
        }

        static bool isBlind => SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;

        static IEnumerator Final()
        {
            yield return Rock(1);
            yield return Trunk(true);
            yield return Outside();
            yield return Distant();
        }

        static IEnumerator Grips()
        {
            AutoPilot5ST.FreezeEnemies();
            yield return Rock(5);
            yield return Trunk(false);
            yield return Fragile();
        }

        static IEnumerator Rock(int most)
        {
            var lamps = new List<BaseLight>();
            int walls = 0;
            foreach (CaveLayout cave in Game.terrain.caves)
            {
                if (cave.mouths.Count == 0 || walls >= most) continue;
                CaveMouth mouth = cave.mouths[0];
                var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                Vector3 feet = mouth.position - outward * 8f;
                feet.y = Game.terrain.GroundHeight(feet.x, feet.z, mouth.position.y);
                if (!Game.terrain.IsInsideCave(feet + Vector3.up)) continue;
                player.motor.Teleport(feet + Vector3.up * 0.2f, 0f);
                yield return new WaitForSeconds(0.6f);
                Vector3 eyes = player.eyePosition;
                for (int turn = 0; turn < 24; turn++)
                {
                    Vector3 way = Quaternion.Euler(0f, turn * 15f, 0f) * Vector3.forward;
                    if (!Physics.Raycast(eyes, way, out RaycastHit wall, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore) || !Game.terrain.IsCaveCollider(wall.collider) || Mathf.Abs(wall.normal.y) > 0.3f) continue;
                    walls++;
                    BaseLight lamp = Hang("tocha_parede", eyes, wall.point);
                    if (lamp == null) break;
                    lamps.Add(lamp);
                    if (isBlind) break;
                    yield return Night(true);
                    yield return Photo("rocha_" + lamps.Count, feet + Vector3.up * 0.1f, lamp.transform.position);
                    break;
                }
            }
            Check(walls > 0 && lamps.Count == walls, $"tochas presas em rocha de caverna: {lamps.Count} de {walls}");
            if (most > 1) yield return Remain(lamps, "rocha de caverna");
        }

        static IEnumerator Remain(List<BaseLight> lamps, string place)
        {
            if (lamps.Count == 0) yield break;
            yield return new WaitForSeconds(15f);
            int standing = 0;
            foreach (BaseLight lamp in lamps) if (lamp != null && lamp.isUsable) standing++;
            Check(standing == lamps.Count, $"{place}: {standing} de {lamps.Count} continuam no lugar depois de 15 s");
            var saves = new List<StructureSave>();
            foreach (StructureSave save in Game.building.CaptureStructures()) if (save.pieceId == "tocha_parede") saves.Add(JsonUtility.FromJson<StructureSave>(JsonUtility.ToJson(save)));
            foreach (BaseLight lamp in lamps) if (lamp != null) lamp.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.4f);
            Game.building.RestoreStructures(saves);
            yield return new WaitForSeconds(15f);
            int back = 0;
            foreach (StructurePiece piece in Game.building.structures) if (piece.lamp != null && piece.isAlive) back++;
            Check(back == saves.Count, $"{place}: {back} de {saves.Count} voltam do mundo salvo e ficam");
            foreach (StructurePiece piece in new List<StructurePiece>(Game.building.structures)) if (piece.lamp != null) piece.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Trunk(bool brief)
        {
            BaseLight lamp = null;
            ResourceNode tree = null;
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node == null || node.kind != ResourceKind.Wood || node.isDepleted) continue;
                Vector3 root = Ground(node.center);
                for (int turn = 0; turn < 8 && lamp == null; turn++)
                {
                    Vector3 way = Quaternion.Euler(0f, turn * 45f, 0f) * Vector3.forward;
                    Vector3 feet = Ground(root + way * 2.4f);
                    Vector3 eyes = feet + Vector3.up * 1.6f;
                    if (Mathf.Abs(feet.y - root.y) > 0.5f || !Physics.Raycast(eyes, -way, out RaycastHit trunk, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    if (trunk.collider.GetComponentInParent<ResourceNode>() != node || Mathf.Abs(trunk.normal.y) > 0.3f) continue;
                    player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
                    yield return new WaitForSeconds(0.5f);
                    lamp = Hang("tocha_parede", player.eyePosition, trunk.point);
                    tree = node;
                    if (lamp == null) break;
                    if (!isBlind) yield return Photo("tronco", feet + Vector3.up * 0.1f, lamp.transform.position);
                }
                if (tree != null) break;
            }
            Check(lamp != null, "tocha presa em tronco de árvore");
            if (lamp == null || brief) yield break;
            Vector3 place = lamp.transform.position;
            yield return new WaitForSeconds(14f);
            Check(lamp != null && lamp.isUsable, "tocha continua no tronco depois de 14 s");
            Game.resources.ServerFell(tree.nodeId, Vector3.forward);
            yield return new WaitForSeconds(9f);
            int dropped = 0;
            foreach (WorldItem item in WorldItem.all) if (item != null && Vector3.Distance(item.transform.position, place) < 5f && item.stack.Value.definition != null && item.stack.Value.definition.id == "tocha_parede") dropped++;
            Check(lamp == null && dropped == 1, $"árvore derrubada: tocha caiu={lamp == null}, itens no chão={dropped}");
        }

        static IEnumerator Fragile()
        {
            Vector3 site = AutoPilot4G.TestSite();
            player.motor.Teleport(Ground(site) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.6f);
            StructurePiece piece = Raise("braseiro", Ground(site + Vector3.forward * 2f), 0f);
            yield return new WaitForSeconds(0.3f);
            int shots = 0;
            while (piece != null && piece.isAlive && shots < 40)
            {
                shots++;
                piece.ApplyDamage(new DamageInfo(40f, piece.center, Vector3.forward, DamageSource.Bullet));
            }
            Check(shots == 7, $"braseiro de 250 de vida quebra com {shots} tiros de 40");
            yield return new WaitForSeconds(1f);
            StructurePiece lantern = Raise("poste_madeira", Ground(site + Vector3.forward * 2f), 0f);
            yield return new WaitForSeconds(0.3f);
            ushort item = Game.items.IndexOf("poste_madeira");
            int before = player.inventory.ServerCount(item);
            bool taken = Game.building.ServerDemolish(lantern, player, out string reason);
            Check(taken && player.inventory.ServerCount(item) == before + 1, $"recolher o poste devolve o item: {taken} {reason}");
        }

        static IEnumerator Outside()
        {
            Vector3 site = AutoPilot4G.TestSite();
            site.y = Level(site, 5f) + 0.14f;
            yield return Night(true);
            Box(site, 2, 2, "pedra", true);
            yield return Stand(site + new Vector3(0f, 0.05f, 0f), site + new Vector3(0f, 1.6f, 2f));
            for (int i = 0; i < 8; i++)
            {
                Vector3 side = Quaternion.Euler(0f, i / 2 * 90f, 0f) * new Vector3(-1.4f + i % 2 * 2.6f, 1.75f, 2.9f);
                Hang("tocha_parede", site + Vector3.up * 1.7f, site + side);
            }
            StructurePiece brazier = Raise("braseiro", Ground(site + new Vector3(-9.4f, 0f, 0.6f)), 0f);
            StructurePiece post = Raise("poste_madeira", Ground(site + new Vector3(0.4f, 0f, 9.2f)), 180f);
            yield return new WaitForSeconds(1.5f);
            yield return Photo("dentro_com_oito", site + new Vector3(2f, 0.05f, -2f), site + new Vector3(-2.4f, 0.8f, 1.6f));
            yield return Spill("braseiro e poste lá fora, oito tochas dentro, noite", site, brazier, post);
            foreach (StructurePiece piece in Game.building.structures) if (piece.pieceId == "tocha_parede") piece.lamp.lit.Value = false;
            yield return Night(false);
            yield return Stand(site + new Vector3(2f, 0.05f, -2f), site + new Vector3(-2.4f, 0.8f, 1.6f));
            yield return Spill("braseiro e poste lá fora, sala apagada, meio-dia", site, brazier, post);
            brazier.ServerDestroy(false);
            post.ServerDestroy(false);
            foreach (StructurePiece piece in Game.building.structures) if (piece.pieceId == "tocha_parede") piece.lamp.lit.Value = true;
            yield return Night(true);
            GraphicsPreset chosen = GraphicsOptions.current;
            foreach (GraphicsPreset preset in new[] { GraphicsPreset.Low, GraphicsPreset.High })
            {
                GraphicsOptions.Select(preset);
                yield return FromAfar(site, preset == GraphicsPreset.Low ? 47f : 88f, preset.ToString());
            }
            if (chosen != GraphicsPreset.Custom) GraphicsOptions.Select(chosen);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator FromAfar(Vector3 site, float away, string label)
        {
            player.motor.Teleport(Ground(site + new Vector3(0f, 0f, -away)) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(1.5f);
            yield return new WaitForEndOfFrame();
            var torches = new List<GameObject>();
            foreach (StructurePiece piece in Game.building.structures) if (piece.pieceId == "tocha_parede") torches.Add(piece.gameObject);
            Vector3 from = Ground(site + new Vector3(0f, 0f, -away)) + Vector3.up * 9f;
            byte[] lit = Take("longe_" + label, from, site, 14f);
            int holding = 0;
            foreach (GameObject torch in torches) if (torch.GetComponent<BaseLight>().lamp.GetComponent<LampShade>().isShadowed) holding++;
            foreach (GameObject torch in torches) torch.SetActive(false);
            byte[] dark = Take("longe_" + label + "_sem", from, site, 14f);
            foreach (GameObject torch in torches) torch.SetActive(true);
            float gain = Brighter(lit, dark, out float share);
            Check(share < 0.004f, $"casa fechada com {torches.Count} tochas vista a {away:0} m em {label}: luz que escapa {gain:0.000} em {share * 100f:0.00}% da tela, {holding} com sombra");
        }

        static IEnumerator Spill(string label, Vector3 site, params StructurePiece[] outside)
        {
            yield return new WaitForEndOfFrame();
            string name = label.Contains("noite") ? "sobra_noite" : "sobra_dia";
            Vector3 from = site + new Vector3(2.3f, 1.6f, -2.3f);
            Vector3 look = site + new Vector3(-2.2f, 0.5f, 1.8f);
            byte[] lit = Take(name + "_ligado", from, look, 72f);
            int holding = 0;
            foreach (StructurePiece piece in outside)
            {
                LampShade shade = piece.lamp.lamp.GetComponent<LampShade>();
                if (shade.isShadowed) holding++;
                pilot.Note($"{label}: {piece.pieceId} com sombra={shade.isShadowed} alcance {piece.lamp.lamp.range:0.0} de {shade.range:0.0}");
            }
            foreach (StructurePiece piece in outside) piece.gameObject.SetActive(false);
            byte[] dark = Take(name + "_sem", from, look, 72f);
            foreach (StructurePiece piece in outside) piece.gameObject.SetActive(true);
            float gain = Brighter(lit, dark, out float share);
            Check(share < 0.004f, $"{label}: luz de fora dentro da sala {gain:0.000} em {share * 100f:0.00}% da tela, {holding} de {outside.Length} com sombra");
        }

        static IEnumerator Hold(string id)
        {
            ushort item = Game.items.IndexOf(id);
            if (!player.inventory.model.TryFind(item, out _, out _)) player.inventory.ServerAdd(new ItemStack(item, 1));
            yield return new WaitForSeconds(0.4f);
            ushort[] bar = player.inventory.model.hotbar;
            for (int i = 0; i < bar.Length; i++) if (bar[i] == item) player.inventory.RequestSelectRpc((byte)(i + 1));
            yield return new WaitForSeconds(0.7f);
        }

        static IEnumerator Showcase()
        {
            AutoPilot5ST.FreezeEnemies();
            Vector3 site = AutoPilot4G.TestSite();
            site.y = Level(site, 7f) + 0.14f;
            yield return Night(false);
            var lamps = new List<BaseLight>();
            yield return Furnish(site, lamps);
            yield return Stand(site + new Vector3(-0.6f, 0.05f, 0.4f), site + new Vector3(-0.6f, 1f, 2f));
            lamps.Add(Hang("lampiao_mesa", site + new Vector3(-0.6f, 1.75f, 0.6f), site + new Vector3(-0.2f, 0.98f, 2.05f)));
            yield return Photo("mesa_bancada", site + new Vector3(-0.9f, 0.05f, 0.4f), site + new Vector3(-0.2f, 1f, 2.1f));
            yield return Stand(site + new Vector3(2.4f, 0.05f, 0.8f), site + new Vector3(3.9f, 1.6f, 2.3f));
            lamps.Add(Hang("lampiao_mesa", site + new Vector3(2.4f, 1.8f, 0.1f), site + new Vector3(3.8f, 0.9f, -0.2f)));
            yield return Photo("mesa_caixa_metal", site + new Vector3(2.3f, 0.05f, 0.9f), site + new Vector3(3.8f, 0.9f, -0.2f));
            yield return Hold("tocha_parede");
            yield return Photo("mao_parede_dia", site + new Vector3(-1.6f, 0.05f, 0.6f), site + new Vector3(-3.4f, 1.7f, 2.9f));
            yield return Photo("mao_no_chao", site + new Vector3(-1.6f, 0.05f, 0.2f), site + new Vector3(-2.2f, 0f, 1.4f));
            yield return Night(true);
            yield return Photo("mao_parede_noite", site + new Vector3(-1.6f, 0.05f, 0.6f), site + new Vector3(-3.4f, 1.7f, 2.9f));
            yield return Hold("lampiao_teto");
            yield return Photo("mao_teto", site + new Vector3(-0.4f, 0.05f, -1.4f), site + new Vector3(-1.4f, 3f, -1.6f) + Vector3.left * 1.2f);
            yield return Hold("lampiao_mesa");
            yield return Photo("mao_mesa", site + new Vector3(-2.6f, 0.05f, 0.2f), site + new Vector3(-3.7f, 0.5f, 1.8f));
            yield return Hold("poste_madeira");
            yield return Photo("mao_poste", Ground(site + new Vector3(2f, 0f, -8f)) + Vector3.up * 0.1f, Ground(site + new Vector3(3f, 0f, -5.2f)));
            yield return Hold("braseiro");
            yield return Photo("mao_braseiro", Ground(site + new Vector3(2f, 0f, -8f)) + Vector3.up * 0.1f, Ground(site + new Vector3(3f, 0f, -5.2f)));
            player.cameraRig.SetThirdPerson(true);
            yield return Photo("terceira_braseiro", Ground(site + new Vector3(-1.4f, 0f, -8.4f)) + Vector3.up * 0.1f, site + new Vector3(-1.4f, 1.2f, -3f));
            yield return Hold("tocha_parede");
            yield return Photo("terceira_tocha", Ground(site + new Vector3(-2.4f, 0f, -7.4f)) + Vector3.up * 0.1f, site + new Vector3(-1.4f, 1.2f, -3f));
            player.inventory.RequestSelectRpc(0);
            yield return Photo("terceira_sala", site + new Vector3(-0.2f, 0.05f, -1.2f), site + new Vector3(-3f, 1.2f, 2f));
            player.cameraRig.SetThirdPerson(false);
            yield return Photo("fora_janelas", Ground(site + new Vector3(1.4f, 0f, -9.5f)) + Vector3.up * 0.1f, site + new Vector3(0.4f, 1.4f, -3f));
            yield return Photo("fora_lado", Ground(site + new Vector3(-9f, 0f, -1f)) + Vector3.up * 0.1f, site + new Vector3(-4f, 1.4f, 0f));
            if (Game.ui == null) yield break;
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.4f);
            Game.ui.ShowTab(ScreenTab.Crafting);
            yield return new WaitForSeconds(0.5f);
            CraftingScreen crafting = Object.FindAnyObjectByType<CraftingScreen>();
            if (crafting != null) crafting.SetSearch("lampi");
            yield return new WaitForSeconds(0.7f);
            pilot.Shot("fabricar_lampiao");
            yield return new WaitForSeconds(0.3f);
            if (crafting != null) crafting.SetSearch("tocha");
            yield return new WaitForSeconds(0.7f);
            pilot.Shot("fabricar_tocha");
            yield return new WaitForSeconds(0.3f);
            Game.ui.CloseAll();
        }

        static IEnumerator Headlights()
        {
            AutoPilot5ST.FreezeEnemies();
            Vector3 site = AutoPilot4G.TestSite();
            site.y = Level(site, 7f) + 0.14f;
            yield return Night(true);
            Box(site, 3, 2, "madeira", false);
            Vector3 spot = Ground(site + new Vector3(1.4f, 0f, -11.5f));
            player.motor.Teleport(Ground(site + new Vector3(6f, 0f, -14f)) + Vector3.up * 0.1f, 0f);
            Vehicle car = VehicleSystem.instance != null ? VehicleSystem.instance.Spawn("carro", spot + Vector3.up * 0.3f, Quaternion.identity, Swatch.ClothRed) : null;
            if (car == null)
            {
                Check(false, "sem carro");
                yield break;
            }
            car.ServerSetup(car.maxHealth, car.tankLiters);
            car.lights.Value = true;
            yield return new WaitForSeconds(2.5f);
            yield return Photo("carro_lado", Ground(site + new Vector3(7.5f, 0f, -12f)) + Vector3.up * 0.1f, site + new Vector3(1.4f, 0.8f, -5f));
            yield return Photo("carro_atras", Ground(site + new Vector3(4f, 0f, -17f)) + Vector3.up * 0.1f, site + new Vector3(1f, 1f, -5f));
            yield return Photo("carro_frente", Ground(site + new Vector3(4.2f, 0f, -5f)) + Vector3.up * 0.1f, car.transform.position + Vector3.up * 0.7f);
            yield return Photo("carro_de_dentro", site + new Vector3(1f, 0.05f, 2f), site + new Vector3(0.4f, 1.1f, -3f));
            yield return new WaitForEndOfFrame();
            Vector3 from = site + new Vector3(2.4f, 1.6f, 2.2f);
            Vector3 look = site + new Vector3(4f, 0.4f, 1.4f);
            var beams = new List<GameObject>();
            foreach (Light beam in car.headlights) if (beam != null) beams.Add(beam.gameObject);
            byte[] lit = Take("carro_parede_agora", from, look, 70f);
            Plain(true);
            byte[] before = Take("carro_parede_antes", from, look, 70f, false);
            foreach (GameObject beam in beams) beam.SetActive(false);
            byte[] dark = Take("carro_parede_apagado", from, look, 70f, false);
            foreach (GameObject beam in beams) beam.SetActive(true);
            Plain(false);
            float now = Brighter(lit, dark, out float nowShare);
            float old = Brighter(before, dark, out float oldShare);
            pilot.Note($"farol do carro no canto fechado da casa: agora {now:0.000} em {nowShare * 100f:0.00}% da tela, sem sombra {old:0.000} em {oldShare * 100f:0.0}%");
            player.motor.Teleport(car.transform.TransformPoint(new Vector3(-1.9f, 0.2f, 0.2f)), car.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(0.5f);
            car.Interact(player);
            yield return new WaitForSeconds(1.6f);
            if (!car.lights.Value) car.lights.Value = true;
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("carro_dirigindo_a");
            yield return null;
            player.cameraRig.SetThirdPerson(!player.cameraRig.isThirdPerson);
            yield return new WaitForSeconds(1f);
            pilot.Shot("carro_dirigindo_b");
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Distant()
        {
            yield return Night(true);
            PoiLamp tower = null;
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>(FindObjectsInactive.Exclude)) if (lamp.spinner != null) tower = lamp;
            if (tower == null)
            {
                Check(false, "sem farol neste mapa");
                yield break;
            }
            Vector3 foot = Ground(tower.transform.position);
            Vector3 inland = Vector3.ProjectOnPlane(-foot, Vector3.up).normalized;
            LampShade[] beams = tower.GetComponentsInChildren<LampShade>();
            foreach (float away in new[] { 90f, 150f })
            {
                Vector3 spot = Ground(foot + inland * away);
                yield return Stand(spot + Vector3.up * 0.1f, foot + Vector3.up * 6f);
                float shortest = float.MaxValue;
                foreach (LampShade beam in beams) shortest = Mathf.Min(shortest, beam.target.range);
                Check(shortest > 60f, $"farol visto a {away:0} m: alcance do feixe {shortest:0.0} de {beams[0].range:0.0}");
                yield return new WaitForEndOfFrame();
                for (int i = 0; i < 3; i++)
                {
                    Take($"farol_{away:0}_{i}", spot + Vector3.up * 16f, foot + Vector3.up * 5f, 45f);
                    yield return new WaitForSeconds(0.7f);
                    yield return new WaitForEndOfFrame();
                }
            }
        }
    }
}
