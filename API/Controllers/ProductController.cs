using Domain.Abstractions;
using Domain.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductController : Controller
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreteProduct([FromBody] ProductDto dto, CancellationToken cancellationToken)
        {
            await _service.AddProduct(dto, cancellationToken);
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult> GetProducts(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllProducts(cancellationToken);
            return Ok(result);
        }
    }
}
