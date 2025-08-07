using RentalCarSystem.Models;
namespace RentalCarSystem.Interfaces;

public interface IBookingService
{
    void BookVehicle(Customer customer, Vehicle vehicle, DateTime startDate, DateTime endDate);
}