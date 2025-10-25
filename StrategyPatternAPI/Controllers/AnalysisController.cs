using Microsoft.AspNetCore.Mvc;
using StrategyPatternAPI.Enums;
using StrategyPatternAPI.Services;

namespace StrategyPatternAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AnalysisController : ControllerBase
{
    private readonly IAnaliseService _service;

    public AnalysisController(IAnaliseService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult PostAsync(TipoAnalise tipoAnalise)
    {
        var result = _service.FinalizarAnalise(tipoAnalise);

        return Ok(result);
    }
}
