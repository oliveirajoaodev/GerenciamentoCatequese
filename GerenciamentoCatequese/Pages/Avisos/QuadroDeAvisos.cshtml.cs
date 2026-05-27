using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Markdig;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GerenciamentoCatequese.Pages.Avisos
{
    public class QuadroDeAvisosModel : PageModel
    {
        public readonly IGerenciamentoService _gerenciamentoService;
        public IEnumerable<Aviso> _avisos { get; set; } = Enumerable.Empty<Aviso>();
        public string? IdUsuarioClaim { get; set; } = null;
        public string? IdPerfilClaim { get; set; } = null;

        public QuadroDeAvisosModel(IGerenciamentoService gerenciamentoService)
        {
            _gerenciamentoService = gerenciamentoService;
        }

        public async Task<IActionResult> OnGet()
        {
            int idPerfil = 0;

            if (User.Identity?.IsAuthenticated == true)
            {
                IdPerfilClaim = User.FindFirst("IdPerfil")?.Value;

                if (int.TryParse(IdPerfilClaim, out int parsed))
                {
                    idPerfil = parsed;
                }            
            }


            _avisos = await _gerenciamentoService.ListarAvisos();

            var pipeline = new MarkdownPipelineBuilder()
                            .UseSoftlineBreakAsHardlineBreak()
                            .Build();

            foreach (var item in _avisos)
            {
                item.ConteudoHtml = Markdown.ToHtml(item.ConteudoAviso!, pipeline);
            }
            return Page();
        }


        public async Task<IActionResult> OnPostInserirAvisoAsync()
        {
            try
            {
                int IdUsuario = 0;

                IdUsuarioClaim = User.FindFirst("IdUsuario")?.Value;

                if (int.TryParse(IdUsuarioClaim, out int parsedUsuario))
                {
                    IdUsuario = parsedUsuario;
                }

                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();

                var dados = JsonSerializer.Deserialize<Aviso>(
                  body,
                  new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );


                var retorno  = await _gerenciamentoService.InserirAviso(dados!,IdUsuario);

                return new JsonResult(retorno);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public async Task<IActionResult> OnPostAtualizarAvisoAsync()
        {
            try
            {
                int IdUsuario = 0;

                IdUsuarioClaim = User.FindFirst("IdUsuario")?.Value;

                if (int.TryParse(IdUsuarioClaim, out int parsedUsuario))
                {
                    IdUsuario = parsedUsuario;
                }

                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();

                var dados = JsonSerializer.Deserialize<Aviso>(
                    body,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        NumberHandling = JsonNumberHandling.AllowReadingFromString
                    }
                );

                if (dados == null || dados.IdAviso <= 0)
                {
                    return new BadRequestObjectResult(new { mensagem = "Dados do aviso inválidos." });
                }

                var retorno = await _gerenciamentoService.EditarAviso(dados,IdUsuario);

                return new JsonResult(retorno);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IActionResult> OnPostExcluirAvisoAsync()
        {
            try
            {
                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();

                var idAviso = JsonSerializer.Deserialize<int>(
                    body,
                    new JsonSerializerOptions 
                    { PropertyNameCaseInsensitive = true,
                      NumberHandling = JsonNumberHandling.AllowReadingFromString
                    }
                );

                if (idAviso <= 0)
                {
                    return new BadRequestObjectResult(new { mensagem = "Id do aviso inválido." });
                }

                await _gerenciamentoService.ExcluirAviso(idAviso);

                return new JsonResult(new { mensagem = "Aviso excluído com sucesso." });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
