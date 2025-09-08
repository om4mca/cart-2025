using Core.Entities;
using Core.UseCases;
using Inftrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductRepository _repo) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts()
        {
            var products = await _repo.GetProductsAsync();
            if (products == null || !products.Any())
            {
                return NotFound("No products found");
            }
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _repo.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound("No product found");
            }
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            if (product==null)
            {
                return BadRequest("Product cannot be null.");
            }
            _repo.AddProduct(product);
            if (!await _repo.SaveChangesAsync())
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error saving product to database.");
            }            
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
            
        }

        
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id,Product product)
        {
            if (id!=product.Id)
            {
                return BadRequest("Product ID mismatch. ");
            }
            _repo.UpdateProduct(product);
            try
            {
                await _repo.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_repo.ProductExists(id))
                {
                    return NotFound("Product not found");
                }
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _repo.GetProductByIdAsync(id);
            if (product==null)
            {
                return NotFound("Product not found");
            }
            _repo.DeleteProduct(product);
            await _repo.SaveChangesAsync();
            return NoContent();
        }
    }
}
