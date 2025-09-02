using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AplicacionPOWII.Data;
namespace AplicationPOWII.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosFinalesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductosFinalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ProductosFinales
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoFinal>>> GetProductosFinales()
        {
            return await _context.ProductosFinales.ToListAsync();
        }

        // GET: api/ProductosFinales/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoFinal>> GetProductoFinal(int id)
        {
            var producto = await _context.ProductosFinales.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            return producto;
        }

        // PUT: api/ProductosFinales/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductoFinal(int id, ProductoFinal producto)
        {
            if (id != producto.IdProducto)
            {
                return BadRequest();
            }

            _context.Entry(producto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoFinalExists(id))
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

        // POST: api/ProductosFinales
        [HttpPost]
        public async Task<ActionResult<ProductoFinal>> PostProductoFinal(ProductoFinal producto)
        {
            _context.ProductosFinales.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProductoFinal", new { id = producto.IdProducto }, producto);
        }

        // DELETE: api/ProductosFinales/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductoFinal(int id)
        {
            var producto = await _context.ProductosFinales.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            _context.ProductosFinales.Remove(producto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductoFinalExists(int id)
        {
            return _context.ProductosFinales.Any(e => e.IdProducto == id);
        }
    }
}