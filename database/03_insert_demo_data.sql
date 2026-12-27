USE FinanceTrackDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Ano INT = 2026;
DECLARE @Mes INT = 1;

DECLARE @Movimentacoes TABLE
(
    Descricao VARCHAR(200),
    Categoria VARCHAR(100),
    Tipo VARCHAR(10),
    Dia INT,
    ValorBase DECIMAL(12,2),
    Variacao DECIMAL(12,2)
);

INSERT INTO @Movimentacoes
VALUES

-- RECEITAS

('Pagamento salarial', 'Salário',
 'Receita', 5, 4500.00, 0),

('Projeto freelance', 'Freelance',
 'Receita', 15, 800.00, 700),

('Rendimento mensal', 'Investimentos',
 'Receita', 20, 150.00, 150),

('Receita complementar', 'Outras receitas',
 'Receita', 25, 200.00, 200),

-- DESPESAS

('Aluguel residencial', 'Moradia',
 'Despesa', 10, 1500.00, 0),

('Conta de energia', 'Moradia',
 'Despesa', 12, 120.00, 80),

('Conta de água', 'Moradia',
 'Despesa', 15, 70.00, 40),

('Internet residencial', 'Moradia',
 'Despesa', 18, 100.00, 0),

('Supermercado', 'Alimentação',
 'Despesa', 6, 350.00, 200),

('Restaurante', 'Alimentação',
 'Despesa', 14, 100.00, 100),

('Compras de alimentos', 'Alimentação',
 'Despesa', 22, 200.00, 150),

('Combustível', 'Transporte',
 'Despesa', 8, 250.00, 150),

('Transporte por aplicativo', 'Transporte',
 'Despesa', 21, 60.00, 80),

('Curso profissionalizante', 'Educação',
 'Despesa', 9, 100.00, 100),

('Farmácia', 'Saúde',
 'Despesa', 16, 50.00, 100),

('Entretenimento', 'Lazer',
 'Despesa', 23, 100.00, 150),

('Compras pessoais', 'Compras',
 'Despesa', 26, 150.00, 200),

('Despesas diversas', 'Outras despesas',
 'Despesa', 28, 80.00, 120);

-- Validar categorias necessárias

IF EXISTS
(
    SELECT 1
    FROM @Movimentacoes M
    WHERE
    (
        SELECT COUNT(*)
        FROM Categorias C
        WHERE C.Nome = M.Categoria
          AND C.Tipo = M.Tipo
    ) <> 1
)
BEGIN
    THROW 50001,
        'Existem categorias ausentes ou duplicadas.',
        1;
END;

BEGIN TRY

    BEGIN TRANSACTION;

    WHILE @Mes <= 12
    BEGIN

        INSERT INTO Transacoes
        (
            Descricao,
            Valor,
            DataTransacao,
            CategoriaID
        )

        SELECT

            M.Descricao,

            CAST(
                M.ValorBase +
                (
                    (
                        ABS(
                            CAST(
                                CHECKSUM(NEWID())
                                AS BIGINT
                            )
                        ) % 10001
                    ) / 10000.0
                ) * M.Variacao

                AS DECIMAL(12,2)
            ),

            DATEFROMPARTS(@Ano, @Mes, M.Dia),

            C.CategoriaID

        FROM @Movimentacoes M

        INNER JOIN Categorias C
            ON C.Nome = M.Categoria
            AND C.Tipo = M.Tipo

        WHERE NOT EXISTS
        (
            SELECT 1
            FROM Transacoes T

            WHERE T.Descricao =
                M.Descricao

            AND T.DataTransacao =
                DATEFROMPARTS(@Ano, @Mes, M.Dia)

            AND T.CategoriaID = C.CategoriaID
        );

        SET @Mes = @Mes + 1;

    END;

    COMMIT TRANSACTION;

    PRINT 'Dados fictícios gerados com sucesso!';

END TRY

BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;