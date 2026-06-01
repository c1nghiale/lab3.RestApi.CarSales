namespace CarSalesApi.Models;

// Связующая таблица: многие ко многим (Автомобили ↔ Покупатели)
public class Sale
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public decimal FinalPrice { get; set; }

    public int CarId { get; set; }
    public Car Car { get; set; } = null!;

    public int BuyerId { get; set; }
    public Buyer Buyer { get; set; } = null!;
}
