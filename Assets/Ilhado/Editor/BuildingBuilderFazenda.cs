using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        sealed class FarmDesign
        {
            public string id;
            public string folder = "CURRAL";
            public string name;
            public string description;
            public PieceKind kind = PieceKind.Placeable;
            public BuildTier tier;
            public float health = 300f;
            public (string id, int amount)[] cost = new (string, int)[0];
            public Bounds bounds;
            public Bounds[] boxes;
            public Vector2Int slots;
            public bool masculine;
            public Vector3 view = new Vector3(18f, 148f, 0f);
            public string debris = "pequeno";
            public Vector3 leafSize;
            public float gap;
            public string noun;
            public bool faces;
            public float fenceLength;
            public bool gate;
            public float fenceThickness;
            public Action<GameObject, Dictionary<string, GameObject>> setup;
        }

        static Vector3 At(float x, float y, float z) => new Vector3(x, y, z);

        static IEnumerable<FarmDesign> FarmDesigns()
        {
            yield return new FarmDesign { id = "cerca_madeira", name = "Cerca de Madeira", description = "Quatro varas e um mourão. Aponte para onde quer ir: emenda na ponta da outra, acompanha o morro e fecha o canto sozinha.", health = 260f, cost = new[] { ("madeira", 4) }, fenceLength = FenceSection.fullLength, fenceThickness = 0.16f };
            yield return new FarmDesign { id = "cerca_arame", name = "Cerca de Arame", description = "Cinco fios de arame em estacas finas. A mais barata para cercar um pasto grande.", health = 180f, cost = new[] { ("madeira", 2), ("metal", 1) }, fenceLength = FenceSection.fullLength, fenceThickness = 0.14f };
            yield return new FarmDesign { id = "cerca_pedra", name = "Muro de Pedra Baixo", description = "Pedra encaixada sem massa. Pesada, bonita e difícil de derrubar.", tier = BuildTier.Stone, health = 900f, cost = new[] { ("pedra", 8) }, fenceLength = FenceSection.fullLength, fenceThickness = 0.44f };
            yield return new FarmDesign { id = "porteira", name = "Porteira", description = "Duas folhas largas: passa cavalo montado e picape. Abre para os dois lados e aceita tranca.", masculine = false, health = 420f, cost = new[] { ("madeira", 14), ("metal", 2) }, fenceLength = 3.6f, gate = true, fenceThickness = 0.2f, leafSize = At(1.64f, 1.14f, 0.1f), gap = 3.2f, noun = "porteira" };
            yield return new FarmDesign { id = "portinhola", name = "Portinhola", description = "Portãozinho branco para passar a pé. Abre para os dois lados e aceita tranca.", health = 260f, cost = new[] { ("madeira", 6), ("metal", 1) }, fenceLength = 1.5f, gate = true, fenceThickness = 0.14f, leafSize = At(1.31f, 1.14f, 0.09f), gap = 1.3f, noun = "portinhola" };

            yield return new FarmDesign { id = "cocho", name = "Cocho", description = "Ponha trigo, feno, milho ou legumes: os bichos comem sozinhos. Cabem 30 porções.", cost = new[] { ("madeira", 10) }, bounds = Box(0f, 0.35f, 0f, 2f, 0.7f, 0.7f), boxes = new[] { Box(0f, 0.3f, 0f, 2f, 0.6f, 0.6f) }, setup = (root, rig) => Feeder(root, rig, false, 0.33f, 0.53f) };
            yield return new FarmDesign { id = "bebedouro", name = "Bebedouro", description = "Tina de madeira com água para o rebanho. Encha com o balde ou deixe na chuva.", masculine = true, cost = new[] { ("madeira", 12), ("metal", 2) }, bounds = Box(0f, 0.3f, 0f, 1.8f, 0.62f, 1.08f), boxes = new[] { Box(0f, 0.29f, 0f, 1.2f, 0.6f, 1.06f), Box(0f, 0.29f, 0f, 1.76f, 0.6f, 0.62f) }, setup = (root, rig) => Feeder(root, rig, true, 0.2f, 0.5f) };
            yield return new FarmDesign { id = "ninho", name = "Ninho", description = "Caixote com palha. A galinha bota aqui e você recolhe os ovos.", masculine = true, health = 120f, cost = new[] { ("madeira", 5) }, slots = new Vector2Int(4, 2), bounds = Box(0f, 0.2f, 0f, 0.7f, 0.4f, 0.56f), setup = (root, rig) => Nest(root, At(0f, 0.25f, 0f)) };
            yield return new FarmDesign { id = "galinheiro", name = "Galinheiro", description = "Casa de galinha com escadinha, poleiro e caixa de ovos do lado. Cabem muitos ovos.", masculine = true, health = 480f, cost = new[] { ("madeira", 34), ("metal", 3) }, slots = new Vector2Int(6, 3), bounds = Box(0f, 1f, 0f, 1.75f, 2f, 1.4f), boxes = new[] { Box(0f, 1.1f, 0f, 1.7f, 1.05f, 1.3f), Box(0f, 1.72f, 0f, 1.9f, 0.3f, 0.8f), Box(-1.02f, 0.82f, -0.1f, 0.4f, 0.4f, 0.95f), Box(0.79f, 0.3f, 0.59f, 0.12f, 0.64f, 0.12f), Box(-0.79f, 0.3f, 0.59f, 0.12f, 0.64f, 0.12f), Box(0.79f, 0.3f, -0.59f, 0.12f, 0.64f, 0.12f), Box(-0.79f, 0.3f, -0.59f, 0.12f, 0.64f, 0.12f) }, setup = (root, rig) => { Nest(root, At(0.35f, 0.05f, 1.45f)); Shelter(root, Box(0f, 0.5f, 0f, 2.4f, 2f, 2.4f), false, At(0.35f, 0.05f, 1.4f), At(-0.4f, 0.05f, 1.3f), At(0f, 0.05f, 0f), At(0.4f, 0.05f, 0.2f)); Ramp(root, At(0.35f, 0.3f, 1.03f), At(0.34f, 0.05f, 1.02f), 39f); } };
            yield return new FarmDesign { id = "casinha_ovelha", name = "Casinha de Ovelha", description = "Abrigo baixo e forrado de palha. As ovelhas e os porcos dormem aqui dentro.", health = 420f, cost = new[] { ("madeira", 30) }, debris = "bloco", bounds = Box(0f, 0.95f, 0f, 2.6f, 1.9f, 2f), boxes = new[] { Box(0f, 0.6f, -0.93f, 2.5f, 1.3f, 0.1f), Box(1.21f, 0.6f, 0f, 0.1f, 1.3f, 1.86f), Box(-1.21f, 0.6f, 0f, 0.1f, 1.3f, 1.86f), Box(1.19f, 0.85f, 0.89f, 0.15f, 1.75f, 0.15f), Box(-1.19f, 0.85f, 0.89f, 0.15f, 1.75f, 0.15f) }, setup = (root, rig) => { Ramp(root, At(0f, 1.6f, 0.04f), At(2.9f, 0.08f, 2.55f), -14f); Shelter(root, Box(0f, 0.8f, 0f, 2.3f, 1.6f, 1.8f), false, At(-0.6f, 0.12f, 0f), At(0.6f, 0.12f, 0f), At(0f, 0.12f, -0.4f)); } };
            yield return new FarmDesign { id = "baia_cavalo", name = "Baia de Cavalo", description = "Cobertura alta com feno na parede e ferradura da sorte. Cabe um cavalo ou uma vaca com folga.", health = 620f, cost = new[] { ("madeira", 44), ("metal", 4) }, debris = "bloco", bounds = Box(0f, 1.4f, 0f, 3f, 2.8f, 3f), boxes = new[] { Box(0f, 1.1f, -1.37f, 2.9f, 2.25f, 0.1f), Box(1.37f, 0.7f, 0f, 0.12f, 1.5f, 2.8f), Box(-1.37f, 0.7f, 0f, 0.12f, 1.5f, 2.8f), Box(1.37f, 1.35f, 1.37f, 0.16f, 2.75f, 0.16f), Box(-1.37f, 1.35f, 1.37f, 0.16f, 2.75f, 0.16f), Box(1.37f, 1.3f, 0f, 0.16f, 2.6f, 0.16f), Box(-1.37f, 1.3f, 0f, 0.16f, 2.6f, 0.16f), Box(0f, 1.3f, -1.1f, 1.2f, 0.7f, 0.5f) }, setup = (root, rig) => { Ramp(root, At(0f, 2.66f, 0.02f), At(3.3f, 0.1f, 3.55f), -10.6f); Shelter(root, Box(0f, 1.2f, 0f, 2.6f, 2.4f, 2.7f), false, At(0f, 0.05f, 0f)); } };
            yield return new FarmDesign { id = "viveiro", name = "Viveiro", description = "Gaiola grande de jardim, com porta, poleiros e telhado verde. Casa de papagaio.", masculine = true, health = 380f, cost = new[] { ("madeira", 22), ("metal", 10) }, debris = "bloco", bounds = Box(0f, 1.5f, 0f, 2.7f, 3f, 2.7f), boxes = new[] { Box(0f, 2.55f, 0f, 2.6f, 0.4f, 2.6f), Box(0f, 2.9f, 0f, 1.3f, 0.4f, 1.3f) }, leafSize = At(0.9f, 2.16f, 0.07f), gap = 0.9f, noun = "porta do viveiro", setup = (root, rig) => { AviaryWalls(root); Shelter(root, Box(0f, 1.2f, 0f, 2.3f, 2.4f, 2.3f), true, At(0f, 1.45f, -0.42f), At(0.6f, 1.42f, -0.46f), At(-0.5f, 1.9f, -0.05f), At(0.4f, 1.9f, 0.05f), At(-0.35f, 1.95f, -0.3f)); } };
            yield return new FarmDesign { id = "fardo_feno", name = "Fardo de Feno", description = "Feno amarrado com corda. Enfeita, serve de degrau e, recolhido, devolve todo o feno.", masculine = true, health = 90f, cost = new[] { ("feno", 6) }, bounds = Box(0f, 0.29f, 0f, 1.16f, 0.58f, 0.62f) };
            yield return new FarmDesign { id = "silo", name = "Silo Pequeno", description = "Guarda a colheita: 80 espaços só para grão, legume, fruta e semente.", masculine = true, tier = BuildTier.Metal, health = 1200f, cost = new[] { ("metal", 26), ("madeira", 6) }, debris = "bloco", slots = new Vector2Int(10, 8), bounds = Box(0f, 1.9f, 0f, 1.9f, 3.8f, 1.9f), boxes = new[] { Box(0f, 2.05f, 0f, 1.3f, 2.2f, 1.74f), Box(0f, 2.05f, 0f, 1.74f, 2.2f, 1.3f), Box(0f, 3f, 0f, 1.1f, 0.6f, 1.1f), Box(0.62f, 0.5f, 0.62f, 0.14f, 1.1f, 0.14f), Box(-0.62f, 0.5f, 0.62f, 0.14f, 1.1f, 0.14f), Box(0.62f, 0.5f, -0.62f, 0.14f, 1.1f, 0.14f), Box(-0.62f, 0.5f, -0.62f, 0.14f, 1.1f, 0.14f) } };

            yield return new FarmDesign { id = "canteiro", name = "Canteiro Elevado", description = "Terra boa numa moldura de madeira. Planta em qualquer lugar, até em cima de piso.", masculine = true, cost = new[] { ("madeira", 12) }, bounds = Box(0f, 0.2f, 0f, 3.3f, 0.5f, 1.75f), boxes = BedBoxes(false), setup = (root, rig) => Bed(root) };
            yield return new FarmDesign { id = "canteiro_trelica", name = "Canteiro com Treliça", description = "Canteiro com treliça atrás, para tomate, pimenta e tudo que gosta de subir.", masculine = true, cost = new[] { ("madeira", 18) }, bounds = Box(0f, 0.9f, 0f, 3.3f, 1.9f, 1.75f), boxes = BedBoxes(true), setup = (root, rig) => Bed(root) };
            yield return new FarmDesign { id = "espantalho", name = "Espantalho", description = "Assusta os corvos num raio de 14 metros. Com o martelo na mão, o botão de mirar troca a roupa.", masculine = true, health = 140f, cost = new[] { ("madeira", 6), ("corda", 1) }, bounds = Box(0f, 1.1f, 0f, 1.6f, 2.2f, 0.4f), boxes = new[] { Box(0f, 1.05f, 0f, 0.42f, 2.1f, 0.3f) }, faces = true, setup = (root, rig) => Extra(root, "CropScarecrow", ("radius", 14f)) };
            yield return new FarmDesign { id = "poco", name = "Poço", description = "Água limpa que não acaba. Chegue com um balde na mão.", masculine = true, tier = BuildTier.Stone, health = 1100f, cost = new[] { ("pedra", 26), ("madeira", 12), ("metal", 2) }, debris = "bloco", bounds = Box(0f, 1.3f, 0f, 1.95f, 2.6f, 1.95f), boxes = new[] { Box(0f, 0.37f, 0f, 1.3f, 0.78f, 1.86f), Box(0f, 0.37f, 0f, 1.86f, 0.78f, 1.3f), Box(0.86f, 1.4f, 0f, 0.14f, 1.8f, 0.16f), Box(-0.86f, 1.4f, 0f, 0.14f, 1.8f, 0.16f), Box(0f, 2.38f, 0f, 2.1f, 0.3f, 0.9f) }, setup = Well };
            yield return new FarmDesign { id = "colmeia", name = "Colmeia", description = "As abelhas enchem um pote de mel a cada 7 minutos de sol e ajudam as plantas de perto.", health = 160f, cost = new[] { ("madeira", 14) }, slots = new Vector2Int(3, 2), bounds = Box(0f, 0.6f, 0f, 0.66f, 1.2f, 0.66f), setup = (root, rig) => root.AddComponent<FarmHive>() };
            yield return new FarmDesign { id = "estufa_parede", name = "Parede de Estufa", description = "Vidro em armação branca sobre tijolo. Encaixa nas fundações e pisos como uma parede comum.", kind = PieceKind.Wall, health = 420f, cost = new[] { ("madeira", 8), ("pedra", 6), ("metal", 3) }, debris = "parede", bounds = Box(0f, 1.6f, 0f, 3f, 3f, 0.3f), boxes = new[] { Box(0f, 1.58f, 0f, 3.1f, 3.18f, 0.2f) } };
            yield return new FarmDesign { id = "estufa_porta", name = "Porta de Estufa", description = "Parede de estufa com porta de vidro. Abre para os dois lados e aceita tranca.", kind = PieceKind.Wall, health = 420f, cost = new[] { ("madeira", 10), ("pedra", 4), ("metal", 4) }, debris = "parede", bounds = Box(0f, 1.6f, 0f, 3f, 3f, 0.3f), boxes = new[] { Box(1.09f, 1.58f, 0f, 0.92f, 3.18f, 0.2f), Box(-1.09f, 1.58f, 0f, 0.92f, 3.18f, 0.2f), Box(0f, 2.74f, 0f, 1.3f, 0.86f, 0.18f) }, leafSize = At(1.17f, 2.16f, 0.08f), gap = 1.26f, noun = "porta da estufa" };
            yield return new FarmDesign { id = "estufa_oitao", name = "Oitão de Estufa", description = "Triângulo de vidro que fecha a ponta do telhado da estufa. Vai em cima da parede; gire para o outro lado.", masculine = true, kind = PieceKind.Wall, health = 260f, cost = new[] { ("madeira", 5), ("metal", 2) }, debris = "parede", bounds = Box(0f, 0.8f, 0f, 3f, 1.6f, 0.2f), boxes = Steps(1.55f, x => 1.55f * (1.5f + x) / 3f) };
            yield return new FarmDesign { id = "estufa_telhado", name = "Telhado de Estufa", description = "Meia água de vidro. Duas, uma de frente para a outra, cobrem uma estufa de 6 metros.", masculine = true, kind = PieceKind.Floor, health = 300f, cost = new[] { ("madeira", 6), ("metal", 4) }, debris = "parede", bounds = Box(0f, 0.8f, 0f, 3f, 1.7f, 3f), boxes = new Bounds[0], setup = (root, rig) => Ramp(root, At(0f, 0.72f, -0.1f), At(3f, 0.08f, 3.62f), -27.3f) };

            yield return new FarmDesign { id = "celeiro_parede", name = "Parede de Celeiro", description = "Tábua vermelha com X branco dos dois lados. Encaixa nas bases e combina com as paredes comuns.", kind = PieceKind.Wall, health = 800f, cost = new[] { ("madeira", 18) }, debris = "parede", bounds = Box(0f, 1.6f, 0f, 3f, 3f, 0.3f), boxes = new[] { Box(0f, 1.58f, 0f, 3.2f, 3.18f, 0.24f) } };
            yield return new FarmDesign { id = "celeiro_portao", name = "Portão de Celeiro", description = "Portão duplo de 2,5 metros: passa vaca, cavalo montado e picape. Aceita tranca.", masculine = true, kind = PieceKind.Wall, health = 800f, cost = new[] { ("madeira", 22), ("metal", 4) }, debris = "parede", bounds = Box(0f, 1.6f, 0f, 3f, 3f, 0.3f), boxes = new[] { Box(1.43f, 1.58f, 0f, 0.3f, 3.18f, 0.24f), Box(-1.43f, 1.58f, 0f, 0.3f, 3.18f, 0.24f), Box(0f, 2.95f, 0f, 2.7f, 0.46f, 0.2f) }, leafSize = At(1.25f, 2.66f, 0.1f), gap = 2.5f, noun = "portão do celeiro" };
            yield return new FarmDesign { id = "celeiro_oitao", name = "Oitão de Celeiro", description = "Fecha a ponta do telhado alto. Vai em cima da parede ou do portão; gire para fazer o outro lado.", masculine = true, kind = PieceKind.Wall, health = 500f, cost = new[] { ("madeira", 12) }, debris = "parede", bounds = Box(0f, 1.3f, 0f, 3f, 2.7f, 0.26f), boxes = Steps(2.75f, BarnHeight) };
            yield return new FarmDesign { id = "celeiro_telhado", name = "Telhado de Celeiro", description = "Telhado alto em duas quebras. Duas peças, uma de frente para a outra, cobrem um celeiro de 6 metros de largura.", masculine = true, kind = PieceKind.Floor, health = 700f, cost = new[] { ("madeira", 20) }, debris = "parede", bounds = Box(0f, 1.2f, 0f, 3f, 3f, 3f), boxes = new Bounds[0], setup = (root, rig) => { Ramp(root, At(0f, 0.69f, -1.16f), At(3f, 0.14f, 2.64f), -59f); Ramp(root, At(0f, 2.32f, 0.54f), At(3f, 0.14f, 2.25f), -27.2f); } };

            yield return new FarmDesign { id = "moinho_vento", name = "Moinho de Vento", description = "Vira para o vento e gira mais rápido na ventania. Mói trigo e milho.", masculine = true, health = 1500f, cost = new[] { ("madeira", 50), ("pedra", 40), ("metal", 8) }, debris = "bloco", bounds = Box(0f, 3f, 0f, 3.1f, 6f, 3.1f), boxes = new[] { Box(0f, 0.3f, 0f, 2.9f, 1f, 1.5f), Box(0f, 0.3f, 0f, 1.5f, 1f, 2.9f), Box(0f, 0.3f, 0f, 2.3f, 1f, 2.3f), Box(0f, 2f, 0f, 2f, 2.6f, 2f), Box(0f, 4.2f, 0f, 1.6f, 2f, 1.6f), Box(0f, 5.5f, 0f, 1.4f, 0.9f, 1.4f), Box(-0.82f, 0.4f, 1.68f, 0.46f, 0.85f, 0.42f), Box(0f, 0.25f, 1.5f, 1f, 0.6f, 0.34f), Box(0f, 0.05f, 1.8f, 1f, 0.5f, 0.34f) }, setup = Windmill };
            yield return new FarmDesign { id = "moinho_mao", name = "Moinho de Mão", description = "Duas pedras e um punho. Devagar, mas faz farinha em qualquer canto.", masculine = true, tier = BuildTier.Stone, health = 300f, cost = new[] { ("pedra", 10), ("madeira", 8) }, bounds = Box(0f, 0.55f, 0f, 1.05f, 1.1f, 1.05f), boxes = new[] { Box(0f, 0.46f, 0f, 0.92f, 0.96f, 0.92f) }, setup = (root, rig) => Station(root, CraftingStationKind.Mill, At(0f, 1.05f, 0.1f), At(0f, 0.34f, 0.74f)) };
            yield return new FarmDesign { id = "forno_barro", name = "Forno de Barro", description = "Forno a lenha redondo, com boca de tijolo. Assa pão, pizza, torta e bolo.", masculine = true, tier = BuildTier.Stone, health = 900f, cost = new[] { ("pedra", 30), ("madeira", 8) }, debris = "bloco", bounds = Box(0f, 0.95f, 0f, 1.6f, 1.95f, 1.6f), boxes = new[] { Box(0f, 0.36f, 0f, 1.56f, 0.86f, 1.56f), Box(0f, 1.1f, -0.22f, 1.3f, 0.66f, 0.9f), Box(0f, 1.66f, -0.28f, 0.34f, 0.6f, 0.34f), Box(0.52f, 1.05f, 0.45f, 0.2f, 0.55f, 0.5f), Box(-0.52f, 1.05f, 0.45f, 0.2f, 0.55f, 0.5f) }, setup = (root, rig) => { Station(root, CraftingStationKind.Oven, At(0f, 1f, 0.75f), At(-0.2f, 0.8f, 0.2f), At(0.2f, 0.8f, 0.08f)); Embers(root, At(0f, 1.05f, 1f)); } };
            yield return new FarmDesign { id = "fogao_lenha", folder = "COZINHA", name = "Fogão a Lenha", description = "Forno de tijolo com chapa e chaminé, para dentro de casa. Assa dois pratos de uma vez: pão, pizza, bolo e o que couber na boca.", masculine = true, tier = BuildTier.Stone, health = 900f, cost = new[] { ("pedra", 24), ("metal", 8), ("madeira", 6) }, debris = "bloco", bounds = Box(0f, 1.04f, 0f, 1.44f, 2.08f, 0.86f), boxes = new[] { Box(0f, 0.46f, 0f, 1.42f, 0.92f, 0.82f), Box(-0.45f, 1.5f, -0.17f, 0.24f, 1.16f, 0.24f) }, setup = (root, rig) => { Station(root, CraftingStationKind.Oven, At(0f, 1f, 0.1f), At(-0.24f, 0.425f, 0.06f), At(0.24f, 0.425f, 0.06f)); Embers(root, At(0f, 0.55f, 0.7f)); } };
            yield return new FarmDesign { id = "mesa_preparo", folder = "COZINHA", name = "Mesa de Preparo", description = "Tábua, facas e espaço para fazer bagunça. Sove a massa, monte sanduíches e esprema sucos aqui.", health = 420f, cost = new[] { ("madeira", 20), ("metal", 3) }, bounds = Box(0f, 0.8f, 0f, 1.46f, 1.6f, 0.78f), boxes = new[] { Box(0f, 0.46f, 0f, 1.44f, 0.92f, 0.74f), Box(0f, 1.26f, -0.34f, 1.44f, 0.7f, 0.07f) }, setup = (root, rig) => Station(root, CraftingStationKind.PrepTable, At(0f, 1.1f, 0f), At(0f, 0.94f, 0.1f), At(-0.42f, 0.92f, 0.16f)) };
            yield return new FarmDesign { id = "batedeira", folder = "COZINHA", name = "Batedeira de Manteiga", description = "Barril, leite e braço. Faz manteiga, iogurte e sorvete, e dispensa academia.", health = 320f, cost = new[] { ("madeira", 14), ("metal", 2) }, bounds = Box(0f, 0.62f, 0f, 0.66f, 1.24f, 0.66f), boxes = new[] { Box(0f, 0.42f, 0f, 0.5f, 0.84f, 0.5f) }, setup = (root, rig) => Station(root, CraftingStationKind.Churn, At(0f, 0.9f, 0f), At(0.2f, 0.06f, 0.24f)) };

            yield return new FarmDesign { id = "placa_texto", name = "Placa com Texto", description = "Escreva o que quiser: o nome da fazenda, um aviso, uma ameaça ao ladrão de galinha.", health = 120f, cost = new[] { ("madeira", 5) }, bounds = Box(0f, 0.8f, 0f, 1.45f, 1.6f, 0.16f), boxes = new[] { Box(0f, 1.2f, 0f, 1.42f, 0.62f, 0.14f), Box(0.5f, 0.45f, -0.05f, 0.1f, 0.9f, 0.1f), Box(-0.5f, 0.45f, -0.05f, 0.1f, 0.9f, 0.1f) }, setup = Sign };
            yield return new FarmDesign { id = "pier", name = "Píer", description = "Módulo de 3 metros sobre estacas que descem até o fundo. Emenda nos quatro lados e tem cabeço para amarrar barco.", masculine = true, health = 700f, cost = new[] { ("madeira", 16), ("metal", 1) }, debris = "bloco", bounds = Box(0f, -0.1f, 0f, 3f, 0.3f, 3f), boxes = new[] { Box(0f, -0.12f, 0f, 3f, 0.24f, 3f), Box(1.36f, 0.14f, 0f, 0.15f, 0.28f, 0.15f), Box(-1.36f, 0.14f, 0f, 0.15f, 0.28f, 0.15f) }, setup = (root, rig) => root.AddComponent<FarmPier>().moorings = new[] { At(1.36f, 0.13f, 0f), At(-1.36f, 0.13f, 0f) } };
            yield return new FarmDesign { id = "pier_escada", name = "Escada de Píer", description = "Desce do tablado até dentro da água, para subir nadando, ou até a areia da praia.", health = 500f, cost = new[] { ("madeira", 12) }, debris = "bloco", bounds = Box(0f, -0.9f, 0f, 2.4f, 2f, 3f), boxes = new Bounds[0], setup = (root, rig) => { Ramp(root, At(0f, -1.11f, 0f), At(2.2f, 0.1f, 3.66f), 34.9f); root.AddComponent<FarmPier>().isStairs = true; } };
        }

        static float BarnHeight(float x)
        {
            float t = -x;
            return t >= 0.45f ? 1.75f * (1.5f - t) / 1.05f : 1.75f + (0.45f - t) / 1.95f;
        }

        static Bounds[] Steps(float top, Func<float, float> height)
        {
            var boxes = new Bounds[6];
            for (int i = 0; i < boxes.Length; i++)
            {
                float x = -1.25f + i * 0.5f;
                float tall = Mathf.Max(0.1f, height(-x));
                boxes[i] = Box(x, tall * 0.5f, 0f, 0.5f, tall, 0.2f);
            }
            return boxes;
        }

        static Bounds[] BedBoxes(bool trellis)
        {
            var boxes = new List<Bounds> { Box(0f, 0.1f, 0.8f, 3.3f, 0.58f, 0.1f), Box(0f, 0.1f, -0.8f, 3.3f, 0.58f, 0.1f), Box(1.56f, 0.1f, 0f, 0.1f, 0.58f, 1.6f), Box(-1.56f, 0.1f, 0f, 0.1f, 0.58f, 1.6f), Box(0f, 0.04f, 0f, 3.04f, 0.5f, 1.52f) };
            if (trellis) boxes.Add(Box(0f, 1.1f, -0.8f, 3.1f, 1.6f, 0.08f));
            return boxes.ToArray();
        }

        static void Ramp(GameObject root, Vector3 center, Vector3 size, float pitch)
        {
            GameObject slab = BuildKit.NewObject("Rampa", root.transform, Layers.structure);
            slab.transform.SetLocalPositionAndRotation(center, Quaternion.Euler(pitch, 0f, 0f));
            AddBox(slab, Vector3.zero, size);
        }

        static void AviaryWalls(GameObject root)
        {
            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f;
                if (i == 0) continue;
                GameObject side = BuildKit.NewObject("Tela" + i, root.transform, Layers.structure);
                side.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
                AddBox(side, At(0f, 1.15f, 1.247f), At(1.06f, 2.4f, 0.08f));
            }
        }

        static void Feeder(GameObject root, Dictionary<string, GameObject> rig, bool water, float empty, float full)
        {
            var trough = root.AddComponent<FarmTrough>();
            trough.holdsWater = water;
            trough.capacity = water ? 40f : 30f;
            trough.filling = rig["Nivel"].transform;
            trough.emptyHeight = empty;
            trough.fullHeight = full;
            trough.places = water ? new[] { At(0f, 0f, 1f), At(0f, 0f, -1f), At(1.3f, 0f, 0f), At(-1.3f, 0f, 0f) } : new[] { At(-0.6f, 0f, 0.8f), At(0.6f, 0f, 0.8f), At(-0.6f, 0f, -0.8f), At(0.6f, 0f, -0.8f) };
            rig["Nivel"].SetActive(false);
        }

        static void Nest(GameObject root, params Vector3[] places) => root.AddComponent<FarmNest>().places = places;

        static void Shelter(GameObject root, Bounds room, bool birds, params Vector3[] points)
        {
            var shelter = root.AddComponent<FarmShelter>();
            shelter.room = room;
            shelter.holdsBirds = birds;
            shelter.points = points;
        }

        static void Bed(GameObject root) => Extra(root, "CropBed", ("tiles", new Vector2Int(2, 1)), ("soilHeight", 0.3f));

        static void Extra(GameObject root, string type, params (string field, object value)[] values)
        {
            Type found = typeof(StructurePiece).Assembly.GetType("Ilhado." + type);
            if (found == null)
            {
                Debug.LogWarning("[Builder] Fazenda sem o componente " + type);
                return;
            }
            Component made = root.AddComponent(found);
            foreach ((string field, object value) in values) found.GetField(field)?.SetValue(made, value);
        }

        static void Station(GameObject root, CraftingStationKind kind, Vector3 work, params Vector3[] foods)
        {
            CookSpot spot = KitchenStations.Equip(root, kind, work, foods);
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "Pilao") spot.plunger = child;
                if (child.name != "Pedra") continue;
                spot.spinner = child;
                spot.spinAxis = Vector3.up;
                spot.spinSpeed = 190f;
            }
        }

        static void Well(GameObject root, Dictionary<string, GameObject> rig)
        {
            var well = root.AddComponent<FarmWell>();
            well.bucket = rig["Balde"].transform;
            well.rope = rig["Corda"].transform;
            well.crank = rig["Manivela"].transform;
        }

        static void Windmill(GameObject root, Dictionary<string, GameObject> rig)
        {
            var mill = root.AddComponent<FarmMill>();
            mill.head = rig["Cabeca"].transform;
            mill.sails = rig["Pas"].transform;
            Station(root, CraftingStationKind.Mill, At(-0.82f, 1.1f, 1.7f), At(-0.82f, 0.9f, 1.68f));
        }

        static void Sign(GameObject root, Dictionary<string, GameObject> rig)
        {
            var sign = root.AddComponent<FarmSign>();
            sign.center = At(0f, 1.2f, 0.048f);
            sign.area = new Vector2(1.22f, 0.5f);
        }

        static Ingredient[] FarmCost(Context context, (string id, int amount)[] wanted)
        {
            var cost = new List<Ingredient>();
            foreach ((string id, int amount) in wanted)
            {
                ItemDefinition item = null;
                foreach (string guid in AssetDatabase.FindAssets(id + " t:ItemDefinition", new[] { AssetPaths.itemsFolder }))
                {
                    var candidate = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                    if (candidate != null && candidate.id == id) item = candidate;
                }
                if (item != null) cost.Add(new Ingredient { item = item, amount = amount });
                else Debug.LogWarning("[Builder] Fazenda sem o material " + id);
            }
            return cost.Count > 0 ? cost.ToArray() : Cost(context.wood, 6);
        }

        static Mesh FarmMesh(Context context, FarmDesign design, BlenderPart part) => CachedFarm(design.id + "_" + part.name.ToLowerInvariant(), part);

        static readonly Dictionary<string, Mesh> farmMeshes = new Dictionary<string, Mesh>();

        static Mesh CachedFarm(string key, BlenderPart part)
        {
            if (farmMeshes.TryGetValue(key, out Mesh mesh) && mesh != null) return mesh;
            return farmMeshes[key] = BuildKit.SaveMesh(part.ToMesh(key), meshFolder + "/Fazenda_" + key + ".asset");
        }

        static void AddFarm(List<BuildPiece> pieces, Context context)
        {
            farmMeshes.Clear();
            bool background = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;
            foreach (FarmDesign design in FarmDesigns())
            {
                if (pieces.Exists(piece => piece.id == design.id)) continue;
                if (!System.IO.File.Exists("Assets/Ilhado/Modelos/" + design.folder + "/" + design.id + ".bytes")) Debug.LogWarning("[Builder] Fazenda sem o modelo " + design.id);
                else pieces.Add(CreatePiece(FarmSpec(design, context), context));
            }
            pieces.Add(CreatePiece(StringLights(context), context));
            pieces.Add(CreatePiece(BarnLantern(context), context));
            ShaderUtil.allowAsyncCompilation = background;
        }

        static Spec BarnLantern(Context context)
        {
            BlenderModel model = BlenderModel.Load("CURRAL/lampiao_celeiro");
            Bounds bounds = Box(0f, -0.06f, 0.24f, 0.3f, 0.66f, 0.48f);
            var design = new LampDesign { id = "lampiao_celeiro", name = "Lampião de Celeiro", noun = "o lampião", mount = MountKind.Wall, tier = BuildTier.Metal, intensity = 4.6f, range = 15f, flicker = 0.05f, sway = 0.006f, swing = 2f, castShadow = false, bounds = bounds };
            var meshes = new Dictionary<string, Mesh>();
            var rig = new LampRig();
            return new Spec
            {
                id = design.id,
                displayName = design.name,
                description = "Prende na parede do celeiro, em qualquer parede e no mourão da porteira. Acende e apaga.",
                kind = PieceKind.Placeable,
                mount = MountKind.Wall,
                group = BuildGroup.Farm,
                tier = BuildTier.Metal,
                maxHealth = 120f,
                cost = FarmCost(context, new[] { ("metal", 4), ("madeira", 1) }),
                boundsCenter = bounds.center,
                boundsSize = bounds.size,
                debris = "pequeno",
                puff = "poeira_pequena",
                iconEuler = new Vector3(0f, -48f, 0f),
                visual = (parts, ctx) => LampVisual(parts, ctx, design, model, meshes, rig),
                colliders = (root, parts) => AddBox(root, At(0f, -0.08f, 0.24f), At(0.2f, 0.5f, 0.44f)),
                components = (root, parts, ctx) => LampComponents(root, design, rig)
            };
        }

        static void Embers(GameObject root, Vector3 place)
        {
            GameObject holder = BuildKit.NewObject("LuzBrasa", root.transform, Layers.structure);
            holder.transform.localPosition = place;
            var light = holder.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.67f, 0.4f, 1f);
            light.range = 9f;
            light.intensity = 3f;
            light.shadows = LightShadows.None;
            var glow = root.AddComponent<FarmGlow>();
            glow.lamp = light;
            glow.intensity = 3f;
            glow.range = 9f;
        }

        static Spec StringLights(Context context)
        {
            BlenderModel model = BlenderModel.Load("CURRAL/varal_luz");
            var design = new LampDesign { id = "varal_luz", name = "Varal de Luz", noun = "o varal", tier = BuildTier.Wood, intensity = 6.5f, range = 19f, flicker = 0f, sway = 0f, castShadow = false };
            var meshes = new Dictionary<string, Mesh>();
            var rig = new LampRig();
            return new Spec
            {
                id = design.id,
                displayName = design.name,
                description = "Nove lâmpadas num fio entre dois postes de 4 metros. Festa na roça toda noite.",
                kind = PieceKind.Placeable,
                group = BuildGroup.Farm,
                tier = BuildTier.Wood,
                maxHealth = 140f,
                cost = FarmCost(context, new[] { ("madeira", 6), ("metal", 3) }),
                boundsCenter = At(0f, 1.3f, 0f),
                boundsSize = At(4.1f, 2.6f, 0.2f),
                debris = "pequeno",
                puff = "poeira_pequena",
                iconEuler = ViewToPose(new Vector3(8f, 160f, 0f)),
                visual = (parts, ctx) => LampVisual(parts, ctx, design, model, meshes, rig),
                colliders = (root, parts) =>
                {
                    AddBox(root, At(2f, 1.3f, 0f), At(0.15f, 2.6f, 0.15f));
                    AddBox(root, At(-2f, 1.3f, 0f), At(0.15f, 2.6f, 0.15f));
                },
                components = (root, parts, ctx) => LampComponents(root, design, rig)
            };
        }

        static Spec FarmSpec(FarmDesign design, Context context)
        {
            BlenderModel model = BlenderModel.Load(design.folder + "/" + design.id);
            var rig = new Dictionary<string, GameObject>();
            if (design.fenceLength > 0f) design.bounds = Box(0f, 0.6f, 0f, design.fenceLength, 1.25f, Mathf.Max(0.2f, design.fenceThickness));
            return new Spec
            {
                id = design.id,
                displayName = design.name,
                description = design.description,
                kind = design.kind,
                group = BuildGroup.Farm,
                tier = design.tier,
                maxHealth = design.health,
                cost = FarmCost(context, design.cost),
                boundsCenter = design.bounds.center,
                boundsSize = design.bounds.size,
                debris = design.debris,
                puff = "poeira_pequena",
                iconEuler = ViewToPose(design.view),
                visual = (parts, ctx) => FarmVisual(parts, ctx, design, model, rig),
                colliders = (root, parts) => FarmColliders(root, design, rig),
                components = (root, parts, ctx) => FarmComponents(root, parts, ctx, design, rig)
            };
        }

        static GameObject FarmPart(Parts parts, Transform parent, string label, BlenderPart part, FarmDesign design, Context context)
        {
            Material material = part.name.StartsWith("Vidro") ? BuildKit.Load<Material>(AssetPaths.paletteGlassMaterial) : part.name == "Brilho" ? context.glow : context.lit;
            GameObject made = AddPart(parts, parent, label, FarmMesh(context, design, part), material);
            if (!parts.ghost && (part.name.StartsWith("Vidro") || part.name == "Brilho")) Quiet(made);
            return made;
        }

        static void FarmVisual(Parts parts, Context context, FarmDesign design, BlenderModel model, Dictionary<string, GameObject> rig)
        {
            rig.Clear();
            if (design.fenceLength > 0f)
            {
                FenceVisual(parts, context, design, model, rig);
                return;
            }
            int layer = parts.ghost ? ghostLayer : Layers.structure;
            foreach (BlenderPart part in model.parts)
            {
                if (IsMarker(part)) continue;
                if (parts.ghost && (part.name == "Tela1" || part.name == "Tela2" || part.name == "Conteudo" || part.name == "Nivel")) continue;
                if (part.name == "Poste")
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        GameObject post = FarmPart(parts, parts.visual, "Poste" + (side < 0 ? 0 : 1), part, design, context);
                        post.transform.localPosition = At(side * BuildingSystem.halfCell, 0f, 0f);
                        if (!parts.ghost) parts.posts.Add(post);
                    }
                    continue;
                }
                Transform parent = parts.visual;
                string hinge = part.name.StartsWith("Vidro") && part.name.Length > 5 ? part.name.Substring(5) : part.name;
                if (hinge.StartsWith("Folha"))
                {
                    if (!rig.TryGetValue("Eixo" + hinge, out GameObject axis))
                    {
                        rig["Eixo" + hinge] = axis = BuildKit.NewObject("Eixo" + hinge, parts.visual, layer);
                        axis.transform.localPosition = part.pivot;
                    }
                    parent = axis.transform;
                }
                if (part.name == "Pas") parent = rig["Cabeca"].transform;
                GameObject made = FarmPart(parts, parent, part.name, part, design, context);
                made.transform.position = part.pivot;
                rig[part.name] = made;
                if (part.name.StartsWith("Estaca"))
                {
                    parts.stilts.Add(made.transform);
                    if (!parts.ghost) AddBox(made, At(0f, -0.5f, 0f), At(0.2f, 1f, 0.2f));
                }
                if (parts.ghost) continue;
                if (part.name == "Conteudo") parts.contents.Add(made);
                if (part.name == "Tela1" || part.name == "Tela2") made.SetActive(false);
            }
        }

        static void FenceVisual(Parts parts, Context context, FarmDesign design, BlenderModel model, Dictionary<string, GameObject> rig)
        {
            int layer = parts.ghost ? ghostLayer : Layers.structure;
            var shape = parts.visual.parent.gameObject.AddComponent<FenceShape>();
            shape.length = design.fenceLength;
            shape.isGate = design.gate;
            shape.thickness = design.fenceThickness;
            var bends = new List<FenceBend>();
            foreach (BlenderPart part in model.parts)
            {
                if (part.name == "Poste" || part.name == "Canto") continue;
                Transform parent = parts.visual;
                if (design.gate)
                {
                    GameObject axis = BuildKit.NewObject("Eixo" + part.name, parts.visual, layer);
                    axis.transform.localPosition = part.pivot;
                    rig["Eixo" + part.name] = axis;
                    parent = axis.transform;
                }
                GameObject made = FarmPart(parts, parent, part.name, part, design, context);
                rig[part.name] = made;
                bends.Add(new FenceBend { filter = made.GetComponent<MeshFilter>(), source = made.GetComponent<MeshFilter>().sharedMesh, pivot = design.gate ? part.pivot.x : 0f, stretches = !design.gate });
            }
            shape.bends = bends.ToArray();
            shape.posts = new Transform[2];
            shape.corners = new GameObject[2];
            shape.plains = new GameObject[2];
            for (int side = 0; side < 2; side++)
            {
                GameObject holder = BuildKit.NewObject("Ponta" + side, parts.visual, layer);
                holder.transform.localPosition = At((side == 0 ? -0.5f : 0.5f) * design.fenceLength, 0f, 0f);
                shape.posts[side] = holder.transform;
                if (model.Has("Poste")) shape.plains[side] = FarmPart(parts, holder.transform, "Poste", model.Part("Poste"), design, context);
                if (!model.Has("Canto")) continue;
                if (parts.ghost && model.Has("Poste")) continue;
                shape.corners[side] = FarmPart(parts, holder.transform, "Canto", model.Part("Canto"), design, context);
                if (model.Has("Poste")) shape.corners[side].SetActive(false);
            }
            if (design.gate) shape.plains = new GameObject[0];
        }

        static void FarmColliders(GameObject root, FarmDesign design, Dictionary<string, GameObject> rig)
        {
            if (design.fenceLength > 0f)
            {
                var shape = root.GetComponent<FenceShape>();
                if (design.gate)
                {
                    for (int side = -1; side <= 1; side += 2) AddBox(root, At(side * design.fenceLength * 0.5f, 0.6f, 0f), At(design.fenceThickness, 2.2f, design.fenceThickness));
                    return;
                }
                shape.barriers = new BoxCollider[2];
                for (int i = 0; i < 2; i++)
                {
                    GameObject barrier = BuildKit.NewObject("Barreira" + i, root.transform, Layers.structure);
                    barrier.transform.localPosition = At((i - 0.5f) * design.fenceLength * 0.5f, 0f, 0f);
                    shape.barriers[i] = AddBox(barrier, At(0f, 0.42f, 0f), At(design.fenceLength * 0.5f, 1.55f, design.fenceThickness));
                }
                return;
            }
            foreach (Bounds box in design.boxes ?? new[] { design.bounds }) AddBox(root, box.center, box.size);
        }

        static void FarmComponents(GameObject root, Parts parts, Context context, FarmDesign design, Dictionary<string, GameObject> rig)
        {
            if (design.fenceLength > 0f)
            {
                var fence = root.AddComponent<FenceSection>();
                fence.shape = root.GetComponent<FenceShape>();
                fence.isGate = design.gate;
            }
            if (design.leafSize.x > 0f) FarmDoor(root, parts, context, design, rig);
            if (design.slots.x > 0)
            {
                StorageBox box = design.id == "silo" ? root.AddComponent<FarmSilo>() : root.AddComponent<StorageBox>();
                box.width = design.slots.x;
                box.height = design.slots.y;
                box.title = design.name;
                box.masculine = design.masculine;
                box.visual = CrateBuilder.AddVisual(root, parts.movers, parts.contents);
                box.visual.openSfx = SfxId.ChestOpen;
            }
            if (design.faces)
            {
                var furniture = root.AddComponent<Furniture>();
                furniture.faces = new[] { rig["Tela0"], rig["Tela1"], rig["Tela2"] };
                furniture.variants = 3;
                furniture.variantAction = "Trocar a roupa";
            }
            if (design.setup != null) design.setup(root, rig);
        }

        static void FarmDoor(GameObject root, Parts parts, Context context, FarmDesign design, Dictionary<string, GameObject> rig)
        {
            var door = root.AddComponent<Door>();
            door.hinge = rig["EixoFolhaE"].transform;
            door.twinHinge = rig.TryGetValue("EixoFolhaD", out GameObject twin) ? twin.transform : null;
            door.bothWays = true;
            door.gapWidth = design.gap;
            door.noun = design.noun;
            door.openAngle = 96f;
            door.swingSpeed = design.leafSize.x > 1.2f ? 3f : 5f;
            door.shockFxPrefab = Vfx(context, "choque");
            var leaves = new List<Transform>();
            foreach (Transform hinge in new[] { door.hinge, door.twinHinge })
            {
                if (hinge == null) continue;
                float way = hinge == door.hinge ? 1f : -1f;
                GameObject leaf = BuildKit.NewObject("Folha", hinge, Layers.structure);
                AddBox(leaf, At(way * design.leafSize.x * 0.5f, design.leafSize.y * 0.5f + 0.08f, 0f), design.leafSize);
                leaves.Add(leaf.transform);
            }
            if (root.TryGetComponent(out FenceShape shape)) shape.leaves = leaves.ToArray();
            GameObject anchor = BuildKit.NewObject("Tranca", leaves[0], Layers.structure);
            anchor.transform.localPosition = At(design.leafSize.x - 0.14f, design.leafSize.y > 1.5f ? 1.24f : 0.8f, 0f);
            door.lockAnchor = anchor.transform;
            door.padlockModels = new[] { LockModel(parts, anchor.transform, context, false) };
            door.keypadModels = new[] { LockModel(parts, anchor.transform, context, true) };
        }
    }
}
