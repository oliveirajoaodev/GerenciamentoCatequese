using GerenciamentoCatequese.Models;
using System.Data;

namespace GerenciamentoCatequese.Interfaces
{
    public interface IFrequenciaService
    {
        Task<int> RegistrarFrequenciaCatequisando(int IdTurma, DateTime DataFrequencia, DataTable frequenciaCatequisandos, int IdUsuario);
        Task<int> AtualizarFrequenciaCatequisando(int IdFrequenciaData, int IdUsuario, DataTable frequenciaCatequisandos);
        Task<IEnumerable<RelatorioFrequenciaLancada>> GerarRelatorioFrequenciaLancada(int idPerfil, int idturma);
        Task<IEnumerable<RelatorioFrequenciaTurma>> GerarRelatorioFrequenciaTurma(int IdFrequenciaData);
    }
}
