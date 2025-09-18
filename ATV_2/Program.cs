using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ATV_2_AGREGACAO.Program;

namespace ATV_2_AGREGACAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor professor = new Professor();
            Disciplina disciplina = new Disciplina();

            disciplina.professor = professor;
            disciplina.nomeDisciplina = " Matematica ";

            professor.nome = "Andre";
            professor.especialidade = "Matematico";


            disciplina.ExibirDisciplinaAutor();
        }
        public class Professor
        {
            public string nome;
            public string especialidade;
        }
        public class Disciplina
        {
            public Professor professor;
            public string nomeDisciplina;

            public void ExibirDisciplinaAutor()
            {
                Console.WriteLine($" Disciplina : {nomeDisciplina}, Nome: {professor.nome}, Especialidade : {professor.especialidade} ");
            }
        }
    }
}
