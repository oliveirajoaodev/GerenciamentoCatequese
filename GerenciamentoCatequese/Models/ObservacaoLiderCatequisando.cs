namespace GerenciamentoCatequese.Models
{

    public class ObservacaoLiderCatequisando
    {
        public int IdObservacaoLiderCatequisando { get; set; }
        public int IdCatequisando { get; set; }

        public string? TextoObservacao { get; set; }
        public string? NomeCatequisando { get; set; }
        public DateTime? DataCriacao { get; set; }
        public string? NomeUsuarioInserido { get; set; }
        public string? Iniciais { get; set; }
        public string? DescricaoTurma { get; set; }
    }
}
