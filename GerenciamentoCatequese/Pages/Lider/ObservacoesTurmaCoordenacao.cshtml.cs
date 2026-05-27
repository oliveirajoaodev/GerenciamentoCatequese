using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Markdig;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace GerenciamentoCatequese.Pages.Lider
{
    public class ObservacoesLiderTurmaCoordenacaoModel : PageModel
    {
        public IEnumerable<ObservacaoLiderTurma> _observacaoLiderTurma { get; set; }

        private readonly IGerenciamentoService _gerenciamentoService;

        public string? IdPerfilClaim { get; set; } = null;
        public string? IdTurmaClaim { get; set; } = null;
        public string? IdUsuarioClaim { get; set; } = null;

        [BindProperty]
        public string TextoResposta { get; set; } = string.Empty;

        [BindProperty]
        public int IdObservacaoEdicao { get; set; } = 0;

        public ObservacoesLiderTurmaCoordenacaoModel(IGerenciamentoService gerenciamentoService)
        {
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

            _observacaoLiderTurma = await _gerenciamentoService.ListarObservacoesLiderTurmaComResposta(IdTurma, idPerfil);

            var pipeline = new MarkdownPipelineBuilder()
                                .UseSoftlineBreakAsHardlineBreak()
                                .Build();

            foreach (var item in _observacaoLiderTurma)
            {
                item.Iniciais = RetornaIniciais(item.NomeUsuarioInserido!);
                item.TextoObservacao = Markdown.ToHtml(item.TextoObservacao!, pipeline);

                if (!string.IsNullOrEmpty(item.Resposta))
                {
                    item.Resposta = Markdown.ToHtml(item.Resposta!, pipeline);
                }

                if (!string.IsNullOrEmpty(item.NomeUsuarioResposta))
                {
                    item.IniciaisResposta = RetornaIniciais(item.NomeUsuarioResposta);
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostResponderObservacaoAsync()
        {
            try
            {
                int idPerfil = 0;
                int IdTurma = 0;
                int IdUsuario = 0;

                if (User.Identity?.IsAuthenticated == true)
                {
                    IdPerfilClaim = User.FindFirst("IdPerfil")?.Value;
                    IdTurmaClaim = User.FindFirst("IdTurma")?.Value;
                    IdUsuarioClaim = User.FindFirst("IdUsuario")?.Value;

                    if (int.TryParse(IdPerfilClaim, out int parsed))
                    {
                        idPerfil = parsed;
                    }

                    if (int.TryParse(IdTurmaClaim, out int parsedTurma))
                    {
                        IdTurma = parsedTurma;
                    }

                    if (int.TryParse(IdUsuarioClaim, out int parsedUsuario))
                    {
                        IdUsuario = parsedUsuario;
                    }
                }

                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();

                var dados = JsonSerializer.Deserialize<ObservacaoLiderTurma>(
                    body,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (dados == null || string.IsNullOrWhiteSpace(dados.Resposta))
                {
                    return new JsonResult(new { status = 400, mensagem = "Resposta não pode ser vazia." });
                }

                var retorno = await _gerenciamentoService.AtualizarRespostaObservacaoLiderTurma(
                    dados.IdObservacaoLiderTurma,
                    dados.Resposta!,
                    IdUsuario
                );

                // Retorna a resposta formatada (já convertida para HTML no backend)
                var pipeline = new MarkdownPipelineBuilder()
                                    .UseSoftlineBreakAsHardlineBreak()
                                    .Build();

                var htmlResposta = Markdig.Markdown.ToHtml(retorno.Resposta!, pipeline);
                var iniciaisResposta = RetornaIniciais(retorno.NomeUsuarioResposta ?? string.Empty);

                return new JsonResult(new
                {
                    status = 200,
                    mensagem = "Resposta enviada com sucesso.",
                    idObservacao = retorno.IdObservacaoLiderTurma,
                    respostaHtml = htmlResposta,
                    dataResposta = retorno.DataResposta?.ToString("dd/MM/yyyy"),
                    iniciaisResposta = iniciaisResposta,
                    nomeUsuarioResposta = retorno.NomeUsuarioResposta
                });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = 500, mensagem = ex.Message });
            }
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
