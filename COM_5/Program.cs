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
            Telefone telefone = new Telefone();
            telefone.Ligar();
        }
        public class Chip
        {
            public void Ativar()
            {
                Console.WriteLine("Chip ativado!");
            }
        }
        public class Telefone
        {
            private Chip chip;
            public Telefone()
            {
               chip = new Chip();
            }
            public void Ligar()
            {
               chip.Ativar();
            }

        }

    }
}
