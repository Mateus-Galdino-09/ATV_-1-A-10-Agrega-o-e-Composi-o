using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COM_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro livro = new Livro();
            livro.AbrirLivro();

        }
        public class Pagina
        {
            public void Ler()
            {
                Console.WriteLine("Pagina sendo lida!");
            }
        }
        public class Livro
        {
            private Pagina Pagina;
            public Livro()
            {
                Pagina = new Pagina();
            }
            public void AbrirLivro()
            {
                Pagina.Ler();
            }

        }

    }
}
