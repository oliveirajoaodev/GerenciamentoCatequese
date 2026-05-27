using AspNetCoreHero.ToastNotification.Abstractions;
using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using GerenciamentoCatequese.Models.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace GerenciamentoCatequese.Pages.Catequisando
{
    using Catequisando = GerenciamentoCatequese.Models.Catequisando;
    public class FaltasCatequisandoModel : PageModel
    {
        private readonly IGerenciamentoService _gerenciamentoService;
        private readonly INotyfService _notificacao;
        public IEnumerable<Catequisando> _catquisando { get; set; } = Enumerable.Empty<Catequisando>();
        public IEnumerable<Turma> _turmas { get; set; } = Enumerable.Empty<Turma>();

        [BindProperty(SupportsGet = true)]
        public int IdFrequenciaData { get; set; } = new();

        public IEnumerable<Models.RelatorioFrequenciaTurma> FrequenciasEditar { get; set; } = Enumerable.Empty<Models.RelatorioFrequenciaTurma>();

        public string? IdPerfilClaim { get; set; } = null;
        public string? IdUsuarioClaim { get; set; } = null;
        public string? IdTurmaClaim { get; set; } = null;

        public FaltasCatequisandoModel(IGerenciamentoService gerenciamentoService, INotyfService notificacao)
        {
            _gerenciamentoService = gerenciamentoService;
            _notificacao = notificacao;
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

            if(IdFrequenciaData != 0)
            {
                FrequenciasEditar = await _gerenciamentoService.GerarRelatorioFrequenciaTurma(IdFrequenciaData);
            }

            _catquisando = await _gerenciamentoService.ListaCatequisandos(idPerfil, IdTurma, 2026);

            _turmas = await _gerenciamentoService.ListarTurmas();

            return Page();
        }

        public async Task<IActionResult> OnPostRegistrar([FromBody] FrequenciaRequestDTO request)
        {
            int IdUsuario = 0;
            int IdTurma = 0;

            IdUsuarioClaim = User.FindFirst("IdUsuario")?.Value;
            IdTurmaClaim = User.FindFirst("IdTurma")?.Value;

            if (int.TryParse(IdUsuarioClaim, out int parsed))
            {
                IdUsuario = parsed;
            }

            if (int.TryParse(IdTurmaClaim, out int parsedTurma))
            {
                IdTurma = parsedTurma;
            }


            var tabela = new DataTable();
            tabela.Columns.Add("IdCatequisando", typeof(int));
            tabela.Columns.Add("Frequencia", typeof(int));
            tabela.Columns.Add("Justificativa", typeof(string));

            foreach (var item in request.Frequencias)
            {
                tabela.Rows.Add(item.IdCatequisando, item.Frequencia, item.Justificativa ?? (object)DBNull.Value);
            }
            int retornoRegistro = 0;

            if (request.IdFrequenciaDataEditar == 0)
            {
                retornoRegistro = await _gerenciamentoService.RegistrarFrequenciaCatequisando(IdTurma, request.DataFrequencia, tabela, IdUsuario);
            }
            else
            {
                retornoRegistro = await _gerenciamentoService.AtualizarFrequenciaCatequisando(request.IdFrequenciaDataEditar, IdUsuario, tabela);
            }

            if (retornoRegistro == -1)
            {
                return StatusCode(700, "Frequ�ncia ja registrada para a data informada");
            }

            return StatusCode(200, "Frequ�ncia registrada com sucesso");
        }
    }
}
