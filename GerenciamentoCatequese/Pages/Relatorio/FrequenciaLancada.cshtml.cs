using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace GerenciamentoCatequese.Pages.Relatorio
{
    public class RelatorioFrequenciaLancadaModel(IGerenciamentoService gerenciamentoService) : PageModel
    {

        public IEnumerable<RelatorioFrequenciaLancada> _frequencias = Enumerable.Empty<RelatorioFrequenciaLancada>();

        public string? IdPerfilClaim { get; set; } = null;
        public string? IdTurmaClaim { get; set; } = null;
        public async Task<IActionResult> OnGet()
        {
            int idPerfil = 0;
            int idTurma = 0;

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
                    idTurma = parsedTurma;
                }
            }

            _frequencias = await gerenciamentoService.GerarRelatorioFrequenciaLancada(idPerfil, idTurma);

            return Page();
        }
    }
}
