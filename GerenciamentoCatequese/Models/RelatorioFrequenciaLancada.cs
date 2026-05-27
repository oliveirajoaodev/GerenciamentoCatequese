namespace GerenciamentoCatequese.Models
{
    public class RelatorioFrequenciaLancada
    {
        public int IdFrequenciaData { get; set; }
        public string? DescricaoTurma { get; set; }
        public DateTime DataFrequencia { get; set; }
        public int Idturma { get; set; }
        public string? NomeUsuario { get; set; }
        public bool PodeEditar { get; set; }
        public DateTime DataLancamento { get; set; }

    }
}
