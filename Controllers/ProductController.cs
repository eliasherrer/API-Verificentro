using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using test.Context;
using test.DTOs;
using test.Models;
using test.Services;

namespace test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        
        private ICommunService<ProductDto, ProductInsertDto, ProductUpdateDto> _productService;

        public ProductController([FromKeyedServices("prodcutService")]ICommunService<ProductDto, ProductInsertDto, ProductUpdateDto> productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductDto>> Get() =>
            await _productService.Get();

        [HttpGet("{id}")]

        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var productDto = await _productService.GetById(id);

            return productDto == null ? NotFound() : Ok(productDto);
        }

        [HttpPost]

        public async Task<ActionResult<ProductDto>> Add(ProductInsertDto productInsertDto)
        {
            var productDto = await _productService.Add(productInsertDto);

            return CreatedAtAction(nameof(GetById), new { id = productDto.ProductId }, productDto);
        }

        [HttpPut("{id}")]

        public async Task<ActionResult<ProductDto>> Update(ProductUpdateDto productUpdateDto, int id)
        {
            var productDto = await _productService.Update(productUpdateDto, id);

            return productDto == null ? NotFound() : Ok(productDto);

        }

        [HttpDelete("{id}")]

        public async Task<ActionResult<ProductDto>> Delete(int id)
        {
            var productoDto = await _productService.Delete(id);

            return productoDto == null ? NotFound() : Ok(productoDto);
        }



    }
}
