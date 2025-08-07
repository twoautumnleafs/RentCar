using RentalCarSystem.Models;
using RentalCarSystem.Interfaces;

namespace RentalCarSystem.Services;

public class BookingService : IBookingService
{
    private readonly IPaymentProcessor _paymentProcessor;
    private readonly IBookingRepository _bookingRepository;
    private readonly INotificationService _notificationService;

    public BookingService(
        IPaymentProcessor paymentProcessor,
        IBookingRepository bookingRepository,
        INotificationService notificationService)
    {
        _paymentProcessor = paymentProcessor;
        _bookingRepository = bookingRepository;
        _notificationService = notificationService;
    }

    public void BookVehicle(Customer customer, Vehicle vehicle, DateTime startDate, DateTime endDate)
    {
        int days = (endDate - startDate).Days;
        decimal totalPrice = days * vehicle.PricePerDay;

        _paymentProcessor.ProcessPayment(totalPrice);

        var booking = new Booking
        {
            CustomerId = customer.Id,
            VehicleId = vehicle.Id,
            StartDate = startDate,
            EndDate = endDate,
            TotalPrice = totalPrice
        };

        _bookingRepository.AddBooking(booking);
        _notificationService.SendConfirmation(customer, booking);
    }
}