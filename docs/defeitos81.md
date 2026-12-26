# Defeitos do Abismo (geometria que vai para o jogo)

Feito por `Modelagem/ABISMO_detector.py`; uso e significado das classes em `detector81.md`. Lista completa, com posição, em `Logs/detector/<peça>.txt`.

## As fotos do dono
| foto | peça | lugar | achado |
|---|---|---|---|
| 10 monitor com quadros para fora | DEADZONE/abismo, `saguao.seguranca` | (21.5, 1.3 a 1.9, 25.7 e 27.7) | letreiro g3, 5 achados: 7,6 cm no ar |
| 13 escada na passagem | DEADZONE/abismo, `escada_c` com a mina | (-44.6, -14.6, 6.9) | passagem g2: vão de 1,60 m com 1,16 m livres |
| 14 fresta ao lado da escada de fora | DEADZONE/abismo, `casca` | (-36.0, 0 a 5, 24.0 a 24.1) | fresta g3: rasgo de 10 cm, sem a face da ponta da escada |
| 16 estante na frente do baú | DEADZONE/abismo, `capela` | (11.2, -10.3, 24.8) | virado g2: estante a 14 cm das costas |
| 16 quadrado vermelho | não achado | | não existe na geometria exportada perto daquela janela; deve ser criado pelo jogo |
| 17 texto maior que a placa | DEADZONE/abismo, `vela` | (-9.0, -9.3, 15.9) | letreiro g3: 30% do texto fora |
| 19 piso redondo fino | ABISMO/ponte, `murosudoeste` | (-36.8, 7.2, -42.0) | fino g3: 30 cm, mas a face da lateral não existe |
| 20 tijolos sem face | ABISMO/torre_rachada (ou a torre da foto 19) | topo quebrado, y de 6 a 11 | vazado g3 |
| 22 braseiro no baú | ABISMO/necropole, `jazigo` | (2.0, 0.4, -14.4) | atravessa g3 e virado g3 |

As fotos 13, 14, 16, 17, 19 e 22 foram achadas no mesmo ângulo. A da 20 é a mais provável, não certa.

## Causas que valem para muitas peças
1. **Baús ao contrário**: 82 dos 163 do `ABISMO` abrem para a parede. O baú do jogo abre para -Z e os montadores (`caixa()`) contam com +Z. Conserto num lugar só: somar 180 graus em `PoiAbismo.Loot`. `PoiCavern.cs` parece ter o mesmo engano. 33 baús ainda têm coisa dentro ou estão dentro da parede.
2. **Chapéu de cogumelo gigante**: a face de baixo (`LumeTeal`, `FungusGlow`) está virada para cima. De baixo o chapéu some e ficam só as bolinhas no ar.
3. **Telhado de torre sem forro**: de dentro se vê o céu (`CastleRoof`, `RoofSlateDark`).
4. **Muro em ruína** (`paredes` com `ruinas`): degraus da quebra sem as faces de lado e de baixo.
5. **`piso_redondo`** sem a face da lateral quando a parede em volta quebrou.
6. **Molduras e fitas** (`fita`, `CastleStoneLight`): sem a face de baixo ou de trás.
7. **Z-fighting de folga zero**: pedra contra base (`CastleStoneDark` com `CastleStoneLight`, `StoneBlock` ou `RockDark`), viga contra telha (`WoodDark` com `RoofShingleDark`, em 24 peças), reboco contra viga (22 peças).
8. **Tampo de barril** solto uns 5 cm do corpo, com o chão aparecendo em volta.

## Confiança
Conferidos por imagem: z-fighting e vazado quase sempre certos; solto certo, mas às vezes pequeno; **atravessa** entre móveis erra perto de metade das vezes, por isso nunca é grave (os graves são só baús). Em `necropole` o vazado está inflado: parte dos olhos cai dentro da encosta. Um buraco grande conta uma vez a cada 1,6 m, então o número é para comparar antes e depois, não para contar defeitos.

