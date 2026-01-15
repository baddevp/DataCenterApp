using DataCenterApp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace DataCenterApp.Controllers.C0301
{
    [Route("api/[controller]")]
    [ApiController]
    public class C0301HandleStoreProceduceController : Controller
    {
        private readonly S0301StoreProceduceService _spService;
        private readonly S0301DynamicClassGeneratorService _classGenerator;
        private readonly IWebHostEnvironment _env;

        public C0301HandleStoreProceduceController(S0301StoreProceduceService spService, S0301DynamicClassGeneratorService classGenerator, IWebHostEnvironment env)
        {
            _spService = spService;
            _classGenerator = classGenerator;
            _env = env;
        }

        [HttpPost("create-and-get")]
        public async Task<IActionResult> CreateAndGet([FromBody] CreateStoredProcedureRequest request)
        {
            var creationResult = await _spService.CreateDynamicStoredProcedure(request.SpName, request.PropertyNames);
            if (!creationResult.Contains("thành công"))
            {
                return BadRequest(new { message = creationResult });
            }
            var solutionName = Assembly.GetEntryAssembly().GetName().Name;
            var solutionDirectory = _env.ContentRootPath;
            var generationResult = await _classGenerator.GenerateClassFileFromStoredProcedure(request.SpName, solutionDirectory, solutionName);

            return Ok(new
            {
                message = "Thành công!",
                data = generationResult
            });
        }
    }

    public class CreateStoredProcedureRequest
    {
        public string SpName { get; set; }
        public List<string> PropertyNames { get; set; }
    }
}

