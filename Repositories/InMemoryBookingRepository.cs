using RentalCarSystem.Interfaces;
using RentalCarSystem.Models;

namespace RentalCarSystem.Repositories;

public class InMemoryBookingRepository : IBookingRepository
{
    private readonly List<Booking> _bookings = new();

    public void AddBooking(Booking booking)
    {
        _bookings.Add(booking);
        Console.WriteLine($"booking added: {booking.Id}");
    }

    public void CancelBooking(Guid bookingId)
    {
        var booking = _bookings.FirstOrDefault(b => b.Id == bookingId);
        if (booking != null)
        {
            _bookings.Remove(booking);
            Console.WriteLine($"booking canceled: {bookingId}");
        }
    }
}