using Lab7_2;

namespace Lab7_2
{
    public class ListsA1
    {
        public double WorkTime { get; } = 2.0;
        public double Price { get; } = 150.0;
        public void StartWork() => Logger.Write(" СТАРТ: Печать A1 (Плоттер)");
        public void EndWork() => Logger.Write(" КОНЕЦ: Печать A1 (Плоттер)");
    }

    public class ListsA3
    {
        public double WorkTime { get; } = 1.5;
        public double Price { get; } = 50.0;
        public void StartWork() => Logger.Write(" СТАРТ: Печать A3 (Цветной принтер)");
        public void EndWork() => Logger.Write(" КОНЕЦ: Печать A3 (Цветной принтер)");
    }

    public class ListsA4
    {
        public double WorkTime { get; } = 1.0;
        public double Price { get; } = 20.0;
        public void StartWork() => Logger.Write(" СТАРТ: Печать A4 (Ч/Б принтер)");
        public void EndWork() => Logger.Write(" КОНЕЦ: Печать A4 (Ч/Б принтер)");
    }

    public class ListsHeap
    {
        public double WorkTime { get; } = 2.0;
        public double Price { get; } = 10.0;
        public void StartWork() => Logger.Write(" СТАРТ: Сборка листов в стопку");
        public void EndWork() => Logger.Write(" КОНЕЦ: Сборка листов в стопку");
    }

    public class Booklet
    {
        public double WorkTime { get; } = 3.0;
        public double Price { get; } = 100.0;
        public void StartWork() => Logger.Write(" СТАРТ: Брошюровка");
        public void EndWork() => Logger.Write(" КОНЕЦ: Брошюровка");
    }
}