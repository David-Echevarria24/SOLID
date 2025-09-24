using System;

namespace ISP.BadExample
{
    public interface IWorker
    {
        void Work();
        void Eat();
    }

    public class Robot : IWorker
    {
        public void Work() => Console.WriteLine("Robot is working.");
        public void Eat() => throw new NotImplementedException(); // Robots don’t eat
    }

    class Program
    {
        static void Main()
        {
            IWorker worker = new Robot();
            worker.Work();
            // worker.Eat(); // Would throw
        }
    }
}
