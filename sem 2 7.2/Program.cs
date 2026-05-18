using Lab7_2;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace Lab7_2
{
    class Program
    {
        static async Task Main()
        {

            var shop = new Tipography();

            int a1 = 1;
            int a3 = 5;
            int a4 = 10;
            bool needHeap = true;
            bool needBooklet = true;

            Console.WriteLine(" ЗАКАЗ СТУДЕНТА:");
            Console.WriteLine($" A1: {a1} | A3: {a3} | A4: {a4}");
            Console.WriteLine($" Стоимость: {shop.CalculateCost(a1, a3, a4, needHeap, needBooklet)} руб.");

            Console.WriteLine(new string('=', 50));


            Console.WriteLine("\n ЗАПУСК СИНХРОННОГО РЕЖИМА ");
            Console.WriteLine(new string('=', 50));
            var swSync = Stopwatch.StartNew();
            shop.PrintListA1(a1);
            shop.PrintListA3(a3);
            shop.PrintListA4(a4);
            shop.CreateHeap(shop.A4);
            shop.CreateBooklet(shop.Heap);
            swSync.Stop();
            Console.WriteLine($"\n Готово  время: {swSync.Elapsed.TotalSeconds:F2} сек.\n");
            Console.WriteLine(new string('=', 50));

            Console.WriteLine("Нажмите любую кнопку чтобы продолжить");
            Console.ReadKey(true);

            Console.WriteLine(" ЗАПУСК АСИНХРОННОГО РЕЖИМА ");
            Console.WriteLine(new string('=', 50));
            var swAsync = Stopwatch.StartNew();


            var taskA1 = shop.PrintListA1Async(a1);
            var taskA3 = shop.PrintListA3Async(a3);
            var taskA4 = shop.PrintListA4Async(a4);


            await taskA4;
            await shop.CreateHeapAsync(shop.A4);
            await shop.CreateBookletAsync(shop.Heap);

   
            await Task.WhenAll(taskA1, taskA3);
            swAsync.Stop();
            Console.WriteLine($"\n Готово время: {swAsync.Elapsed.TotalSeconds:F2} сек.\n");
            Console.WriteLine(new string('=', 50));

            Console.WriteLine("\n Сравнение времени ");
            Console.WriteLine($" Синхронно {swSync.Elapsed.TotalSeconds:F2} сек.");
            Console.WriteLine($"Ассинхронно {swAsync.Elapsed.TotalSeconds:F2} сек.");

            Console.WriteLine("Нажмите любую кнопку для выхода...");
            Console.ReadLine();
        }
    }
}