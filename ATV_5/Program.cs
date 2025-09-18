using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Medico medico = new Medico();
            Paciente paciente = new Paciente();

            medico.nome = "Carlos";
            medico.especialidade = "Neurolista";

            paciente.nomePaciente = "Galdino";
            paciente.medico = medico;

            paciente.ExibirDadosPaciente();

        }
        public class Medico 
        {
            public string nome;
            public string especialidade;
        }
        public class Paciente
        {
            public Medico medico;
            public string nomePaciente;
            public void ExibirDadosPaciente()
            {
                Console.WriteLine($" Paciente : {nomePaciente}, Medico : {medico.nome}, Especialidade : {medico.especialidade}");
            }
        }

    }
}
