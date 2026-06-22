using System;

interface IPayment
{
    void ProcessPayment(double amount);
}

class CreditCardPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Processing payment of ₹{amount} through Credit Card.");
    }
}

class UpiPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Processing payment of ₹{amount} through UPI.");
    }
}

class NetBankingPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Processing payment of ₹{amount} through Net Banking.");
    }
}

class PaymentFactory
{
    public static IPayment GetPaymentMethod(string type)
    {
        switch (type.ToLower())
        {
            case "creditcard":
                return new CreditCardPayment();

            case "upi":
                return new UpiPayment();

            case "netbanking":
                return new NetBankingPayment();

            default:
                throw new ArgumentException("Invalid payment method");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter Payment Method (CreditCard/UPI/NetBanking): ");
        string paymentType = Console.ReadLine();

        IPayment payment = PaymentFactory.GetPaymentMethod(paymentType);
        payment.ProcessPayment(1000);
    }
}