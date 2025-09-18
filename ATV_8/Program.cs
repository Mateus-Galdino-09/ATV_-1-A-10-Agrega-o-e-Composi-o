using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace ATV_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Motorista motorista = new Motorista();
            Carro carro = new Carro();

            motorista.nome = "Leandro";
            motorista.CNH = "B";

            carro.motorista = motorista;
            carro.modelo = "onix";

            carro.Exibir();

        }
        public class Motorista 
        {
            public string nome;
            public string CNH;
        }
        public class Carro 
        {
            public Motorista motorista;
            public string modelo;

            public void Exibir()
            {
                Console.WriteLine($"nome : {motorista.nome}, CNH : {motorista.CNH}, modelo : {modelo}");
            }
        }


    }
}
