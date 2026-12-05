using System;
using System.Collections.Generic;
using System.Globalization;
using pizzaria_nicollas.Classes;

namespace pizzaria_nicollas
{
    internal class Program
    {
        // Lista com todos os produtos disponíveis
        static List<Produto> produtos = new List<Produto>();

        // Pedido e cliente atuais
        static Pedido pedido = new Pedido();
        static Cliente cliente = null!;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

            CriarCardapio();

            Console.WriteLine("========================================");
            Console.WriteLine("             PIZZARIA");
            Console.WriteLine("========================================\n");

            Console.Write("Nome: ");
            string nome = Console.ReadLine() ?? "";

            Console.Write("Endereço: ");
            string endereco = Console.ReadLine() ?? "";

            cliente = new Cliente(nome, endereco);

            int opcao;
            do
            {
                ExibirMenuPrincipal();
                opcao = LerInteiro("Opção: ");

                switch (opcao)
                {
                    case 1:
                        VisualizarCardapio();
                        Pausar();
                        break;
                    case 2:
                        AdicionarProduto(true);
                        Pausar();
                        break;
                    case 3:
                        AdicionarProduto(false);
                        Pausar();
                        break;
                    case 4:
                        VisualizarPedido();
                        Pausar();
                        break;
                    case 5:
                        AlterarQuantidade();
                        Pausar();
                        break;
                    case 6:
                        ExcluirItem();
                        Pausar();
                        break;
                    case 7:
                        FinalizarPedido();
                        break;
                    case 0:
                        Console.WriteLine("\nAté logo!");
                        break;
                    default:
                        Console.WriteLine("\nO número que você escolheu não está disponível.");
                        Pausar();
                        break;
                }
            } while (opcao != 0 && opcao != 7);
        }

        // Cadastra os produtos do cardápio
        static void CriarCardapio()
        {
            produtos.Add(new PizzaCalabresa());
            produtos.Add(new PizzaMussarela());
            produtos.Add(new PizzaPortuguesa());
            produtos.Add(new PizzaFrangoCatupiry());
            produtos.Add(new PizzaQuatroQueijos());
            produtos.Add(new Refrigerante());
            produtos.Add(new SucoNatural());
            produtos.Add(new AguaMineral());
        }

        static void ExibirMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("             PIZZARIA NICOLLAS");
            Console.WriteLine("========================================\n");
            Console.WriteLine("1 - Ver cardápio");
            Console.WriteLine("2 - Escolher pizza");
            Console.WriteLine("3 - Escolher bebida");
            Console.WriteLine("4 - Ver pedido");
            Console.WriteLine("5 - Alterar quantidade");
            Console.WriteLine("6 - Excluir item");
            Console.WriteLine("7 - Finalizar pedido");
            Console.WriteLine("0 - Sair");
            Console.WriteLine();
        }

        static void VisualizarCardapio()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("                 CARDÁPIO");
            Console.WriteLine("========================================");
            ExibirTabelaProdutos(true);
            ExibirTabelaProdutos(false);
        }

        // Exibe produtos e suas descrições
        static void ExibirTabelaProdutos(bool apenasPizza)
        {
            Console.WriteLine(apenasPizza ? "\nPIZZAS" : "\nBEBIDAS");
            Console.WriteLine("----------------------------------------");

            int opcao = 1;
            foreach (Produto produto in produtos)
            {
                if (apenasPizza && produto is Pizza pizza)
                {
                    string ingredientes = string.Join(", ", pizza.GetIngredientes());
                    Console.WriteLine($"{opcao} - {produto.GetNome(),-25} {produto.GetPreco(),8:C}");
                    Console.WriteLine($"    {pizza.GetTamanho()} | {ingredientes}");
                    opcao++;
                }
                else if (!apenasPizza && produto is Bebida bebida)
                {
                    Console.WriteLine($"{opcao} - {produto.GetNome(),-25} {produto.GetPreco(),8:C}");
                    Console.WriteLine($"    {bebida.GetApresentacao()}");
                    opcao++;
                }
            }
            Console.WriteLine("----------------------------------------");
        }

        static void AdicionarProduto(bool apenasPizza)
        {
            Console.Clear();
            ExibirTabelaProdutos(apenasPizza);

            int quantidadeProdutos = apenasPizza ? 5 : 3;
            int escolha = LerInteiro("\nEscolha uma opção: ");

            if (escolha < 1 || escolha > quantidadeProdutos)
            {
                Console.WriteLine("O número que você escolheu não está disponível.");
                return;
            }

            int contador = 0;
            Produto? produtoSelecionado = null;

            foreach (Produto produto in produtos)
            {
                if ((apenasPizza && produto is Pizza) || (!apenasPizza && produto is Bebida))
                {
                    contador++;
                    if (contador == escolha)
                    {
                        produtoSelecionado = produto;
                        break;
                    }
                }
            }

            if (produtoSelecionado == null) return;

            int quantidade = LerInteiro("Quantidade desejada: ");
            pedido.AdicionarItem(produtoSelecionado, quantidade);
        }

        static void VisualizarPedido()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("               PEDIDO ATUAL");
            Console.WriteLine("========================================");
            cliente.ExibirDados();
            pedido.ExibirPedido();
        }

        static void AlterarQuantidade()
        {
            Console.Clear();
            pedido.ExibirPedido();

            List<ItemPedido> itens = pedido.GetItens();
            if (itens.Count == 0) return;

            int posicao = LerInteiro("\nNúmero do item: ");
            if (posicao < 1 || posicao > itens.Count)
            {
                Console.WriteLine("O número que você escolheu não está disponível.");
                return;
            }

            Console.WriteLine($"Produto: {itens[posicao - 1].GetProduto().GetNome()}");
            int novaQuantidade = LerInteiro("Nova quantidade: ");
            pedido.AlterarQuantidade(posicao, novaQuantidade);
        }

        static void ExcluirItem()
        {
            Console.Clear();
            pedido.ExibirPedido();

            if (pedido.GetItens().Count == 0) return;

            int posicao = LerInteiro("\nNúmero do item para excluir: ");
            pedido.RemoverItemPorPosicao(posicao);
        }

        static void FinalizarPedido()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("             FINALIZAR PEDIDO");
            Console.WriteLine("========================================\n");

            if (pedido.GetItens().Count == 0)
            {
                Console.WriteLine("Seu pedido está vazio.");
                return;
            }

            Console.WriteLine("1 - Entrega");
            Console.WriteLine("2 - Retirada no estabelecimento");
            int opcao = LerInteiro("Opção: ");

            decimal taxaEntrega = 0;
            if (opcao == 1)
            {
                taxaEntrega = 7.00m;
            }
            else if (opcao == 2)
            {
                cliente.SetEndereco("Retirada no estabelecimento");
            }
            else
            {
                Console.WriteLine("O número que você escolheu não está disponível.");
                return;
            }

            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("               RESUMO DO PEDIDO");
            Console.WriteLine("========================================");
            cliente.ExibirDados();
            pedido.ExibirPedido();
            Console.WriteLine($"Entrega:          {taxaEntrega:C}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"TOTAL:            {pedido.CalcularTotalGeral() + taxaEntrega:C}");
            Console.WriteLine("========================================\n");
            Console.WriteLine("Pedido finalizado. Obrigado pela preferência!");
            Pausar();
        }

        static int LerInteiro(string mensagem)
        {
            int valor;
            Console.Write(mensagem);
            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Digite um número válido: ");
            }
            return valor;
        }

        static void Pausar()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}
