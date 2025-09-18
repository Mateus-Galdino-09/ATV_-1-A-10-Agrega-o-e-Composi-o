using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Jogador jogador = new Jogador();
            Time time = new Time();

            jogador.nome = "Roberto Carlos";
            jogador.posicao = "Lateral Esquerda";

            time.jogador = jogador;
            time.NomeTime = "Milan";

            time.ExibirTime();
        }
        public class Jogador 
        {
            public string nome;
            public string posicao;
        }
        public class Time
        {
            public Jogador jogador;
            public string NomeTime;

            public void ExibirTime()
            {
                Console.WriteLine($"nome do jogador: {jogador.nome}, posicao : {jogador.posicao}, time : {NomeTime}");
            }
        }
    }
}
