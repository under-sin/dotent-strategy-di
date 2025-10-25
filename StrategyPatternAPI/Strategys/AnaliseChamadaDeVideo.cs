using StrategyPatternAPI.Enums;

namespace StrategyPatternAPI.Strategys;

public class AnaliseChamadaDeVideo : IFinalizarAnaliseStrategy
{
    public TipoAnalise tipoAnalise => TipoAnalise.CHAMADA_DE_VIDEO;

    public string Finalizar()
    {
        return "Analise por CHAMADA DE VÍDEO finalizada com sucesso!";
    }
}
