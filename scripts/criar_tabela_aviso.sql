-- ============================================
-- Script: Criação da tabela de Avisos
-- Descrição: Tabela para armazenar avisos da coordenação
-- ============================================

USE Catequese 
GO



IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Aviso' AND xtype='U')
CREATE TABLE dbo.Aviso (
    IdAviso INT IDENTITY(1,1) PRIMARY KEY,
    TituloAviso NVARCHAR(200) NOT NULL,
    ConteudoAviso NVARCHAR(MAX) NOT NULL,
    Ativo BIT NOT NULL DEFAULT 1,
    DataCriacao DATETIME NOT NULL DEFAULT GETDATE(),
    IdUsuarioCriador INT NOT NULL
);

-- ============================================
-- Script: Criação da procedure para inserir aviso
-- ============================================

IF OBJECT_ID('dbo.UspInserirAviso', 'P') IS NOT NULL
    DROP PROCEDURE dbo.UspInserirAviso;
GO

CREATE PROCEDURE dbo.UspInserirAviso
    @Titulo NVARCHAR(200),
    @Conteudo NVARCHAR(MAX),
    @IdUsuarioCriador INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Aviso (TituloAviso, ConteudoAviso, IdUsuarioCriador)
    VALUES (@Titulo, @Conteudo, @IdUsuarioCriador);

    SELECT SCOPE_IDENTITY() AS IdAviso;
END
GO

-- ============================================
-- Script: Procedure para listar avisos ativos
-- ============================================

IF OBJECT_ID('dbo.UspListarAvisos', 'P') IS NOT NULL
    DROP PROCEDURE dbo.UspListarAvisos;
GO

CREATE PROCEDURE dbo.UspListarAvisos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.IdAviso,
        a.TituloAviso,
        a.ConteudoAviso,
        a.DataCriacao,
        u.NomeUsuario AS NomeCriador
    FROM Aviso a
    INNER JOIN dbo.Usuarios u ON a.IdUsuarioCriador = u.IdUsuario
    WHERE a.Ativo = 1
    ORDER BY a.DataCriacao DESC;
END
GO