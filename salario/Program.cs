namespace salario
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double salario;
            bool correcto; 
            do
            {
                Console.WriteLine("ingrese el salario ");
                correcto = double.TryParse(Console.ReadLine(), out salario);
                if(!correcto)
                {
                    Console.WriteLine("error, salario no valido, vuelva a intentar "); 

                }
                else
                {
                    if(salario<0)
                    {
                        Console.WriteLine("error salario no valido, vuelva a intentar");
                        correcto = false;
                    }
                    else
                    {
                        correcto=true;
                    }
                }


            }while(!correcto);
            Console.WriteLine("salario valido");
        }
    }
}
