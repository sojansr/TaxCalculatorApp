using Microsoft.AspNetCore.Mvc;
using TaxCalculatorApp.Services.TaxEngine;

namespace TaxCalculatorApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxController(INewRegimeEngine newRegimeEngine) : ControllerBase
    {
        [HttpGet("GetTaxRate")]
        public async Task<IActionResult> Get([FromQuery]decimal taxRate)
        {
            return Ok(await newRegimeEngine.CalculateTaxAsync(taxRate));
        }
    }
}
