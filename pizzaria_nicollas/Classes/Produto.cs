using System;
using System.Collections.Generic;
using System.Text;

namespace pizzaria_nicollas.Classes
{
    internal abstract class Produto
    {
            private int id;
            private string nome;
            private decimal preco;

            // Construtor da classe
            protected Produto(int id, string nome, decimal preco)
            {
                this.id = id;
                this.nome = nome;
                this.preco = preco;
            }

            // Encapsulamento: métodos para acessar e modificar os atributos

            public int GetId()
            {
                return id;
            }

            public void SetId(int id)
            {
                this.id = id;
            }

            public string GetNome()
            {
                return nome;
            }

            public void SetNome(string nome)
            {
                this.nome = nome;
            }

            public decimal GetPreco()
            {
                return preco;
            }

            public void SetPreco(decimal preco)
            {
                this.preco = preco;
            }

            public abstract void ExibirInformacoes();
    }
}