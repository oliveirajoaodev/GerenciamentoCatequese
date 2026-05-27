namespace GerenciamentoCatequese.Interfaces
{
    public interface IGerenciamentoService :
        ILookupService,
        ICatequisandoService,
        ICatequistaService,
        IFrequenciaService,
        IRelatorioService,
        IPagamentoService,
        IObservacaoService,
        IAvisoService,
        IContaService
    {
    }
}
