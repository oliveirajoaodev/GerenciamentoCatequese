using AspNetCoreHero.ToastNotification.Abstractions;
using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using GerenciamentoCatequese.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace GerenciamentoCatequese.Pages
{
    public class IndexModel : PageModel
    {
        private const int IdTurmaCrismaAdulto = 5;

        private readonly ILogger<IndexModel> _logger;
        private readonly IUsuarioService _usuarioService;
        private readonly IGerenciamentoService _gerenciamentoService;
        private readonly IFileManager _file;
        private readonly INotyfService _notificacao;

        [BindProperty]
        public int _turmaRelatorio { get; set; } = 0;

        [BindProperty]
        public TipoRelatorio _TipoRelatorio { get; set; }

        [BindProperty(SupportsGet = true)]
        public int AnoCatequese { get; set; } = 0;

        [BindProperty]
        public string NovaSenha { get; set; }

        [BindProperty]
        public string ConfirmarSenha { get; set; }
        public bool SenhaAlterada { get; set; } = false;

        public IEnumerable<UsuarioModel> _usuarios = Enumerable.Empty<UsuarioModel>();
        public IEnumerable<GerenciamentoCatequese.Models.Catequisando> _catquisando { get; set; } = Enumerable.Empty<GerenciamentoCatequese.Models.Catequisando>();
        public IEnumerable<Turma> _turmas { get; set; } = Enumerable.Empty<Turma>();
        public string? IdPerfilClaim { get; set; } = null;
        public string? IdTurmaClaim { get; set; } = null;

        public IndexModel(ILogger<IndexModel> logger, IUsuarioService usuarioService, IGerenciamentoService gerenciamentoService, IFileManager file, INotyfService notificacao)
        {
            _logger = logger;
            _usuarioService = usuarioService;
            _gerenciamentoService = gerenciamentoService;
            _file = file;
            _notificacao = notificacao;
        }

        public async Task<IActionResult> OnGet()
        {
            SenhaAlterada = VerificarSenhaAlterada();

            int idPerfil = 0;
            int IdTurma = 0;

            if (User.Identity?.IsAuthenticated == true)
            {
                IdPerfilClaim = User.FindFirst("IdPerfil")?.Value;
                IdTurmaClaim = User.FindFirst("IdTurma")?.Value;

                if (int.TryParse(IdPerfilClaim, out int parsed))
                    idPerfil = parsed;

                if (int.TryParse(IdTurmaClaim, out int parsedTurma))
                    IdTurma = parsedTurma;
            }

            var ano = AnoCatequese == 0 ? 2026 : AnoCatequese;
            _catquisando = await _gerenciamentoService.ListaCatequisandos(idPerfil, IdTurma, ano);
            _turmas = await _gerenciamentoService.ListarTurmas();

            return Page();
        }

        public async Task<IActionResult> OnPostExcluirCadastro(int IdCatequisandoParaExcluir)
        {
            await _gerenciamentoService.ExcluirCadastro(IdCatequisandoParaExcluir);
            return RedirectToPage("Index");
        }

        public async Task<IActionResult> OnPostGerarRelatorio()
        {
            IEnumerable<RelatorioFrequencia> retornoFrequencia = Enumerable.Empty<RelatorioFrequencia>();
            IEnumerable<CatequisandoRelatorio> retornoCompleto = Enumerable.Empty<CatequisandoRelatorio>();
            IEnumerable<RelatorioResponsaveis> retornoResponsaveis = Enumerable.Empty<RelatorioResponsaveis>();
            DataTable retornoExcel = new DataTable();

            bool isCrismaAdulto = _turmaRelatorio == IdTurmaCrismaAdulto;

            switch (_TipoRelatorio)
            {
                case TipoRelatorio.Completo:
                    retornoCompleto = await _gerenciamentoService.GerarRelatorioCompleto(_turmaRelatorio);
                    retornoExcel = await _file.GerarExecelCompleto(retornoCompleto);
                    break;

                case TipoRelatorio.Frequencia:
                    retornoFrequencia = isCrismaAdulto
                        ? await _gerenciamentoService.GerarRelatorioFrequenciaCrismaAdulto(_turmaRelatorio)
                        : await _gerenciamentoService.GerarRelatorioFrequencia(_turmaRelatorio);
                    retornoExcel = isCrismaAdulto
                        ? await _file.GerarExcelFrequenciaCrismaAdulto(retornoFrequencia)
                        : await _file.GerarExcelFrequencia(retornoFrequencia);
                    break;

                case TipoRelatorio.Responsaveis:
                    retornoResponsaveis = await _gerenciamentoService.GerarRelatorioResponsaveis(_turmaRelatorio);
                    retornoExcel = await _file.GerarExcelResponsaveis(retornoResponsaveis);
                    break;
            }

            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var fileName = _TipoRelatorio switch
            {
                TipoRelatorio.Completo => "RelatorioCompleto.xlsx",
                TipoRelatorio.Frequencia => "RelatorioFrequencia.xlsx",
                TipoRelatorio.Responsaveis => "RelatorioResponsaveis.xlsx",
                _ => "RelatorioPadrao.xlsx"
            };

            var retornoArquivo = await _file.GerarArquivo(retornoExcel);
            return File(retornoArquivo, contentType, fileName);
        }

        public bool VerificarSenhaAlterada()
        {
            int IdUsuario = 0;
            if (User.Identity?.IsAuthenticated == true)
            {
                var IdUsuarioClaim = User.FindFirst("IdUsuario")?.Value;
                if (int.TryParse(IdUsuarioClaim, out int parsed))
                    IdUsuario = parsed;
            }
            return _gerenciamentoService.VerificarSenhaAlterada(IdUsuario).Result;
        }

        public async Task<IActionResult> OnPostAlterarSenhaInicialAsync()
        {
            if (string.IsNullOrEmpty(NovaSenha) || string.IsNullOrEmpty(ConfirmarSenha))
            {
                _notificacao.Error("Por favor, preencha ambos os campos de senha.");
                return RedirectToPage();
            }

            if (NovaSenha != ConfirmarSenha)
            {
                _notificacao.Error("As senhas não coincidem. Por favor, tente novamente.");
                return RedirectToPage();
            }

            if (NovaSenha.Length < 6)
            {
                _notificacao.Error("A senha deve conter pelo menos 6 caracteres.");
                return RedirectToPage();
            }

            await _gerenciamentoService.AtualizarSenha(int.Parse(User.FindFirst("IdUsuario")?.Value ?? "0"), NovaSenha);
            return RedirectToPage();
        }
    }
}
