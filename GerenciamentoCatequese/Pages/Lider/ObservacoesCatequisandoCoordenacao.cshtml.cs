using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Markdig;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoCatequese.Pages.Lider
{
    public class ObservacoesCatequisandoCoordenacaoModel : PageModel
    {      
        public IEnumerable<ObservacaoLiderCatequisando> _Observacoes { get; set; } = new List<ObservacaoLiderCatequisando>();

        private readonly IGerenciamentoService _gerenciamentoService;
        public string? IdPerfilClaim { get; set; } = null;
        public string? IdTurmaClaim { get; set; } = null;
        public string? IdUsuarioClaim { get; set; } = null;

        public ObservacoesCatequisandoCoordenacaoModel(IEnumerable<ObservacaoLiderCatequisando> inserirObservacaoRequests, IGerenciamentoService gerenciamentoService)
        {
            _Observacoes = inserirObservacaoRequests;
            _gerenciamentoService = gerenciamentoService;
        }

        public async Task<IActionResult> OnGet()
        {
            int idPerfil = 0;
            int IdTurma = 0;

            if (User.Identity?.IsAuthenticated == true)
            {
                IdPerfilClaim = User.FindFirst("IdPerfil")?.Value;
                IdTurmaClaim = User.FindFirst("IdTurma")?.Value;

                if (int.TryParse(IdPerfilClaim, out int parsed))
                {
                    idPerfil = parsed;
                }

                if (int.TryParse(IdTurmaClaim, out int parsedTurma))
                {
                    IdTurma = parsedTurma;
                }
            }

            _Observacoes = await _gerenciamentoService.ListarObservacoesLiderCatequisando(IdTurma, idPerfil);

            var pipeline = new MarkdownPipelineBuilder()
                                .UseSoftlineBreakAsHardlineBreak()
                                .Build();

            foreach (var item in _Observacoes)
            {
                item.Iniciais = RetornaIniciais(item.NomeUsuarioInserido!);
                item.TextoObservacao = Markdown.ToHtml(item.TextoObservacao!, pipeline);
            }


            return Page();
        }

        private string RetornaIniciais(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) return string.Empty;

            var palavras = nome.Split(' ')
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .ToArray();

            if (palavras.Length < 2) return string.Empty;

            return $"{palavras[0][0]}{palavras[1][0]}".ToUpper();
        }
    }
}
