using DataCenterApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DataCenterApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;


        public AuthController(IAuthService authService)
        {
            _authService = authService;
          
        }

        public class ClientDto
        {
            public string ProjectKey { get; set; }
            public string HmacSecretKey { get; set; }
            public string RsaPublicKey { get; set; }
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveConnectionString([FromBody] ClientDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.ProjectKey) || string.IsNullOrEmpty(dto.HmacSecretKey) || string.IsNullOrEmpty(dto.RsaPublicKey))
            {
                return BadRequest("Invalid input data.");
            }

            try
            {
                await _authService.UpdateAsync(dto.ProjectKey, dto.HmacSecretKey, dto.RsaPublicKey);
                return Ok("Connection string saved successfully.");
            }
            catch (System.Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }
    }
}
