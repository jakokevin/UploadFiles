using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UploadFiles.Services.Interfaces;

namespace UploadFiles.Controllers
{
    [Route("files")]
    [ApiController]
    public class UploadFileController : ControllerBase
    {
        private readonly IUploadFile _uploadFile;

        public UploadFileController(IUploadFile uploadFile)
        {
            _uploadFile = uploadFile;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(1_100_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 1_100_000_000)]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            var up = await _uploadFile.UploadAsync(formFile);

            if (up is null)
            {
                return StatusCode(400, up);
            }

            return StatusCode(201, up);
        }

        [HttpGet("download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var download = await _uploadFile.DownloadAsync(id) as Models.File;

            if (download is null)
            {
                return StatusCode(400, download);
            }

            return File(download.FileData!, download.ContentType!, download.FileName);
        }
    }
}
