using System.ComponentModel.DataAnnotations;

namespace GerenciamentoCatequese.Models
{
    public class Catequista
    {
        public int IdCatequista { get; set; }

        [Required(ErrorMessage = "Turma é obrigatória")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma turma válida")]
        public int IdTurma { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(200, ErrorMessage = "Nome deve ter no máximo 200 caracteres")]
        public string? NomeCatequista { get; set; }

        public DateTime? DataNascimento { get; set; }

        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string? Email { get; set; }

        public string? Telefone { get; set; }
        public string? Endereco { get; set; }
        public int IdPerfil { get; set; }
        public int Trabalha { get; set; }
        public string? Profissao { get; set; }
        public string? Disponibilidade { get; set; }
        public string? TamanhoCamiseta { get; set; }
        public string? EstadoCivil { get; set; }
        public int? Pastoral { get; set; }
        public string? DescricaoPastoral { get; set; }
        public string? Senha { get; set; }
        public string? DescricaoTurma { get; set; }
        public string? DescricaoPerfil { get; set; }
        public string? Foto { get; set; }
        public List<int> SelectedSacramentos { get; set; } = new();
        public List<int> SelectedPreferencias { get; set; } = new();
        public List<ExperienciaAtuacaoVM> Experiencias { get; set; } = new();
        public List<CatequistaResponsavel> Responsaveis { get; set; } = new();
    }

    public class ExperienciaAtuacaoVM
    {
        public int? Ano { get; set; }
        public string? Atuacao { get; set; }
    }
}
