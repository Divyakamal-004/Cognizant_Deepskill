using System;
using System.Threading;

namespace Singleton
{
    class PaymentGatewayManager
    {
        private static PaymentGatewayManager instance;
        private static readonly object lockObj = new object();

        private PaymentGatewayManager()
        {
            Console.WriteLine("Payment Gateway Manager initialized");
        }

        public static PaymentGatewayManager GetInstance()
        {
            if (instance == null)
            {
                lock (lockObj)
                {
                    if (instance == null)
                    {
                        instance = new PaymentGatewayManager();
                    }
                }
            }

            return instance;
        }

        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing payment of {amount} through the payment gateway");
        }
    }

    class PaymentGateway
    {
        static void Main(string[] args)
        {
            PaymentGatewayManager paymentGateway = PaymentGatewayManager.GetInstance();
            paymentGateway.ProcessPayment(100.00);

            PaymentGatewayManager anotherPayment = PaymentGatewayManager.GetInstance();

            if (paymentGateway == anotherPayment)
            {
                Console.WriteLine("Both instances are same. Singleton pattern is working.");
            }
            else
            {
                Console.WriteLine("Singleton pattern is not working.");
            }
        }
    }
}