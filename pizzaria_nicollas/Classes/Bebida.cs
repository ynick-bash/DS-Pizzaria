using System;

namespace pizzaria_nicollas.Classes
{
    // Classe abstrata que representa uma bebida
    // Herda os atributos e métodos da classe Produto
    internal abstract class Bebida : Produto
    {
        // Informação de apresentação da bebida
        private string apresentacao;

        // Construtor da classe
        protected Bebida(int id, string nome, decimal preco, string apresentacao)
            : base(id, nome, preco)
        {
            this.apresentacao = apresentacao;
        }

        // Métodos Get e Set para encapsulamento
        public string GetApresentacao()
        {
            return apresentacao;
        }

        public void SetApresentacao(string apresentacao)
        {
            this.apresentacao = apresentacao;
        }

        // Implementação do método abstrato herdado de Produto
        public override void ExibirInformacoes()
        {
            Console.WriteLine($"{GetNome()} - {apresentacao} - {GetPreco():C}");
        }
    }
}
