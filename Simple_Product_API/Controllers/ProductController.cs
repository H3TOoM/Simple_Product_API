using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Simple_Product_API.Models;
using Simple_Product_API.Services.Base;

namespace Simple_Product_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            var products = await _productService.GetProductsAsync();
            return Ok(products);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductByIdAsync(int id)
        {
            var product =await _productService.GetProductByIdAsync(id);
            if(product == null) 
                return NotFound();


            return Ok(product);
        }


        [HttpPost]
        public async Task<IActionResult> CreateProductAsync(Product product)
        {
            await _productService.CreateProductAsync(product);
            return Ok(product);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProductAsync(int id , Product product)
        {
            await _productService.UpdateProductAsync(id, product);
            return Ok(product);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteProductAsync(int id)
        {
            await _productService.DeleteProductAsync(id);
            return Ok("Product Deleted Successfully!");
        }

    }
}
