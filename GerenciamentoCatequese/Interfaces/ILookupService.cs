using GerenciamentoCatequese.Models;

namespace GerenciamentoCatequese.Interfaces
{
    public interface ILookupService
    {
        Task<IEnumerable<Turma>> ListarTurmas();
        Task<IEnumerable<Documento>> ListarDocumentos();
        Task<IEnumerable<TipoParentesco>> ListarParentesco();
    }
}
