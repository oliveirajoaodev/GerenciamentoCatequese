namespace GerenciamentoCatequese.Interfaces
{
    public interface IContaService
    {
        Task<bool> VerificarSenhaAlterada(int IdUsuario);
        Task AtualizarSenha(int IdUsuario, string senha);
    }
}
