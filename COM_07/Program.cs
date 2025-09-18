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
            Televisao televisao = new Televisao();
            televisao.Assistir();
        }
        public class ControleRemoto
        {
            public void LigarTv()
            {
                Console.WriteLine("A TV foi ligada no controle!");
            }
        }
        public class Televisao
        {
            private ControleRemoto controleRemoto;
            public Televisao()
            {
                controleRemoto = new ControleRemoto();
            }
            public void Assistir()
            {
                controleRemoto.LigarTv();
            }

        }

    }
}
