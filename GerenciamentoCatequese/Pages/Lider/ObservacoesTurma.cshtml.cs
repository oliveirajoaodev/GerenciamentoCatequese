using DocumentFormat.OpenXml.Office2013.Excel;
using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Markdig;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Threading.Tasks;

namespace GerenciamentoCatequese.Pages.Lider
{
    public class ObservacoesLiderTurmaModel : PageModel
    {

        public IEnumerable<ObservacaoLiderTurma> _observacaoLiderTurma {  get; set; }

        private readonly IGerenciamentoService _gerenciamentoService;

        public string? IdPerfilClaim { get; set; } = null;
        public string? IdTurmaClaim { get; set; } = null;
        public string? IdUsuarioClaim { get; set; } = null;

        public ObservacoesLiderTurmaModel(IGerenciamentoService gerenciamentoService)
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
                    item.IniciaisResposta = RetornaIniciais(item.NomeUsuarioResposta ?? string.Empty);
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostInserirObservacaoLiderTurmaAsync()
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
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true}
                );

                var retorno = await _gerenciamentoService.InserirObservacaoLiderTurma(dados!, IdUsuario, IdTurma);

                return new JsonResult(new
                {
                    data = retorno.DataCriacao?.ToString("dd/MM/yyyy"),
                    textoHtml = Markdown.ToHtml(retorno.TextoObservacao!)
                });
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public async Task<IActionResult> OnPostRemoverObservacoesLiderTurma([FromBody] int idObservacaoLiderTurma)
        {
            try
            {
                await _gerenciamentoService.RemoverObservacaoLiderTurma(idObservacaoLiderTurma);
                return new JsonResult(new
                {
                    status = 200,
                    mensagem = "Observa��o removida com sucesso"
                });
            }
            catch (Exception)
            {

                throw;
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
