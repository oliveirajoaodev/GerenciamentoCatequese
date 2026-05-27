namespace GerenciamentoCatequese.Models
{
    public class Aviso
    {
        public int IdAviso { get; set; }
        public string? TituloAviso { get; set; }
        public string? ConteudoAviso { get; set; }
        public string? ConteudoHtml { get; set; }
        public string? NomeUsuarioInserido { get; set; }
        public DateTime? DataCriacao { get; set; }

    }
}
