namespace CarSalesApi.Models;

public class Car
{
    public int Id { get; set; }
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal Price { get; set; }
    public string Color { get; set; } = string.Empty;

    // Внешний ключ → Бренд (один ко многим)
    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;

    // Многие ко многим с покупателями через таблицу Sale
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
