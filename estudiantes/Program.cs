namespace estudiantes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool correcto;
            int cantidadEstudiantes;

            do
            {
                Console.WriteLine("ingrese la cantidad de estudiantes");
                correcto = int.TryParse(Console.ReadLine(), out cantidadEstudiantes);

                if(!correcto )
                {
                    Console.WriteLine("error, cantidad no valida, vuelva a intentar");

                }
                else
                {
                    if(cantidadEstudiantes<1)
                    {
                        Console.WriteLine("error, cantidad no valida, vuelva a intentar");

                    }
                    else
                    {

                        Console.WriteLine("cantidad valida");
                    }
                }
            }while(!correcto);
        }
    }
}
