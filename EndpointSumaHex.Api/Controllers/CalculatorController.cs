using Microsoft.AspNetCore.Mvc;
using EndpointSumaHex.Application.DTOs;
using EndpointSumaHex.Application.Ports;
using System.Threading.Tasks;


namespace EndpointSumaHex.Api.Controllers
{
    [ApiController]
    [Route("api/math")]
    public class CalculatorController : ControllerBase
    {
        private readonly ICalculatorUseCase _calculatorUseCase;

        public CalculatorController(ICalculatorUseCase calculatorUseCase)
        {
            _calculatorUseCase = calculatorUseCase;
        }

        [HttpPost("sum")]
        public async Task<IActionResult> Sum([FromBody] SumRequest request)
        {
            if (request == null)
                return BadRequest("Request body is required.");

            var result = await _calculatorUseCase.SumAsync(request);
            return Ok(result);
        }
    }
}
