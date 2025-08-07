using RentalCarSystem.Models;
using RentalCarSystem.Interfaces;
using RentalCarSystem.Services;
using RentalCarSystem.Repositories;

var customer = new Customer
{
    FullName = "Dmytro Didichenko",
    Email = "tron@example.com"
};

var car = new Car
{
    Brand = "Toyota",
    Model = "BMW",
    PricePerDay = 1000,
    Seats = 5
};

IPaymentProcessor paymentProcessor = new CreditCardProcessor();
INotificationService notificationService = new ConsoleNotification();
IBookingRepository bookingRepository = new InMemoryBookingRepository();
IBookingService bookingService = new BookingService(paymentProcessor, bookingRepository, notificationService);

DateTime start = DateTime.Today;
DateTime end = start.AddDays(3);

bookingService.BookVehicle(customer, car, start, end);