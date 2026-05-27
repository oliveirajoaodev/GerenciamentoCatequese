using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using GerenciamentoCatequese.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using System.Text.Json;

namespace GerenciamentoCatequese.Pages.Catequista
{
    using Catequista = GerenciamentoCatequese.Models.Catequista;
    public class CatequistaCadastroModel : PageModel
    {
        [BindProperty]
        public string ImagemBase64 { get; set; } = string.Empty;

        [BindProperty]
        public Catequista _catequista { get; set; } = new Catequista();

        public IEnumerable<SacramentosCatequista> Sacramentos { get; set; } = Enumerable.Empty<SacramentosCatequista>();
        public IEnumerable<PrioridadeFaixaEtariaCatequista> Preferencias { get; set; } = Enumerable.Empty<PrioridadeFaixaEtariaCatequista>();

        [BindProperty(SupportsGet = true)]
        public int IdCatequistaEditar { get; set; } = new();

        public IEnumerable<Turma> _turmas { get; set; } = Enumerable.Empty<Turma>();

        private readonly IGerenciamentoService _gerenciamento;

        public CatequistaCadastroModel(IGerenciamentoService gerenciamento)
        {
            _gerenciamento = gerenciamento;
        }

        public async Task<IActionResult> OnGet()
        {
            _turmas = await _gerenciamento.ListarTurmas();

            Sacramentos = await _gerenciamento.GetSacramentosCatequistas();
            Preferencias = await _gerenciamento.GetPrioridadeFaixaEtariaCatequista();

            if (IdCatequistaEditar != 0)
            {
                _catequista = await _gerenciamento.PesquisaCatequista(IdCatequistaEditar);
            }

            return Page();
        }



        public async Task<IActionResult> OnPostSalvarImagem()
        {
           
            var Sacramentos = new DataTable();
            Sacramentos.Columns.Add("IdSacramento", typeof(int));

            var FaixasEtarias = new DataTable();
            FaixasEtarias.Columns.Add("IdFaixaEtaria", typeof(int));

            var Experiencias = new DataTable();
            Experiencias.Columns.Add("Ano", typeof(int));
            Experiencias.Columns.Add("Atuacao", typeof(string));

            var Responsaveis = new DataTable();
            Responsaveis.Columns.Add("Nome", typeof(string));
            Responsaveis.Columns.Add("Celular", typeof(string));
            Responsaveis.Columns.Add("Parentesco", typeof(string));


            foreach (var item in _catequista.SelectedSacramentos)
            {
                Sacramentos.Rows.Add(item);
            }

            foreach (var item in _catequista.SelectedPreferencias)
            {
                FaixasEtarias.Rows.Add(item);
            }           
         
            foreach (var exp in _catequista.Experiencias)
            {
                Experiencias.Rows.Add(exp.Ano, exp.Atuacao ?? string.Empty);
            }

            foreach(var resp in _catequista.Responsaveis)
            {
                Responsaveis.Rows.Add(resp.Nome ?? string.Empty, resp.Celular ?? string.Empty, resp.Parentesco ?? string.Empty);
            }


            if (ImagemBase64 != null && ImagemBase64 != "")
            {
                var base64 = ImagemBase64.Substring(ImagemBase64.IndexOf(',') + 1);
                byte[] imageBytes = Convert.FromBase64String(base64);

                var nomeArquivo = $"foto_{_catequista.NomeCatequista?.Replace(" ", "")}.png";
                var caminhoCompleto = Path.Combine("wwwroot", "assets", nomeArquivo);

                // Cria pasta se n�o existir
                Directory.CreateDirectory(Path.GetDirectoryName(caminhoCompleto)!);

                // Salva o arquivo
                await System.IO.File.WriteAllBytesAsync(caminhoCompleto, imageBytes);

                _catequista.Foto = Path.Combine("assets/", nomeArquivo);

            }

            if (IdCatequistaEditar != 0)
            {
                var retorno = await _gerenciamento.AtualizarCatequista(_catequista, IdCatequistaEditar,Sacramentos,FaixasEtarias,Experiencias, Responsaveis);
            }
            else
            {

                var retorno = await _gerenciamento.InserirCatequista(_catequista,Sacramentos,FaixasEtarias, Experiencias, Responsaveis);
            }

            return RedirectToPage("Index");
        }

    }
}
