namespace RentalCarSystem.Models;

public abstract class Vehicle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Brand { get; set; }
    public string Model { get; set; }
    public decimal PricePerDay { get; set; }
}