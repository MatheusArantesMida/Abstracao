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
            produto.ExibirInformacoesProduto();

            //Exercicio 2

            Aluno aluno = new Aluno();

            aluno.Nome = "João Matheus";
            aluno.Matricula = "4002-8922";
            aluno.Nota1 = 7;
            aluno.Nota2 = 9;
            double media = aluno.CalcularMedia();

            Console.WriteLine("Informações do aluno:");
            aluno.ExibirInformacoesAluno();
            Console.WriteLine($"Média: {media:F1}");
            Console.WriteLine("--------------------------------------");

            //Exercicio 3

            ContaBancaria conta = new ContaBancaria();

            conta.Titular = "Froés";
            conta.NumeroConta = "25";
            conta.Saldo = 750;

            Console.WriteLine("Informações da conta bancaria:");
            conta.ExibirInformacoesContaBancaria1();
            conta.Depositar(500);
            conta.ExibirInformacoesContaBancaria2();
            conta.Sacar(300);
            conta.ExibirInformacoesContaBancaria3();

            //Exercicio 4

            Time time = new Time();

            time.NomeDoTime = "Fudidos FC";

            Jogador jogador1 = new Jogador();

            jogador1.Nome = "Gabriel Fróes";
            jogador1.Posicao = "Volante";
            jogador1.NumeroCamisa = 9;

            Jogador jogador2 = new Jogador();

            jogador2.Nome = "CR7";
            jogador2.Posicao = "Atacante";
            jogador2.NumeroCamisa = 7;

            Jogador jogador3 = new Jogador();

            jogador3.Nome = "Erik";
            jogador3.Posicao = "Lateral/Ponta";
            jogador3.NumeroCamisa = 17;

            time.AdicionarJogador(jogador1);
            time.AdicionarJogador(jogador2);
            time.AdicionarJogador(jogador3);

            time.ListarJogadores();
            Console.WriteLine("--------------------------------------");

            Console.ReadKey();
        }
    }
}
