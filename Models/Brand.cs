namespace CarSalesApi.Models;

public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    // Один бренд → много автомобилей (один ко многим)
    public ICollection<Car> Cars { get; set; } = new List<Car>();
}
