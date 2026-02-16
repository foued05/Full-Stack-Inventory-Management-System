
using Microsoft.AspNetCore.Mvc;
using InventoryHub.API.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly InventoryDbContext _context;

        public ItemsController(InventoryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var items = await _context.Items.ToListAsync();

            return Ok(new
            {
                success = true,
                count = items.Count,
                data = items
            });
        }

        [HttpPost]
        public async Task<IActionResult> Post(Item item)
        {
            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            return Created("", item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Items.FindAsync(id);

            if (item == null)
                return NotFound();

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }
    }
}
