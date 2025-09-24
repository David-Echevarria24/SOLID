using System;
namespace OCP.BadExample
{
    public class PaymentProcessor
    {
        public void ProcessPayment(string method)
        {
            if (method == "CreditCard")
                Console.WriteLine("Processing credit card payment...");
            else if (method == "PayPal")
                Console.WriteLine("Processing PayPal payment...");
            else if (method == "Crypto") // New requirement forces change
                Console.WriteLine("Processing crypto payment...");
        }
    }

    class Program
    {
        static void Main()
        {
            var processor = new PaymentProcessor();
            processor.ProcessPayment("PayPal");
        }
    }
}

