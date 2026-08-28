using System;

namespace Abstracao
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro meuFusca = new Carro();

            meuFusca.Marca = "Volkswagen";
            meuFusca.Modelo = "Fusca";
            meuFusca.Ano = 1975;
            meuFusca.Cor = "Azul";

            Carro carroVizinho = new Carro();

            carroVizinho.Marca = "Fiat";
            carroVizinho.Modelo = "Uno";
            carroVizinho.Ano = 2010;
            carroVizinho.Cor = "Prata";

            Console.WriteLine("Informações do meu carro:");
            carroVizinho.ExibirInformacoes();

            //Exercicio 1

            Produto produto = new Produto();

            produto.Nome = "Frigedeira";
            produto.Preco = 79.99;
            produto.QuantidadeEmEstoque = 10;

            Console.WriteLine("Informações do produto:");
            produto.ExibirInformacoes();

            Console.ReadKey();
        }
    }
}
