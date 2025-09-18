using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COM_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Porta porta = new Porta();
            porta.Abrir();
        }
        public class Porta
        { 
            public void Abrir()
            {
                Console.WriteLine("A Porta esta sendo aberta!");
            }
        }
        public class Casa
        {
            public void EntrarNaCasa()
            {
                Porta porta = new Porta();
                porta.Abrir();
            }
        }

    }
}
