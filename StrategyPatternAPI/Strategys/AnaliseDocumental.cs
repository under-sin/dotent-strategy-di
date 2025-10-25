using StrategyPatternAPI.Enums;

namespace StrategyPatternAPI.Strategys;

public class AnaliseDocumental : IFinalizarAnaliseStrategy
{
    public TipoAnalise tipoAnalise => TipoAnalise.DOCUMENTAL;

    public string Finalizar() => "Analise DOCUMENTAL finalizada com sucesso!";
}
