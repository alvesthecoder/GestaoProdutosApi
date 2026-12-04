IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204010853_InitialCreate'
)
BEGIN
    CREATE TABLE [Categorias] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(100) NOT NULL,
        [Descricao] nvarchar(300) NULL,
        [Ativo] bit NOT NULL DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Categorias] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204010853_InitialCreate'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(100) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [SenhaHash] nvarchar(256) NOT NULL,
        [Role] nvarchar(20) NOT NULL,
        [DataCriacao] datetime2 NOT NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204010853_InitialCreate'
)
BEGIN
    CREATE TABLE [Produtos] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(150) NOT NULL,
        [Descricao] nvarchar(500) NULL,
        [Preco] decimal(18,2) NOT NULL,
        [QuantidadeEstoque] int NOT NULL,
        [DataCadastro] datetime2 NOT NULL,
        [CategoriaId] int NOT NULL,
        CONSTRAINT [PK_Produtos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Produtos_Categorias_CategoriaId] FOREIGN KEY ([CategoriaId]) REFERENCES [Categorias] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204010853_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Ativo', N'Descricao', N'Nome') AND [object_id] = OBJECT_ID(N'[Categorias]'))
        SET IDENTITY_INSERT [Categorias] ON;
    EXEC(N'INSERT INTO [Categorias] ([Id], [Ativo], [Descricao], [Nome])
    VALUES (1, CAST(1 AS bit), N''Dispositivos eletrônicos, notebooks e smartphones.'', N''Eletrônicos''),
    (2, CAST(1 AS bit), N''Teclados, mouses, monitores e headsets.'', N''Periféricos''),
    (3, CAST(1 AS bit), N''Cadeiras ergonômicas, mesas e suprimentos.'', N''Escritório'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Ativo', N'Descricao', N'Nome') AND [object_id] = OBJECT_ID(N'[Categorias]'))
        SET IDENTITY_INSERT [Categorias] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204010853_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DataCriacao', N'Email', N'Nome', N'Role', N'SenhaHash') AND [object_id] = OBJECT_ID(N'[Usuarios]'))
        SET IDENTITY_INSERT [Usuarios] ON;
    EXEC(N'INSERT INTO [Usuarios] ([Id], [DataCriacao], [Email], [Nome], [Role], [SenhaHash])
    VALUES (1, ''2026-01-01T00:00:00.0000000Z'', N''admin@gestaoprodutos.com'', N''Administrador'', N''Admin'', N''U2VlZEFkbWluU2FsdDAwMQ==.j/7e+Db9gaZj3b4J+xnJVgOeCtqnKlfhZFeQ3860PAE=''),
    (2, ''2026-01-01T00:00:00.0000000Z'', N''user@gestaoprodutos.com'', N''Usuário Padrão'', N''User'', N''U2VlZFVzZXJTYWx0MDAwMg==.HVm3Vi1I1sXiPLsmdrgthCtcaFHBWD4HnJQARSpz6Nw='')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DataCriacao', N'Email', N'Nome', N'Role', N'SenhaHash') AND [object_id] = OBJECT_ID(N'[Usuarios]'))
        SET IDENTITY_INSERT [Usuarios] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204010853_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CategoriaId', N'DataCadastro', N'Descricao', N'Nome', N'Preco', N'QuantidadeEstoque') AND [object_id] = OBJECT_ID(N'[Produtos]'))
        SET IDENTITY_INSERT [Produtos] ON;
    EXEC(N'INSERT INTO [Produtos] ([Id], [CategoriaId], [DataCadastro], [Descricao], [Nome], [Preco], [QuantidadeEstoque])
    VALUES (1, 1, ''2026-01-01T00:00:00.0000000Z'', N''Notebook corporativo 16GB RAM SSD 512GB.'', N''Notebook Pro 15'', 5499.9, 12),
    (2, 2, ''2026-01-01T00:00:00.0000000Z'', N''Teclado mecânico ABNT2 switch brown.'', N''Teclado Mecânico RGB'', 349.5, 30)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CategoriaId', N'DataCadastro', N'Descricao', N'Nome', N'Preco', N'QuantidadeEstoque') AND [object_id] = OBJECT_ID(N'[Produtos]'))
        SET IDENTITY_INSERT [Produtos] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204010853_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Produtos_CategoriaId] ON [Produtos] ([CategoriaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204010853_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_Email] ON [Usuarios] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204010853_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204010853_InitialCreate', N'8.0.11');
END;
GO

COMMIT;
GO

