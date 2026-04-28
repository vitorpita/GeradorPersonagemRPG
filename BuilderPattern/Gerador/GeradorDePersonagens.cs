using System;
using BuilderPattern.Builders;

namespace BuilderPattern.Directors
{
    public class GeradorDePersonagens
    {
        private IPersonagemBuilder _builder = null!;
        private readonly Random _random = new Random();

        private int Sortear(int min, int max) => _random.Next(min, max + 1);

        private string SortearDe(string[] opcoes) => opcoes[_random.Next(opcoes.Length)];

        public void DefinirBuilder(IPersonagemBuilder builder) => _builder = builder;

        public void CriarGuerreiroAleatorio()
        {
            string[] racas = { "Humano", "Anão", "Meio-Orc" };
            string[] armas = { "Espada Longa", "Machado de Guerra", "Martelo Rúnico" };
            string[] armaduras = { "Armadura de Couro", "Cota de Malha", "Armadura de Placas" };
            string[] habilidades = { "Golpe Poderoso", "Resistência", "Fúria", "Provocar", "Escudo Impenetrável" };

            int nivel = Sortear(1, 20);

            _builder
                .DefinirRaca(SortearDe(racas))
                .DefinirNivel(nivel)
                .DefinirForca(Sortear(14, 22))
                .DefinirInteligencia(Sortear(6, 12))
                .DefinirDestreza(Sortear(10, 16))
                .DefinirPontosDeVida(Sortear(50, 200))
                .EquiparArma(SortearDe(armas))
                .EquiparArmadura(SortearDe(armaduras))
                .AdicionarHabilidade(SortearDe(habilidades))
                .AdicionarHabilidade(SortearDe(habilidades));
        }

        public void CriarMagoAleatorio()
        {
            string[] racas = { "Elfo", "Meio-Elfo", "Humano", "Tiefling" };
            string[] armas = { "Cajado de Noviço", "Varinha Arcana", "Orbe Místico", "Cajado do Arcanista" };
            string[] armaduras = { "Manto de Pano", "Vestes Arcanas", "Capa das Sombras" };
            string[] habilidades = { "Míssil Mágico", "Bola de Fogo", "Gelo Eterno", "Relâmpago", "Invocar Familiar", "Escudo de Força" };

            _builder
                .DefinirRaca(SortearDe(racas))
                .DefinirNivel(Sortear(1, 20))
                .DefinirForca(Sortear(4, 10))
                .DefinirInteligencia(Sortear(16, 24))
                .DefinirDestreza(Sortear(12, 18))
                .DefinirPontosDeVida(Sortear(25, 100))
                .EquiparArma(SortearDe(armas))
                .EquiparArmadura(SortearDe(armaduras))
                .AdicionarHabilidade(SortearDe(habilidades))
                .AdicionarHabilidade(SortearDe(habilidades))
                .AdicionarHabilidade(SortearDe(habilidades));
        }
    }
}