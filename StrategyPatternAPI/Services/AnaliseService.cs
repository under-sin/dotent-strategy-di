
using StrategyPatternAPI.Enums;
using StrategyPatternAPI.Strategys;

namespace StrategyPatternAPI.Services;

public class AnaliseService : IAnaliseService
{
    private readonly IEnumerable<IFinalizarAnaliseStrategy> _finalizarAnalise;

    public AnaliseService(IEnumerable<IFinalizarAnaliseStrategy> finalizarAnalise)
    {
        _finalizarAnalise = finalizarAnalise;
    }

    public string FinalizarAnalise(TipoAnalise tipoAnalise)
    {
        var strategy = _finalizarAnalise.FirstOrDefault(x => x.tipoAnalise == tipoAnalise);

        if (strategy is null)
            throw new ArgumentException("Strategy not found.");

        return strategy.Finalizar();
    }
}
