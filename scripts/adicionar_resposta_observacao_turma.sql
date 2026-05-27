-- ============================================
-- Script SQL: Adicionar resposta às observações de líder de turma
-- Tabela: ObservacaoLiderTurma
-- ============================================

-- 1. Adicionar colunas para resposta do coordenador
ALTER TABLE ObservacaoLiderTurma
ADD
    Resposta NVARCHAR(MAX) NULL,
    DataResposta DATETIME NULL,
    IdUsuarioResposta INT NULL;

-- Índice para otimizar consultas por turma com/sem resposta
CREATE NONCLUSTERED INDEX IX_ObservacaoLiderTurma_IdTurma_DataCriacao
ON ObservacaoLiderTurma (IdTurma, DataCriacao DESC);

-- ============================================
-- Stored Procedure: Atualizar resposta à observação do líder
-- ============================================
CREATE OR ALTER PROCEDURE dbo.UspAtualizarRespostaObservacaoLiderTurma
    @IdObservacaoLiderTurma INT,
    @IdUsuarioResposta INT,
    @Resposta NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ObservacaoLiderTurma
    SET
        Resposta = @Resposta,
        DataResposta = GETDATE(),
        IdUsuarioResposta = @IdUsuarioResposta
    WHERE IdObservacaoLiderTurma = @IdObservacaoLiderTurma;

    -- Retorna a observação atualizada
    SELECT
        ol.IdObservacaoLiderTurma,
        ol.TextoObservacao,
        ol.DataCriacao,
        ol.NomeUsuarioInserido,
        ol.DescricaoTurma,
        ol.Resposta,
        ol.DataResposta,
        u.NomeUsuario AS NomeUsuarioResposta
    FROM dbo.ObservacaoLiderTurma ol
    LEFT JOIN dbo.Usuario u ON ol.IdUsuarioResposta = u.IdUsuario
    WHERE ol.IdObservacaoLiderTurma = @IdObservacaoLiderTurma;
END
GO

-- ============================================
-- Stored Procedure: Listar observações com respostas (coordenação)
-- ============================================
CREATE OR ALTER PROCEDURE dbo.UspListarObservacoesLiderTurmaComResposta
    @IdTurma INT,
    @IdPerfil INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ol.IdObservacaoLiderTurma,
        ol.TextoObservacao,
        ol.DataCriacao,
        ol.NomeUsuarioInserido,
        ol.Iniciais,
        ol.DescricaoTurma,
        ol.Resposta,
        ol.DataResposta,
        u.NomeUsuario AS NomeUsuarioResposta
    FROM dbo.ObservacaoLiderTurma ol
    LEFT JOIN dbo.Usuario u ON ol.IdUsuarioResposta = u.IdUsuario
    WHERE ol.IdTurma = @IdTurma
    ORDER BY ol.DataCriacao DESC;
END
GO

-- ============================================
-- Comentários sobre a implementação no código
-- ============================================
/*
-- MODELO (Models/ObservacaoLiderTurma.cs) - adicionar:
public string? Resposta { get; set; }
public DateTime? DataResposta { get; set; }
public string? NomeUsuarioResposta { get; set; }

-- INTERFACE (Interfaces/IGerenciamentoService.cs) - adicionar:
Task<ObservacaoLiderTurma> AtualizarRespostaObservacaoLiderTurma(int idObservacao, string resposta, int idUsuario);
Task<IEnumerable<ObservacaoLiderTurma>> ListarObservacoesLiderTurmaComResposta(int idTurma, int idPerfil);

-- REPOSITÓRIO (Repositories/GerenciamentoRespository.cs) - implementar:
public async Task<ObservacaoLiderTurma> AtualizarRespostaObservacaoLiderTurma(int idObservacao, string resposta, int idUsuario) { ... }
public async Task<IEnumerable<ObservacaoLiderTurma>> ListarObservacoesLiderTurmaComResposta(int idTurma, int idPerfil) { ... }

-- PÁGINA COORDENAÇÃO (Pages/ObservacoesLiderTurmaCoordenacao.cshtml):
--  - Exibir campo de resposta editável (textarea + botão "Responder")
--  - Se já houver resposta, mostrar em outra cor/setor
--  - Adicionar OnPostResponderObservacao handler

-- PÁGINA LÍDER (Pages/ObservacoesLiderTurma.cshtml):
--  - Opcional: mostrar que a observação já foi respondida (ícone/seta)
*/
