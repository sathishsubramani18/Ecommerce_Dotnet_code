using Ecommerce.DB;
using Ecommerce.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly ApplicatoinDBcontext _context;

        public RegisterController(ApplicatoinDBcontext context)
        {
            _context = context;
        }

        [HttpGet("Users")]
        public async Task<ActionResult<IEnumerable<Register>>> GetUsers()
       => await _context.Users.ToListAsync();

        [HttpGet("Members")]
        public async Task<ActionResult<IEnumerable<Members>>> GetMembers()
        {
            var members = await _context.RegisteredMembers.ToListAsync();
            return Ok(members);
        }
        //    [HttpPost]
        //    public async Task<ActionResult<Product>> CreateProduct(Product product)
        //    {
        //        _context.Products.Add(product);
        //        await _context.SaveChangesAsync();
        //        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        //    }

        [HttpPost("/Members")]
        public async Task<ActionResult<Members>> AddMembers(Members member)
        {
            _context.RegisteredMembers.Add(member);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMembers), new { id = member.Id }, member);

        }

        //    [HttpGet("{id}")]
        //    public async Task<ActionResult<Product>> GetProduct(int id)
        //    {
        //        var product = await _context.Products.FindAsync(id);
        //        return product is not null ? Ok(product) : NotFound();
        //    }



        //    [HttpPut("{id}")]
        //    public async Task<IActionResult> UpdateProduct(int id, Product product)
        //    {
        //        if (id != product.Id) return BadRequest();

        //        _context.Entry(product).State = EntityState.Modified;

        //        try
        //        {
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!_context.Products.Any(e => e.Id == id))
        //                return NotFound();
        //            throw;
        //        }

        //        return NoContent();
        //    }

        //    [HttpDelete("{id}")]
        //    public async Task<IActionResult> DeleteProduct(int id)
        //    {
        //        var product = await _context.Products.FindAsync(id);
        //        if (product is null) return NotFound();

        //        _context.Products.Remove(product);
        //        await _context.SaveChangesAsync();

        //        return NoContent();
        //    }
    }
}
