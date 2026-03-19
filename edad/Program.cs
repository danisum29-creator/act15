namespace edad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool correcto;
            int edad; 

            do
            {
                Console.Write("ingrese su edad\n"); 
                correcto = int.TryParse(Console.ReadLine(), out edad);
                if(!correcto)
                {
                    Console.WriteLine("edad no válida, vuelva a intentarlo\n");
                }
                else
                {
                    if(edad >=1 && edad <=120)
                    {
                        Console.WriteLine("edad valida");
                        correcto = true;
                    }
                    else
                    {
                        Console.WriteLine("rango de edad no valido");
                        correcto = false;
                    }
                }
               
            }while (!correcto) ;

          

        }
    }
}
