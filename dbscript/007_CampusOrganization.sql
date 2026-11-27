BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126111319_CampusOrganization'
)
BEGIN
    CREATE TABLE [dbo].[tb_campus_units] (
        [Id] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [ParentId] uniqueidentifier NULL,
        [Kind] nvarchar(12) NOT NULL,
        [Name] nvarchar(120) NOT NULL,
        [UniqueKey] nvarchar(120) NOT NULL,
        [Code] nvarchar(32) NULL,
        [Location] nvarchar(200) NULL,
        [Head] nvarchar(120) NULL,
        [StaffCategory] nvarchar(80) NULL,
        [IsActive] bit NOT NULL,
        [CreatedOn] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [ModifiedOn] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_tb_campus_units] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_tb_campus_units_CompanyId_Id] UNIQUE ([CompanyId], [Id]),
        CONSTRAINT [FK_tb_campus_units_tb_campus_units_CompanyId_ParentId] FOREIGN KEY ([CompanyId], [ParentId]) REFERENCES [dbo].[tb_campus_units] ([CompanyId], [Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tb_campus_units_tb_companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[tb_companies] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126111319_CampusOrganization'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_tb_campus_units_CompanyId_ParentId_UniqueKey] ON [dbo].[tb_campus_units] ([CompanyId], [ParentId], [UniqueKey]) WHERE [ParentId] IS NOT NULL AND [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126111319_CampusOrganization'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_tb_campus_units_CompanyId_UniqueKey] ON [dbo].[tb_campus_units] ([CompanyId], [UniqueKey]) WHERE [ParentId] IS NULL AND [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126111319_CampusOrganization'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126111319_CampusOrganization', N'10.0.14');
END;

COMMIT;
GO

