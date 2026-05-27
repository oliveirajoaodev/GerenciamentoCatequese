namespace GerenciamentoCatequese.Models
{
    public class RelatorioFrequenciaTurma
    {
        public int IdFrequenciaCatequisando { get; set; }
        public int IdCatequisando { get; set; }
        public int Frequencia { get; set; }
        public string? NomeCatequisando { get; set; }
        public string? DescricaoFrequencia { get; set; }
        public string? Justificativa { get; set; }
        public string? DescricaoTurma { get; set; }
        public DateTime? DataFrequencia { get; set; }
    }
}
