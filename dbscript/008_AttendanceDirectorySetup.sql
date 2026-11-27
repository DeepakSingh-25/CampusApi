BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [DirectoryView] nvarchar(4) NOT NULL DEFAULT N'Grid';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [EmployeeIdPrefix] nvarchar(16) NOT NULL DEFAULT N'EMP';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [FacultyIdPrefix] nvarchar(16) NOT NULL DEFAULT N'FAC';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [GraceMinutes] int NOT NULL DEFAULT 10;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [StudentIdPrefix] nvarchar(16) NOT NULL DEFAULT N'STU';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [WorkingDayEnd] nvarchar(5) NOT NULL DEFAULT N'15:45';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    ALTER TABLE [dbo].[tb_companies] ADD [WorkingDayStart] nvarchar(5) NOT NULL DEFAULT N'09:00';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    CREATE TABLE [dbo].[tb_campus_catalog_status] (
        [Id] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [EntryKey] nvarchar(80) NOT NULL,
        [Active] bit NOT NULL,
        [CreatedOn] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [ModifiedOn] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_tb_campus_catalog_status] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tb_campus_catalog_status_tb_companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[tb_companies] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    CREATE UNIQUE INDEX [IX_tb_campus_catalog_status_CompanyId_EntryKey] ON [dbo].[tb_campus_catalog_status] ([CompanyId], [EntryKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126131312_AttendanceDirectorySetup'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126131312_AttendanceDirectorySetup', N'10.0.14');
END;

COMMIT;
GO

