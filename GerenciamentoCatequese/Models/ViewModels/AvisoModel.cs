using System.ComponentModel.DataAnnotations;

namespace GerenciamentoCatequese.Models.ViewModels
{
    public class AvisoCriarViewModel
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres")]
        [Display(Name = "Título do Aviso")]
        public string? Titulo { get; set; }

        [Required(ErrorMessage = "O conteúdo é obrigatório")]
        [Display(Name = "Conteúdo (Markdown)")]
        public string? Conteudo { get; set; }
    }

    public class AvisoEditarViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres")]
        [Display(Name = "Título do Aviso")]
        public string? Titulo { get; set; }

        [Required(ErrorMessage = "O conteúdo é obrigatório")]
        [Display(Name = "Conteúdo (Markdown)")]
        public string? Conteudo { get; set; }
    }
}