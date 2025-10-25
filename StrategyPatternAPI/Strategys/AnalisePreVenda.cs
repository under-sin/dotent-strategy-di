using StrategyPatternAPI.Enums;

namespace StrategyPatternAPI.Strategys;

public class AnalisePreVenda : IFinalizarAnaliseStrategy
{
    public TipoAnalise tipoAnalise => TipoAnalise.PRE_VENDA;

    public string Finalizar() => "Analise PRÉ-VENDA finaizada com sucesso!";
}
