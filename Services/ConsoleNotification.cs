using RentalCarSystem.Interfaces;
using RentalCarSystem.Models;

namespace RentalCarSystem.Services;

public class ConsoleNotification : INotificationService
{
    public void SendConfirmation(Customer customer, Booking booking)
    {
        Console.WriteLine($"Email sended {customer.Email}:");
        Console.WriteLine($"booking accepted {booking.TotalPrice:C}, from {booking.StartDate.ToShortDateString()} to {booking.EndDate.ToShortDateString()}");
    }
}