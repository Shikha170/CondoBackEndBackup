using CondoClaims.Model.Dto;
using Microsoft.AspNetCore.Mvc;
namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MediaController : ControllerBase
    {
        private readonly IWebHostEnvironment env;

        public MediaController(IWebHostEnvironment env)
        {
            this.env = env;
        }

        [HttpPost]
        public async Task<ActionResult> Upload([FromForm] MediaDto mediaDto)
        {
            var fileName = mediaDto.Img.FileName;
            var subFolder = "images";

            string storeFileDirectory = Path.Combine(env.WebRootPath, subFolder);
            if (!Directory.Exists(storeFileDirectory))
            {
                Directory.CreateDirectory(storeFileDirectory);
            }

            string route = Path.Combine(storeFileDirectory, fileName);

            using (var ms = new MemoryStream())
            {
                await mediaDto.Img.CopyToAsync(ms);
                var content = ms.ToArray();
                await System.IO.File.WriteAllBytesAsync(route, content);
            }

            var fileLocation = Path.Combine(subFolder, fileName).Replace("\\", "/");

            return Ok(new { fileLocation = fileLocation });
        }
    }



}