using System;
using System.Reflection;
using System.Runtime.ConstrainedExecution;

namespace Abstracao
{
    internal class Aluno
    {
        public string Nome;
        public string Matricula;
        public double Nota1;
        public double Nota2;

        public double CalcularMedia()
        {
            return (Nota1 + Nota2) / 2;
        }

        public void ExibirInformacoesAluno()
        {
            Console.WriteLine($"Aluno: {Nome}, Matricula: {Matricula}");
            Console.WriteLine($"Nota 1 = {Nota1}, Nota 2 = {Nota2}");
        }
    }
}
