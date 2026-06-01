using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarSalesApi.Data;
using CarSalesApi.Models;

namespace CarSalesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BuyersController : ControllerBase
{
    private readonly AppDbContext _db;

    public BuyersController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/buyers
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Buyer>>> GetAll()
        => Ok(await _db.Buyers.ToListAsync());

    // GET api/buyers/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Buyer>> GetById(int id)
    {
        var buyer = await _db.Buyers
            .Include(b => b.Sales)
                .ThenInclude(s => s.Car)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (buyer is null)
            return NotFound(new { message = $"Покупатель с ID {id} не найден" });

        return Ok(buyer);
    }

    // POST api/buyers
    [HttpPost]
    public async Task<ActionResult<Buyer>> Create(Buyer buyer)
    {
        _db.Buyers.Add(buyer);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = buyer.Id }, buyer);
    }

    // PUT api/buyers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Buyer updated)
    {
        var buyer = await _db.Buyers.FindAsync(id);
        if (buyer is null)
            return NotFound(new { message = $"Покупатель с ID {id} не найден" });

        buyer.FullName = updated.FullName;
        buyer.Email = updated.Email;
        buyer.Phone = updated.Phone;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/buyers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var buyer = await _db.Buyers.FindAsync(id);
        if (buyer is null)
            return NotFound(new { message = $"Покупатель с ID {id} не найден" });

        _db.Buyers.Remove(buyer);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
