using System;
using System.Collections.Generic;
using System.Text;

namespace pizzaria_nicollas.Classes
{
    internal class Cliente
    {
        private string nome;
        private string endereco;

        // Construtor da classe
        public Cliente(string nome, string endereco)
        {
            this.nome = nome;
            this.endereco = endereco;
        }

        // Encapsulamento: métodos Get e Set

        public string GetNome()
        {
            return nome;
        }

        public void SetNome(string nome)
        {
            this.nome = nome;
        }

        public string GetEndereco()
        {
            return endereco;
        }

        public void SetEndereco(string endereco)
        {
            this.endereco = endereco;
        }

        // Método para exibir os dados do cliente
        public void ExibirDados()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Endereço: {endereco}");
            Console.WriteLine("--------------------------------");
        }
    }
}