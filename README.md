# Ilhado (nome provisório)

Survival multiplayer em ilhas low-poly geradas por semente, com co-op e PvP no mesmo mundo.
Você nasce pelado na praia, saqueia vilas e bases militares, derruba árvores, constrói sua base, enfrenta acampamentos inimigos e, a cada 5 dias, um chefe gigante.
Co-op e PvP no mesmo mundo: dá pra fazer grupo com os amigos e raidar a base dos outros.

## Como abrir no Unity

1. Unity Hub → **Add** → **Add project from disk** → escolha esta pasta (`Ilhado`).
2. Abra com o **Unity 6000.7.1f1** (Unity 6.7 LTS). A primeira abertura importa tudo e demora alguns minutos.
3. Menu **Ilhado → Abrir Cena do Jogo** e aperte **Play**.

Para gerar um executável, use **Ilhado → Build Windows (Distribuição)**. A versão 0.4.0 fica em `Builds/Ilhado-0.4.0/Ilhado.exe`. O menu **Build Windows (Dev)** grava em `Builds/Expansao/`. O ZIP distribuível é `Builds/Ilhado-0.4.0-Windows.zip`. Extraia tudo antes de executar. Para regenerar os modelos e efeitos antes de compilar, use `Ilhado.EditorTools.BuildTools.RebuildDistribution` no modo batch do Unity.

## Alfa 0.4.0

- Todos os jogadores precisam usar a mesma versão. Os mundos novos ficam em `SavesV4`; os da 0.3.x continuam em `SavesV3` e não aparecem nesta versão.
- **Teclas novas:** Q/E inclinam (em terceira pessoa trocam o ombro), Z deita, segurar agachar desliza. Interagir passou para **F** e a lanterna para **L**.
- **Construção:** paredes encaixam em cima de paredes sem piso, e a construção não cai quando a fundação quebra. Machado tira 2 de madeira e picareta tira 1 de pedra por golpe; metal só cai com explosivo ou chefe. Inimigos comuns não ferem pedra nem metal. Portas de pedra e metal só abrem para o dono e o grupo; há cadeado e teclado com senha.
- **Casas:** as portas abrem, fecham e podem ser destruídas para você colocar a sua. As janelas são transparentes. As placas com nomes saíram. Cada vila tem um traçado próprio e a cidade tem prédios em que dá para subir.
- **Saque:** os itens ficam pelo chão e em cima dos móveis, com tema por cômodo. Armas são raras e aparecem com munição por perto.
- **Armas:** 21, em quatro grupos (civil, policial, caçador e militar), com modelos novos. Recuo maior e menos dano entre jogadores. O rifle de caça acerta na hora; os militares têm uma sniper pesada.
- **Chefes:** avisam por mais tempo, não repetem o mesmo golpe em sequência, mostram ponto fraco e têm pausas para você atacar.
- **Grupo:** veja "Jogando com os amigos". O menu principal lista sozinho os mundos abertos na rede.
- **Sobrevivência:** a noite é escura, a queda tira no máximo 25 e as muito altas quebram a perna por 30 s. Bandagem cura 50% e o kit médico 100%, e dá para usar os dois correndo.
- **Fabricação:** bancada de trabalho, bancada de armas, bigorna e fogueira.

## Alfa 0.3.1

- As cores do chão e das montanhas se misturam em degradê, sem um triângulo de cada cor. A luz também é suave no terreno; só os paredões de pedra mantêm um pouco de relevo facetado. O mapa (tela) usa as mesmas cores.
- O tempo passa 20% mais rápido: o ciclo completo caiu de 12 para 10 minutos (6:40 de dia e 3:20 de noite). Vale também para mundos já salvos.
- Os mundos da 0.3.0 continuam valendo.

## Alfa 0.3.0

