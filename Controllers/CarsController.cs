using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarSalesApi.Data;
using CarSalesApi.DTOs;
using CarSalesApi.Models;

namespace CarSalesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly AppDbContext _db;

    public CarsController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/cars — список всех автомобилей
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarResponseDto>>> GetAll()
    {
        var cars = await _db.Cars
            .Include(c => c.Brand)
            .Select(c => new CarResponseDto
            {
                Id = c.Id,
                Model = c.Model,
                Year = c.Year,
                Price = c.Price,
                Color = c.Color,
                BrandId = c.BrandId,
                BrandName = c.Brand.Name
            })
            .ToListAsync();

        return Ok(cars);
    }

    // GET api/cars/{id} — один автомобиль по ID
    [HttpGet("{id}")]
    public async Task<ActionResult<CarResponseDto>> GetById(int id)
    {
        var car = await _db.Cars
            .Include(c => c.Brand)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (car is null)
            return NotFound(new { message = $"Автомобиль с ID {id} не найден" });

        return Ok(new CarResponseDto
        {
            Id = car.Id,
            Model = car.Model,
            Year = car.Year,
            Price = car.Price,
            Color = car.Color,
            BrandId = car.BrandId,
            BrandName = car.Brand.Name
        });
    }

    // POST api/cars — создать автомобиль
    [HttpPost]
    public async Task<ActionResult<CarResponseDto>> Create(CarCreateDto dto)
    {
        var brandExists = await _db.Brands.AnyAsync(b => b.Id == dto.BrandId);
        if (!brandExists)
            return BadRequest(new { message = $"Бренд с ID {dto.BrandId} не найден" });

        var car = new Car
        {
            Model = dto.Model,
            Year = dto.Year,
            Price = dto.Price,
            Color = dto.Color,
            BrandId = dto.BrandId
        };

        _db.Cars.Add(car);
        await _db.SaveChangesAsync();

        // Загружаем бренд для ответа
        await _db.Entry(car).Reference(c => c.Brand).LoadAsync();

        var response = new CarResponseDto
        {
            Id = car.Id,
            Model = car.Model,
            Year = car.Year,
            Price = car.Price,
            Color = car.Color,
            BrandId = car.BrandId,
            BrandName = car.Brand.Name
        };

        return CreatedAtAction(nameof(GetById), new { id = car.Id }, response);
    }

    // PUT api/cars/{id} — обновить автомобиль
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CarCreateDto dto)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car is null)
            return NotFound(new { message = $"Автомобиль с ID {id} не найден" });

        var brandExists = await _db.Brands.AnyAsync(b => b.Id == dto.BrandId);
        if (!brandExists)
            return BadRequest(new { message = $"Бренд с ID {dto.BrandId} не найден" });

        car.Model = dto.Model;
        car.Year = dto.Year;
        car.Price = dto.Price;
        car.Color = dto.Color;
        car.BrandId = dto.BrandId;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/cars/{id} — удалить автомобиль
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car is null)
            return NotFound(new { message = $"Автомобиль с ID {id} не найден" });

        _db.Cars.Remove(car);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
