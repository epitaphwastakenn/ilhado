using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class FarmSpecs
    {
        static readonly Dictionary<string, string> words = new Dictionary<string, string>
        {
            { CropBook.wheat, "Espigas douradas. Vira farinha, feno e a maior parte das coisas boas da vida." },
            { CropBook.potato, "Feia, suja de terra e amada por todos. Crua não convence; frita, convence qualquer um." },
            { CropBook.tomato, "Fruta que se fingiu de legume e foi parar na pizza." },
            { CropBook.pumpkin, "Pesada, laranja e orgulhosa. Dá sopa, torta e um susto de vez em quando." },
            { CropBook.onion, "Faz chorar mais do que despedida. Sem ela, nenhuma panela fica completa." },
            { CropBook.lettuce, "Crocante e cheia de água. Coelho de bom gosto já sabe disso." },
            { CropBook.strawberry, "Pequeno, vermelho e sempre acaba antes de chegar em casa." },
            { CropBook.pepper, "Arde na ida. Dá um gás na corrida e um arrependimento breve." },
            { CropBook.sunflower, "Segue o sol o dia inteiro. As sementes dão óleo, petisco e alegria de papagaio." },
            { CropBook.rice, "Um punhado não é nada, um saco é um almoço. Gosta de pé molhado." },
            { CropBook.cassava, "Raiz comprida que aguenta seca. Cozinhe antes: crua, ela briga com você." },
            { CropBook.cane, "Doce de mastigar e melhor ainda virando açúcar. Cresce mais alta que você." },
            { CropBook.cocoa, "Por fora parece um fruto zangado. Por dentro é chocolate esperando a hora." },
            { CropBook.coffee, "Grãos vermelhos colhidos no pé. Ainda não acordam ninguém, mas vão." },
            { CropBook.pineapple, "Coroa na cabeça e armadura no corpo. Doce para quem passar pelos espinhos." },
            { CropBook.beet, "Tinge a mão, o prato e a roupa. Ama terra gelada." },
            { CropBook.blueberry, "Azul de verdade, coisa rara na natureza e comum na Tundra." },
            { CropBook.cabbage, "Camada sobre camada de folha. Aguenta neve e dá uma sopa de respeito." },
            { CropBook.date, "Passa do deserto: doce, pegajosa e cheia de energia." },
            { CropBook.watermelon, "Um balde de água com casca. No deserto, vale mais do que bala." },
            { CropBook.cactusFruit, "O figo que o cacto defende com unhas. Ou melhor, com espinhos." },
            { CropBook.glowMushroom, "Brilha no escuro antes e depois de comer. Dizem que faz bem." },
            { CropBook.crystalRoot, "Uma raiz que resolveu virar joia. Crocante, gelada e muito bem paga." },
            { CropBook.orange, "Descasca fácil, espirra no olho e mata a sede." }
        };

        public static List<ItemSpec> All()
        {
            var all = new List<ItemSpec>();
            foreach (CropPlant plant in CropBook.all)
            {
                if (words.TryGetValue(plant.id, out string line)) all.Add(Crop(plant, line));
                all.Add(Seed(plant));
            }
            all.Add(Make(CropBook.leather, "Couro", Rarity.Common, "Couro curtido e firme. Vira sela, mochila e cara de quem vive do campo.", 20, 18).View(48f, -28f).Grip(0.3f, 0f, 0.02f, 0.03f, -30f, 20f, 0f));
            all.Add(Make(CropBook.wool, "Lã", Rarity.Common, "Novelo macio, ainda com cheiro de ovelha. Ela já está fazendo mais.", 20, 16).View(28f, -30f).Grip(0.19f, 0f, 0.05f, 0.02f, 0f, 20f, 0f));
            all.Add(Make(CropBook.feather, "Pena", Rarity.Common, "Leve como uma pena. É uma pena. Equilibra virotes como ninguém.", 50, 5).View(44f, -40f).Grip(0.24f, 0f, 0.06f, 0.03f, -30f, 40f, 0f));
            all.Add(ItemSpecs.Spec(CropBook.milk, "Leite", ItemCategory.Drink, Rarity.Common, "Garrafa de leite fresco, com a nata em cima. A vaca manda lembranças.").Stack(10, 12).Eat(10f, 24f, 0f, 0f).Use(1.8f).View(14f, -28f).Grip(0.22f, 0f, 0.05f, 0.02f, 0f, 0f, 0f));
            all.Add(ItemSpecs.Spec(CropBook.egg, "Ovo", ItemCategory.Food, Rarity.Common, "Dá para engolir cru, se ninguém estiver olhando. Na frigideira é outra conversa.").Stack(12, 8).Eat(7f, 2f, 0f, 0f).Use(1f).View(18f, -30f).Grip(0.085f, 0f, 0.04f, 0.02f, 0f, 0f, 0f));
            all.Add(ItemSpecs.Spec(CropBook.truffle, "Trufa", ItemCategory.Food, Rarity.Rare, "Parece um torrão, cheira a dinheiro. O porco achou, mas quem fica rico é você.").Stack(10, 90).Eat(10f, 0f, 0f, 10f).Use(1.4f).View(24f, -30f).Grip(0.1f, 0f, 0.04f, 0.02f, 0f, 20f, 0f));
            all.Add(Make(CropBook.fat, "Gordura", Rarity.Common, "Um bloco de gordura de foca. Queima devagar e frita de tudo.", 20, 14).View(28f, -30f).Grip(0.17f, 0f, 0.04f, 0.03f, 0f, 20f, 0f));
            all.Add(Make(CropBook.venom, "Veneno", Rarity.Uncommon, "Frasquinho de veneno de cascavel. Não beba. É sério, não é desafio.", 10, 45).View(14f, -28f).Grip(0.15f, 0f, 0.05f, 0.02f, 0f, 0f, 0f));
            all.Add(Make(CropBook.sharkTooth, "Dente de Tubarão", Rarity.Uncommon, "Ele tem mais trezentos, não vai sentir falta. Corta igual faca, porque é.", 20, 60).View(30f, -30f).Grip(0.13f, 0f, 0.04f, 0.02f, -20f, 20f, 0f));
            all.Add(ItemSpecs.Spec(CropBook.crabMeat, "Carne de Caranguejo", ItemCategory.Food, Rarity.Common, "Duas garras e muita paciência. Rende uma moqueca que apaga brigas.").Stack(10, 16).Eat(14f, 2f, 0f, 0f).Use(2f).View(38f, -30f).Grip(0.19f, 0f, 0.03f, 0.03f, -10f, 40f, 0f));
            all.Add(Make(CropBook.glowGoo, "Gosma-Lume", Rarity.Uncommon, "Pote de gosma que acende sozinha. Não se sabe do que o axolote se alimenta.", 10, 24).View(18f, -28f).Grip(0.14f, 0f, 0.05f, 0.02f, 0f, 0f, 0f));
            all.Add(Make(CropBook.geodeShell, "Casca de Geodo", Rarity.Rare, "Pedra por fora, ametista por dentro. O besouro já vestiu outra.", 10, 55).View(30f, -34f).Grip(0.2f, 0f, 0.03f, 0.03f, -10f, 30f, 0f));
            all.Add(Make(CropBook.hay, "Feno", Rarity.Common, "Fardinho amarrado de capim seco. Vaca acha uma delícia; experimente por sua conta.", 50, 4).View(28f, -34f).Grip(0.34f, 0f, -0.02f, 0.08f, 0f, 30f, 0f));
            all.Add(Make(FarmRules.manure, "Adubo", Rarity.Common, "Saco de terra preta que cheira a sucesso. Jogue na terra arada: cresce mais rápido e rende mais.", 20, 8).View(22f, -28f).Grip(0.3f, 0f, -0.02f, 0.06f, 0f, 20f, 0f));
            all.Add(Make(CropBook.hoe, "Enxada", Rarity.Common, "Aponte para a terra e segure: cada golpe abre um canteiro alinhado com o anterior. Segure sobre uma planta para arrancá-la.", 1, 45).Size(1, 3).View(12f, -62f).Grip(1.3f, 0.02f, 0.06f, 0.16f, 42f, 0f, 0f));
            all.Add(Make(CropBook.wateringCan, "Regador", Rarity.Common, "Vinte e quatro regadas, cada uma molha o canteiro e os vizinhos. Encha na água, no poço ou na neve.", 1, 40).Size(2, 2).View(16f, 130f).Grip(0.46f, 0.02f, -0.1f, 0.2f, 0f, -14f, 0f));
            all.Add(Make(CropBook.shears, "Tesoura de Tosa", Rarity.Common, "Para deixar a ovelha na moda. Ela finge que não gosta.", 1, 55).Size(1, 2).View(28f, -60f).Grip(0.3f, 0f, 0.04f, 0.1f, 62f, 0f, 0f));
            all.Add(Make(CropBook.bucket, "Balde", Rarity.Common, "Madeira, aro de ferro e alça. Serve para leite, água e para sentar em cima.", 1, 30).Size(2, 2).View(20f, -30f).Grip(0.36f, 0f, -0.1f, 0.12f, 0f, 90f, 0f));
            all.Add(Make(CropBook.lasso, "Laço", Rarity.Common, "Corda com um nó teimoso. Gire, jogue e convença o bicho a vir com você.", 1, 40).Size(2, 2).View(40f, -28f).Grip(0.36f, 0f, 0f, 0.08f, -20f, 20f, 0f));
            all.Add(Make(CropBook.saddle, "Sela", Rarity.Uncommon, "Couro, estribo e meia hora de coragem. Ponha num cavalo ou camelo domado e monte.", 1, 180).Size(3, 2).View(22f, -40f).Grip(0.52f, 0f, -0.12f, 0.16f, 0f, 20f, 0f));
            return all;
        }

        static ItemSpec Make(string id, string name, Rarity rarity, string line, int stack, int price) => ItemSpecs.Spec(id, name, ItemCategory.Material, rarity, line).Stack(stack, price);

        static ItemSpec Crop(CropPlant plant, string line)
        {
            bool big = plant.id == CropBook.pumpkin || plant.id == CropBook.watermelon;
            bool longer = plant.id == CropBook.cane || plant.id == CropBook.cassava;
            ItemSpec spec = ItemSpecs.Spec(plant.id, plant.name, plant.eaten ? ItemCategory.Food : ItemCategory.Material, plant.price >= 40 ? Rarity.Uncommon : Rarity.Common, line).Stack(big ? 5 : 20, plant.price).View(30f, -30f);
            if (big) spec.Size(2, 2);
            if (plant.eaten) spec.Eat(plant.food, plant.water, 0f, plant.stamina).Use(big ? 3f : 1.3f);
            float size = big ? 0.3f : longer ? 0.34f : plant.id == CropBook.wheat || plant.id == CropBook.rice ? 0.3f : plant.id == CropBook.lettuce || plant.id == CropBook.cabbage || plant.id == CropBook.pineapple || plant.id == CropBook.sunflower ? 0.22f : 0.14f;
            return spec.Grip(size, 0f, big ? -0.02f : 0.04f, big ? 0.06f : 0.03f, longer ? -25f : -8f, longer ? 70f : 20f, 0f);
        }

        static ItemSpec Seed(CropPlant plant)
        {
            string where = plant.map == CropBook.everywhere ? "Pega em qualquer terra boa" : plant.map == CropBook.islandMap ? "Só pega na Ilha ou numa estufa" : plant.map == CropBook.tundraMap ? "Só pega na Tundra ou numa estufa" : plant.map == CropBook.desertMap ? "Só pega no Deserto ou numa estufa" : "Só pega no Abismo ou numa estufa";
            string later = plant.tree ? " Árvore: demora, mas dá fruta para sempre." : plant.regrows ? " Depois da primeira colheita, continua dando." : string.Empty;
            return Make(plant.seed, plant.seedName, Rarity.Common, where + "." + later + " Are a terra com a enxada, plante e regue.", plant.tree ? 5 : 50, plant.seedPrice).View(plant.tree ? 14f : 22f, -28f).Grip(plant.tree ? 0.34f : 0.17f, 0f, 0.03f, 0.03f, 0f, 20f, 0f);
        }
    }
}