- Todos os jogadores precisam usar a mesma versão. Os mundos novos ficam em `SavesV3`; os mundos da 0.2.x continuam em `SavesV2` e não aparecem nesta versão.
- Os mapas têm cerca de 3 vezes a área da 0.2.1, com montanhas, vulcão, mesas, cânions e fiordes de até cerca de 140 m. Cada mapa tem até 8 cavernas com cristais, minérios e caixas, boas para esconder base.
- São cerca de 38 locais por mapa, ligados por estradas: cidade média com ruas, vilas com igreja (o altar guarda uma melhoria épica), fazendas, acampamentos de pesca, acampamentos de sobreviventes e de inimigos, bases militares, postos, serraria, torre de vigia, mercado e cabanas. A maior parte do mapa continua livre para construção.
- As florestas são densas e têm dezenas de árvores de tamanhos e espécies diferentes. Os troncos não se atravessam.
- O personagem é um corpo único e arredondado, também nos inimigos humanoides. De mãos vazias nenhum braço aparece na tela; M1 soca com o braço esquerdo e M2 com o direito.
- Os tiros têm sons próprios por arma, com versão de perto e de longe, atraso pela distância e eco. O traçante é maior e mais brilhante; o clarão, as cápsulas, as marcas de bala e os impactos mudam conforme a superfície.
- Os chefes andam e pulam sobre casas e construções, não atravessam paredes e derrubam as árvores por onde passam. Construções do jogador no caminho deles sofrem dano.

## Alfa 0.2.1

- Todos os jogadores precisam usar a mesma versão. O formato da confirmação de dano na rede mudou. Os mundos da 0.2.0 continuam em `SavesV2`.
- A faca usa estocada. O instante de contato acompanha o movimento de cada arma. O servidor resolve primeiro a linha da mira e verifica a área ao redor quando ela passa junto ao alvo. O som de acerto e o recuo dependem dessa resposta.
- Passos variam por piso e movimento. Há sons de caminhada dos inimigos e ambientes de vento e floresta. São 133 arquivos WAV para 55 eventos em `Assets/Resources/FieldAudio/` e dois ambientes em `Assets/Resources/Ambience/`. Os efeitos restantes continuam sintetizados. Distribua `AUDIO.txt` junto do jogo.
- Os estilhaços acompanham a direção do impacto. Fumaça e poeira usam material translúcido. Golpes corpo a corpo em inimigos produzem um único efeito de contato.

## Alfa 0.2.0

- Use a mesma versão com todos os jogadores. O raio nominal passou de 176 para 352 metros nos três mapas. A geração mudou e os mundos novos ficam em `SavesV2`. Os mundos da 0.1.0 continuam em `Saves` e abrem pelo executável antigo em `Builds/Windows/`.
- Os mapas têm clareiras planas para bases, árvores maiores, lagos ou oásis e novas áreas de saque. Procure a Serraria, a Torre de Vigia e o Mercado Abandonado. A quantidade de clareiras varia com a semente.
- Em **Configurações → Alterar controles**, escolha teclado e mouse ou controle. Clique no botão da ação e pressione a nova tecla ou botão. Se já estiver em uso, as ações trocam de tecla. Esc cancela a captura. Restaurar controles redefine os dois dispositivos. Eixos analógicos, roda do mouse, modificadores da interface e atalhos de depuração permanecem fixos.
- No inventário, arraste o personagem para girá-lo. Ao pegar roupas ou melhorias de caixas, os espaços livres são preenchidos automaticamente. O que já está equipado fica no lugar. A coleta rápida também pode equipar armas e relíquias.
- A mira aberta usa a ponta laranja central como referência. As armas com luneta mantêm a sobreposição de zoom.
- A pasta `Assets/Resources/FieldAudio/` guarda 58 arquivos WAV para 28 eventos. O jogo carrega os arquivos locais e sintetiza os demais efeitos. As origens e licenças estão em `AUDIO.txt`.

## Jogando com os amigos (Radmin VPN)

1. Todo mundo instala o **Radmin VPN** e entra na mesma rede do Radmin.
2. Quem hospeda: **Hospedar** → escolha o mapa (Ilha, Tundra ou Deserto), o nome do mundo e a semente → **Criar e hospedar**. O jogo mostra o seu IP do Radmin (começa com `26.`).
3. Os amigos: o mundo aparece sozinho no menu principal e em **Entrar → Servidores na rede** (Radmin VPN ou mesma rede local). É só clicar em **Entrar**. Se não aparecer, digitem o IP do Radmin de quem hospeda, porta **7777** → **Conectar**.
4. Na primeira vez, o Windows pode perguntar se o Ilhado pode usar a rede: permita (redes privadas e públicas), senão os amigos não conseguem entrar.

