using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalesAnalytics.Services;

namespace SalesAnalytics.Controllers
{
    [ApiController]
    [Route("api/revenue")]
    public class RevenueController : ControllerBase
    {
        private readonly RevenueService _service;

        public RevenueController(RevenueService service)
        {
            _service = service;
        }

        [HttpGet("total")]
        public IActionResult Total(DateTime from, DateTime to)
            => Ok(_service.GetTotalRevenue(from, to));

        [HttpGet("category")]
        public IActionResult ByCategory(DateTime from, DateTime to)
            => Ok(_service.RevenueByCategory(from, to));
    }

}
