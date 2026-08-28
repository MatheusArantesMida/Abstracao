using System;
using System.Reflection;
using System.Runtime.ConstrainedExecution;

namespace Abstracao
{
    internal class Produto
    {
        public string Nome;
        public double Preco;
        public int QuantidadeEmEstoque;

        public void ExibirInformacoesProduto()
        {
            Console.WriteLine($"Nome: {Nome} - R${Preco}");
            Console.WriteLine($"Quantidade em estoque: {QuantidadeEmEstoque}");
            Console.WriteLine("---------------------------------------------");
        }
    }
}
