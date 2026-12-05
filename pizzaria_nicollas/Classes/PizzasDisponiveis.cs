using System;
using System.Collections.Generic;
using System.Text;

namespace pizzaria_nicollas.Classes
{

    internal class PizzaCalabresa : Pizza
    {
        public PizzaCalabresa()
            : base(1, "Calabresa", 45.00m, "Grande",
                  new List<string> { "Mussarela", "Calabresa", "Cebola", "Orégano" })
        {
        }
    }

    internal class PizzaMussarela : Pizza
    {
        public PizzaMussarela()
            : base(2, "Mussarela", 42.00m, "Grande",
                  new List<string> { "Mussarela", "Tomate", "Orégano" })
        {
        }
    }

    internal class PizzaPortuguesa : Pizza
    {
        public PizzaPortuguesa()
            : base(3, "Portuguesa", 48.00m, "Grande",
                  new List<string> { "Mussarela", "Presunto", "Ovo", "Cebola", "Azeitona" })
        {
        }
    }

    internal class PizzaFrangoCatupiry : Pizza
    {
        public PizzaFrangoCatupiry()
            : base(4, "Frango com Catupiry", 49.00m, "Grande",
                  new List<string> { "Frango", "Catupiry", "Mussarela", "Orégano" })
        {
        }
    }

    internal class PizzaQuatroQueijos : Pizza
    {
        public PizzaQuatroQueijos()
            : base(5, "Quatro Queijos", 52.00m, "Grande",
                  new List<string> { "Mussarela", "Provolone", "Parmesão", "Gorgonzola" })
        {
        }
    }
}

