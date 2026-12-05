using System;
using System.Collections.Generic;

namespace pizzaria_nicollas.Classes
{
    // Classe responsável por administrar o pedido
    internal class Pedido
    {
        private List<ItemPedido> itens;

        public Pedido()
        {
            itens = new List<ItemPedido>();
        }

        // Retorna uma cópia da lista de itens
        public List<ItemPedido> GetItens()
        {
            return new List<ItemPedido>(itens);
        }

        // Adiciona um produto ou aumenta sua quantidade
        public void AdicionarItem(Produto produto, int quantidade)
        {
            if (quantidade <= 0)
            {
                Console.WriteLine("A quantidade deve ser maior que zero.");
                return;
            }

            foreach (ItemPedido item in itens)
            {
                if (item.GetProduto().GetId() == produto.GetId())
                {
                    item.SetQuantidade(item.GetQuantidade() + quantidade);
                    Console.WriteLine("Quantidade atualizada.");
                    return;
                }
            }

            itens.Add(new ItemPedido(produto, quantidade));
            Console.WriteLine("Produto adicionado ao pedido.");
        }

        // Altera a quantidade de um item pela posição exibida
        public void AlterarQuantidade(int posicao, int novaQuantidade)
        {
            if (posicao < 1 || posicao > itens.Count)
            {
                Console.WriteLine("O número que você escolheu não está disponível.");
                return;
            }

            if (novaQuantidade <= 0)
            {
                Console.WriteLine("A quantidade deve ser maior que zero. Para excluir, use a opção de excluir item.");
                return;
            }

            itens[posicao - 1].SetQuantidade(novaQuantidade);
            Console.WriteLine("Quantidade alterada.");
        }

        // Remove um item inteiro pela posição exibida
        public void RemoverItemPorPosicao(int posicao)
        {
            if (posicao < 1 || posicao > itens.Count)
            {
                Console.WriteLine("O número que você escolheu não está disponível.");
                return;
            }

            itens.RemoveAt(posicao - 1);
            Console.WriteLine("Item removido do pedido.");
        }

        public decimal CalcularTotalPizzas()
        {
            decimal total = 0;
            foreach (ItemPedido item in itens)
            {
                if (item.GetProduto() is Pizza)
                    total += item.CalcularSubtotal();
            }
            return total;
        }

        public decimal CalcularTotalBebidas()
        {
            decimal total = 0;
            foreach (ItemPedido item in itens)
            {
                if (item.GetProduto() is Bebida)
                    total += item.CalcularSubtotal();
            }
            return total;
        }

        public decimal CalcularTotalGeral()
        {
            return CalcularTotalPizzas() + CalcularTotalBebidas();
        }

        public void ExibirPedido()
        {
            Console.WriteLine("\nITENS DO PEDIDO");
            Console.WriteLine("-----------------------------------------------");

            if (itens.Count == 0)
            {
                Console.WriteLine("Nenhum produto adicionado.");
                return;
            }

            Console.WriteLine($"{"ITEM",-4} {"PRODUTO",-23} {"QTD.",5} {"UNITÁRIO",10} {"TOTAL",10}");
            Console.WriteLine("-----------------------------------------------");

            for (int i = 0; i < itens.Count; i++)
            {
                ItemPedido item = itens[i];
                Console.WriteLine($"{i + 1,-4} {item.GetProduto().GetNome(),-23} {item.GetQuantidade(),5} {item.GetProduto().GetPreco(),10:C} {item.CalcularSubtotal(),10:C}");
            }

            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine($"Pizzas:  {CalcularTotalPizzas():C}");
            Console.WriteLine($"Bebidas: {CalcularTotalBebidas():C}");
            Console.WriteLine($"Total:   {CalcularTotalGeral():C}");
        }
    }
}
