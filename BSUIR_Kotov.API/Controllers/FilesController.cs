using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace BSUIR_Kotov.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public FilesController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost]
        public async Task<IActionResult> Post(IFormFile file)
        {
            if (file == null) return BadRequest("No file");

            var extension = Path.GetExtension(file.FileName);
            var fileName = Path.ChangeExtension(Path.GetRandomFileName(), extension);
            var filePath = Path.Combine(_env.WebRootPath, "Images", fileName);

            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var url = $"{Request.Scheme}://{Request.Host}/Images/{fileName}";
            return Ok(url);
        }

        [HttpDelete("{fileName}")]
        public IActionResult Delete(string fileName)
        {
            var filePath = Path.Combine(_env.WebRootPath, "Images", fileName);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            return Ok();
        }
    }
}