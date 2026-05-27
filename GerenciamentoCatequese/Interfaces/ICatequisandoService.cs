using GerenciamentoCatequese.Models;

namespace GerenciamentoCatequese.Interfaces
{
    public interface ICatequisandoService
    {
        Task<IEnumerable<Catequisando>> ListaCatequisandos(int IdPerfil, int IdTurma, int AnoCatequese);
        Task<Catequisando> PesquisaCatequisando(int IdCatequisando);
        Task<int> GravarDadosPessoais(Catequisando catequisando, int IdUsuario);
        Task<int> AtualizarDadosCatequisando(Catequisando catequisando, int IdCatequisando);
        Task ExcluirCadastro(int IdCatequisando);

        Task<int> GravarDocumentoEntregue(DocumentosEntregues documentosEntregues, int idCatequisando);
        Task<IEnumerable<DocumentosEntregues>> ListarDocumentosEntregues(int IdCatequisando);

        Task<int> GravarDadosPagamento(DadosPagamento dadosPagamento, int IdCatequisando);
        Task<DadosPagamento> ListarDadosPagamento(int IdCatequisando);

        Task<IEnumerable<RelatorioFrequencia>> GravarObservacoes(int IdCatequisando, string ObservacoesGerais);
        Task<string> ListarObservacoes(int IdCatequisando);

        Task<int> GravarDadosResponsavel(ResponsavelCatequisando _responsavelCatequisando);
        Task<int> AtualizarDadosResponsavel(ResponsavelCatequisando responsavel, int IdResponsavelCatequisando);
        Task RemoverResponsavelCatequisando(int IdResponsavelCatequisando, int IdCatequisando);
        Task<IEnumerable<ResponsavelCatequisando>> ListarResponsaveisCatequisando(int IdCatequisando);
    }
}
