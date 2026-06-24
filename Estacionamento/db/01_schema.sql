-- SQL Server schema for: EstacionamentoDb
-- Execute no SQL Server (SSMS) connected to the same instance used by Conexao.cs.

IF DB_ID('EstacionamentoDb') IS NULL
BEGIN
    CREATE DATABASE EstacionamentoDb;
END
GO

USE EstacionamentoDb;
GO

-- VEICULOS
IF OBJECT_ID('dbo.Veiculos', 'U') IS NOT NULL DROP TABLE dbo.Veiculos;
GO

CREATE TABLE dbo.Veiculos (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    Placa           NVARCHAR(15) NOT NULL UNIQUE,
    Modelo          NVARCHAR(80) NOT NULL,
    Cor             NVARCHAR(30) NOT NULL,
    Tipo            INT NOT NULL -- 1=Carro, 2=Moto, 3=Caminhao
);
GO

-- TICKETS
IF OBJECT_ID('dbo.Tickets', 'U') IS NOT NULL DROP TABLE dbo.Tickets;
GO

CREATE TABLE dbo.Tickets (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    VeiculoId       INT NOT NULL,
    HorarioEntrada  DATETIME2 NOT NULL,
    HorarioSaida    DATETIME2 NULL,
    Vaga            INT NOT NULL,
    Status          INT NOT NULL, -- 1=Ativo, 2=Encerrado, 3=Pago
    ValorTotal      DECIMAL(18,2) NULL,

    CONSTRAINT FK_Tickets_Veiculos FOREIGN KEY (VeiculoId)
        REFERENCES dbo.Veiculos(Id)
        ON DELETE CASCADE
);
GO

-- PAGAMENTOS
IF OBJECT_ID('dbo.Pagamentos', 'U') IS NOT NULL DROP TABLE dbo.Pagamentos;
GO

CREATE TABLE dbo.Pagamentos (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    TicketId       INT NOT NULL,
    Tipo            INT NOT NULL, -- 1=Dinheiro, 2=Cartao
    Valor           DECIMAL(18,2) NOT NULL,
    DataHora        DATETIME2 NOT NULL,

    CONSTRAINT FK_Pagamentos_Tickets FOREIGN KEY (TicketId)
        REFERENCES dbo.Tickets(Id)
        ON DELETE CASCADE
);
GO

-- Índices úteis
CREATE INDEX IX_Tickets_Status ON dbo.Tickets(Status);
GO
CREATE INDEX IX_Pagamentos_TicketId ON dbo.Pagamentos(TicketId);
GO

-- Atenção: após executar este schema, o C# deve inserir/consultar usando os mesmos nomes
-- de tabelas/colunas.

