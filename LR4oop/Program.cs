using System;

namespace LR4oop
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            const int N = 5;
            IParent[] arr = new IParent[N];
            Random rnd = new Random();


            for (int i = 0; i < N; i++)
            {
                bool makeMarine = rnd.Next(2) == 0;

                double speed = rnd.Next(10, 101);
                double cost = rnd.Next(1000, 10001);

                if (makeMarine)
                {
                    arr[i] = new Child1(speed, cost);
                }
                else
                {
                    double roadFee = rnd.Next(0, 501);
                    arr[i] = new Child2(speed, cost, roadFee);
                }
            }

            Console.WriteLine("=== ДО СОРТУВАННЯ ===");
            foreach (var item in arr)
            {
                item.Method();
                Console.WriteLine(item.Info());
            }

            Console.WriteLine("\n=== ПІСЛЯ СОРТУВАННЯ (зростання швидкості) ===");
            foreach (var item in arr)
            {
                item.Method();
                Console.WriteLine(item.Info());
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}