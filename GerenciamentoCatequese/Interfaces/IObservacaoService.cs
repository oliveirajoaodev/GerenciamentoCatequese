using GerenciamentoCatequese.Models;

namespace GerenciamentoCatequese.Interfaces
{
    public interface IObservacaoService
    {
        Task<ObservacaoLiderCatequisando> InserirObservacaoLiderCatequisando(ObservacaoLiderCatequisando observacaoRequest, int IdUsuario, int IdTurma);
        Task<IEnumerable<ObservacaoLiderCatequisando>> ListarObservacoesLiderCatequisando(int IdTurma, int IdPerfil);
        Task RemoverObservacaoLiderCatequisando(int idObservacaoLiderCatequisando);

        Task<ObservacaoLiderTurma> InserirObservacaoLiderTurma(ObservacaoLiderTurma observacaoRequest, int idUsuario, int IdTurma);
        Task<IEnumerable<ObservacaoLiderTurma>> ListarObservacoesLiderTurma(int IdTurma, int IdPerfil);
        Task RemoverObservacaoLiderTurma(int idObservacaoLiderTurma);
        Task<ObservacaoLiderTurma> AtualizarRespostaObservacaoLiderTurma(int idObservacao, string resposta, int idUsuario);
        Task<IEnumerable<ObservacaoLiderTurma>> ListarObservacoesLiderTurmaComResposta(int idTurma, int idPerfil);
    }
}
