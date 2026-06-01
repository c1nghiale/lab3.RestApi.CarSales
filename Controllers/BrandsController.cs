using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarSalesApi.Data;
using CarSalesApi.Models;

namespace CarSalesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BrandsController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/brands
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Brand>>> GetAll()
        => Ok(await _db.Brands.ToListAsync());

    // GET api/brands/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Brand>> GetById(int id)
    {
        var brand = await _db.Brands
            .Include(b => b.Cars)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (brand is null)
            return NotFound(new { message = $"Бренд с ID {id} не найден" });

        return Ok(brand);
    }

    // POST api/brands
    [HttpPost]
    public async Task<ActionResult<Brand>> Create(Brand brand)
    {
        _db.Brands.Add(brand);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = brand.Id }, brand);
    }

    // PUT api/brands/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Brand updated)
    {
        var brand = await _db.Brands.FindAsync(id);
        if (brand is null)
            return NotFound(new { message = $"Бренд с ID {id} не найден" });

        brand.Name = updated.Name;
        brand.Country = updated.Country;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/brands/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var brand = await _db.Brands.FindAsync(id);
        if (brand is null)
            return NotFound(new { message = $"Бренд с ID {id} не найден" });

        _db.Brands.Remove(brand);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
