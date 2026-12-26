# Detector de defeitos de geometria (Abismo)

Lê o que o jogo recebe (os `.bytes` de `Assets/Ilhado/Modelos/ABISMO` e `DEADZONE/abismo*`), nunca o script. Python puro com numpy e scipy, sem Blender e sem Unity.

## Rodar
```
python Modelagem/ABISMO_detector.py capela ponte        uma ou mais peças (até 4 ao mesmo tempo)
python Modelagem/ABISMO_detector.py abismo abismo_d_boca   zona morta (Estação Nadir e lugares)
python Modelagem/ABISMO_detector.py tudo                todas, uns 5 a 8 min
python Modelagem/ABISMO_detector.py ponte +fresta +fino    só algumas classes (apaga as outras do arquivo!)
python Modelagem/ABISMO_detector_tabela.py              refaz docs/defeitos81.md
```
Sai em `Logs/detector/<peça>.txt` (para ler) e `.json` (para as ferramentas); a zona morta sai com `nadir_` na frente. Posição sempre em metros, eixos da Unity, relativa à peça. Rode de novo depois de cada exportação: o número da peça que você mexe tem de cair, e as outras classes não podem subir.

## Classes
| classe | o que é |
|---|---|
| zfighting | duas faces para o mesmo lado, a menos de 5,6 mm, com cor ou sombra diferente, vistas. Grave abaixo de 0,7 mm (pisca), médio até 2,5 mm. Faces de costas uma para a outra não entram: o material só desenha a frente. |
| vazado | face vista por trás de onde o jogador pode estar: o jogo não desenha, então aparece o fundo. |
| solto | pedaço que não encosta em nada (1,6 cm de tolerância) nem está ligado ao resto. |
| fresta | vão de 1,6 a 16 cm entre partes de pedra que deviam se juntar. |
| atravessa | móvel dentro de parede ou de outro móvel, e baú ou caixa com coisa dentro. |
| virado | baú ou caixa sem espaço na frente, ou com móvel colado. A frente do baú do jogo é o lado **-Z** da marca. |
| passagem | porta, passagem marcada ou vão sem porta com algo no caminho a menos de 1 m. |
| fino | piso onde se anda, borda à mostra, com menos de 25 cm ou sem a face da lateral. |
| letreiro | texto, desenho ou chapa fina que sai do que segura. |

Gravidade 3 é o que o dono notaria andando, 2 é visível de perto, 1 é aviso.

"Visto" quer dizer: há linha livre até um olho a 1,6 m de um ponto onde dá para andar. Os pontos saem dos colisores (`solido`, `casca`, `terra`) por caminhada a partir de fora e das marcas.

## Acabamento depois de exportar
A Cidadela sai com `ABISMO_remata` (planos e avessos dentro do Blender) e depois `python Modelagem/ABISMO_remenda.py -avesso cidadela`. As outras peças levam `python Modelagem/ABISMO_remenda.py <peça>`.

## Conferir com imagem, sem o jogo
```
python Modelagem/ABISMO_detector_foto.py capela,ponte vazado Logs/v.jpg 16 2       16 sorteados de gravidade 2 ou mais
python Modelagem/ABISMO_detector_foto.py ponte - Logs/v.jpg 16 1 12,40,77            por número
```
O retrato é a própria geometria exportada, só com as faces da frente, como no jogo. Magenta é o vazio, vermelho é face vista por trás, laranja com amarelo é o baú do jogo (amarelo é a frente).

## Modo do jogo `-olhos`
Anda pelas salas e fachadas (olho a 1,6 m, 4 lados por sala, fachadas a uns 3,5 m) e tira uma foto de 1600x900 de cada, mais uma a 1,5 m de cada achado do json.
```
PORT=$(cat v8/<FRENTE>/.port) bash tools/runL.sh v8/<FRENTE> olhos "3" 600 -olhos capela,nadir_abismo -olhosPasta v8/<FRENTE>/Logs/detector -pastaDados v8/<FRENTE>/dados
```
| opção | padrão | |
|---|---|---|
| `-olhos` | capela | nomes dos json, sem extensão |
| `-olhosPartes` | salas,achados | só `salas` ou só `achados` |
| `-olhosSo` | tudo | começo do nome da vista: `sala03`, `fachada` |
| `-olhosMax` | 60 | achados por peça, um de cada classe por vez |
| `-olhosGrave` | 3 | gravidade mínima |
| `-olhosClasses`, `-olhosIds` | todas | `vazado,fresta` ou `12,40` |
| `-olhosPerto` | 1.5 | distância; coisa grande é vista de mais longe |
| `-olhosLuz` | 1 | lanterna só nos achados; `0` mostra a luz real |
| `-hora` | 0.45 | hora do dia |

O jogo mostra a geometria que está **na build**. Depois de mexer nos `.bytes`, rode `AbismoBuilder.Run` (ou `DeadzoneBuilder.Run`) antes de fotografar. Se a peça não existe naquele mundo, o `autopilot.txt` avisa: troque a `SEED`.

## O que ele não vê
Leitura (quadro que ninguém entende), gosto, móvel que não combina com o lugar, água, cor da caverna, e coisas que o jogo cria sozinho além de baús. Móvel de frente para a parede só é conferido em baús e caixas: a geometria não diz qual é a frente de uma mesa.
