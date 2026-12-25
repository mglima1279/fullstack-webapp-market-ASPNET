IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'dbMarket')
BEGIN
    CREATE DATABASE [dbMarket];
END
GO

USE [dbMarket];
GO

CREATE TABLE [dbo].[Users] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] VARCHAR(45) NOT NULL,
    [Login] VARCHAR(255) NOT NULL,
    [PasswordHash] VARCHAR(60) NOT NULL,
    [IsActive] BIT NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT (1),
    [IsAdmin] BIT NOT NULL CONSTRAINT [DF_Users_IsAdmin] DEFAULT (0),
    [IsOwner] BIT NOT NULL CONSTRAINT [DF_Users_IsOwner] DEFAULT (0),
    [CreatedAt] DATE NOT NULL,
    [UpdatedAt] DATE NOT NULL,

    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_Users_Login] UNIQUE NONCLUSTERED ([Login] ASC)
);
GO

CREATE TABLE [dbo].[Products] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] VARCHAR(45) NOT NULL,
    [Description] VARCHAR(500) NULL,
    [Price] DECIMAL(18, 2) NOT NULL,
    [StockQuantity] INT NOT NULL,
    [LastRestockedAt] DATE NOT NULL,
    [IsActive] BIT NOT NULL CONSTRAINT [DF_Products_IsActive] DEFAULT (1),

    CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[Orders] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [CreatedAt] DATETIME NOT NULL,
    [AuthorizedById] INT NOT NULL,
    [TotalAmount] DECIMAL(18, 2) NOT NULL,

    CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Orders_Users] FOREIGN KEY ([AuthorizedById]) REFERENCES [dbo].[Users] ([Id])
);
GO

CREATE TABLE [dbo].[OrderItems] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [ProductId] INT NOT NULL,
    [OrderId] INT NOT NULL,
    [Amount] INT NOT NULL,
    [UnitPrice] DECIMAL(18, 2) NOT NULL,

    CONSTRAINT [PK_OrderItems] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([Id]),
    CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([Id]),
    CONSTRAINT [UQ_OrderItems_Product_Order] UNIQUE NONCLUSTERED ([ProductId] ASC, [OrderId] ASC)
);
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Users] WHERE [Login] = 'antonio')
BEGIN
    INSERT INTO [Users] ([Name], [Login], [PasswordHash], [IsAdmin], [IsOwner], [CreatedAt], [UpdatedAt])
    VALUES (
        'Antonio',
        'antonio',
        '$2a$07$LmW5bXFfuAyyHRUDWLl78u3ovb7NvWW38/bBKRswk.dqRBuLNeKI.', --1234 HASH
        1,
        1,
        CAST(GETDATE() AS DATE),
        CAST(GETDATE() AS DATE)
    );
END
GO