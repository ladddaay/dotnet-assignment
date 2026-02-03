using Domain.Abstractions;
using Domain.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly IProductService _service;

        public HomeController(ILogger<HomeController> logger, IProductService service)
        {
            _logger = logger;
            _service = service;
        }

        public async Task<IActionResult> Index(CancellationToken cancellation)
        {
            var result = await _service.GetAllProducts(cancellation);
            var count = await _service.GetTotalProductCount(cancellation);

            var dto = new ProductsDashboardViewDto
            {
                Products = result,
                TotalProductCount = count
            };

            return View(dto);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ProductDto dto,
            CancellationToken cancellation)
        {
            if (!ModelState.IsValid)
            {
                throw new ArgumentException("any of the fields can not be empty, try again");
            }

            await _service.AddProduct(dto, cancellation);

            return RedirectToAction(nameof(Index));
        }
    }
}
