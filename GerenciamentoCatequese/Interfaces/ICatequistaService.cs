using GerenciamentoCatequese.Models;
using System.Data;

namespace GerenciamentoCatequese.Interfaces
{
    public interface ICatequistaService
    {
        Task<int> InserirCatequista(Catequista catequista, DataTable Sacramentos, DataTable FaixasEtarias, DataTable Experiencias, DataTable Responsaveis);
        Task<IEnumerable<Catequista>> ListarCatequistas();
        Task<Catequista> PesquisaCatequista(int IdCatequista);
        Task<int> AtualizarCatequista(Catequista catequista, int idCatequista, DataTable Sacramentos, DataTable FaixasEtarias, DataTable Experiencias, DataTable Responsaveis);

        Task<IEnumerable<SacramentosCatequista>> GetSacramentosCatequistas();
        Task<IEnumerable<PrioridadeFaixaEtariaCatequista>> GetPrioridadeFaixaEtariaCatequista();
    }
}
