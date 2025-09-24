using System;

namespace OCP.GoodExample
{
    public abstract class PaymentProcessor
    {
        public abstract void ProcessPayment();
    }

    public class CreditCardProcessor : PaymentProcessor
    {
        public override void ProcessPayment() =>
            Console.WriteLine("Processing credit card payment...");
    }

    public class PayPalProcessor : PaymentProcessor
    {
        public override void ProcessPayment() =>
            Console.WriteLine("Processing PayPal payment...");
    }

    class Program
    {
        static void Main()
        {
            PaymentProcessor processor = new PayPalProcessor();
            processor.ProcessPayment();
        }
    }
}
