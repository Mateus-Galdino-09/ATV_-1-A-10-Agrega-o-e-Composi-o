using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cantor cantor = new Cantor();
            Musica musica = new Musica();

            cantor.nome = "Nirvana";
            cantor.EstiloMusical = "Rock";

            musica.Cantor = cantor;
            musica.titulo = "this is love";

            musica.ExibirDados();
        }
        public class Cantor 
        {
            public string nome;
            public string EstiloMusical;
        }
        public class Musica 
        {
            public Cantor Cantor;
            public string titulo;
            public void ExibirDados()
            {
                Console.WriteLine($"nome do cantor :{Cantor.nome}, EstiloMusical : {Cantor.EstiloMusical}, musica : {titulo}");
            }
        }


    }
}
