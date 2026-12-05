using System;
using System.Collections.Generic;
using System.Text;  

namespace pizzaria_nicollas.Classes
{
    // Classe abstrata que representa uma pizza
    // Herda os atributos e métodos da classe Produto
    internal abstract class Pizza : Produto
    {
        // Atributos específicos de uma pizza
        private string tamanho;
        private List<string> ingredientes;

        // Construtor da classe
        protected Pizza(int id, string nome, decimal preco, string tamanho, List<string> ingredientes)
            : base(id, nome, preco)
        {
            this.tamanho = tamanho;
            this.ingredientes = ingredientes;
        }

        // Métodos Get e Set para encapsulamento

        public string GetTamanho()
        {
            return tamanho;
        }

        public void SetTamanho(string tamanho)
        {
            this.tamanho = tamanho;
        }

        public List<string> GetIngredientes()
        {
            return new List<string>(ingredientes);
        }

        public void SetIngredientes(List<string> ingredientes)
        {
            this.ingredientes = new List<string>(ingredientes);
        }

        // Implementação do método abstrato herdado de Produto
        public override void ExibirInformacoes()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Código: {GetId()}");
            Console.WriteLine($"Pizza: {GetNome()}");
            Console.WriteLine($"Tamanho: {tamanho}");
            Console.WriteLine($"Ingredientes: {string.Join(", ", ingredientes)}");
            Console.WriteLine($"Preço: R$ {GetPreco():F2}");
            Console.WriteLine("--------------------------------");
        }
    }
}

