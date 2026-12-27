USE FinanceTrackDB;
GO

-- Criação da tabela de categorias

CREATE TABLE Categorias (

    CategoriaID INT IDENTITY(1,1) PRIMARY KEY,

    Nome VARCHAR(100) NOT NULL,

    Tipo VARCHAR(10) NOT NULL,

    CONSTRAINT CK_Categorias_Tipo
        CHECK (Tipo IN ('Receita', 'Despesa'))

);
GO

-- Criação da tabela de transações

CREATE TABLE Transacoes (

    TransacaoID INT IDENTITY(1,1) PRIMARY KEY,

    Descricao VARCHAR(200) NOT NULL,

    Valor DECIMAL(12,2) NOT NULL,

    DataTransacao DATE NOT NULL,

    CategoriaID INT NOT NULL,

    CONSTRAINT FK_Transacoes_Categorias
        FOREIGN KEY (CategoriaID)
        REFERENCES Categorias(CategoriaID),

    CONSTRAINT CK_Transacoes_Valor
        CHECK (Valor > 0)

);
GO

-- Cadastro das categorias iniciais

INSERT INTO Categorias (Nome, Tipo)
VALUES
    ('Salário', 'Receita'),
    ('Freelance', 'Receita'),
    ('Investimentos', 'Receita'),
    ('Outras receitas', 'Receita'),
    ('Alimentação', 'Despesa'),
    ('Transporte', 'Despesa'),
    ('Moradia', 'Despesa'),
    ('Educação', 'Despesa'),
    ('Saúde', 'Despesa'),
    ('Lazer', 'Despesa'),
    ('Compras', 'Despesa'),
    ('Outras despesas', 'Despesa');
GO