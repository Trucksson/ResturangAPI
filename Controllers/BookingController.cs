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
    public class BookingController : ControllerBase
    {
        private readonly RestaurantDbContext _context;
        public BookingController(RestaurantDbContext context)
        {
            _context = context;
        }
        // GET
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Table)
                .ToListAsync();
        }
        // GET: API
        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> GetBooking(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Table)
                .FirstOrDefaultAsync(b => b.Id == id);
            
            if (booking == null)
            {
                return NotFound();
            }
            return booking;
        }
        // POST
        [AllowAnonymous] // Anonyma användare kan göra bokningar (lösning kanske)
        [HttpPost]
        public async Task<ActionResult<Booking>> PostBooking(Booking booking)
        {
            // Kollar om bord är ledigt eller inte //
            var conflictingBooking = await _context.Bookings
                .Where(b => b.TableId == booking.TableId)
                .Where(b => b.BookingTime >= booking.BookingTime.AddHours(-2) && 
                           b.BookingTime <= booking.BookingTime.AddHours(2))
                .FirstOrDefaultAsync();

            if (conflictingBooking != null)
            {
                return Conflict(new { message = "Detta bord är redan bokat inom 2 timmar från den valda tiden" });
            }

            // Check if table exists and capacity
            var table = await _context.Tables.FindAsync(booking.TableId);
            if (table == null)
            {
                return BadRequest(new { message = "Bordet finns inte" });
            }

            if (booking.NumberOfGuests > table.capacity)
            {
                return BadRequest(new { message = "Antalet gäster överstiger bordets kapacitet" });
            }
            
            var customerExists = await _context.Customers.AnyAsync(c => c.Id == booking.CustomerId);
            if (!customerExists)
            {
                return BadRequest(new { message = "Kunden finns inte" });
            }

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
        }

        // PUT: 
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBooking(int id, Booking booking)
        {
            if (id != booking.Id)
            {
                return BadRequest();
            }

            // Kollar bord
            var conflictingBooking = await _context.Bookings
                .Where(b => b.Id != id) // Exclude current booking
                .Where(b => b.TableId == booking.TableId)
                .Where(b => b.BookingTime >= booking.BookingTime.AddHours(-2) && 
                           b.BookingTime <= booking.BookingTime.AddHours(2))
                .FirstOrDefaultAsync();

            if (conflictingBooking != null)
            {
                return Conflict(new { message = "Detta bord är redan bokat inom 2 timmar från den valda tiden" });
            }

            // Check table
            var table = await _context.Tables.FindAsync(booking.TableId);
            if (table == null)
            {
                return BadRequest(new { message = "Bordet finns inte" });
            }

            if (booking.NumberOfGuests > table.capacity)
            {
                return BadRequest(new { message = "Antalet gäster överstiger bordets kapacitet" });
            }

            _context.Entry(booking).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.Id == id);
        }
    }
}