using BuilderPattern.Models;

namespace BuilderPattern.Builders
{
    public interface IPersonagemBuilder
    {
        IPersonagemBuilder DefinirNome(string nome);
        IPersonagemBuilder DefinirRaca(string raca);
        IPersonagemBuilder DefinirNivel(int nivel);
        IPersonagemBuilder DefinirForca(int forca);
        IPersonagemBuilder DefinirInteligencia(int inteligencia);
        IPersonagemBuilder DefinirDestreza(int destreza);
        IPersonagemBuilder DefinirPontosDeVida(int pontosDeVida);
        IPersonagemBuilder EquiparArma(string arma);
        IPersonagemBuilder EquiparArmadura(string armadura);
        IPersonagemBuilder AdicionarHabilidade(string habilidade);
        Personagem Construir();
    }
}
