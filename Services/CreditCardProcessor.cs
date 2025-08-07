using RentalCarSystem.Interfaces;

namespace RentalCarSystem.Services;

public class CreditCardProcessor : IPaymentProcessor
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"[CreditCard] Payment succeded: {amount:C}");
    }
}