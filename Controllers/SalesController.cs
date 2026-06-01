using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarSalesApi.Data;
using CarSalesApi.Models;

namespace CarSalesApi.Controllers;

public class SaleCreateDto
{
    public int CarId { get; set; }
    public int BuyerId { get; set; }
    public decimal FinalPrice { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly AppDbContext _db;

    public SalesController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/sales
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sales = await _db.Sales
            .Include(s => s.Car).ThenInclude(c => c.Brand)
            .Include(s => s.Buyer)
            .Select(s => new
            {
                s.Id,
                s.SaleDate,
                s.FinalPrice,
                Car = new { s.Car.Id, s.Car.Model, Brand = s.Car.Brand.Name },
                Buyer = new { s.Buyer.Id, s.Buyer.FullName, s.Buyer.Email }
            })
            .ToListAsync();

        return Ok(sales);
    }

    // GET api/sales/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var sale = await _db.Sales
            .Include(s => s.Car).ThenInclude(c => c.Brand)
            .Include(s => s.Buyer)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale is null)
            return NotFound(new { message = $"Продажа с ID {id} не найдена" });

        return Ok(new
        {
            sale.Id,
            sale.SaleDate,
            sale.FinalPrice,
            Car = new { sale.Car.Id, sale.Car.Model, Brand = sale.Car.Brand.Name },
            Buyer = new { sale.Buyer.Id, sale.Buyer.FullName, sale.Buyer.Email }
        });
    }

    // POST api/sales — оформить продажу (связь многие ко многим)
    [HttpPost]
    public async Task<IActionResult> Create(SaleCreateDto dto)
    {
        var carExists = await _db.Cars.AnyAsync(c => c.Id == dto.CarId);
        if (!carExists)
            return BadRequest(new { message = $"Автомобиль с ID {dto.CarId} не найден" });

        var buyerExists = await _db.Buyers.AnyAsync(b => b.Id == dto.BuyerId);
        if (!buyerExists)
            return BadRequest(new { message = $"Покупатель с ID {dto.BuyerId} не найден" });

        var sale = new Sale
        {
            CarId = dto.CarId,
            BuyerId = dto.BuyerId,
            FinalPrice = dto.FinalPrice,
            SaleDate = DateTime.UtcNow
        };

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
    }

    // PUT api/sales/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SaleCreateDto dto)
    {
        var sale = await _db.Sales.FindAsync(id);
        if (sale is null)
            return NotFound(new { message = $"Продажа с ID {id} не найдена" });

        sale.CarId = dto.CarId;
        sale.BuyerId = dto.BuyerId;
        sale.FinalPrice = dto.FinalPrice;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/sales/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var sale = await _db.Sales.FindAsync(id);
        if (sale is null)
            return NotFound(new { message = $"Продажа с ID {id} не найдена" });

        _db.Sales.Remove(sale);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
