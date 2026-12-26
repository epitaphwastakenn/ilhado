namespace Ilhado
{
    public static class PoiCatalog
    {
        public static PoiRule[] For(Biome biome)
        {
            switch (biome)
            {
                case Biome.Tundra: return Tundra();
                case Biome.Desert: return Desert();
                case Biome.Cavern: return Cavern();
                default: return Island();
            }
        }

        public static PoiRule[] Extra(Biome biome, int generation) => biome == Biome.Cavern ? new PoiRule[0] : generation >= 3 ? new[] { DeadZone(biome), Airfield(biome) } : generation >= 2 ? new[] { DeadZone(biome) } : new PoiRule[0];

        public static PoiRule Airfield(Biome biome) => Rule(PoiKind.Airfield, 1, 0.3f, 0.84f, 0f, biome == Biome.Tundra ? "Aeródromo Polar" : biome == Biome.Desert ? "Pista do Escorpião" : "Base Aérea do Cabo");

        public static PoiRule DeadZone(Biome biome) => Rule(PoiKind.DeadZone, 1, 0.34f, 0.8f, 0f, biome == Biome.Tundra ? "Usina Aurora" : biome == Biome.Desert ? "Instituto Meridiano" : biome == Biome.Cavern ? "Estação Nadir" : "Perfuração Marulho");

        static PoiRule[] Island()
        {
            return new[]
            {
                Rule(PoiKind.BossArena, 1, 0f, 0.45f, 0f, "Clareira Antiga"),
                Rule(PoiKind.Military, 2, 0.45f, 0.86f, 0f, "Base Naval", "Quartel do Norte"),
                Rule(PoiKind.Trader, 1, 0f, 0.5f, 0f, "Posto do Zé"),
                Rule(PoiKind.Landmark, 1, 0.55f, 0.97f, 0f, "Farol"),
                Rule(PoiKind.Town, 1, 0.1f, 0.62f, 0f, "Porto Coqueiro"),
                Rule(PoiKind.Village, 3, 0.2f, 0.84f, 0f, "Vila dos Pescadores", "Santa Luzia", "São Bento"),
                Rule(PoiKind.Farm, 3, 0.15f, 0.84f, 0f, "Fazenda Palmeiral", "Sítio Boa Vista", "Fazenda do Morro"),
                Layout(PoiKind.Outpost, "serraria", 0.15f, 0.82f, "Serraria"),
                Layout(PoiKind.Outpost, "torre", 0.25f, 0.85f, "Torre de Vigia"),
                Layout(PoiKind.Outpost, "mercado", 0.1f, 0.8f, "Mercado Abandonado"),
                Rule(PoiKind.GasStation, 2, 0.15f, 0.82f, 0f, "Posto Maré Alta", "Posto da Estrada"),
                Rule(PoiKind.FishingCamp, 3, 0.05f, 0.97f, 0f, "Pesqueiro da Lagoa", "Rancho do Pescador", "Ponta da Rede"),
                Rule(PoiKind.Camp, 5, 0.2f, 0.88f, 0f, "Ninho Gosmento", "Toca das Pulgas", "Covil do Brutamonte", "Gruta Verde", "Lamaçal"),
                Rule(PoiKind.SurvivorCamp, 5, 0.1f, 0.88f, 0f, "Acampamento Abandonado", "Refúgio da Mata", "Abrigo dos Sobreviventes", "Clareira do Rádio", "Acampamento da Trilha"),
                Rule(PoiKind.Cabin, 8, 0.1f, 0.88f, 0f, "Cabana do Pescador", "Casa da Colina", "Refúgio do Mangue", "Cabana do Eremita", "Casa do Lago", "Chalé da Mata", "Cabana do Caçador", "Casa da Praia")
            };
        }

        static PoiRule[] Tundra()
        {
            return new[]
            {
                Rule(PoiKind.BossArena, 1, 0f, 0.45f, 0f, "Círculo Gelado"),
                Rule(PoiKind.Military, 2, 0.4f, 0.86f, 0f, "Estação Polar", "Bunker Boreal"),
                Rule(PoiKind.Trader, 1, 0f, 0.5f, 0f, "Cabana da Nina"),
                Rule(PoiKind.Landmark, 1, 0.1f, 0.8f, 0f, "Torre de Rádio"),
                Rule(PoiKind.Town, 1, 0.1f, 0.62f, 0f, "Pedra Fria"),
                Rule(PoiKind.Village, 3, 0.2f, 0.84f, 0f, "Vila Geada", "Vale Branco", "São Nicolau"),
                Rule(PoiKind.Farm, 3, 0.15f, 0.84f, 0f, "Fazenda Geada", "Sítio do Alce", "Fazenda Boreal"),
                Layout(PoiKind.Outpost, "serraria", 0.15f, 0.82f, "Serraria"),
                Layout(PoiKind.Outpost, "torre", 0.25f, 0.85f, "Torre de Vigia"),
                Layout(PoiKind.Outpost, "mercado", 0.1f, 0.8f, "Mercado Abandonado"),
                Rule(PoiKind.GasStation, 2, 0.15f, 0.82f, 0f, "Posto Aurora", "Posto do Fim da Estrada"),
                Rule(PoiKind.FishingCamp, 3, 0.05f, 0.97f, 0f, "Pesca no Gelo", "Rancho do Fiorde", "Porto das Focas"),
                Rule(PoiKind.Camp, 5, 0.2f, 0.88f, 0f, "Toca dos Lobos", "Caverna do Yeti", "Poça Congelada", "Vigília Branca", "Ninho de Gelo"),
                Rule(PoiKind.SurvivorCamp, 5, 0.1f, 0.88f, 0f, "Acampamento Gelado", "Abrigo da Nevasca", "Refúgio do Caçador", "Fogueira Solitária", "Barracas da Encosta"),
                Rule(PoiKind.Cabin, 8, 0.1f, 0.88f, 0f, "Cabana do Lenhador", "Abrigo do Caçador", "Cabana do Lago", "Refúgio Nevado", "Cabana da Encosta", "Chalé do Pinheiral", "Cabana do Urso", "Casa da Neve")
            };
        }

        static PoiRule[] Desert()
        {
            return new[]
            {
                Rule(PoiKind.BossArena, 1, 0f, 0.45f, 0f, "Anfiteatro do Sol"),
                Rule(PoiKind.Military, 2, 0.4f, 0.86f, 0f, "Forte Areia", "Arsenal das Dunas"),
                Rule(PoiKind.Trader, 1, 0f, 0.5f, 0f, "Bazar do Omar"),
                Rule(PoiKind.Landmark, 1, 0.1f, 0.78f, 0f, "Pirâmide"),
                Rule(PoiKind.Town, 1, 0.1f, 0.62f, 0f, "Cidade Fantasma"),
                Rule(PoiKind.Village, 3, 0.2f, 0.84f, 0f, "Poço Seco", "Vila do Cacto", "Santa Rita"),
                Rule(PoiKind.Farm, 3, 0.15f, 0.84f, 0f, "Fazenda do Oásis", "Rancho Poeira", "Sítio das Tâmaras"),
                Layout(PoiKind.Outpost, "serraria", 0.15f, 0.82f, "Serraria"),
                Layout(PoiKind.Outpost, "torre", 0.25f, 0.85f, "Torre de Vigia"),
                Layout(PoiKind.Outpost, "mercado", 0.1f, 0.8f, "Mercado Abandonado"),
                Rule(PoiKind.GasStation, 3, 0.15f, 0.84f, 0f, "Posto Miragem", "Posto 66", "Posto Escorpião"),
                Rule(PoiKind.FishingCamp, 3, 0.05f, 0.97f, 0f, "Pesqueiro do Oásis", "Rancho da Costa", "Ponta dos Barcos"),
                Rule(PoiKind.Camp, 5, 0.2f, 0.88f, 0f, "Ninho de Escorpiões", "Toca dos Lagartos", "Tumba Saqueada", "Templo Partido", "Covil da Areia"),
                Rule(PoiKind.SurvivorCamp, 5, 0.1f, 0.88f, 0f, "Acampamento da Caravana", "Abrigo do Cânion", "Refúgio das Dunas", "Fogueira do Viajante", "Barracas do Deserto"),
                Rule(PoiKind.Cabin, 7, 0.1f, 0.88f, 0f, "Casebre do Garimpeiro", "Rancho do Coiote", "Casa do Poço", "Cabana do Cânion", "Posto do Fim do Mundo", "Casa da Duna", "Abrigo do Eremita")
            };
        }

        public static string CavernName(string id)
        {
            switch (id)
            {
                case "veu": return "O Véu";
                case "cidadela": return "Cidadela Oca";
                case "geodo": return "Campos de Geodo";
                case "ponte": return "Ponte das Sentinelas";
                case "nadir": return "Estação Nadir";
                case "ferro": return "Terraço de Ferro";
                case "afundado": return "Castelo Afundado";
                case "bosque": return "Bosque Fúngico";
                case "vila": return "Vila Candeia";
                case "arena": return "Círculo do Juramento";
                default: return "Feira da Candeia";
            }
        }

        static PoiRule[] Cavern()
        {
            return new[]
            {
                Small(PoiKind.Landmark, "farol_lume", 16f, 0.3f, 0.46f, "Farol de Lume"),
                Small(PoiKind.Landmark, "aqueduto", 24f, 0.34f, 0.86f, "Aqueduto Partido"),
                Small(PoiKind.Landmark, "necropole", 22f, 0.4f, 0.9f, "Necrópole da Encosta"),
                Small(PoiKind.Landmark, "circulo", 16f, 0.32f, 0.88f, "Roda de Pedra"),
                Each(PoiKind.Landmark, new[] { "santuario", "santuario_partido" }, 11f, 0.32f, 0.88f, "Santuário das Três Velas", "Santuário Partido"),
                Each(PoiKind.Outpost, new[] { "torre_vigia", "torre_rachada" }, 14f, 0.34f, 0.9f, "Torre da Vigília", "Torre Rachada"),
                Small(PoiKind.Outpost, "posto_meridiano", 22f, 0.36f, 0.88f, "Posto Meridiano 7"),
                Small(PoiKind.Outpost, "mina", 22f, 0.4f, 0.9f, "Boca da Mina"),
                Small(PoiKind.Outpost, "moinho", 18f, 0.3f, 0.7f, "Moinho d'Água"),
                Small(PoiKind.Cabin, "eremita", 12f, 0.34f, 0.88f, "Casa do Eremita"),
                Small(PoiKind.Cabin, "capela", 15f, 0.32f, 0.88f, "Capela das Candeias"),
                new PoiRule { kind = PoiKind.Camp, count = CavernWilds.nests.Length, minReach = 0.3f, maxReach = 0.9f, names = new[] { "Colônia dos Morcegos", "Ninho de Cristal", "Roda dos Cogumelões", "Toca das Aranhas", "Fosso de Lume" }, layouts = CavernWilds.nests },
                Small(PoiKind.SurvivorCamp, "escavadores", 16f, 0.3f, 0.9f, "Acampamento de Escavadores", "Barracas do Poço 2", "Fogueira dos Perdidos")
                Each(PoiKind.Camp, new[] { "covil_morcegos", "ninho_cristal", "roda_cogumelos", "toca_aranhas", "fosso_lume" }, 0f, 0.3f, 0.9f, "Colônia dos Morcegos", "Ninho de Cristal", "Roda dos Cogumelões", "Toca das Aranhas", "Fosso de Lume"),
                Each(PoiKind.SurvivorCamp, new[] { "escavadores", "escavadores_poco", "escavadores_perdidos" }, 16f, 0.3f, 0.9f, "Acampamento de Escavadores", "Barracas do Poço 2", "Fogueira dos Perdidos"),
                Small(PoiKind.Landmark, "caravana", 14f, 0.3f, 0.88f, "Comboio Parado")
            };
        }

        static PoiRule Small(PoiKind kind, string layout, float footprint, float near, float far, params string[] names)
        {
            return new PoiRule { kind = kind, count = names.Length, minReach = near, maxReach = far, footprint = footprint, names = names, layouts = new[] { layout } };
        }

        static PoiRule Each(PoiKind kind, string[] layouts, float footprint, float near, float far, params string[] names)
        {
            return new PoiRule { kind = kind, count = names.Length, minReach = near, maxReach = far, footprint = footprint, names = names, layouts = layouts };
        }

        static PoiRule Rule(PoiKind kind, int count, float near, float far, float spacing, params string[] names)
        {
            return new PoiRule { kind = kind, count = count, minReach = near, maxReach = far, minSpacing = spacing, names = names };
        }

        static PoiRule Layout(PoiKind kind, string layout, float near, float far, string name)
        {
            return new PoiRule { kind = kind, count = 1, minReach = near, maxReach = far, names = new[] { name }, layouts = new[] { layout } };
        }
    }
}