O mundo fica salvo no computador de quem hospeda (salvamento automático a cada 5 minutos e ao sair). Para continuar outro dia, **Hospedar** → escolha o mundo salvo → **Continuar**. Cada jogador é reconhecido pelo nome, então use sempre o mesmo nome.

### Grupo

- Para todo mundo jogar junto, ligue **Co-op (grupo único)** ao hospedar: quem entra já cai no mesmo grupo. O host também liga e desliga dentro do jogo, na tela do grupo ou com `/coop`.
- Sem co-op, olhe para um amigo e aperte **P** para convidar, ou abra o grupo (**P**, ou a aba Grupo do inventário, ou o botão na pausa). Quem recebe aceita com **Y** ou recusa com **N**.
- Aliados não se ferem (nem com granada ou molotov), abrem as portas, caixas e camas uns dos outros, constroem no mesmo território e aparecem no minimapa, na bússola e no mapa. O líder pode dar nome ao grupo e remover alguém.
- O minimapa gira com você, fica com o norte fixo ou desliga em **Configurações → Minimapa**.

## Controles

| Ação | Teclado e mouse | Controle |
| --- | --- | --- |
| Mover / olhar | WASD / mouse | Analógicos |
| Correr / pular / agachar | Shift / Espaço / C ou Ctrl | L3 / A / B |
| Deslizar | Segure agachar correndo, ao cair de um pulo ou numa descida | B |
| Deitar / levantar | Z | Direcional ← |
| Inclinar para os lados (em 3ª pessoa troca o ombro) | Segure Q / E | |
| Atirar / mirar | Botão esquerdo / direito | RT / LT |
| Recarregar | R | X |
| Interagir (abrir, pegar, comer, negociar) | F | Y |
| Inventário | Tab ou I | Select |
| Mapa | M | Direcional ↑ |
| Atalhos (1 primária, 2 secundária, 3–9 itens) | 1–9 / rodinha | |
| Primeira / terceira pessoa | V | R3 |
| Construir | B | Direcional ↓ |
| Girar peça (com o modo construção aberto) | Q / rodinha | RB |
| Largar item na mão | G | |
| Lanterna | L | |
| Grupo / convidar quem está na mira | P | |
| Aceitar / recusar convite de grupo | Y / N | Direcional → / LB |
| Chat | Enter ou T (`/g mensagem` fala só com o grupo) | |
| Menu | Esc | Start |
| Intensidade dos pixels | F2 | |

O inventário ocupa a tela toda e tem as abas **Inventário**, **Fabricação**, **Grupo** e **Mapa**: personagem, armas e melhorias à esquerda, bolsos no meio e **Por perto** à direita, com o que está no chão até uns 3 m e a caixa aberta em cima.

| No inventário | Como |
| --- | --- |
| Mover, equipar, pegar do chão, largar | Arraste. Soltar em **Por perto** ou fora dos painéis larga no chão |
| Girar enquanto arrasta | R |
| Largar no chão | **Ctrl+clique** |
| Dividir a pilha | **Alt+arrastar** leva metade |
| Pegar, guardar na caixa aberta ou equipar | **Shift+clique** |
| Usar, equipar ou pegar | Duplo clique |
| Outras opções | Botão direito |
| Pôr na tecla | Mouse em cima do item (ou menu aberto) e o número: **1** arma primária, **2** secundária, **3 a 9** o resto |

Roupa com itens dentro pode ser trocada ou tirada direto: os itens se reorganizam na peça nova e nos bolsos livres, e só o que não couber cai no chão. Se sobrar espaço, a peça antiga vai para dentro da nova.

Tela de fabricação (aba **Fabricação** do inventário, ou **F** numa estação): cada linha mostra os materiais, a estação e o resultado; o que dá para fazer vem primeiro. Dá para filtrar por categoria, estação, "só o que posso fazer" e "só estações por perto", ou buscar pelo nome do item ou do material. **Setas** escolhem, **Enter** fabrica, **R** muda a quantidade (1, 5, máx.), **Q/E** trocam de categoria e **F** vai para a busca. No controle: direcional, **A**, **X**, **LB/RB** e **B** para fechar.

