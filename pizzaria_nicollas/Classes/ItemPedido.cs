using System;
using System.Collections.Generic;
using System.Text;

namespace pizzaria_nicollas.Classes
{

    internal class ItemPedido
    {
        // Atributos privados
        private Produto produto;
        private int quantidade;

        // Construtor da classe
        public ItemPedido(Produto produto, int quantidade)
        {
            this.produto = produto;
            this.quantidade = quantidade;
        }

        // Encapsulamento: métodos Get e Set

        public Produto GetProduto()
        {
            return produto;
        }

        public void SetProduto(Produto produto)
        {
            this.produto = produto;
        }

        public int GetQuantidade()
        {
            return quantidade;
        }

        public void SetQuantidade(int quantidade)
        {
            this.quantidade = quantidade;
        }

        // Calcula o subtotal do item
        public decimal CalcularSubtotal()
        {
            return produto.GetPreco() * quantidade;
        }

        // Exibe as informações do item
        public void ExibirItem()
        {
            Console.WriteLine($"Produto: {produto.GetNome()}");
            Console.WriteLine($"Quantidade: {quantidade}");
            Console.WriteLine($"Subtotal: R$ {CalcularSubtotal():F2}");
        }
    }
}