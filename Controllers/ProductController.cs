using Brud_Application.Server.Models.DTOs;
using Brud_Application.Server.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Brud_Application.Server.Controllers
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
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ProductDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddProduct([FromBody] ProductDetailsDto productDto)
        {
            var product = await _productService.AddProductAsync(productDto);
            return Ok(product);
        }

        [HttpPost("add/new-size/{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ProductSizesDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddNewSize(int id,[FromBody] ProductSizesDto productSizeDto)
        {
            var size = await _productService.AddSizesAsync(id, productSizeDto);
            return Ok(size);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.GetProductAsync(id);
            return Ok(product);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);
            return NoContent();
        }

       [HttpDelete("{productId}/sizes/{sizeId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSize(int productId, int sizeId)
        {
            var result = await _productService.DeleteSizeAsync(productId, sizeId);
            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDetailsDto productDto)
        {
            var updatedProduct = await _productService.UpdateProductAsync(id, productDto);
            return Ok(updatedProduct);
        }

        [HttpPut("sizes/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateSize(int id, [FromBody] ProductSizesDto sizeDto)
        {
            var updatedSize = await _productService.UpdateSizeAsync(id, sizeDto);
            return Ok(updatedSize);
        }
        [HttpGet("all-products")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetListOfProducts();
            return Ok(products);
        }

        [HttpGet("{productId}/sizes")]
        public async Task<IActionResult> GetProductSizes(int productId)
        {
            var sizes = await _productService.GetListOfProductSizes(productId);
            return Ok(sizes);
        }

        [HttpGet("sizes/{id}")]
        public async Task<IActionResult> GetSize(int id)
        {
            var size = await _productService.GetSize(id);
            return Ok(size);
        }
    }
}
