using System;

namespace LSP.GoodExample
{
    public interface IBird
    {
        void Eat();
    }

    public interface IFlyingBird : IBird
    {
        void Fly();
    }

    public class Sparrow : IFlyingBird
    {
        public void Eat() => Console.WriteLine("Sparrow is eating.");
        public void Fly() => Console.WriteLine("Sparrow is flying.");
    }

    public class Penguin : IBird
    {
        public void Eat() => Console.WriteLine("Penguin is eating.");
    }

    class Program
    {
        static void Main()
        {
            IFlyingBird sparrow = new Sparrow();
            sparrow.Fly();

            IBird penguin = new Penguin();
            penguin.Eat();
        }
    }
}
