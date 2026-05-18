using Lab7_2;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Lab7_2
{
    public class Tipography
    {
        public ListsA1 A1 { get; } = new ListsA1();
        public ListsA3 A3 { get; } = new ListsA3();
        public ListsA4 A4 { get; } = new ListsA4();
        public ListsHeap Heap { get; } = new ListsHeap();
        public Booklet Booklet { get; } = new Booklet();

        public void PrintListA1(int count)
        {
            A1.StartWork();
            for (int i = 1; i <= count; i++) { Logger.Write($"   Печать A1: лист {i}"); Thread.Sleep((int)(A1.WorkTime * 1000)); }
            A1.EndWork();
        }
        public void PrintListA3(int count)
        {
            A3.StartWork();
            for (int i = 1; i <= count; i++) { Logger.Write($"   Печать A3: лист {i}"); Thread.Sleep((int)(A3.WorkTime * 1000)); }
            A3.EndWork();
        }
        public void PrintListA4(int count)
        {
            A4.StartWork();
            for (int i = 1; i <= count; i++) { Logger.Write($"   Печать A4: лист {i}"); Thread.Sleep((int)(A4.WorkTime * 1000)); }
            A4.EndWork();
        }
        public void CreateHeap(ListsA4 lists)
        {
            Heap.StartWork();
            Logger.Write("   Складываем листы A4");
            Thread.Sleep((int)(Heap.WorkTime * 1000));
            Heap.EndWork();
        }
        public void CreateBooklet(ListsHeap heap)
        {
            Booklet.StartWork();
            Logger.Write("   Брошюруем готовую работу");
            Thread.Sleep((int)(Booklet.WorkTime * 1000));
            Booklet.EndWork();
        }

 
        public async Task PrintListA1Async(int count)
        {
            A1.StartWork();
            for (int i = 1; i <= count; i++) { Logger.Write($"    Печать A1: лист {i}"); await Task.Delay((int)(A1.WorkTime * 1000)); }
            A1.EndWork();
        }
        public async Task PrintListA3Async(int count)
        {
            A3.StartWork();
            for (int i = 1; i <= count; i++) { Logger.Write($"    Печать A3: лист {i}"); await Task.Delay((int)(A3.WorkTime * 1000)); }
            A3.EndWork();
        }
        public async Task PrintListA4Async(int count)
        {
            A4.StartWork();
            for (int i = 1; i <= count; i++) { Logger.Write($"    Печать A4: лист {i}"); await Task.Delay((int)(A4.WorkTime * 1000)); }
            A4.EndWork();
        }
        public async Task CreateHeapAsync(ListsA4 lists)
        {
            Heap.StartWork();
            Logger.Write("   Складываем листы A4");
            await Task.Delay((int)(Heap.WorkTime * 1000));
            Heap.EndWork();
        }
        public async Task CreateBookletAsync(ListsHeap heap)
        {
            Booklet.StartWork();
            Logger.Write("    Брошюруем готовую работу");
            await Task.Delay((int)(Booklet.WorkTime * 1000));
            Booklet.EndWork();
        }

     
        public double CalculateCost(int a1, int a3, int a4, bool needHeap, bool needBooklet)
        {
            double cost = a1 * A1.Price + a3 * A3.Price + a4 * A4.Price;
            if (needHeap) cost += Heap.Price;
            if (needBooklet) cost += Booklet.Price;
            return cost;
        }

       
    }
}