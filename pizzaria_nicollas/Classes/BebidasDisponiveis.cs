namespace pizzaria_nicollas.Classes
{

    internal class Refrigerante : Bebida
    {
        public Refrigerante()
            : base(6, "Refrigerante", 8.00m, "Garrafa 2 L")
        {
        }
    }

    internal class SucoNatural : Bebida
    {
        public SucoNatural()
            : base(7, "Suco Natural", 7.00m, "Garrafa 500 ml")
        {
        }
    }

    internal class AguaMineral : Bebida
    {
        public AguaMineral()
            : base(8, "Água Mineral", 4.00m, "Garrafa 500 ml")
        {
        }
    }
}
