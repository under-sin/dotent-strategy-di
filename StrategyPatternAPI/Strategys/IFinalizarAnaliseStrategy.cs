using StrategyPatternAPI.Enums;

namespace StrategyPatternAPI.Strategys;

public interface IFinalizarAnaliseStrategy
{
    TipoAnalise tipoAnalise { get; }
    string Finalizar();
}
