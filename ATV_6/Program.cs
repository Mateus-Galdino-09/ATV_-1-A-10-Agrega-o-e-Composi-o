using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario funcionario = new Funcionario();
            Empresa empresa = new Empresa();

            funcionario.nome = "Junior";
            funcionario.cargo = "Full-stack";

            empresa.nomeEmpresa = "C&T";
            empresa.funcionario = funcionario;

            empresa.ExibirDadosEmpresa();
        }
        public class Funcionario 
        {
            public string nome;
            public string cargo;
        }
        public class Empresa
        {
            public Funcionario funcionario;
            public string nomeEmpresa;

            public void ExibirDadosEmpresa()
            {
                Console.WriteLine($"nome : {funcionario.nome}, cargo : {funcionario.cargo}, empresa : {nomeEmpresa}");
            }
        }

    }
}
