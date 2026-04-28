using System.Collections.Generic;

namespace BuilderPattern.Models
{
    public class Personagem
    {
        public string Nome { get; set; } = string.Empty;
        public string Classe { get; set; } = string.Empty;
        public string Raca { get; set; } = string.Empty;
        public int Nivel { get; set; }
        public int Forca { get; set; }
        public int Inteligencia { get; set; }
        public int Destreza { get; set; }
        public int PontosDeVida { get; set; }
        public string Arma { get; set; } = "Nenhuma";
        public string Armadura { get; set; } = "Nenhuma";
        public List<string> Habilidades { get; set; } = new List<string>();

        public override string ToString()
        {
            var habilidades = Habilidades.Count > 0 ? string.Join(", ", Habilidades) : "Nenhuma";

            return $"Ficha do Personagem\n" +
                   $"Nome: {Nome} | Classe: {Classe} | Raça: {Raca} | Nível: {Nivel}\n" +
                   $"Força: {Forca} | Inteligência: {Inteligencia} | Destreza: {Destreza} | Vida: {PontosDeVida}\n" +
                   $"Arma: {Arma} | Armadura: {Armadura}\n" +
                   $"Habilidades: {habilidades}\n";
        }
    }
}