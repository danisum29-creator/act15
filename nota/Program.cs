using System;

class Program
{
    static void Main()
    {
        bool correcto;
        double numero;

        do
        {
            Console.Write("Ingrese un número para calcular su raíz cuadrada:\n");

            correcto = double.TryParse(Console.ReadLine(), out numero);

            if (!correcto)
            {
                Console.WriteLine("Error: El valor ingresado no es un número válido.\n");
            }
            else
            {
                if (numero >= 0)
                {
                    double raiz = Math.Sqrt(numero);
                    Console.WriteLine($"\nLa raíz cuadrada de {numero} es: {raiz:F2}");
                    correcto = true;
                }
                else
                {
                    Console.WriteLine("Error: No se puede calcular la raíz de un número negativo.\n");
                    correcto = false;
                }
            }

        } while (!correcto);

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}