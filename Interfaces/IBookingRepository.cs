using RentalCarSystem.Models;

namespace RentalCarSystem.Interfaces;

public interface IBookingRepository
{
    void AddBooking(Booking booking);
}