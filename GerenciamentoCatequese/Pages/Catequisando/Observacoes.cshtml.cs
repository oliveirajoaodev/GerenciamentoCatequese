using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Markdig;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace GerenciamentoCatequese.Pages.Catequisando
{
    using Catequisando = GerenciamentoCatequese.Models.Catequisando;
    public class ObservacoesCatequisando : PageModel
    {
        public IEnumerable<Catequisando> _catequisandos { get; set; } = new List<Catequisando>();
        public IEnumerable<ObservacaoLiderCatequisando> _inserirObservacaoRequests { get; set; } = new List<ObservacaoLiderCatequisando>();

        private readonly IGerenciamentoService _gerenciamentoService;
        public string? IdPerfilClaim { get; set; } = null;
        public string? IdTurmaClaim { get; set; } = null;
        public string? IdUsuarioClaim { get; set; } = null;

        public ObservacoesCatequisando(IGerenciamentoService gerenciamentoService)
        {
            _gerenciamentoService = gerenciamentoService;
        }

        public async Task<IActionResult> OnGet()
        {
            int idPerfil = 0;
            int IdTurma = 0;

            if (User.Identity?.IsAuthenticated == true)
            {
                // DescricaoPerfil j� � uma propriedade da classe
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

            _catequisandos = await _gerenciamentoService.ListaCatequisandos(idPerfil, IdTurma, 2026);
            _inserirObservacaoRequests = await _gerenciamentoService.ListarObservacoesLiderCatequisando(IdTurma,idPerfil);

            var pipeline = new MarkdownPipelineBuilder()
                                .UseSoftlineBreakAsHardlineBreak()
                                .Build();

            foreach (var item in _inserirObservacaoRequests)
            {
                item.Iniciais = RetornaIniciais(item.NomeUsuarioInserido!);
                item.TextoObservacao = Markdown.ToHtml(item.TextoObservacao!, pipeline);
            }


            return Page();
        }

        public async Task<IActionResult> OnPostInserirObservacaoAsync()
        {
            try
            {

                int idPerfil = 0;
                int IdTurma = 0;
                int IdUsuario = 0;

                if (User.Identity?.IsAuthenticated == true)
                {
                    // DescricaoPerfil j� � uma propriedade da classe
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

                var dados = JsonSerializer.Deserialize<ObservacaoLiderCatequisando>(
                    body,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                var retorno = await _gerenciamentoService.InserirObservacaoLiderCatequisando(dados!, IdUsuario, IdTurma);

                return new JsonResult(new
                {
                    data = retorno.DataCriacao?.ToString("dd/MM/yyyy"),
                    textoHtml = Markdown.ToHtml(retorno.TextoObservacao),
                    nomeCatequisando = retorno.NomeCatequisando
                });
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
          
        }

        public async Task<IActionResult> OnPostRemoverObservacoesCatequisando([FromBody] int idObservacaoLiderCatequisando)
        {
            try
            {
                await _gerenciamentoService.RemoverObservacaoLiderCatequisando(idObservacaoLiderCatequisando);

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