Fabricação: bandagem, pano, corda, taco, fogueira e a própria **Bancada de Trabalho** são feitos em qualquer lugar. Perto da **Bancada de Trabalho** (até 4 m): baús, cama, bandeira, mochila, cadeado, teclado, ferramentas de pedra e as outras estações. **Bancada de Armas**: munição e explosivos. **Bigorna**: ferramentas e armas brancas. **Fogueira**: comida.

## Como funciona

- **Inventário em grade**: grade de mãos (5x3) + grades extras de cada roupa (camisa, calça, colete, mochila). Roupas também dão armadura.
- **Armas**: 21 armas de fogo com recuo aprendível, mira, munição por tipo; facas, machados, picaretas, martelo, granadas, C4 e coquetel molotov.
- **Melhorias (mods)**: até 3 equipadas: balas magnéticas que fazem curva, balas bumerangue, bala-semente que planta arbusto, recuo-foguete pra voar, e mais 20. Caem quando você morre.
- **Construção**: fundações, paredes, portas (as de pedra e metal só você e seu grupo abrem; cadeado ou teclado com código trancam qualquer uma, até de madeira), janelas, pisos, escadas em madeira/pedra/metal; baús, cama (ponto de renascer), bandeira de território e fogueira. Paredes encaixam em cima de outras paredes, e destruir a fundação não derruba o resto. Na mão, só machado em madeira (2 por golpe) e picareta em pedra (1 por golpe); metal só cede com explosivos ou chefes. Tiros mal arranham madeira e pedra: para raidar use C4 e granadas.
- **Inimigos** vivem em acampamentos nos mapas e voltam com o tempo; de noite grupos saem caçando. Eles soltam **moedas**, que compram coisas no **comerciante** (zona segura, sem PvP).
- **Chefes**: a cada 5 dias um chefe gigante aparece na Arena. Quem pegar o baú dele leva uma **relíquia**, uma super melhoria. A cada 2 minutos, a posição de quem carrega a relíquia aparece no mapa e na bússola de todos por 5 segundos.
- **Sobrevivência**: vida, comida, água e estamina. Com comida e água altas a vida regenera. Na Tundra, sem roupa quente você congela.
- **Morte**: tudo vai para uma mochila no chão. Renasça na sua cama ou numa praia aleatória.

## Chefes e relíquias

Ficam mais fortes a cada ciclo e com mais jogadores no servidor. Todo ataque é avisado com uma marca no chão; ondas de choque dá pra pular.

| Mapa | Chefe | Relíquia |
| --- | --- | --- |
| Ilha | Rei Gosma | Coroa do Rei Gosma: tiro se divide em dois, balas fazem curva e grudam |
| Ilha | Caranguejo Colossal | Carapaça Colossal: muito menos dano recebido e devolve pancada |
| Ilha | Árvore Anciã | Semente Ancestral: regeneração, tiro vira arbusto, corta árvore rápido |
| Tundra | Yeti Titã | Coração do Yeti: balas congelam, mais vida, menos fome |
| Tundra | Lobo Alfa Fantasma | Uivo do Alfa: muito mais velocidade, pulo duplo, vida por abate |
| Tundra | Golem de Gelo | Núcleo de Gelo: balas atravessam 4 alvos, mais rápidas e fortes |
| Deserto | Escorpião Imperador | Ferrão Imperial: tiro envenena, mais dano, ricochete |
| Deserto | Verme da Areia | Dente do Verme: balas quicam e pulam de alvo em alvo |
| Deserto | Mecha Bandido | Motor do Mecha: tudo vira automático, pente dobrado, bala explosiva |
| Deserto | Faraó Lich | Olho do Faraó: vê inimigos através das paredes, rouba vida, plana |

## Teclas de debug (só funcionam para quem hospeda)

F1 ajuda · F3 modo deus · F4 arma aleatória · F5 materiais · F6 dia/noite · F7 chefe · F8 +moedas · F9 curar e alimentar · F10 matar inimigos próximos · F11 mod aleatório · F12 C4.
No chat, o host tem `/pvp`, `/dia`, `/noite`, `/salvar` e `/expulsar nome`.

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

