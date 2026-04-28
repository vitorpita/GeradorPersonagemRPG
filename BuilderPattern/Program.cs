using System;
using System.Text;
using BuilderPattern.Builders;
using BuilderPattern.Directors;

namespace BuilderPattern
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var diretor = new GeradorDePersonagens();

            var guerreiroBuilder = new GuerreiroBuilder();
            diretor.DefinirBuilder(guerreiroBuilder);
            diretor.CriarGuerreiroAleatorio();
            var guerreiro = guerreiroBuilder.DefinirNome("Finn").Construir();
            Console.WriteLine(guerreiro);

            var magoBuilder = new MagoBuilder();
            diretor.DefinirBuilder(magoBuilder);
            diretor.CriarMagoAleatorio();
            var mago = magoBuilder.DefinirNome("Marceline").Construir();
            Console.WriteLine(mago);
        }
    }
}