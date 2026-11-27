BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126102212_CampusProfile'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[tb_companies]') AND [c].[name] = N'Phone');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [dbo].[tb_companies] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [dbo].[tb_companies] ALTER COLUMN [Phone] nvarchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126102212_CampusProfile'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [DefaultCurrency] nvarchar(3) NOT NULL DEFAULT N'INR';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126102212_CampusProfile'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [FinancialYearStart] nvarchar(9) NOT NULL DEFAULT N'April';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126102212_CampusProfile'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [RegisteredAddress] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126102212_CampusProfile'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126102212_CampusProfile', N'10.0.14');
END;

COMMIT;
GO

