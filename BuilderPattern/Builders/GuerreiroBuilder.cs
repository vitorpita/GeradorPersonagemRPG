using BuilderPattern.Models;

namespace BuilderPattern.Builders
{
    public class GuerreiroBuilder : IPersonagemBuilder
    {
        private Personagem _personagem;

        public GuerreiroBuilder() => _personagem = new Personagem { Classe = "Guerreiro" };

        public IPersonagemBuilder DefinirNome(string nome)         { _personagem.Nome = nome; return this; }
        public IPersonagemBuilder DefinirRaca(string raca)         { _personagem.Raca = raca; return this; }
        public IPersonagemBuilder DefinirNivel(int nivel)          { _personagem.Nivel = nivel; return this; }
        public IPersonagemBuilder DefinirForca(int forca)          { _personagem.Forca = forca; return this; }
        public IPersonagemBuilder DefinirInteligencia(int intelig) { _personagem.Inteligencia = intelig; return this; }
        public IPersonagemBuilder DefinirDestreza(int destreza)    { _personagem.Destreza = destreza; return this; }
        public IPersonagemBuilder DefinirPontosDeVida(int pv)      { _personagem.PontosDeVida = pv; return this; }
        public IPersonagemBuilder EquiparArma(string arma)         { _personagem.Arma = arma; return this; }
        public IPersonagemBuilder EquiparArmadura(string armadura) { _personagem.Armadura = armadura; return this; }

        public IPersonagemBuilder AdicionarHabilidade(string habilidade)
        {
            _personagem.Habilidades.Add(habilidade);
            return this;
        }

        public Personagem Construir()
        {
            var resultado = _personagem;
            _personagem = new Personagem { Classe = "Guerreiro" };
            return resultado;
        }
    }
}
