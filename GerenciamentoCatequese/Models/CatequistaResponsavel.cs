namespace GerenciamentoCatequese.Models
{
    public class CatequistaResponsavel
    {
        public int IdCatequistaResponsavel { get; set; }
        public int IdCatequista { get; set; }
        public string? Nome { get; set; }
        public string? Celular { get; set; }
        public string? Parentesco { get; set; }
    }
}
