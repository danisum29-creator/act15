namespace parImpar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            bool correcto;

            do
            {
                Console.WriteLine("ingrese un numero");
                correcto = int.TryParse(Console.ReadLine(), out numero);

                if(! correcto )
                {
                    Console.WriteLine("error, el valor ingresado no es valido");
                }
                else
                {
                    if(numero<=0)
                    {
                        Console.WriteLine("el numero ingresado no es valido");
                        correcto = false;
                    }
                    else
                    {
                        correcto = true;
                    }
                }
            }while(! correcto);


            if (numero % 2 == 0)
            {
                Console.WriteLine("el numero es par");
            }
            else

            {
                Console.WriteLine("el numero es impar");
            }
        }
    }
}
