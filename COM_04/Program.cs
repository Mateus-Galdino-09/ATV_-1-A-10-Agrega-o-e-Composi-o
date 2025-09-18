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
            Escola escola = new Escola();
            escola.IniciarAula();
        }
        public class SalaDeAula
        {
            public void AbrirSala()
            {
                Console.WriteLine("Sala de aula aberta!");
            }
        }
        public class Escola
        {
            private SalaDeAula SalaDeAula;
            public Escola( )
            {
                SalaDeAula = new SalaDeAula();
            }
            public void IniciarAula()
            {
                SalaDeAula.AbrirSala();
            }

        }

    }
}
