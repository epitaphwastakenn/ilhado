using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class PropExhibit
    {
        public string name;
        public bool indoor;
        public System.Action<PoiBuild> build;
    }

    public static class PoiShowcaseProps
    {
        static readonly Vector3 zero = Vector3.zero;

        public static void Fill(List<PropExhibit> list, Biome biome)
        {
            Bedroom(list);
            Kitchen(list);
            Living(list);
            Commerce(list);
            Church(list);
            Service(list);
            Work(list);
            Street(list);
            Yard(list);
            Camp(list);
            Farm(list);
            Structures(list);
            Vehicles(list);
        }

        static void Indoor(List<PropExhibit> list, string name, System.Action<PoiBuild> build) => list.Add(new PropExhibit { name = name, indoor = true, build = build });

        static void Outdoor(List<PropExhibit> list, string name, System.Action<PoiBuild> build) => list.Add(new PropExhibit { name = name, build = build });

        static void Bedroom(List<PropExhibit> list)
        {
            Indoor(list, "cama_casal", b => PoiFurniture.Bed(b, zero, 0f, 1.45f, Swatch.ClothBlue, Swatch.WoodLight));
            Indoor(list, "cama_solteiro", b => PoiFurniture.Bed(b, zero, 0f, 0.95f, Swatch.ClothRed, Swatch.WoodDark));
            Indoor(list, "beliche", b =>
            {
                PoiFurniture.BunkBed(b, zero, 0f, Swatch.ClothKhaki);
                PoiFurniture.Footlocker(b, new Vector3(0f, 0f, 1.3f), 0f);
            });
            Indoor(list, "criado", b => PoiFurniture.Nightstand(b, zero, 0f, Swatch.WoodLight));
            Indoor(list, "guarda_roupa", b => PoiFurniture.Wardrobe(b, zero, 0f, Swatch.WoodLight));
            Indoor(list, "comoda", b => PoiFurniture.Dresser(b, zero, 0f, Swatch.PlankLight));
            Indoor(list, "bau", b => PoiFurniture.Chest(b, zero, 0f));
            Indoor(list, "catre", b => PoiFurniture.Cot(b, zero, 0f));
        }

        static void Kitchen(List<PropExhibit> list)
        {
            Indoor(list, "bancada_cozinha", b => PoiFurniture.KitchenCounter(b, zero, 0f, 2.4f, Swatch.PlasterCream, b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.FloorTile));
            Indoor(list, "bancada_pequena", b => PoiFurniture.KitchenCounter(b, zero, 0f, 1.2f, Swatch.AdobeLight, Swatch.FloorTile));
            Indoor(list, "fogao", b => PoiFurniture.Stove(b, zero, 0f));
            Indoor(list, "fogareiro", b => PoiFurniture.WoodStove(b, zero, 0f, 2.6f, -1));
            Indoor(list, "geladeira", b => PoiFurniture.Fridge(b, zero, 0f));
            Indoor(list, "armario_cozinha", b => PoiFurniture.Shelf(b, zero, 0f, 1.0f, 1.8f, 0.42f, Swatch.WoodLight, true));
            Indoor(list, "mesa_jantar", b => PoiFurniture.Table(b, zero, 0f, 1.4f, 0.8f, Swatch.WoodLight, 4));
            Indoor(list, "mesa_bar", b => PoiFurniture.Table(b, zero, 0f, 0.9f, 0.9f, Swatch.WoodDark, 2));
            Indoor(list, "cadeira", b => PoiFurniture.Chair(b, zero, 0f, Swatch.PlankLight));
        }

        static void Living(List<PropExhibit> list)
        {
            Indoor(list, "sofa", b => PoiFurniture.Sofa(b, zero, 0f, 2.0f, Swatch.ClothBlue));
            Indoor(list, "poltrona", b => PoiFurniture.Sofa(b, zero, 0f, 0.92f, Swatch.ClothGreen));
            Indoor(list, "mesinha", b => PoiFurniture.CoffeeTable(b, zero, 0f, Swatch.WoodLight));
            Indoor(list, "televisao", b => PoiFurniture.TvStand(b, zero, 0f));
            Indoor(list, "lareira", b => PoiFurniture.Fireplace(b, zero, 0f, b.biome == Biome.Tundra ? Swatch.StoneBlockDark : Swatch.Brick));
            Indoor(list, "livros", b => PoiFurniture.Books(b, zero, 0f, 1.0f, 1.9f));
            Indoor(list, "tapete", b => PoiFurniture.Rug(b, zero, 0f, 2.4f, 1.7f, Swatch.ClothRed, Swatch.Canvas));
            Indoor(list, "planta", b => PoiFurniture.Plant(b, zero, 1f));
            Indoor(list, "luminaria", b => PoiFurniture.FloorLamp(b, zero));
            Indoor(list, "quadros", b =>
            {
                for (int i = 0; i < 6; i++) PoiFurniture.Picture(b, new Vector3(-1.5f + i % 3 * 1.1f, i < 3 ? 2.15f : 1.3f, 0f), 0f, 0.5f + i % 3 * 0.12f, 0.45f + i % 2 * 0.15f);
            });
            Indoor(list, "piano", b => PoiFurniture.Piano(b, zero, 0f));
        }

        static void Commerce(List<PropExhibit> list)
        {
            Indoor(list, "balcao_loja", b => PoiFurniture.ShopCounter(b, zero, 0f, 2.4f, Swatch.ClothRed));
            Indoor(list, "prateleira_loja", b => PoiFurniture.Shelf(b, zero, 0f, 1.2f, 1.8f, 0.42f, Swatch.MetalLight, true));
            Indoor(list, "prateleira_estoque", b => PoiFurniture.Shelf(b, zero, 0f, 1.2f, 1.8f, 0.42f, Swatch.WoodDark, true));
            Indoor(list, "gondola", b => PoiFurniture.Gondola(b, zero, 0f, 2.0f));
            Indoor(list, "geladeira_loja", b => PoiFurniture.Cooler(b, zero, 0f));
            Indoor(list, "bar", b => PoiFurniture.BarSet(b, zero, 0f, 4.4f, 4));
            Indoor(list, "banqueta", b => PoiFurniture.Stool(b, zero, Swatch.Leather));
        }

        static void Church(List<PropExhibit> list)
        {
            Indoor(list, "banco_igreja", b => PoiFurniture.Pew(b, zero, 0f, 2.6f, Swatch.WoodLight));
            Indoor(list, "altar", b => PoiFurniture.Altar(b, zero, 0f, Swatch.StoneBlock));
            Indoor(list, "atril", b => PoiFurniture.Lectern(b, zero, 0f));
            Indoor(list, "cruz", b => PoiFurniture.WallCross(b, new Vector3(0f, 1.6f, 0f), 0f, 1.6f, Swatch.Gold));
            Outdoor(list, "cemiterio", b => PoiChurch.Graveyard(b, zero, 6.6f, 9f, 0f));
        }

        static void Service(List<PropExhibit> list)
        {
            Indoor(list, "escrivaninha_pc", b => PoiFurniture.Desk(b, zero, 0f, true));
            Indoor(list, "escrivaninha", b => PoiFurniture.Desk(b, zero, 0f, false));
            Indoor(list, "arquivo", b => PoiFurniture.FilingCabinet(b, zero, 0f));
            Indoor(list, "armario_vestiario", b => PoiFurniture.Locker(b, zero, 0f, b.biome == Biome.Desert ? Swatch.ClothKhaki : Swatch.ClothOlive));
            Indoor(list, "bau_militar", b => PoiFurniture.Footlocker(b, zero, 0f));
            Indoor(list, "armeiro", b => PoiFurniture.WeaponRack(b, zero, 0f));
            Indoor(list, "maca", b =>
            {
                PoiFurniture.HospitalBed(b, zero, 0f);
                PoiFurniture.IvStand(b, new Vector3(0.68f, 0f, -0.7f));
            });
            Indoor(list, "armario_remedio", b => PoiFurniture.MedicineCabinet(b, zero, 0f));
            Indoor(list, "cortina", b => PoiFurniture.Curtain(b, zero, 90f, 2.2f));
            Indoor(list, "grade", b => PoiFurniture.CellBars(b, zero, 0f, 3.2f, 1.15f));
        }

        static void Work(List<PropExhibit> list)
        {
            Indoor(list, "porta_palete", b => PoiFurniture.PalletRack(b, zero, 0f, 2.4f));
            Indoor(list, "palete", b => PoiFurniture.PalletStack(b, zero, 0f));
            Indoor(list, "bancada_oficina", b => PoiFurniture.Workbench(b, zero, 0f, 1.6f));
            Indoor(list, "ferramentas", b => PoiFurniture.ToolRack(b, zero, 0f));
            Indoor(list, "feno", b => PoiFurniture.HayBales(b, zero, 0f, 2));
            Indoor(list, "feno_baixo", b => PoiFurniture.HayBales(b, zero, 0f, 1));
            Indoor(list, "baia", b => PoiFurniture.StallFence(b, zero, 90f, 2.4f));
            Indoor(list, "cocho", b => PoiFurniture.Trough(b, zero, 0f, 1.6f));
            Indoor(list, "rede", b => PoiFurniture.NetPile(b, zero));
            Indoor(list, "varas", b => PoiFurniture.RodRack(b, zero, 0f));
            Indoor(list, "sacos", b =>
            {
                PoiFurniture.Sack(b, new Vector3(-0.35f, 0f, 0f), 20f);
                PoiFurniture.Sack(b, new Vector3(0.35f, 0f, 0f), -30f);
            });
            Outdoor(list, "barris", b =>
            {
                Swatch[] paints = { Swatch.Rust, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothOlive, Swatch.WoodDark };
                for (int i = 0; i < paints.Length; i++) PoiFurniture.Barrel(b, new Vector3(-1.8f + i * 0.9f, 0f, 0f), paints[i]);
            });
        }

        static void Street(List<PropExhibit> list)
        {
            Outdoor(list, "poste", b => PoiProps.LampPost(b, zero, 0f, b.owner.lampPrefab));
            Outdoor(list, "banco_praca", b => PoiProps.Bench(b, zero, 0f));
            Outdoor(list, "lixeira", b => PoiProps.TrashCan(b, zero));
            Outdoor(list, "correio", b => PoiProps.Mailbox(b, zero, 0f));
            Outdoor(list, "hidrante", b => PoiDecor.Hydrant(b, zero));
            Outdoor(list, "canteiro", b => PoiDecor.Planter(b, zero, 0f, 2.6f, 1.4f, Swatch.StoneBlock));
            Outdoor(list, "coreto", b => PoiDecor.Bandstand(b, zero, 0f, Swatch.RoofTile, Swatch.White));
            Outdoor(list, "estatua", b => PoiDecor.Statue(b, zero, 0f));
            Outdoor(list, "chafariz", b => PoiProps.Fountain(b, zero));
            Outdoor(list, "cacamba", b => PoiDecor.Dumpster(b, zero, 0f, Swatch.PaintGreen));
            Outdoor(list, "balizador", b => PoiDecor.Bollard(b, zero));
            Outdoor(list, "amarrador", b => PoiDecor.HitchingRail(b, zero, 0f));
        }

        static void Yard(List<PropExhibit> list)
        {
            Outdoor(list, "cerca_ripa", b => PoiProps.Fence(b, new Vector3(-2.4f, 0f, 0f), new Vector3(2.4f, 0f, 0f), FenceKind.Picket, Swatch.White));
            Outdoor(list, "cerca_tora", b => PoiProps.Fence(b, new Vector3(-2.4f, 0f, 0f), new Vector3(2.4f, 0f, 0f), FenceKind.Rail, Swatch.WoodLight));
            Outdoor(list, "cerca_arame", b => PoiProps.Fence(b, new Vector3(-2.4f, 0f, 0f), new Vector3(2.4f, 0f, 0f), FenceKind.Wire, Swatch.MetalLight));
            Outdoor(list, "cerca_pedra", b => PoiProps.Fence(b, new Vector3(-2.4f, 0f, 0f), new Vector3(2.4f, 0f, 0f), FenceKind.Stone, Swatch.StoneBlock));
            Outdoor(list, "cerca_adobe", b => PoiProps.Fence(b, new Vector3(-2.4f, 0f, 0f), new Vector3(2.4f, 0f, 0f), FenceKind.Adobe, Swatch.AdobeLight));
            Outdoor(list, "palicada", b => PoiProps.Fence(b, new Vector3(-2.4f, 0f, 0f), new Vector3(2.4f, 0f, 0f), FenceKind.Palisade, Swatch.BarkDark));
            Outdoor(list, "mesa_piquenique", b => PoiProps.PicnicTable(b, zero, 0f));
            Outdoor(list, "barris_grupo", b => PoiProps.Barrels(b, zero, 4));
            Outdoor(list, "caixotes_1", b => PoiProps.CrateStack(b, zero, 0f, Swatch.WoodLight, 1));
            Outdoor(list, "caixotes_3", b => PoiProps.CrateStack(b, zero, 0f, Swatch.PlankLight, 3));
            Outdoor(list, "lenha", b => PoiProps.WoodPile(b, zero, 0f));
            Outdoor(list, "tora", b => PoiProps.Log(b, zero, 90f, 1.6f));
            Outdoor(list, "toco_machado", b => PoiProps.Stump(b, zero, true));
            Outdoor(list, "toco", b => PoiProps.Stump(b, zero, false));
            Outdoor(list, "varal", b => PoiDecor.Clothesline(b, new Vector3(-2f, 0f, 0f), new Vector3(2f, 0f, 0f)));
            Outdoor(list, "horta", b => PoiDecor.GardenBed(b, zero, 0f, 2.4f, 1.4f));
            Outdoor(list, "poco", b => PoiProps.Well(b, zero, b.biome == Biome.Desert ? Swatch.Sandstone : Swatch.StoneBlock, Swatch.PlankDark, b.biome == Biome.Tundra));
            Outdoor(list, "casinha", b => PoiProps.Outhouse(b, zero, 0f, Swatch.PlankDark, Swatch.RoofShingle));
            Outdoor(list, "boneco_neve", b => PoiProps.Snowman(b, zero, 0f));
            Outdoor(list, "arvore_folha", b => PoiDecor.Tree(b, zero, 1f, TreeKind.Broadleaf));
            Outdoor(list, "arvore_flor", b => PoiDecor.Tree(b, zero, 1f, TreeKind.Blossom));
            Outdoor(list, "arvore_palmeira", b => PoiDecor.Tree(b, zero, 1f, TreeKind.Palm));
            Outdoor(list, "arvore_pinheiro", b => PoiDecor.Tree(b, zero, 1f, TreeKind.Pine));
            Outdoor(list, "arvore_acacia", b => PoiDecor.Tree(b, zero, 1f, TreeKind.Acacia));
            Outdoor(list, "arbusto", b => PoiDecor.Shrub(b, zero, 1f));
        }

        static void Camp(List<PropExhibit> list)
        {
            Outdoor(list, "fogueira", b => PoiProps.Campfire(b, zero, b.owner.campfirePrefab));
            Outdoor(list, "barraca", b => PoiProps.Tent(b, zero, 30f, 2.6f, Swatch.Tarp));
            Outdoor(list, "tenda", b => PoiProps.BigTent(b, zero, 20f, Swatch.ClothOlive));
            Outdoor(list, "abrigo", b => PoiProps.LeanTo(b, zero, 20f, b.biome == Biome.Tundra ? Swatch.PlankDark : Swatch.Tarp));
            Outdoor(list, "totem", b => PoiProps.Totem(b, zero, 0f, Swatch.WoodLight, Swatch.ClothRed));
            Outdoor(list, "sacos_areia", b => PoiProps.Sandbags(b, new Vector3(-1.6f, 0f, 0f), new Vector3(1.6f, 0f, 0f), 3, Swatch.ClothKhaki));
            Outdoor(list, "bandeira", b => PoiProps.Flag(b, zero, 5f, Swatch.ClothBlue));
            Outdoor(list, "iglu", b => PoiProps.Igloo(b, zero, 20f));
        }

        static void Farm(List<PropExhibit> list)
        {
            Outdoor(list, "espantalho", b => PoiProps.Scarecrow(b, zero, 0f));
            Outdoor(list, "palheiro", b => PoiProps.Haystack(b, zero));
            Outdoor(list, "canteiro_milho", b => PoiProps.CropRows(b, zero, 0f, 4f, 3f, 1));
            Outdoor(list, "canteiro_abobora", b => PoiProps.CropRows(b, zero, 0f, 4f, 3f, 2));
            Outdoor(list, "canteiro_verde", b => PoiProps.CropRows(b, zero, 0f, 4f, 3f, 0));
            foreach (CropKind crop in new[] { CropKind.Corn, CropKind.Wheat, CropKind.Cabbage, CropKind.Pumpkin, CropKind.Cane })
            {
                CropKind chosen = crop;
                Outdoor(list, "campo_" + crop.ToString().ToLowerInvariant(), b => PoiFarm.Field(b, zero, 0f, 6f, 6f, chosen));
            }
            Outdoor(list, "cata_vento", b => PoiFarm.Windpump(b, zero));
            Outdoor(list, "silo", b => PoiStructures.Silo(b, zero, 2.2f, 9f, Swatch.MetalPlate));
        }

        static void Structures(List<PropExhibit> list)
        {
            Outdoor(list, "torre_militar", b => PoiStructures.MilitaryTower(b, zero, 0f, Swatch.WoodDark, Swatch.ClothOlive, false, 90f));
            Outdoor(list, "mirante", b => PoiStructures.LookoutTower(b, zero, 0f, 9.6f, Swatch.WoodDark, Swatch.RoofTile));
            Outdoor(list, "varal_peixe", b => PoiStructures.FishRack(b, zero, 0f));
            Outdoor(list, "barraca_feira", b => PoiStructures.MarketStall(b, zero, 0f, Swatch.ClothRed, 0));
            Outdoor(list, "barraca_peixe", b => PoiStructures.MarketStall(b, zero, 0f, Swatch.ClothBlue, 1));
            Outdoor(list, "cobertura_posto", b => PoiStructures.FuelCanopy(b, zero, 0f, 8.4f, 9f, b.owner.lampPrefab));
            Outdoor(list, "bomba", b => PoiStructures.Pump(b, zero, 0f));
            Outdoor(list, "heliponto", b => PoiStructures.Helipad(b, zero, 0f, 9f));
            Outdoor(list, "muro", b => PoiStructures.PerimeterWall(b, new Vector3(-4.5f, 0f, 0f), new Vector3(4.5f, 0f, 0f), 3.2f, Swatch.Concrete, Swatch.ConcreteDark, false));
            Outdoor(list, "muralha", b => PoiStructures.PerimeterWall(b, new Vector3(-4.5f, 0f, 0f), new Vector3(4.5f, 0f, 0f), 3.2f, Swatch.Sandstone, Swatch.SandstoneDark, true));
            Outdoor(list, "guarita", b => PoiStructures.GuardBooth(b, zero, 180f, Swatch.Concrete, Swatch.MetalPlateDark));
            Outdoor(list, "cancela", b => PoiStructures.Barrier(b, new Vector3(-2.4f, 0f, 0f), 0f, 4.6f));
            Outdoor(list, "radar", b => PoiStructures.RadarDish(b, zero, 0f));
            Outdoor(list, "gerador", b => PoiStructures.Generator(b, zero, 0f));
            Outdoor(list, "tanque", b => PoiStructures.FuelTank(b, zero, 60f, Swatch.ClothOlive));
            Outdoor(list, "galpao_aberto", b => PoiStructures.OpenShed(b, zero, 0f, 8.4f, 5f, 3f, PoiStyles.House(b)));
            Outdoor(list, "serra", b => PoiStructures.SawBench(b, zero, 60f));
            Outdoor(list, "toras", b => PoiStructures.LogStack(b, zero, 60f, 4.2f, 3));
            Outdoor(list, "tabuas", b => PoiStructures.LumberStack(b, zero, 60f));
            Outdoor(list, "caixa_dagua", b => PoiStructures.WaterTower(b, zero, 5.4f));
        }

        static void Vehicles(List<PropExhibit> list)
        {
            Outdoor(list, "carro", b => PoiVehicles.Car(b, zero, 40f, Swatch.ClothBlue, false));
            Outdoor(list, "carro_branco", b => PoiVehicles.Car(b, zero, 40f, Swatch.ClothWhite, false));
            Outdoor(list, "carro_sucata", b => PoiVehicles.Car(b, zero, 40f, Swatch.ClothRed, true));
            Outdoor(list, "caminhao", b => PoiVehicles.Truck(b, zero, 40f, Swatch.ClothBlue, false));
            Outdoor(list, "caminhao_militar", b => PoiVehicles.Truck(b, zero, 40f, Swatch.ClothOlive, true));
            Outdoor(list, "trator", b => PoiVehicles.Tractor(b, zero, 40f, Swatch.ClothRed));
            Outdoor(list, "carroca_feno", b => PoiVehicles.Cart(b, zero, 40f, 0));
            Outdoor(list, "carroca_caixas", b => PoiVehicles.Cart(b, zero, 40f, 1));
            Outdoor(list, "carroca_frutas", b => PoiVehicles.Cart(b, zero, 40f, 2));
            Outdoor(list, "barco", b => PoiVehicles.Boat(b, zero, 50f, Swatch.ClothRed, false));
        }
    }
}
