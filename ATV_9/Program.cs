using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Diretor diretor = new Diretor();
            Filme filme = new Filme();

            diretor.nome = "Alessandro";
            diretor.nacionalidade = "brasileiro";

            filme.diretor = diretor;
            filme.titulo = "Maze Runner";

            filme.ExibirDados();

        }
        public class Diretor
        {
            public string nome;
            public string nacionalidade;
        }
        public class Filme
        {
            public Diretor diretor;
            public string titulo;

            public void ExibirDados()
            {
                Console.WriteLine($"nome : {diretor.nome}, nacionalidade do diretor  :{diretor.nacionalidade}, filme : {titulo}");
            }
        
        }

    }

}
