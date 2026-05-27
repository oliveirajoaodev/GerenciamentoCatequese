namespace GerenciamentoCatequese.Models
{

    public class ObservacaoLiderTurma
    {
        public int IdObservacaoLiderTurma { get; set; }
        public string? TextoObservacao { get; set; }
        public DateTime? DataCriacao { get; set; }
        public string? NomeUsuarioInserido { get; set; }
        public string? Iniciais { get; set; }
        public string? DescricaoTurma { get; set; }

        // Campos para resposta do coordenador
        public string? Resposta { get; set; }
        public DateTime? DataResposta { get; set; }
        public string? NomeUsuarioResposta { get; set; }
        public string? IniciaisResposta { get; set; }
    }
}
