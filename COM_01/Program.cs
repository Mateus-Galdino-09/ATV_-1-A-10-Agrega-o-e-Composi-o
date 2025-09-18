using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador computador = new Computador();
            computador.LigarComputador();
        }

        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador Iniciado!");
            }
        }
        public class Computador
        {

            public void LigarComputador()
            {
                Processador processador = new Processador();
                processador.Iniciar();
            }
        }

    }
}
