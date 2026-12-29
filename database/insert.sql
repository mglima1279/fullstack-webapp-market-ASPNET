USE [dbMarket];
GO

IF EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Login] = 'antonio')
BEGIN
    UPDATE [dbo].[Users]
    SET
        [Name] = 'Antonio',
        [PasswordHash] = '$2a$07$LmW5bXFfuAyyHRUDWLl78u3ovb7NvWW38/bBKRswk.dqRBuLNeKI.',
        [IsAdmin] = 1,
        [IsOwner] = 1,
        [UpdatedAt] = GETDATE()
    WHERE [Login] = 'antonio';
END
ELSE
BEGIN
    INSERT INTO [dbo].[Users]
        ([Name], [Login], [PasswordHash], [IsAdmin], [IsOwner], [CreatedAt], [UpdatedAt])
    VALUES (
        'Antonio',
        'antonio',
        '$2a$07$LmW5bXFfuAyyHRUDWLl78u3ovb7NvWW38/bBKRswk.dqRBuLNeKI.',
        1,
        1,
        GETDATE(),
        GETDATE()
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Products])
BEGIN
    INSERT INTO [dbo].[Products]
        ([Name], [Description], [Price], [StockQuantity], [LastRestockedAt])
    VALUES
        ('Arroz Branco 5kg',        'Arroz tipo 1, pacote de 5kg',   27.90, 40, CAST(GETDATE() AS DATE)),
        ('Feijão Carioca 1kg',      'Feijão carioca tipo 1',          8.49, 60, CAST(GETDATE() AS DATE)),
        ('Açúcar Refinado 1kg',     'Pacote de 1kg',                  4.79, 50, CAST(GETDATE() AS DATE)),
        ('Café Torrado 500g',       'Café torrado e moído',          24.90, 30, CAST(GETDATE() AS DATE)),
        ('Óleo de Soja 900ml',      'Garrafa de 900ml',               7.29, 45, CAST(GETDATE() AS DATE)),
        ('Leite Integral 1L',       'Leite UHT integral',             5.19, 72, CAST(GETDATE() AS DATE)),
        ('Macarrão Espaguete 500g', 'Massa de sêmola',                 4.29, 55, CAST(GETDATE() AS DATE)),
        ('Pão Francês (unidade)',   NULL,                              0.90, 100, CAST(GETDATE() AS DATE)),
        ('Detergente Neutro 500ml', 'Detergente líquido para louças',  2.69, 35, CAST(GETDATE() AS DATE)),
        ('Sabonete 90g',            NULL,                              2.49, 3, CAST(GETDATE() AS DATE));
END
GO

SELECT *
FROM Products