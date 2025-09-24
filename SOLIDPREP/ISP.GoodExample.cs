using System;

namespace ISP.GoodExample
{
    public interface IWork
    {
        void Work();
    }

    public interface IEat
    {
        void Eat();
    }

    public class Human : IWork, IEat
    {
        public void Work() => Console.WriteLine("Human is working.");
        public void Eat() => Console.WriteLine("Human is eating.");
    }

    public class Robot : IWork
    {
        public void Work() => Console.WriteLine("Robot is working.");
    }

    class Program
    {
        static void Main()
        {
            IWork worker1 = new Human();
            worker1.Work();
            IWork worker2 = new Robot();
            worker2.Work();
        }
    }
}
