namespace precio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio;
            bool correcto;

            do
            {
                Console.WriteLine("ingrese el precio de un producto: ");
                correcto = double.TryParse(Console.ReadLine(), out precio);

                if (correcto == false)
                {
                    Console.WriteLine("precio no valido, vuelva a intentarlo");

                }
                if (correcto == true)

                {
                    if (precio < 0)
                    {
                        Console.WriteLine("rango no valido, vuelva a intentar");
                        correcto = false;
                    }
                    else
                    {
                        Console.WriteLine("precio valido");
                    }

                }
            } while (correcto == false);
        }
    }
}
