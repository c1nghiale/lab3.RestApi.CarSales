namespace CarSalesApi.Models;

public class Buyer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    // Многие ко многим с автомобилями через таблицу Sale
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
