# Para quem quer mexer no projeto

## Como abrir no Unity

1. Unity Hub → **Add** → **Add project from disk** → escolha esta pasta (`Ilhado`).
2. Abra com o **Unity 6000.7.1f1** (Unity 6.7 LTS). A primeira abertura importa tudo e demora alguns minutos.
3. Menu **Ilhado → Abrir Cena do Jogo** e aperte **Play**.

Para gerar um executável, use **Ilhado → Build Windows (Distribuição)**. A versão 0.4.0 fica em `Builds/Ilhado-0.4.0/Ilhado.exe`. O menu **Build Windows (Dev)** grava em `Builds/Expansao/`. O ZIP distribuível é `Builds/Ilhado-0.4.0-Windows.zip`. Extraia tudo antes de executar. Para regenerar os modelos e efeitos antes de compilar, use `Ilhado.EditorTools.BuildTools.RebuildDistribution` no modo batch do Unity.

## Como o projeto é montado

Quase tudo é gerado por código: materiais, modelos low-poly, ícones, prefabs e a cena, pelos geradores em `Assets/Ilhado/Editor/`, menu **Ilhado → Montar Projeto**.
Rodar de novo **sobrescreve** os assets gerados (pastas Art, Meshes, Prefabs, Data, Scenes). Mudanças permanentes vão no gerador correspondente:

| Gerador | O que cria |
| --- | --- |
| `SetupBuilder`, `ArtBuilder` | Configurações do projeto, paleta e materiais |
| `ItemBuilder`, `WeaponBuilder`, `BuildingBuilder`, `BossBuilder` | Itens, armas, mods, peças de construção, chefes e relíquias |
| `ItemDatabaseBuilder`, `IconBuilder`, `LootBuilder`, `CraftingBuilder` | Banco de itens, ícones, tabelas de saque e receitas |
| `WorldBuilder` | Os 3 mapas, props e pontos de interesse |
| `PlayerBuilder`, `EnemyBuilder` | Jogador, personagem, inimigos, comerciante e lojas |
| `RenderBuilder`, `NetworkBuilder`, `SceneBuilder` | Tela pixelada, prefabs de rede e a cena |

## Testes automáticos

**Ilhado → Verificar expansão** verifica a troca de controles, o saque, o alinhamento das miras abertas e três sementes por mapa. Para testar com janela oculta e GPU, acrescente `-offscreenShots` ao AutoPilot. Use `-shots <diretório>` para separar os resultados e a mesma porta nos dois processos. O host de teste deve usar `-loopback`. Para conferir os chefes, use `-map 0 -gallery 3`, `-map 1 -gallery 3` ou `-map 2 -gallery 4`.

`Ilhado.exe -autopilot host -loopback` joga sozinho uns 2 minutos e salva prints e um relatório (`autopilot.txt`) em `%USERPROFILE%\AppData\LocalLow\Ilhado\Ilhado\AutoPilot`.
Para repetir o teste da faca, execute `Ilhado.exe -autopilot host -loopback -port 17808 -meleeTest -offscreenShots -duration 17`. O relatório mostra os passos e o dano em sete posições, incluindo distância excessiva, parede na frente e obstáculo ao lado.

Para verificar a confirmação em rede, aumente a duração do host para 35 segundos. Abra outra instância com `-autopilot client -loopback -address 127.0.0.1 -port 17808 -meleeTest -offscreenShots -duration 14` enquanto o host carrega. Compare o dano remoto no relatório do host com o dano e a contagem de impactos em `autopilot_cliente.txt`. Deve haver uma confirmação e um som de impacto por golpe que acertar o inimigo.

Teste multiplayer sem janela: um processo com `-batchmode -nographics -autopilot host -loopback` e outro com `-batchmode -nographics -autopilot client -address 127.0.0.1`.
