using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsAPI.Data;
using ProductsAPI.DTO;
using ProductsAPI.Models;

namespace ProductsAPI.Controllers
{
    // localhost:7078/api/Products/Actionİsmi
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductContext _Context;

        public ProductsController(ProductContext context)
        {
            _Context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _Context.Products
                          .Where(p => p.IsActive)
                          .Select(p => ProductToDTO(p))
                          .ToArrayAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetProduct(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _Context.Products
                          .Where(p => p.Id == id)
                          .Select(p => ProductToDTO(p))
                          .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);

        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(Product entity)
        {
            if (entity == null)
            {
                return NotFound();
            }

            await _Context.Products.AddAsync(entity);
            await _Context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = entity.Id }, entity);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product entity)
        {
            if (id != entity.Id)
            {
                return BadRequest();
            }

            var product = await _Context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            product.Name = entity.Name;
            product.Price = entity.Price;
            product.IsActive = entity.IsActive;

            try
            {
                await _Context.SaveChangesAsync();
            }
            catch (Exception)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveProduct(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var product = await _Context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            _Context.Products.Remove(product);

            try
            {
                await _Context.SaveChangesAsync();
            }
            catch (Exception)
            {
                return NotFound();
            }

            return NoContent();
        }

        private static ProductDTO ProductToDTO(Product p)
        {
            var entity = new ProductDTO();

            if (p != null) 
            {
                entity.Id = p.Id;
                entity.Name = p.Name;
                entity.Price = p.Price;
            }
            return entity;
        }
    }
}
