using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResturangAPI.Data;
using ResturangAPI.Models;

namespace ResturangAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : ControllerBase
    {
        private readonly RestaurantDbContext _context;

        public TableController(RestaurantDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Table>>> GetTables()
        {
            return await _context.Tables.ToListAsync();
        }

       
        [AllowAnonymous]
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<Table>>> GetAvailableTables(
            [FromQuery] DateTime bookingTime,
            [FromQuery] int guests)
        {
            if (guests <= 0)
            {
                return BadRequest(new { message = "Guests must be greater than 0" });
            }

          
            var bookedTableIds = await _context.Bookings
                .Where(b =>
                    b.BookingTime >= bookingTime.AddHours(-2) &&
                    b.BookingTime <= bookingTime.AddHours(2))
                .Select(b => b.TableId)
                .ToListAsync();

        
            var availableTables = await _context.Tables
                .Where(t => t.capacity >= guests)
                .Where(t => !bookedTableIds.Contains(t.Id))
                .OrderBy(t => t.capacity)
                .ThenBy(t => t.tableNumber)
                .ToListAsync();

            return Ok(availableTables);
        }

        
        [AllowAnonymous]
        [HttpGet("suggest")]
        public async Task<ActionResult<Table>> GetSuggestedTable(
            [FromQuery] DateTime bookingTime,
            [FromQuery] int guests)
        {
            if (guests <= 0)
            {
                return BadRequest(new { message = "Guests must be greater than 0" });
            }

            var bookedTableIds = await _context.Bookings
                .Where(b =>
                    b.BookingTime >= bookingTime.AddHours(-2) &&
                    b.BookingTime <= bookingTime.AddHours(2))
                .Select(b => b.TableId)
                .ToListAsync();

            var suggested = await _context.Tables
                .Where(t => t.capacity >= guests)
                .Where(t => !bookedTableIds.Contains(t.Id))
                .OrderBy(t => t.capacity) 
                .ThenBy(t => t.tableNumber)
                .FirstOrDefaultAsync();

            if (suggested == null)
            {
                return NotFound(new { message = "No available table fits the requested number of guests at this time" });
            }

            return Ok(suggested);
        }

       
        [HttpGet("{id}")]
        public async Task<ActionResult<Table>> GetTable(int id)
        {
            var table = await _context.Tables.FindAsync(id);

            if (table == null)
            {
                return NotFound();
            }

            return table;
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<Table>> PostTable(Table table)
        {
            _context.Tables.Add(table);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTable), new { id = table.Id }, table);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTable(int id, Table table)
        {
            if (id != table.Id)
            {
                return BadRequest();
            }

            _context.Entry(table).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TableExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

     
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTable(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null)
            {
                return NotFound();
            }

            _context.Tables.Remove(table);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TableExists(int id)
        {
            return _context.Tables.Any(e => e.Id == id);
        }
    }
}