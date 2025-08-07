using RentalCarSystem.Models;

namespace RentalCarSystem.Interfaces;

public interface INotificationService
{
    void SendConfirmation(Customer customer, Booking booking);
}