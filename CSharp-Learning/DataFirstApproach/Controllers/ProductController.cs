using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DataFirstApproach.Models;

namespace DataFirstApproach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductStoreDbContext _context;

        public ProductController(ProductStoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Products.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();

            return Ok(product);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Product product)
        {
            var existing = _context.Products.Find(id);

            if (existing == null)
                return NotFound();

            existing.Name = product.Name;
            existing.Brand = product.Brand;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.Category = product.Category;

            _context.SaveChanges();

            return Ok("Updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            return Ok("Deleted successfully");
        }
    }
}