using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SalesAnalytics.Controllers
{
    [ApiController]
    [Route("api/refresh")]
    public class RefreshController : ControllerBase
    {
        private readonly CsvImportService _service;
        private readonly string _csvFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "data");


        public RefreshController(CsvImportService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Refresh()
        {
            await _service.ImportAsync("data/sales.csv");
            return Ok("Refresh completed");
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            if (!Directory.Exists(_csvFolderPath))
            {
                Directory.CreateDirectory(_csvFolderPath);
            }

            var filePath = Path.Combine(_csvFolderPath, "sales.csv");
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok("File uploaded successfully.");
        }
    }

}
