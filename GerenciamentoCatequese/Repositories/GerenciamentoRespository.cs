using Dapper;
using GerenciamentoCatequese.Interfaces;
using GerenciamentoCatequese.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GerenciamentoCatequese.Repositories
{
    public class GerenciamentoRespository : IGerenciamentoService
    {
        private readonly string _connectionString;
        private readonly ILogger<GerenciamentoRespository> _logger;

        public GerenciamentoRespository(IConfiguration configuration, ILogger<GerenciamentoRespository> logger)
        {
            _connectionString = configuration.GetConnectionString("Default")!;
            _logger = logger;
        }

        // ─── Helpers privados ────────────────────────────────────────────────

        private async Task<IEnumerable<T>> QuerySpAsync<T>(string sp, DynamicParameters? p = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                return await connection.QueryAsync<T>(sp, p, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao executar {StoredProcedure}", sp);
                throw;
            }
        }

        private async Task<T?> QueryFirstSpAsync<T>(string sp, DynamicParameters? p = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                return await connection.QueryFirstOrDefaultAsync<T>(sp, p, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao executar {StoredProcedure}", sp);
                throw;
            }
        }

        private async Task ExecuteSpAsync(string sp, DynamicParameters? p = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.ExecuteAsync(sp, p, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao executar {StoredProcedure}", sp);
                throw;
            }
        }

        private async Task<T> ExecuteScalarSpAsync<T>(string sp, DynamicParameters? p = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                return await connection.ExecuteScalarAsync<T>(sp, p, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao executar {StoredProcedure}", sp);
                throw;
            }
        }

        // ─── ILookupService ──────────────────────────────────────────────────

        public Task<IEnumerable<Turma>> ListarTurmas() =>
            QuerySpAsync<Turma>("dbo.ListarTurmas");

        public Task<IEnumerable<Documento>> ListarDocumentos() =>
            QuerySpAsync<Documento>("dbo.ListarDocumentos");

        public Task<IEnumerable<TipoParentesco>> ListarParentesco() =>
            QuerySpAsync<TipoParentesco>("dbo.ListarTipoParentesco");

        // ─── ICatequisandoService ─────────────────────────────────────────────

        public Task<IEnumerable<Catequisando>> ListaCatequisandos(int IdPerfil, int IdTurma, int AnoCatequese)
        {
            var p = new DynamicParameters();
            p.Add("IdPerfil", IdPerfil);
            p.Add("Idturma", IdTurma);
            p.Add("AnoCatequese", AnoCatequese);
            return QuerySpAsync<Catequisando>("dbo.UspListaCatequisandos", p);
        }

        public async Task<Catequisando> PesquisaCatequisando(int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", IdCatequisando);
            return (await QueryFirstSpAsync<Catequisando>("dbo.PesquisaCatequisando", p))!;
        }

        public async Task<int> GravarDadosPessoais(Catequisando catequisando, int IdUsuario)
        {
            var p = new DynamicParameters();
            p.Add("@NomeCatequisando", catequisando.NomeCatequisando);
            p.Add("@IdTurma", catequisando.IdTurma);
            p.Add("@DataNascimento", catequisando.DataNascimento);
            p.Add("@UFNaturalidade", catequisando.UFNaturalidade);
            p.Add("@MunicipioNaturalidade", catequisando.MunicipioNaturalidade);
            p.Add("@Batizado", catequisando.Batizado);
            p.Add("@DataBatismo", catequisando.DataBatismo);
            p.Add("@UFBatismo", catequisando.UFBatismo);
            p.Add("@MunicipioBatismo", catequisando.MunicipioBatismo);
            p.Add("@ParoquiBatismo", catequisando.ParoquiBatismo);
            p.Add("@Eucaristia", catequisando.Eucaristia);
            p.Add("@DataEucaristia", catequisando.DataEucaristia);
            p.Add("@UFEucatistia", catequisando.UFEucatistia);
            p.Add("@MunicipioEucaristia", catequisando.MunicipioEucaristia);
            p.Add("@ParoquiaEucaristia", catequisando.ParoquiaEucaristia);
            p.Add("@Pastoral", catequisando.Pastoral);
            p.Add("@DescricaoPastoral", catequisando.DescricaoPastoral);
            p.Add("@CepEndereco", catequisando.CepEndereco);
            p.Add("@UFEndereco", catequisando.UFEndereco);
            p.Add("@LogradouroEndereco", catequisando.LogradouroEndereco);
            p.Add("@BairroEndereco", catequisando.BairroEndereco);
            p.Add("@CidadeEndereco", catequisando.CidadeEndereco);
            p.Add("@NumeroEndereco", catequisando.NumeroEndereco);
            p.Add("@ComplementoEndereco", catequisando.ComplementoEndereco);
            p.Add("@Email", catequisando.Email);
            p.Add("@TelefoneResidencial", catequisando.TelefoneResidencial);
            p.Add("@TelefoneCelular", catequisando.TelefoneCelular);
            p.Add("@IdUsuario", IdUsuario);
            return (await QueryFirstSpAsync<int>("dbo.UspCadastroCatequisando", p));
        }

        public async Task<int> AtualizarDadosCatequisando(Catequisando catequisando, int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", IdCatequisando);
            p.Add("@NomeCatequisando", catequisando.NomeCatequisando);
            p.Add("@IdTurma", catequisando.IdTurma);
            p.Add("@DataNascimento", catequisando.DataNascimento);
            p.Add("@UFNaturalidade", catequisando.UFNaturalidade);
            p.Add("@MunicipioNaturalidade", catequisando.MunicipioNaturalidade);
            p.Add("@Batizado", catequisando.Batizado);
            p.Add("@DataBatismo", catequisando.DataBatismo);
            p.Add("@UFBatismo", catequisando.UFBatismo);
            p.Add("@MunicipioBatismo", catequisando.MunicipioBatismo);
            p.Add("@ParoquiBatismo", catequisando.ParoquiBatismo);
            p.Add("@Eucaristia", catequisando.Eucaristia);
            p.Add("@DataEucaristia", catequisando.DataEucaristia);
            p.Add("@UFEucatistia", catequisando.UFEucatistia);
            p.Add("@MunicipioEucaristia", catequisando.MunicipioEucaristia);
            p.Add("@ParoquiaEucaristia", catequisando.ParoquiaEucaristia);
            p.Add("@Pastoral", catequisando.Pastoral);
            p.Add("@DescricaoPastoral", catequisando.DescricaoPastoral);
            p.Add("@CepEndereco", catequisando.CepEndereco);
            p.Add("@UFEndereco", catequisando.UFEndereco);
            p.Add("@LogradouroEndereco", catequisando.LogradouroEndereco);
            p.Add("@BairroEndereco", catequisando.BairroEndereco);
            p.Add("@CidadeEndereco", catequisando.CidadeEndereco);
            p.Add("@NumeroEndereco", catequisando.NumeroEndereco);
            p.Add("@ComplementoEndereco", catequisando.ComplementoEndereco);
            p.Add("@Email", catequisando.Email);
            p.Add("@TelefoneResidencial", catequisando.TelefoneResidencial);
            p.Add("@TelefoneCelular", catequisando.TelefoneCelular);
            return (await QueryFirstSpAsync<int>("dbo.UspAtualizarCatequisando", p));
        }

        public Task ExcluirCadastro(int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", IdCatequisando);
            return ExecuteSpAsync("dbo.UspExcluirCadastro", p);
        }

        public async Task<int> GravarDocumentoEntregue(DocumentosEntregues documentosEntregues, int idCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdTipoDocumento", documentosEntregues.IdTipoDocumento);
            p.Add("@IdCatequisando", idCatequisando);
            p.Add("@Entregue", documentosEntregues.Entregue);
            p.Add("@LocalDocumento", documentosEntregues.LocalDocumento);
            return (await QueryFirstSpAsync<int>("dbo.UspGravarDocumentoEntregue", p));
        }

        public Task<IEnumerable<DocumentosEntregues>> ListarDocumentosEntregues(int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", IdCatequisando);
            return QuerySpAsync<DocumentosEntregues>("dbo.UpsListarDocumentosEntregues", p);
        }

        public async Task<int> GravarDadosPagamento(DadosPagamento dadosPagamento, int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdTipoPagamento", dadosPagamento.IdTipoPagamento);
            p.Add("@IdCatequisando", IdCatequisando);
            p.Add("@NomeResponsavelPagamento", dadosPagamento.NomeResponsavelPagamento);
            p.Add("@DataPagamento", dadosPagamento.DataPagamento);
            return (await QueryFirstSpAsync<int>("dbo.UspGravaPagamento", p));
        }

        public async Task<DadosPagamento> ListarDadosPagamento(int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", IdCatequisando);
            return (await QueryFirstSpAsync<DadosPagamento>("dbo.UspListarDadosPagamento", p))!;
        }

        public Task<IEnumerable<RelatorioFrequencia>> GravarObservacoes(int IdCatequisando, string ObservacoesGerais)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", IdCatequisando);
            p.Add("@ObservacoesGerais", ObservacoesGerais);
            return QuerySpAsync<RelatorioFrequencia>("dbo.UspCadastrarObservacoes", p);
        }

        public async Task<string> ListarObservacoes(int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", IdCatequisando);
            return (await QueryFirstSpAsync<string>("dbo.UspBuscarObservacoes", p))!;
        }

        public async Task<int> GravarDadosResponsavel(ResponsavelCatequisando _responsavelCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", _responsavelCatequisando.IdCatequisando);
            p.Add("@IdTipoParentesco", _responsavelCatequisando.IdTipoParentesco);
            p.Add("@NomeResponsavel", _responsavelCatequisando.NomeResponsavel);
            p.Add("@DataNascimentoResponsavel", _responsavelCatequisando.DataNascimentoResponsavel);
            p.Add("@Religiao", _responsavelCatequisando.Religiao);
            p.Add("@ProfissaoResponsavel", _responsavelCatequisando.ProfissaoResponsavel);
            p.Add("@DataCasamento", _responsavelCatequisando.DataCasamento);
            p.Add("@Batismo", _responsavelCatequisando.Batismo);
            p.Add("@Eucaristia", _responsavelCatequisando.Eucaristia);
            p.Add("@Crisma", _responsavelCatequisando.Crisma);
            p.Add("@Matrimonio", _responsavelCatequisando.Matrimonio);
            p.Add("@OutraPastoral", _responsavelCatequisando.OutraPastoral);
            p.Add("@DescricaoOutraPastoral", _responsavelCatequisando.DescricaoOutraPastoral);
            p.Add("@Dizimista", _responsavelCatequisando.Dizimista);
            p.Add("@TelefoneCelular", _responsavelCatequisando.TelefoneCelular);
            return (await QueryFirstSpAsync<int>("dbo.UspCadastroResponsavel", p));
        }

        public async Task<int> AtualizarDadosResponsavel(ResponsavelCatequisando responsavel, int IdResponsavelCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdResponsavelCatequisando", IdResponsavelCatequisando);
            p.Add("@IdTipoParentesco", responsavel.IdTipoParentesco);
            p.Add("@NomeResponsavel", responsavel.NomeResponsavel);
            p.Add("@DataNascimentoResponsavel", responsavel.DataNascimentoResponsavel);
            p.Add("@Religiao", responsavel.Religiao);
            p.Add("@ProfissaoResponsavel", responsavel.ProfissaoResponsavel);
            p.Add("@DataCasamento", responsavel.DataCasamento);
            p.Add("@Batismo", responsavel.Batismo);
            p.Add("@Eucaristia", responsavel.Eucaristia);
            p.Add("@Crisma", responsavel.Crisma);
            p.Add("@Matrimonio", responsavel.Matrimonio);
            p.Add("@OutraPastoral", responsavel.OutraPastoral);
            p.Add("@DescricaoOutraPastoral", responsavel.DescricaoOutraPastoral);
            p.Add("@Dizimista", responsavel.Dizimista);
            p.Add("@TelefoneCelular", responsavel.TelefoneCelular);
            return (await QueryFirstSpAsync<int>("dbo.UspAtualizarResponsavel", p));
        }

        public Task RemoverResponsavelCatequisando(int IdResponsavelCatequisando, int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdResponsavelCatequisando", IdResponsavelCatequisando);
            p.Add("@IdCatequisando", IdCatequisando);
            return ExecuteSpAsync("dbo.UspRemoveResponsavelCatequisando", p);
        }

        public Task<IEnumerable<ResponsavelCatequisando>> ListarResponsaveisCatequisando(int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", IdCatequisando);
            return QuerySpAsync<ResponsavelCatequisando>("dbo.UspPesquisaResponsaveis", p);
        }

        // ─── ICatequistaService ───────────────────────────────────────────────

        public Task<int> InserirCatequista(Catequista catequista, DataTable Sacramentos, DataTable FaixasEtarias, DataTable Experiencias, DataTable Responsaveis)
        {
            var p = new DynamicParameters();
            p.Add("@IdTurma", catequista.IdTurma);
            p.Add("@IdPerfil", catequista.IdPerfil);
            p.Add("@NomeCatequista", catequista.NomeCatequista);
            p.Add("@DataNascimento", catequista.DataNascimento);
            p.Add("@Email", catequista.Email);
            p.Add("@Telefone", catequista.Telefone);
            p.Add("@EnderecoCompleto", catequista.Endereco);
            p.Add("@Trabalha", catequista.Trabalha);
            p.Add("@Profissao", catequista.Profissao);
            p.Add("@Disponibilidade", catequista.Disponibilidade);
            p.Add("@TamanhoCamiseta", catequista.TamanhoCamiseta);
            p.Add("@EstadoCivil", catequista.EstadoCivil);
            p.Add("@Pastoral", catequista.Pastoral);
            p.Add("@DescricaoPastoral", catequista.DescricaoPastoral);
            p.Add("@Foto", catequista.Foto);
            p.Add("@Senha", catequista.Senha);
            p.Add("@Sacramentos", Sacramentos.AsTableValuedParameter("dbo.SacramentoType"));
            p.Add("@FaixasEtarias", FaixasEtarias.AsTableValuedParameter("dbo.FaixaEtariaType"));
            p.Add("@Experiencias", Experiencias.AsTableValuedParameter("dbo.ExperienciaType"));
            p.Add("@Responsaveis", Responsaveis.AsTableValuedParameter("dbo.ResponsaveisType"));
            p.Add("IdCatequista", dbType: DbType.Int32, direction: ParameterDirection.Output);
            return ExecuteScalarSpAsync<int>("dbo.UspCadastroCatequista", p);
        }

        public Task<IEnumerable<Catequista>> ListarCatequistas() =>
            QuerySpAsync<Catequista>("dbo.UspPesquisaCatequistas");

        public async Task<Catequista> PesquisaCatequista(int IdCatequista)
        {
            try
            {
                var p = new DynamicParameters();
                p.Add("@IdCatequista", IdCatequista);
                using var connection = new SqlConnection(_connectionString);
                var retorno = await connection.QueryMultipleAsync(
                    "dbo.UspPesquisaCatequista", p, commandType: CommandType.StoredProcedure);

                var catequista = await retorno.ReadFirstOrDefaultAsync<Catequista>();
                catequista!.SelectedSacramentos = (await retorno.ReadAsync<int>()).ToList();
                catequista!.SelectedPreferencias = (await retorno.ReadAsync<int>()).ToList();
                catequista!.Experiencias = (await retorno.ReadAsync<ExperienciaAtuacaoVM>()).ToList();
                catequista!.Responsaveis = (await retorno.ReadAsync<CatequistaResponsavel>()).ToList();
                return catequista;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao pesquisar catequista {IdCatequista}", IdCatequista);
                throw;
            }
        }

        public Task<int> AtualizarCatequista(Catequista catequista, int idCatequista, DataTable Sacramentos, DataTable FaixasEtarias, DataTable Experiencias, DataTable Responsaveis)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequista", idCatequista);
            p.Add("@IdTurma", catequista.IdTurma);
            p.Add("@IdPerfil", catequista.IdPerfil);
            p.Add("@NomeCatequista", catequista.NomeCatequista);
            p.Add("@DataNascimento", catequista.DataNascimento);
            p.Add("@Email", catequista.Email);
            p.Add("@Telefone", catequista.Telefone);
            p.Add("@EnderecoCompleto", catequista.Endereco);
            p.Add("@Trabalha", catequista.Trabalha);
            p.Add("@Profissao", catequista.Profissao);
            p.Add("@Disponibilidade", catequista.Disponibilidade);
            p.Add("@TamanhoCamiseta", catequista.TamanhoCamiseta);
            p.Add("@EstadoCivil", catequista.EstadoCivil);
            p.Add("@Pastoral", catequista.Pastoral);
            p.Add("@DescricaoPastoral", catequista.DescricaoPastoral);
            p.Add("@Foto", catequista.Foto);
            p.Add("@Senha", catequista.Senha);
            p.Add("@Sacramentos", Sacramentos.AsTableValuedParameter("dbo.SacramentoType"));
            p.Add("@FaixasEtarias", FaixasEtarias.AsTableValuedParameter("dbo.FaixaEtariaType"));
            p.Add("@Experiencias", Experiencias.AsTableValuedParameter("dbo.ExperienciaType"));
            p.Add("@Responsaveis", Responsaveis.AsTableValuedParameter("dbo.ResponsaveisType"));
            return ExecuteScalarSpAsync<int>("dbo.UspAtualizaCatequista", p);
        }

        public Task<IEnumerable<SacramentosCatequista>> GetSacramentosCatequistas() =>
            QuerySpAsync<SacramentosCatequista>("dbo.UspListarSacramentosCatequista");

        public Task<IEnumerable<PrioridadeFaixaEtariaCatequista>> GetPrioridadeFaixaEtariaCatequista() =>
            QuerySpAsync<PrioridadeFaixaEtariaCatequista>("dbo.UspListarPrioridadeFaixaEtariaCatequista");

        // ─── IFrequenciaService ───────────────────────────────────────────────

        public async Task<int> RegistrarFrequenciaCatequisando(int IdTurma, DateTime DataFrequencia, DataTable frequenciaCatequisandos, int IdUsuario)
        {
            var p = new DynamicParameters();
            p.Add("@IdTurma", IdTurma);
            p.Add("@DataFrequencia", DataFrequencia);
            p.Add("@IdUsuario", IdUsuario);
            p.Add("@ListaFrequencia", frequenciaCatequisandos.AsTableValuedParameter("dbo.FrequenciaCatequisandoType"));
            return (await QueryFirstSpAsync<int>("dbo.uspRegistraFrequenciaCatequisando", p));
        }

        public async Task<int> AtualizarFrequenciaCatequisando(int IdFrequenciaData, int IdUsuario, DataTable frequenciaCatequisandos)
        {
            var p = new DynamicParameters();
            p.Add("@IdFrequenciaData", IdFrequenciaData);
            p.Add("@IdUsuario", IdUsuario);
            p.Add("@ListaFrequencia", frequenciaCatequisandos.AsTableValuedParameter("dbo.FrequenciaCatequisandoType"));
            return (await QueryFirstSpAsync<int>("dbo.UspAtualizaFrequenciaCatequisando", p));
        }

        public Task<IEnumerable<RelatorioFrequenciaLancada>> GerarRelatorioFrequenciaLancada(int idPerfil, int idturma)
        {
            var p = new DynamicParameters();
            p.Add("@IdPerfil", idPerfil);
            p.Add("@IdTurma", idturma);
            return QuerySpAsync<RelatorioFrequenciaLancada>("dbo.uspListarFrequenciasLancadas", p);
        }

        public Task<IEnumerable<RelatorioFrequenciaTurma>> GerarRelatorioFrequenciaTurma(int IdFrequenciaData)
        {
            var p = new DynamicParameters();
            p.Add("@IdFrequenciaData", IdFrequenciaData);
            return QuerySpAsync<RelatorioFrequenciaTurma>("dbo.UspListarFrequenciaturma", p);
        }

        // ─── IRelatorioService ────────────────────────────────────────────────

        public Task<IEnumerable<CatequisandoRelatorio>> GerarRelatorioCompleto(int IdTurma)
        {
            var p = new DynamicParameters();
            p.Add("@IdTurma", IdTurma);
            return QuerySpAsync<CatequisandoRelatorio>("dbo.UpsGerarRelatorioCatequisandoCompleto", p);
        }

        public Task<IEnumerable<RelatorioFrequencia>> GerarRelatorioFrequencia(int IdTurma)
        {
            var p = new DynamicParameters();
            p.Add("@IdTurma", IdTurma);
            return QuerySpAsync<RelatorioFrequencia>("dbo.UspGerarRelatorioFrequencia", p);
        }

        public Task<IEnumerable<RelatorioFrequencia>> GerarRelatorioFrequenciaCrismaAdulto(int IdTurma)
        {
            var p = new DynamicParameters();
            p.Add("@IdTurma", IdTurma);
            return QuerySpAsync<RelatorioFrequencia>("dbo.UspGerarRelatorioFrequenciaCrismaAdulto", p);
        }

        public Task<IEnumerable<RelatorioResponsaveis>> GerarRelatorioResponsaveis(int IdTurma)
        {
            var p = new DynamicParameters();
            p.Add("@IdTurma", IdTurma);
            return QuerySpAsync<RelatorioResponsaveis>("dbo.UspGerarRelatorioResponsaveis", p);
        }

        public Task<IEnumerable<RelatorioPagamentoTaxa>> GerarRelatorioPagamentoTaxa() =>
            QuerySpAsync<RelatorioPagamentoTaxa>("dbo.GerarRelatorioPagamentoTaxa");

        // ─── IPagamentoService ────────────────────────────────────────────────

        public async Task<int> GravarPagamentoTaxa(PagamentoTaxa pagamentoTaxa)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", pagamentoTaxa.IdCatequisando);
            p.Add("@IdTurma", pagamentoTaxa.IdTurma);
            p.Add("@Parcela", pagamentoTaxa.Parcela);
            p.Add("@DataPagamento", pagamentoTaxa.DataPagamento);
            p.Add("@ValorPagamento", pagamentoTaxa.ValorPagamento);
            p.Add("@NomeResponsavel", pagamentoTaxa.NomeResponsavel);
            return (await QueryFirstSpAsync<int>("dbo.UspGravaPagamentoTaxa", p));
        }

        public Task<IEnumerable<RegistroPagamentosTaxa>> ListarRegistrosPagamentosTaxa(int IdCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdCatequisando", IdCatequisando);
            return QuerySpAsync<RegistroPagamentosTaxa>("dbo.UspListarPagamentosTaxa", p);
        }

        public Task DeletarPagamentoTaxa(int IdPagamentoTaxa)
        {
            var p = new DynamicParameters();
            p.Add("@IdPagamentoTaxa", IdPagamentoTaxa);
            return ExecuteSpAsync("dbo.uspDeletarPagamentoTaxa", p);
        }

        // ─── IObservacaoService ───────────────────────────────────────────────

        public async Task<ObservacaoLiderCatequisando> InserirObservacaoLiderCatequisando(ObservacaoLiderCatequisando observacaoRequest, int IdUsuario, int IdTurma)
        {
            var p = new DynamicParameters();
            p.Add("@IdUsuario", IdUsuario);
            p.Add("@IdTurma", IdTurma);
            p.Add("@IdCatequisando", observacaoRequest.IdCatequisando);
            p.Add("@TextoMarkdown", observacaoRequest.TextoObservacao);
            return (await QueryFirstSpAsync<ObservacaoLiderCatequisando>("dbo.UspInserirObservacaoLiderCatequisando", p))!;
        }

        public Task<IEnumerable<ObservacaoLiderCatequisando>> ListarObservacoesLiderCatequisando(int IdTurma, int IdPerfil)
        {
            var p = new DynamicParameters();
            p.Add("@IdTurma", IdTurma);
            p.Add("@IdPerfil", IdPerfil);
            return QuerySpAsync<ObservacaoLiderCatequisando>("dbo.UspListarObservacoesLiderCatequisando", p);
        }

        public Task RemoverObservacaoLiderCatequisando(int idObservacaoLiderCatequisando)
        {
            var p = new DynamicParameters();
            p.Add("@IdObservacaoLiderCatequisando", idObservacaoLiderCatequisando);
            return ExecuteSpAsync("dbo.UspRemoverObservacaoLiderCatequisando", p);
        }

        public async Task<ObservacaoLiderTurma> InserirObservacaoLiderTurma(ObservacaoLiderTurma observacaoRequest, int idUsuario, int IdTurma)
        {
            var p = new DynamicParameters();
            p.Add("@IdUsuario", idUsuario);
            p.Add("@IdTurma", IdTurma);
            p.Add("@TextoMarkdown", observacaoRequest.TextoObservacao);
            return (await QueryFirstSpAsync<ObservacaoLiderTurma>("dbo.UspInserirObservacaoLiderTurma", p))!;
        }

        public Task<IEnumerable<ObservacaoLiderTurma>> ListarObservacoesLiderTurma(int IdTurma, int IdPerfil)
        {
            var p = new DynamicParameters();
            p.Add("@IdTurma", IdTurma);
            p.Add("@IdPerfil", IdPerfil);
            return QuerySpAsync<ObservacaoLiderTurma>("dbo.UspListarObservacoesLiderTurma", p);
        }

        public Task RemoverObservacaoLiderTurma(int idObservacaoLiderTurma)
        {
            var p = new DynamicParameters();
            p.Add("@IdObservacaoLiderTurma", idObservacaoLiderTurma);
            return ExecuteSpAsync("dbo.UspRemoverObservacaoLiderTurma", p);
        }

        public async Task<ObservacaoLiderTurma> AtualizarRespostaObservacaoLiderTurma(int idObservacao, string resposta, int idUsuario)
        {
            var p = new DynamicParameters();
            p.Add("@IdObservacaoLiderTurma", idObservacao);
            p.Add("@IdUsuarioResposta", idUsuario);
            p.Add("@Resposta", resposta);
            return (await QueryFirstSpAsync<ObservacaoLiderTurma>("dbo.UspAtualizarRespostaObservacaoLiderTurma", p))!;
        }

        public Task<IEnumerable<ObservacaoLiderTurma>> ListarObservacoesLiderTurmaComResposta(int idTurma, int idPerfil)
        {
            var p = new DynamicParameters();
            p.Add("@IdTurma", idTurma);
            p.Add("@IdPerfil", idPerfil);
            return QuerySpAsync<ObservacaoLiderTurma>("dbo.UspListarObservacoesLiderTurmaComResposta", p);
        }

        // ─── IAvisoService ────────────────────────────────────────────────────

        public async Task<int> InserirAviso(Aviso aviso, int idUsuario)
        {
            var p = new DynamicParameters();
            p.Add("@TituloAviso", aviso.TituloAviso);
            p.Add("@ConteudoAviso", aviso.ConteudoAviso);
            p.Add("@IdUsuarioCriador", idUsuario);
            return (await QueryFirstSpAsync<int>("dbo.UspInserirAviso", p));
        }

        public Task<IEnumerable<Aviso>> ListarAvisos() =>
            QuerySpAsync<Aviso>("dbo.UspListarAvisos");

        public async Task<int> EditarAviso(Aviso aviso, int idUsuario)
        {
            var p = new DynamicParameters();
            p.Add("@IdAviso", aviso.IdAviso);
            p.Add("@Titulo", aviso.TituloAviso);
            p.Add("@Conteudo", aviso.ConteudoAviso);
            p.Add("@IdUsuarioEditor", idUsuario);
            return (await QueryFirstSpAsync<int>("dbo.UspAtualizarAviso", p));
        }

        public Task ExcluirAviso(int IdAviso)
        {
            var p = new DynamicParameters();
            p.Add("@IdAviso", IdAviso);
            return ExecuteSpAsync("dbo.UspExcluirAviso", p);
        }

        // ─── IContaService ────────────────────────────────────────────────────

        public async Task<bool> VerificarSenhaAlterada(int IdUsuario)
        {
            var p = new DynamicParameters();
            p.Add("@IdUsuario", IdUsuario);
            return (await QueryFirstSpAsync<bool>("dbo.UspVerificarSenhaAlterada", p));
        }

        public Task AtualizarSenha(int IdUsuario, string senha)
        {
            var p = new DynamicParameters();
            p.Add("@IdUsuario", IdUsuario);
            p.Add("@Senha", senha);
            return ExecuteSpAsync("dbo.UspAtualizarSenha", p);
        }
    }
}
