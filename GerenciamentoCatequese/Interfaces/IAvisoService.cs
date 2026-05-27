using GerenciamentoCatequese.Models;

namespace GerenciamentoCatequese.Interfaces
{
    public interface IAvisoService
    {
        Task<int> InserirAviso(Aviso aviso, int idUsuario);
        Task<IEnumerable<Aviso>> ListarAvisos();
        Task<int> EditarAviso(Aviso aviso, int idUsuario);
        Task ExcluirAviso(int IdAviso);
    }
}
