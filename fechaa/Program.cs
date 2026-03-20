namespace fechaa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool correcto;
            DateTime fecha;

                do
            {
                Console.WriteLine("ingrese una fecha ");
                correcto = DateTime.TryParse(Console.ReadLine(), out fecha);
                if(!correcto)
                {
                    Console.WriteLine("error , fecha no valida");
                }
            }while(!correcto);

            Console.WriteLine(fecha);
        }
    }
}
