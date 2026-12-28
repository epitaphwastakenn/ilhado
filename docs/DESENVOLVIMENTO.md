# Para quem quer mexer no projeto

## Como abrir no Unity

1. Unity Hub → **Add** → **Add project from disk** → escolha esta pasta (`Ilhado`).
2. Abra com o **Unity 6000.7.1f1** (Unity 6.7 LTS). A primeira abertura importa tudo e demora alguns minutos.
3. Menu **Ilhado → Abrir Cena do Jogo** e aperte **Play**.

Para gerar um executável, use **Ilhado → Build Windows (Distribuição)**: ele sai em `Builds/Ilhado-<versão>/Ilhado.exe`. **Ilhado → Empacotar release** monta o ZIP e o `version.json` em `Builds/Release/`. O menu **Build Windows (Dev)** grava em `Builds/Expansao/`. Para regenerar os modelos e efeitos antes de compilar, use `Ilhado.EditorTools.BuildTools.RebuildDistribution` no modo batch do Unity.

As novidades que o jogo mostra ao se atualizar saem do `NOTAS.txt`. A tela só mostra 12 linhas por versão, com uns 85 caracteres cada, então ponha o mais importante primeiro. A lista completa fica em [MUDANCAS.md](MUDANCAS.md).

## Como o projeto é montado

Quase tudo é gerado por código: materiais, modelos low-poly, ícones, prefabs e a cena, pelos geradores em `Assets/Ilhado/Editor/`, menu **Ilhado → Montar Projeto**.
Rodar de novo **sobrescreve** os assets gerados (pastas Art, Meshes, Prefabs, Data, Scenes). Mudanças permanentes vão no gerador correspondente:

| Gerador | O que cria |
| --- | --- |
| `SetupBuilder`, `ArtBuilder` | Configurações do projeto, paleta e materiais |
| `ItemBuilder`, `WeaponBuilder`, `BuildingBuilder`, `BossBuilder` | Itens, armas, mods, peças de construção, chefes e relíquias |
| `ItemDatabaseBuilder`, `IconBuilder`, `LootBuilder`, `CraftingBuilder` | Banco de itens, ícones, tabelas de saque e receitas |
| `WorldBuilder`, `CaveBuilder`, `CavernBuilder`, `AbismoBuilder`, `DeadzoneBuilder`, `AltarBuilder` | Os 4 mapas, props, cavernas, castelos e vila do Abismo, Zonas Mortas e altares |
| `VehicleBuilder`, `VehicleHeliBuilder`, `LampBuilder` | Veículos, helicóptero e luzes de base |
| `PlayerBuilder`, `EnemyBuilder` | Jogador, personagem, inimigos, comerciante e lojas |
| `WeatherBuilder`, `SceneryBuilder`, `WaterBuilder`, `FireBuilder` | Clima, céu e grama, água, fogo e explosões |
| `RenderBuilder`, `NetworkBuilder`, `SceneBuilder` | Tela pixelada, prefabs de rede e a cena |

## Modelos feitos no Blender

Chefes, bichos, veículos, armas pesadas, lampiões, comidas e os cenários da Zona Morta são esculpidos por scripts em `Modelagem/`. Cada script monta a peça, pinta com as cores da paleta do jogo e exporta para `Assets/Ilhado/Modelos/<pasta>/<nome>.bytes`:

`blender -b --factory-startup --python-use-system-env --python Modelagem/VEIC_jipe.py`, com `PYTHONPATH` apontando para `Modelagem/`.

`Modelagem/ilhado_blender.py` é a ponte: `swatch("Cor")` devolve o material de uma cor da `Palette`, `export("pasta/nome")` grava o arquivo e `preview("foto.png")` tira quatro fotos para conferir. No Unity, `BlenderModel.Load("pasta/nome")` entrega as malhas para o gerador. Mudou um modelo? Rode o script e depois **Ilhado → Montar Projeto**.

Os sons refeitos saem de `Modelagem/AUDIO_sons.py`, e as origens e licenças estão em `AUDIO.txt`.

## Mundos antigos

Um mundo salvo guarda só a semente e o que mudou nele, então o mesmo código precisa gerar sempre o mesmo terreno. Toda mudança de mapa fica atrás de `worldGeneration`: mundos criados antes da 0.6.0 usam a geração 1, os novos usam a 2. Nos testes, `-generation 1` ou `-generation 2` escolhe qual.

## Testes automáticos

**Ilhado → Verificar expansão** verifica a troca de controles, o saque, o alinhamento das miras abertas e três sementes por mapa. Para testar com janela oculta e GPU, acrescente `-offscreenShots` ao AutoPilot. Use `-shots <diretório>` para separar os resultados e a mesma porta nos dois processos. O host de teste deve usar `-loopback`. Para conferir os chefes, use `-map 0 -chefoes`, `-map 1 -chefoes` ou `-map 2 -chefoes`.

`Ilhado.exe -autopilot host -loopback` joga sozinho uns 2 minutos e salva prints e um relatório (`autopilot.txt`) em `%USERPROFILE%\AppData\LocalLow\Ilhado\Ilhado\AutoPilot`. Os mundos de teste ficam separados dos seus. Cada parte do jogo tem os próprios modos, registrados com `AutoPilot.RegisterMode` em `Assets/Ilhado/Scripts/Game/AutoPilot*.cs`.
Para repetir o teste da faca, execute `Ilhado.exe -autopilot host -loopback -port 17808 -meleeTest -offscreenShots -duration 17`. O relatório mostra os passos e o dano em sete posições, incluindo distância excessiva, parede na frente e obstáculo ao lado.

Para verificar a confirmação em rede, aumente a duração do host para 35 segundos. Abra outra instância com `-autopilot client -loopback -address 127.0.0.1 -port 17808 -meleeTest -offscreenShots -duration 14` enquanto o host carrega. Compare o dano remoto no relatório do host com o dano e a contagem de impactos em `autopilot_cliente.txt`. Deve haver uma confirmação e um som de impacto por golpe que acertar o inimigo.

Teste multiplayer sem janela: um processo com `-batchmode -nographics -autopilot host -loopback` e outro com `-batchmode -nographics -autopilot client -address 127.0.0.1`.

## Lugares do Abismo (Oficina)

Cada lugar é uma planta em Python: `Modelagem/LUGAR_*.py`. A `Modelagem/OFICINA.py` transforma a planta em paredes, escadas, corrimãos, móveis e colisão, e recusa o que se sobrepõe. Os móveis ficam em `OFICINA_acervo*.py`. O resultado vai para `Assets/Ilhado/Modelos/ABISMO/<lugar>.bytes`, que o `AbismoBuilder` transforma em prefab.

`python Modelagem/OFICINA_confere.py <lugar>` anda pelo arquivo exportado como um jogador e lista escada sem altura, porta para o nada, sala sem acesso, lugar em que se fica preso e faces que tremulam. `Modelagem/OFICINA_exemplo.py` é uma casa pequena para copiar.
