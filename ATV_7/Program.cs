using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aluno aluno = new Aluno();
            Curso curso = new Curso();

            aluno.nome = "Mariana";
            aluno.matricula = 1090;

            curso.aluno = aluno;
            curso.nomeCurso = "Desenvolvimento de Sistemas";

            curso.ExibirDados();
        }
        public class Aluno
        {
            public string nome;
            public int matricula;
        }
        public class Curso 
        { 
            public Aluno aluno;
            public string nomeCurso;

            public void ExibirDados()
            {
                Console.WriteLine($"nome : {aluno.nome}, matricula : {aluno.matricula}, curso : {nomeCurso}");
            }
        }
    }
}
