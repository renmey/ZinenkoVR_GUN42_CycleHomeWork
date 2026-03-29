namespace CycleHomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Fibonaccy
            int a = 0;
            int b = 1;

            for (int i=0; i<10;i++ ) {

               Console.Write(a + " ");

                int f = a + b;
                a = b;
                b = f;
            }
            Console.WriteLine();


            //2

            for (int i = 0; i <= 20; i++)
            {

                if (i % 2 == 0)
                {
                    Console.Write(i + " ");
                }
            }



        Console.WriteLine();


            //3
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j < 5; j++)
                {

                    Console.Write((i * j) + " ");
                    
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            //4
            string password = "qwerty";
            string tryPass;

            do
            {
                tryPass = Console.ReadLine();

                if(tryPass != password)
                {
                    Console.WriteLine("Invalid password");
                }

            } while (tryPass != password);

            Console.WriteLine("Password is correct");

        }
    }
}
