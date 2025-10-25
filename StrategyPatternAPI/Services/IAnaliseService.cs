using StrategyPatternAPI.Enums;

namespace StrategyPatternAPI.Services;

public interface IAnaliseService
{
    string FinalizarAnalise(TipoAnalise tipoAnalise);
}
