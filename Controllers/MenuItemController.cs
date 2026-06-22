using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResturangAPI.Data;
using ResturangAPI.Models;


namespace ResturangAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        private readonly RestaurantDbContext _context;

        public MenuItemController(RestaurantDbContext context)
        {
            _context = context;
        }

        // GET: api
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuItem>>> GetMenuItems()
        {
            return await _context.MenuItems.ToListAsync();
        }

        // GET: api menuitem
        [HttpGet("{id}")]
        public async Task<ActionResult<MenuItem>> Get(int id)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null)
            {
                return NotFound();
            }
            return menuItem;
        }

        // POST: api/MenuItem
        [HttpPost]
        public async Task<ActionResult<MenuItem>> Post([FromBody] MenuItem menuItem)
        {
            _context.MenuItems.Add(menuItem);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = menuItem.Id }, menuItem);
        }

        // PUT menucontroller
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] MenuItem menuItem)
        {
            if (id != menuItem.Id)
            { 
                return BadRequest(); 
            }
            _context.Entry(menuItem).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.MenuItems.Any(e => e.Id == id))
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
        public async Task<IActionResult> Delete(int id)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null)
            {
                return NotFound();
            }

            _context.MenuItems.Remove(menuItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
