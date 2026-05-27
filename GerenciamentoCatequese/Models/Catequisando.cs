using System.ComponentModel.DataAnnotations;

namespace GerenciamentoCatequese.Models
{
    public class Catequisando
    {
        public int IdCatequisando { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(200, ErrorMessage = "Nome deve ter no máximo 200 caracteres")]
        public string? NomeCatequisando { get; set; }

        public DateTime? DataNascimento { get; set; }
        public string? UFNaturalidade { get; set; }
        public string? MunicipioNaturalidade { get; set; }
        public bool Batizado { get; set; }
        public DateTime? DataBatismo { get; set; }
        public string? UFBatismo { get; set; }
        public string? MunicipioBatismo { get; set; }
        public string? ParoquiBatismo { get; set; }
        public bool Eucaristia { get; set; }
        public DateTime? DataEucaristia { get; set; }
        public string? UFEucatistia { get; set; }
        public string? MunicipioEucaristia { get; set; }
        public string? ParoquiaEucaristia { get; set; }
        public bool Pastoral { get; set; }
        public string? DescricaoPastoral { get; set; }

        [StringLength(8, ErrorMessage = "CEP deve ter no máximo 8 caracteres")]
        public string? CepEndereco { get; set; }

        public string? UFEndereco { get; set; }
        public string? LogradouroEndereco { get; set; }
        public string? BairroEndereco { get; set; }
        public string? CidadeEndereco { get; set; }
        public string? NumeroEndereco { get; set; }
        public string? ComplementoEndereco { get; set; }

        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string? Email { get; set; }

        public string? TelefoneResidencial { get; set; }
        public string? TelefoneCelular { get; set; }

        [Required(ErrorMessage = "Turma é obrigatória")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma turma válida")]
        public int IdTurma { get; set; }

        public int Idade { get; set; }
        public string? DescricaoTurma { get; set; }
        public int AnoCatequese { get; set; }
    }
}
