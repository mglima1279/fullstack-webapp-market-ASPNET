USE [dbMarket];
GO

IF EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Login] = 'antonio')
BEGIN
    UPDATE [dbo].[Users]
    SET
        [Name] = 'Antonio',
        [PasswordHash] = '$2a$07$LmW5bXFfuAyyHRUDWLl78u3ovb7NvWW38/bBKRswk.dqRBuLNeKI.', --1234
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
        '$2a$07$LmW5bXFfuAyyHRUDWLl78u3ovb7NvWW38/bBKRswk.dqRBuLNeKI.', --1234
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
        ('Arroz Parboilizado 1kg',       'Arroz parboilizado tipo 1',             6.49, 35, CAST(GETDATE() AS DATE)),
        ('Arroz Integral 1kg',           'Arroz integral tipo 1',                 8.90, 28, CAST(GETDATE() AS DATE)),
        ('Feijão Preto 1kg',             'Feijão preto tipo 1',                   8.99, 42, CAST(GETDATE() AS DATE)),
        ('Feijão Fradinho 500g',         'Feijão fradinho selecionado',           5.49, 25, CAST(GETDATE() AS DATE)),
        ('Açúcar Cristal 1kg',           'Açúcar cristal branco',                 4.29, 48, CAST(GETDATE() AS DATE)),
        ('Sal Refinado 1kg',             'Sal refinado iodado',                   2.19, 60, CAST(GETDATE() AS DATE)),
        ('Farinha de Trigo 1kg',         'Farinha de trigo tradicional',           5.79, 32, CAST(GETDATE() AS DATE)),
        ('Farinha de Mandioca 1kg',      'Farinha de mandioca torrada',            6.99, 22, CAST(GETDATE() AS DATE)),
        ('Fubá de Milho 500g',           'Fubá de milho mimoso',                   3.49, 40, CAST(GETDATE() AS DATE)),
        ('Milho para Pipoca 500g',       'Milho de pipoca tipo 1',                 4.59, 38, CAST(GETDATE() AS DATE)),
        ('Aveia em Flocos 200g',         'Aveia em flocos finos',                  4.99, 20, CAST(GETDATE() AS DATE)),
        ('Amido de Milho 500g',          'Amido de milho tradicional',             5.29, 24, CAST(GETDATE() AS DATE)),
        ('Fermento Químico 100g',        'Fermento químico em pó',                 4.49, 18, CAST(GETDATE() AS DATE)),
        ('Macarrão Parafuso 500g',       'Massa de sêmola tipo parafuso',          4.59, 45, CAST(GETDATE() AS DATE)),
        ('Macarrão Penne 500g',          'Massa de sêmola tipo penne',             4.79, 30, CAST(GETDATE() AS DATE)),
        ('Refrigerante Cola 2L',         'Refrigerante sabor cola',               9.49, 36, CAST(GETDATE() AS DATE)),
        ('Refrigerante Guaraná 2L',      'Refrigerante sabor guaraná',             8.99, 40, CAST(GETDATE() AS DATE)),
        ('Refrigerante Laranja 2L',      'Refrigerante sabor laranja',             8.49, 25, CAST(GETDATE() AS DATE)),
        ('Suco de Uva 1L',               'Suco de uva integral',                  12.90, 18, CAST(GETDATE() AS DATE)),
        ('Suco de Laranja 1L',           'Suco de laranja pronto para beber',      8.90, 22, CAST(GETDATE() AS DATE)),
        ('Água Mineral 500ml',           'Água mineral sem gás',                   2.00, 100, CAST(GETDATE() AS DATE)),
        ('Água Mineral 1,5L',            'Água mineral sem gás',                   3.49, 55, CAST(GETDATE() AS DATE)),
        ('Água com Gás 500ml',           'Água mineral gaseificada',               2.79, 32, CAST(GETDATE() AS DATE)),
        ('Chá Mate 1,5L',                'Bebida pronta sabor mate',               7.49, 20, CAST(GETDATE() AS DATE)),
        ('Achocolatado 400g',            'Achocolatado em pó',                     7.99, 26, CAST(GETDATE() AS DATE)),
        ('Leite Desnatado 1L',           'Leite UHT desnatado',                    5.49, 30, CAST(GETDATE() AS DATE)),
        ('Leite Semidesnatado 1L',       'Leite UHT semidesnatado',                5.39, 28, CAST(GETDATE() AS DATE)),
        ('Leite em Pó Integral 400g',    'Leite em pó integral instantâneo',      16.90, 20, CAST(GETDATE() AS DATE)),
        ('Creme de Leite 200g',          'Creme de leite tradicional',             3.49, 42, CAST(GETDATE() AS DATE)),
        ('Leite Condensado 395g',        'Leite condensado tradicional',           6.99, 35, CAST(GETDATE() AS DATE)),
        ('Iogurte Natural 170g',         'Iogurte natural integral',               3.99, 24, CAST(GETDATE() AS DATE)),
        ('Iogurte Morango 170g',         'Iogurte sabor morango',                  2.99, 38, CAST(GETDATE() AS DATE)),
        ('Manteiga 200g',                'Manteiga com sal',                      12.90, 16, CAST(GETDATE() AS DATE)),
        ('Margarina 500g',               'Margarina cremosa com sal',              7.49, 30, CAST(GETDATE() AS DATE)),
        ('Queijo Mussarela 200g',        'Queijo mussarela fatiado',              11.90, 18, CAST(GETDATE() AS DATE)),
        ('Biscoito Cream Cracker 350g',  'Biscoito salgado tradicional',           5.49, 40, CAST(GETDATE() AS DATE)),
        ('Biscoito Maisena 350g',        'Biscoito doce tipo maisena',             5.29, 35, CAST(GETDATE() AS DATE)),
        ('Biscoito Recheado Chocolate',  'Pacote de biscoito recheado',            3.49, 50, CAST(GETDATE() AS DATE)),
        ('Biscoito Recheado Morango',    'Pacote de biscoito recheado',            3.49, 42, CAST(GETDATE() AS DATE)),
        ('Batata Chips 100g',            'Batata frita sabor tradicional',         8.99, 25, CAST(GETDATE() AS DATE)),
        ('Salgadinho de Milho 80g',      'Salgadinho sabor queijo',                4.49, 45, CAST(GETDATE() AS DATE)),
        ('Amendoim Torrado 150g',        'Amendoim torrado e salgado',             5.99, 22, CAST(GETDATE() AS DATE)),
        ('Pipoca Doce 100g',             'Pipoca doce pronta para consumo',        3.99, 30, CAST(GETDATE() AS DATE)),
        ('Chocolate ao Leite 90g',       'Barra de chocolate ao leite',            6.99, 28, CAST(GETDATE() AS DATE)),
        ('Paçoca 210g',                  'Pacote de paçocas tradicionais',         7.49, 20, CAST(GETDATE() AS DATE)),
        ('Sabonete Líquido 250ml',       'Sabonete líquido para mãos e corpo',     9.90, 18, CAST(GETDATE() AS DATE)),
        ('Shampoo 350ml',                'Shampoo para uso diário',               12.90, 24, CAST(GETDATE() AS DATE)),
        ('Condicionador 350ml',          'Condicionador para uso diário',         13.90, 20, CAST(GETDATE() AS DATE)),
        ('Creme Dental 90g',             'Creme dental com flúor',                 4.99, 45, CAST(GETDATE() AS DATE)),
        ('Escova de Dentes',             'Escova dental macia',                    6.49, 30, CAST(GETDATE() AS DATE)),
        ('Fio Dental 50m',               'Fio dental para higiene bucal',          7.99, 22, CAST(GETDATE() AS DATE)),
        ('Desodorante Aerosol 150ml',    'Desodorante antitranspirante',          14.90, 25, CAST(GETDATE() AS DATE)),
        ('Papel Higiênico 4 Rolos',      'Papel higiênico folha dupla',            8.99, 40, CAST(GETDATE() AS DATE)),
        ('Absorvente 8 Unidades',        'Absorvente feminino',                    6.99, 28, CAST(GETDATE() AS DATE)),
        ('Algodão 50g',                  'Algodão hidrófilo',                      4.49, 15, CAST(GETDATE() AS DATE)),
        ('Detergente Limão 500ml',       'Detergente líquido aroma limão',         2.79, 50, CAST(GETDATE() AS DATE)),
        ('Sabão em Pó 1kg',              'Sabão em pó para roupas',                9.99, 35, CAST(GETDATE() AS DATE)),
        ('Sabão em Barra 5 Unidades',    'Sabão em barra glicerinado',             8.49, 24, CAST(GETDATE() AS DATE)),
        ('Amaciante 2L',                 'Amaciante para roupas',                 11.90, 22, CAST(GETDATE() AS DATE)),
        ('Água Sanitária 1L',            'Água sanitária para limpeza',            3.99, 40, CAST(GETDATE() AS DATE)),
        ('Desinfetante 2L',              'Desinfetante para limpeza geral',        6.99, 32, CAST(GETDATE() AS DATE)),
        ('Multiuso 500ml',               'Limpador multiuso',                      5.49, 28, CAST(GETDATE() AS DATE)),
        ('Esponja de Louça 3 Unidades',  'Esponja dupla face',                     4.99, 35, CAST(GETDATE() AS DATE)),
        ('Pano de Chão',                 'Pano de limpeza multiuso',               5.99, 20, CAST(GETDATE() AS DATE)),
        ('Saco de Lixo 30L',             'Pacote com sacos de lixo',               7.49, 26, CAST(GETDATE() AS DATE)),
        ('Molho de Tomate 300g',         'Molho de tomate tradicional',            2.99, 48, CAST(GETDATE() AS DATE)),
        ('Extrato de Tomate 300g',       'Extrato de tomate concentrado',          4.49, 30, CAST(GETDATE() AS DATE)),
        ('Milho Verde Lata 170g',        'Milho verde em conserva',                4.29, 32, CAST(GETDATE() AS DATE)),
        ('Ervilha Lata 170g',            'Ervilha em conserva',                    4.19, 25, CAST(GETDATE() AS DATE)),
        ('Sardinha em Lata 125g',        'Sardinha em óleo comestível',            6.99, 28, CAST(GETDATE() AS DATE)),
        ('Atum em Lata 170g',            'Atum sólido em conserva',               10.90, 16, CAST(GETDATE() AS DATE)),
        ('Maionese 500g',                'Maionese tradicional',                   8.99, 22, CAST(GETDATE() AS DATE)),
        ('Ketchup 400g',                 'Molho de tomate tipo ketchup',           7.49, 20, CAST(GETDATE() AS DATE)),
        ('Mostarda 200g',                'Molho de mostarda tradicional',          5.99, 18, CAST(GETDATE() AS DATE)),
        ('Vinagre 750ml',                'Vinagre de álcool',                      3.49, 35, CAST(GETDATE() AS DATE));
END
GO