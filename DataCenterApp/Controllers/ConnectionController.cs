using DataCenterApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DataCenterApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConnectionController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConnectionStringService _connectionStringService;

        public ConnectionController(IAuthService authService, IConnectionStringService connectionStringService)
        {
            _authService = authService;
            _connectionStringService = connectionStringService;
        }

        [HttpGet("{projectKey}")]
        public async Task<IActionResult> GetEncryptedConnectionString(string projectKey, [FromHeader(Name = "X-Api-Token")] string apiToken)
        {
            if (string.IsNullOrEmpty(apiToken) || !await _authService.IsValidRequestAsync(projectKey, apiToken))
            {
                return Unauthorized("Invalid API token or project key.");
            }

            var encryptedString = await _connectionStringService.GetEncryptedConnectionStringAsync(projectKey);

            if (string.IsNullOrEmpty(encryptedString))
            {
                return NotFound($"Connection string for project '{projectKey}' not found.");
            }

            return Ok(encryptedString);
        }
        public class ConnectionStringDto
        {
            public string ProjectKey { get; set; }
            public string ConnectionString { get; set; }
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveConnectionString([FromBody] ConnectionStringDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.ProjectKey) || string.IsNullOrEmpty(dto.ConnectionString))
            {
                return BadRequest("Invalid input data.");
            }

            try
            {
                await _connectionStringService.SaveConnectionStringAsync(dto.ProjectKey, dto.ConnectionString);
                return Ok("Connection string saved successfully.");
            }
            catch (System.Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }
    }
}
