using GerenciamentoCatequese.Models;

namespace GerenciamentoCatequese.Interfaces
{
    public interface IPagamentoService
    {
        Task<int> GravarPagamentoTaxa(PagamentoTaxa pagamentoTaxa);
        Task<IEnumerable<RegistroPagamentosTaxa>> ListarRegistrosPagamentosTaxa(int IdCatequisando);
        Task DeletarPagamentoTaxa(int IdPagamentoTaxa);
    }
}
