using GerenciamentoCatequese.Models;

namespace GerenciamentoCatequese.Interfaces
{
    public interface IRelatorioService
    {
        Task<IEnumerable<CatequisandoRelatorio>> GerarRelatorioCompleto(int IdTurma);
        Task<IEnumerable<RelatorioFrequencia>> GerarRelatorioFrequencia(int IdTurma);
        Task<IEnumerable<RelatorioFrequencia>> GerarRelatorioFrequenciaCrismaAdulto(int IdTurma);
        Task<IEnumerable<RelatorioResponsaveis>> GerarRelatorioResponsaveis(int IdTurma);
        Task<IEnumerable<RelatorioPagamentoTaxa>> GerarRelatorioPagamentoTaxa();
    }
}