<!-- tabela -->

Cada casa: graves / graves + médios. Os leves ficam só nos arquivos de `Logs/detector`.

| peça | triângulos | z-fight | vazado | solto | fresta | atravessa | virado | passagem | fino | letreiro | graves |
|---|---|---|---|---|---|---|---|---|---|---|---|
| **TOTAL** | 2580767 | **1708 / 2814** | **17295 / 22871** | **1760 / 4279** | **254 / 440** | **30 / 499** | **83 / 103** | **40 / 53** | **81 / 204** | **54 / 72** | **21305** |
| cidadela | 538944 | 439 / 762 | 4986 / 7031 | 671 / 998 | 84 / 142 | 7 / 89 | 14 / 18 | 6 / 9 | 20 / 47 | 7 / 8 | 6234 |
| vila | 152185 | 127 / 311 | 2782 / 3449 | 200 / 341 | 22 / 27 | 2 / 5 | 3 / 6 | 1 / 3 | 6 / 7 | . | 3143 |
| afundado | 166626 | 199 / 285 | 2099 / 2762 | 147 / 272 | 28 / 41 | 1 / 9 | 16 / 17 | 8 / 11 | 4 / 16 | 4 / 4 | 2506 |
| ponte | 236066 | 226 / 330 | 1845 / 2391 | 274 / 349 | 80 / 147 | 4 / 40 | 17 / 21 | 12 / 16 | 10 / 43 | 1 / 1 | 2469 |
| roda_cogumelos | 7908 | . | 510 / 517 | 0 / 5 | . | . | . | . | . | . | 510 |
| ferro | 141912 | 53 / 72 | 394 / 514 | 32 / 84 | 8 / 8 | 0 / 32 | 6 / 6 | . | 16 / 28 | 0 / 2 | 509 |
| necropole | 16230 | 50 / 54 | 379 / 570 | 11 / 20 | 1 / 5 | 1 / 1 | 2 / 2 | . | . | . | 444 |
| nadir_abismo | 598641 | 20 / 102 | 233 / 287 | 64 / 299 | 4 / 8 | 0 / 96 | 0 / 1 | 0 / 1 | 7 / 22 | 25 / 35 | 353 |
| aqueduto | 15098 | 5 / 14 | 319 / 359 | 1 / 3 | . | 2 / 5 | . | 1 / 1 | . | . | 328 |
| vila_capela | 31445 | 28 / 63 | 266 / 346 | 8 / 16 | 4 / 7 | 0 / 6 | 1 / 1 | 1 / 1 | 3 / 7 | 1 / 1 | 312 |
| aqueduto_2 | 14346 | 4 / 12 | 264 / 309 | 1 / 5 | . | 2 / 5 | 1 / 1 | 1 / 1 | . | . | 273 |
| covil_morcegos | 7685 | . | 208 / 222 | 0 / 23 | . | 1 / 1 | . | . | . | . | 209 |
| eremita | 11048 | 6 / 7 | 150 / 184 | 6 / 75 | . | 0 / 1 | 1 / 1 | . | . | 1 / 1 | 164 |
| eremita_2 | 11052 | 11 / 12 | 144 / 172 | 5 / 71 | . | 0 / 1 | 1 / 1 | . | . | 1 / 1 | 162 |
| moinho | 16869 | 20 / 26 | 132 / 150 | 6 / 35 | . | 0 / 2 | 2 / 2 | . | 1 / 1 | . | 161 |
| fosso_lume | 4569 | . | 149 / 155 | 9 / 17 | . | . | . | . | . | . | 158 |
| toca_aranhas | 4578 | . | 150 / 156 | 2 / 2 | . | 0 / 1 | 0 / 1 | . | . | . | 152 |
| casa_guarda | 8525 | 19 / 22 | 104 / 137 | 20 / 29 | 2 / 2 | 1 / 6 | 1 / 2 | . | . | . | 147 |
| farol_lume | 15007 | 5 / 8 | 122 / 154 | 13 / 36 | 1 / 2 | 0 / 2 | 1 / 1 | . | 0 / 7 | . | 142 |
| farol_lume_2 | 9683 | 5 / 6 | 124 / 144 | 7 / 28 | . | 0 / 1 | 1 / 1 | . | . | . | 137 |
| capela | 9397 | 12 / 13 | 117 / 154 | 0 / 2 | 4 / 4 | 1 / 1 | 0 / 2 | . | . | . | 134 |
| capela_2 | 10225 | 14 / 14 | 114 / 142 | 0 / 2 | 3 / 4 | 1 / 4 | 1 / 2 | . | . | . | 133 |
| vila_estalagem | 20692 | 21 / 32 | 63 / 105 | 19 / 49 | . | 0 / 10 | 1 / 2 | 1 / 1 | 1 / 1 | . | 106 |
| casa_mestre | 17036 | 10 / 21 | 81 / 125 | 9 / 10 | . | 1 / 3 | 1 / 1 | . | . | 1 / 1 | 103 |
| torre_rachada | 5831 | 2 / 3 | 93 / 112 | 6 / 7 | . | . | 2 / 2 | . | . | . | 103 |
| torre_vigia | 6932 | 2 / 5 | 58 / 79 | 31 / 32 | 3 / 9 | . | 1 / 1 | . | . | . | 95 |
| escavadores_perdidos | 5926 | . | 78 / 85 | 8 / 34 | . | 0 / 1 | . | . | . | . | 86 |
| vila_loja | 18802 | 27 / 33 | 39 / 77 | 17 / 32 | 0 / 1 | 0 / 7 | . | 1 / 1 | . | 1 / 1 | 85 |
| escavadores | 6151 | . | 77 / 82 | 5 / 10 | . | 0 / 1 | . | . | . | . | 82 |
| santuario | 5419 | . | 82 / 86 | 0 / 2 | . | . | . | . | . | . | 82 |
| casa_alta | 12125 | 40 / 51 | 27 / 57 | 8 / 43 | 0 / 1 | 0 / 8 | . | . | 2 / 2 | . | 77 |
| casa_alta_b | 12083 | 40 / 57 | 27 / 57 | 8 / 43 | 0 / 1 | 0 / 9 | . | . | 2 / 2 | . | 77 |
| estabulo | 5794 | 5 / 6 | 69 / 86 | 0 / 69 | . | 0 / 6 | . | 2 / 2 | 0 / 2 | . | 76 |
| ninho_cogumelo | 11989 | 3 / 4 | 58 / 176 | 13 / 30 | . | 0 / 1 | . | . | . | . | 74 |
| casa_botica_b | 10839 | 36 / 39 | 29 / 52 | 6 / 44 | . | 0 / 6 | . | 1 / 1 | . | . | 72 |
| posto_meridiano | 24977 | 1 / 1 | 67 / 68 | 2 / 4 | . | 0 / 3 | 1 / 1 | . | . | 1 / 2 | 72 |
| casa_botica | 10813 | 36 / 40 | 28 / 50 | 6 / 44 | . | 0 / 6 | . | 1 / 1 | . | . | 71 |
| escavadores_poco | 6381 | 0 / 1 | 67 / 71 | 1 / 6 | . | 0 / 1 | . | . | . | . | 68 |
| casa_padeiro | 9384 | 29 / 50 | 34 / 50 | 3 / 32 | . | 0 / 9 | . | . | . | . | 66 |
| casa_padeiro_b | 9215 | 26 / 32 | 37 / 55 | 3 / 32 | . | 0 / 5 | . | . | . | . | 66 |
| circulo_2 | 5898 | 10 / 11 | 55 / 73 | 0 / 8 | . | 0 / 1 | . | . | . | . | 65 |
| casa_par_b | 12140 | 17 / 41 | 31 / 50 | 12 / 44 | 1 / 1 | 0 / 4 | . | 2 / 2 | 1 / 3 | . | 64 |
| casa_par | 12461 | 18 / 24 | 29 / 51 | 12 / 44 | 1 / 1 | 0 / 4 | . | 2 / 2 | 1 / 3 | . | 63 |
| mina_2 | 17947 | 11 / 11 | 36 / 44 | 9 / 83 | 1 / 1 | 1 / 8 | 3 / 3 | . | . | . | 61 |
| casa_tecela | 9277 | 28 / 50 | 25 / 42 | 6 / 40 | . | 0 / 1 | . | . | 1 / 3 | . | 60 |
| caravana | 9904 | . | 45 / 53 | 14 / 14 | . | 0 / 1 | . | . | . | . | 59 |
| santuario_partido | 5552 | . | 57 / 59 | 0 / 2 | . | . | . | . | . | . | 57 |
| casa_pescador | 7695 | 8 / 14 | 33 / 56 | 7 / 38 | 1 / 1 | 0 / 4 | . | . | 3 / 4 | 4 / 4 | 56 |
| mina | 17947 | 11 / 11 | 30 / 41 | 9 / 83 | 1 / 2 | 1 / 8 | 2 / 2 | . | . | . | 54 |
| casa_pescador_b | 7589 | 7 / 9 | 30 / 52 | 7 / 39 | . | 0 / 4 | . | . | 3 / 4 | 4 / 4 | 51 |
| casa_velas | 11691 | 16 / 20 | 27 / 41 | 5 / 37 | 1 / 1 | 0 / 11 | . | . | . | . | 49 |
| casa_velas_b | 11816 | 15 / 36 | 28 / 45 | 5 / 37 | 1 / 1 | 0 / 10 | . | . | . | . | 49 |
| vila_ferraria | 10010 | 9 / 15 | 30 / 56 | 10 / 182 | . | 0 / 2 | . | . | . | . | 49 |
| casa_simples_c | 7951 | 3 / 10 | 32 / 49 | 1 / 98 | . | 0 / 4 | . | . | . | . | 36 |
| ferro_topo | 5120 | 0 / 2 | 28 / 37 | 2 / 2 | . | . | . | . | . | 0 / 1 | 30 |
| casa_simples | 8017 | 0 / 9 | 25 / 47 | 1 / 98 | 1 / 1 | 0 / 4 | . | . | . | . | 27 |
| casa_simples_b | 8255 | 1 / 9 | 25 / 48 | 1 / 98 | . | 0 / 4 | . | . | . | . | 27 |
| ninho_cristal | 12149 | . | 15 / 18 | 12 / 15 | . | 0 / 1 | . | . | . | . | 27 |
| vila_trailer | 12327 | 5 / 14 | 16 / 19 | 3 / 6 | . | 0 / 1 | 2 / 2 | . | . | 0 / 1 | 26 |
| ponte_fundo | 3784 | 0 / 2 | 21 / 28 | 1 / 1 | . | 0 / 2 | . | . | . | . | 22 |
| nadir_abismo_d_escavacao | 10962 | . | 19 / 32 | 1 / 1 | . | 0 / 11 | . | . | . | 0 / 1 | 20 |
| estufa_fungos | 6238 | 6 / 7 | 10 / 18 | 2 / 2 | . | . | . | . | . | . | 18 |
| ninho_teia | 14152 | 6 / 10 | 1 / 7 | 7 / 9 | . | 1 / 1 | 1 / 1 | . | . | . | 16 |
| nadir_abismo_d_portaria | 14966 | 0 / 1 | 14 / 23 | 0 / 1 | . | 0 / 1 | . | . | . | 1 / 1 | 15 |
| circulo | 5238 | 5 / 8 | 6 / 20 | 0 / 7 | . | . | . | . | . | . | 11 |
| ninho_lume | 9389 | 2 / 2 | 6 / 40 | 2 / 3 | . | 1 / 2 | 0 / 1 | . | . | . | 11 |
| nadir_abismo_l_arco | 554 | . | 7 / 8 | . | 2 / 4 | . | . | . | . | . | 9 |
| nadir_abismo_l_tubo | 492 | 6 / 6 | . | . | . | . | . | . | . | . | 6 |
| nadir_abismo_d_boca | 14415 | . | . | 4 / 33 | . | 0 / 2 | . | . | . | . | 4 |
| vila_placa | 1212 | . | 1 / 3 | 1 / 1 | . | . | . | . | . | 2 / 2 | 4 |
| cast_barco_a | 560 | . | 2 / 2 | 1 / 3 | . | . | . | . | . | . | 3 |
| cast_barco_b | 496 | . | 3 / 3 | 0 / 2 | . | 0 / 1 | . | . | . | . | 3 |
| ninho_morcego | 11271 | . | 0 / 15 | . | . | 2 / 3 | 1 / 1 | . | . | . | 3 |
| nadir_abismo_d_bombeio | 15168 | 1 / 1 | 0 / 1 | 1 / 6 | . | 0 / 1 | . | . | . | . | 2 |
| nadir_abismo_l_ruina | 228 | . | 2 / 2 | . | . | . | . | . | . | . | 2 |
| ponte_ossada | 1700 | 2 / 2 | 0 / 1 | . | . | . | . | . | . | . | 2 |
| nadir_abismo_d_espera | 14844 | . | . | 1 / 5 | 0 / 8 | 0 / 19 | . | . | . | . | 1 |
| nadir_abismo_l_estrada_cerca | 32 | . | 1 / 1 | . | . | . | . | . | . | . | 1 |
| ponte_rochas | 996 | . | . | 1 / 1 | . | . | . | . | . | . | 1 |
| cast_barco_c | 228 | . | . | . | . | . | . | . | . | . | 0 |
| cast_carga | 203 | . | . | . | . | . | . | . | . | . | 0 |
| cast_contrapeso_a | 674 | . | . | . | . | . | . | . | . | . | 0 |
| cast_contrapeso_b | 1202 | . | . | . | . | . | . | . | . | . | 0 |
| cast_jaula | 1112 | . | 0 / 2 | . | . | . | . | . | . | . | 0 |
| cast_lampiao | 478 | . | 0 / 1 | . | . | . | . | . | . | . | 0 |
| cast_sino | 388 | . | . | . | . | . | . | . | . | . | 0 |
| ferro_cabine | 356 | . | . | 0 / 1 | . | . | . | . | . | . | 0 |
| ferro_lance | 1184 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_b_cerca_a | 1088 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_b_cerca_b | 1246 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_b_cerca_c | 1261 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_abrigo | 700 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_barris | 1074 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_caixotes | 1219 | . | . | . | . | . | . | . | 0 / 2 | 0 / 1 | 0 |
| nadir_abismo_l_capim | 117 | . | 0 / 2 | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_cavaleiro | 1574 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_cogumelo_a | 284 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_cogumelo_b | 426 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_cova | 626 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_crosta | 672 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_espinho_a | 1445 | 0 / 1 | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_espinho_b | 722 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estalagmite_a | 319 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estalagmite_b | 469 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estalagmite_c | 448 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estatua | 359 | . | 0 / 1 | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estrada_barreira | 172 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estrada_malas | 324 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estrada_marco | 124 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estrada_placa | 193 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estrada_poste | 218 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_estrada_poste_aceso | 218 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_lume_a | 502 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_lume_b | 398 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_ossada | 1928 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_ossada_b | 1928 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_ourico | 216 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_pedras_a | 240 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_pedras_b | 320 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_trincheira | 3356 | . | . | . | . | . | . | . | . | . | 0 |
| nadir_abismo_l_vigia | 656 | . | . | . | 0 / 6 | . | . | . | . | . | 0 |
| ponte_gaiola | 244 | . | . | . | . | . | . | . | . | . | 0 |
| ponte_saida | 985 | . | 0 / 2 | . | 0 / 4 | . | . | . | . | . | 0 |
