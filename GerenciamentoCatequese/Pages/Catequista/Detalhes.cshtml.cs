using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace GerenciamentoCatequese.Pages.Catequista
{
    using Catequista = GerenciamentoCatequese.Models.Catequista;
    public class DetalhesCatequistaModel : PageModel
    {
        private readonly IGerenciamentoService _gerenciamento;

        [BindProperty(SupportsGet = true)]
        public int IdCatequista { get; set; } = new();

        [BindProperty]
        public Catequista Catequista { get; set; } = new Catequista();
        public Dictionary<int, string> Preferencias = new()
        {
            { 1, "Crian�as" },
            { 2, "Pr�-Adolescentes" },
            { 3, "Adolescente" },
            { 4, "Jovens" },
            { 5, "Adultos" }
        };
        public Dictionary<int, string> Sacramentos = new()
        {
            { 1, "Batismo" },
            { 2, "Eucaristia" },
            { 3, "Crisma" },
            { 4, "Matrim�nio" }
        };

        public DetalhesCatequistaModel(IGerenciamentoService gerenciamento)
        {
            _gerenciamento = gerenciamento;
        }

        public async Task OnGet()
        {
            Catequista = await _gerenciamento.PesquisaCatequista(IdCatequista);
        }

       
    }

}


