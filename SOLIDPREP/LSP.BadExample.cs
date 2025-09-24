using System;

namespace LSP.BadExample
{
    public class Bird
    {
        public virtual void Fly()
        {
            Console.WriteLine("Flying high in the sky!");
        }
    }

    public class Penguin : Bird
    {
        public override void Fly()
        {
            throw new NotSupportedException("Penguins cannot fly!");
        }
    }

    class Program
    {
        static void Main()
        {
            Bird myBird = new Penguin();
            myBird.Fly(); // Runtime error
        }
    }
}
