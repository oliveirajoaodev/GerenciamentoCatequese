using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace GerenciamentoCatequese.Pages.Lider
{
    using Catequista = GerenciamentoCatequese.Models.Catequista;
    public class GerenciaLiderModel : PageModel
    {
        private readonly IGerenciamentoService _gerenciamento;
        public IEnumerable<Catequista> _catequistas { get; set; } = new List<Catequista>();
        public IEnumerable<Catequista> _catequistasTurma { get; set; } = new List<Catequista>();
        public IEnumerable<Catequista> _catequistasCoordenadores { get; set; } = new List<Catequista>();
        public string? IdTurmaClaim { get; set; } = null;

        public GerenciaLiderModel(IGerenciamentoService gerenciamento)
        {
            _gerenciamento = gerenciamento;
        }

        public async Task OnGet()
        {
            int IdTurma = 0;
            IdTurmaClaim = User.FindFirst("IdTurma")?.Value;
            if (int.TryParse(IdTurmaClaim, out int parsedTurma))
            {
                IdTurma = parsedTurma;
            }
            _catequistas = await _gerenciamento.ListarCatequistas();
            _catequistasTurma = _catequistas.Where(x => x.IdTurma == IdTurma);
            _catequistasCoordenadores = _catequistas.Where(x => x.IdPerfil == 1 || x.IdPerfil == 2);

        }
    }
}
