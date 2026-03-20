namespace fecha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool correcto;
            int nacimiento; 

            do
            {
                Console.WriteLine("ingrese su año de nacimiento");          

                correcto = int.TryParse(Console.ReadLine(), out nacimiento);

                if(!correcto)
                {
                    Console.WriteLine("año de nacimiento no valido");
                }
                else
                {
                    if(nacimiento < 1900 && nacimiento>2026)
                    {
                        Console.WriteLine("error, año de nacimiento no creible");
                        correcto = false;
                    }
                    else
                    {
                        correcto = true;
                    }
                }
                
            }while (!correcto);
        }
    }
}
