using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static ATV_1_AGREGACAO.Program;

namespace ATV_1_AGREGACAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Autor autor = new Autor();
            Livro livro = new Livro();

            autor.Nacionalidade = "Brasileiro";
            autor.Nome = "Machado de Assis";

            livro.autor = autor;
            livro.Autor = "Machado";
            livro.Titulo = "Dom Casmurro";

            livro.ExibirNomeAutorLivro();
        }
        public class Autor
        {
            public string Nome;
            public string Nacionalidade;

        }
        public class Livro
        {
            public Autor autor;
            public string Titulo;
            public string Autor;
            public void ExibirNomeAutorLivro()
            {
                Console.WriteLine($"Nacionalidade : {autor.Nacionalidade}, Nome : {autor.Nome} , Titulo : {Autor}, Livro : {Titulo}");
            }

        }
    }
}
