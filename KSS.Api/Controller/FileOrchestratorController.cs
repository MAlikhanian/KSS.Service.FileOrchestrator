using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KSS.Service.IService;

namespace KSS.API.Controller
{
    [ApiController]
    [Route("Api/[controller]/[action]")]
    [Authorize]
    public class FileOrchestratorController : ControllerBase
    {
        private readonly IFileOrchestratorService _service;

        public FileOrchestratorController(IFileOrchestratorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> GetInstanceByCode([FromQuery] string instanceCode)
        {
            var result = await _service.GetInstanceByCodeAsync(instanceCode);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult> GetAvailableInstance([FromQuery] string category)
        {
            var result = await _service.GetAvailableInstanceAsync(category);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult> Stats()
        {
            var result = await _service.GetStatsAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> Upload([FromBody] FileUploadRequest request)
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            await _service.UploadFileAsync(request.DocumentId, request.Category, request.FileData, authHeader);
            return Ok(new { success = true });
        }

        [HttpPost]
        public async Task<ActionResult> Download([FromBody] FileDownloadRequest request)
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            var fileData = await _service.DownloadFileAsync(request.DocumentId, request.StorageInstanceId, authHeader);
            if (fileData == null)
                return NotFound(new { message = "File not found" });

            return Ok(new { fileData });
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteFile([FromBody] FileDeleteRequest request)
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            await _service.DeleteFileAsync(request.DocumentId, request.StorageInstanceId, authHeader);
            return Ok(new { success = true });
        }
    }

    public class FileUploadRequest
    {
        public Guid DocumentId { get; set; }
        public string Category { get; set; } = string.Empty;
        public byte[] FileData { get; set; } = Array.Empty<byte>();
    }

    public class FileDownloadRequest
    {
        public Guid DocumentId { get; set; }
        public int StorageInstanceId { get; set; }
    }

    public class FileDeleteRequest
    {
        public Guid DocumentId { get; set; }
        public int StorageInstanceId { get; set; }
    }
}
