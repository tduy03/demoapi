using DemoApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DemoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
        {
            var result = await _orderService.GetPagedAsync(
            pageNumber,
            pageSize);
            return Ok(result);
        }

        [HttpGet("performance-test/{userId:int}")]
        public async Task<IActionResult> PerformanceTest(int userId)
        {
            if (userId <= 0)
            {
                return BadRequest("UserId must be greater than 0.");
            }

            var result = await _orderService
                .GetLatestOrdersPerformanceAsync(userId);

            return Ok(result);
        }
    }
}
