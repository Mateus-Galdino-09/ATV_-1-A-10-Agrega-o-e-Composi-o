using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente cliente = new Cliente();
            Pedido pedido = new Pedido();
            pedido.cliente = cliente;
            pedido.NumeroPedido = 60;

            cliente.nome = "diogo";
            cliente.cpf = "975.392.270-10";

            pedido.ExibirDadosCliente();
        }
        public class Cliente
        {
            public string nome;
            public string cpf;
        }
        public class Pedido 
        {
            public Cliente cliente;
            public int NumeroPedido;

            public void ExibirDadosCliente()
            {
                Console.WriteLine($"nome: {cliente.nome}, cpf : {cliente.cpf}, pedido : {NumeroPedido}");
            }
        }
    }
}
