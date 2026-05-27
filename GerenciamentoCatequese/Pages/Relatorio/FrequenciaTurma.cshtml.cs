using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace GerenciamentoCatequese.Pages.Relatorio
{
    public class RelatorioFrequenciaTurma : PageModel
    {
        private readonly IGerenciamentoService _gerenciamentoService;
        private readonly IFileManager _file;
        public IEnumerable<GerenciamentoCatequese.Models.RelatorioFrequenciaTurma> _relatorioFrequenciaTurma { get; set; } = Enumerable.Empty<GerenciamentoCatequese.Models.RelatorioFrequenciaTurma>();
        public IEnumerable<Turma> _turmas { get; set; } = Enumerable.Empty<Turma>();

        public string? IdPerfilClaim { get; set; } = null;
        public string? IdTurmaClaim { get; set; } = null;

        [BindProperty(SupportsGet = true)]
        public int IdFrequenciaData { get; set; } = new();

        public RelatorioFrequenciaTurma(IGerenciamentoService gerenciamentoService, IFileManager file)
        {
            _gerenciamentoService = gerenciamentoService;
            _file = file;
        }

        public async Task OnGet()
        {
            _relatorioFrequenciaTurma = await _gerenciamentoService.GerarRelatorioFrequenciaTurma(IdFrequenciaData);
        }

        public async Task<IActionResult> OnPostGerarRelatorio()
        {
            _relatorioFrequenciaTurma = await _gerenciamentoService.GerarRelatorioFrequenciaTurma(IdFrequenciaData);
            var retornoExcel = await _file.GerarExcelRelatorioFrequenciaTurma(_relatorioFrequenciaTurma);

            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            var fileName = "RelatorioFrequenciaTurma.xlsx";

            var retornoArquivo = await _file.GerarArquivo(retornoExcel);

            return File(retornoArquivo, contentType, fileName);
        }
    }
}
