BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127044115_StudentDirectory'
)
BEGIN
    CREATE TABLE [dbo].[tb_students] (
        [Id] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [AdmissionNumber] nvarchar(50) NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Programme] nvarchar(120) NOT NULL,
        [Semester] int NOT NULL,
        [Section] nvarchar(32) NOT NULL,
        [Admitted] date NOT NULL,
        [Blood] nvarchar(8) NOT NULL,
        [Residence] nvarchar(120) NOT NULL,
        [Fees] nvarchar(16) NOT NULL,
        [Mentor] nvarchar(150) NOT NULL,
        [Status] nvarchar(24) NOT NULL,
        [Revision] uniqueidentifier NOT NULL,
        [CreatedOn] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [ModifiedOn] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_tb_students] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tb_students_tb_companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[tb_companies] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127044115_StudentDirectory'
)
BEGIN
    CREATE UNIQUE INDEX [IX_tb_students_CompanyId_AdmissionNumber] ON [dbo].[tb_students] ([CompanyId], [AdmissionNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127044115_StudentDirectory'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127044115_StudentDirectory', N'10.0.14');
END;

COMMIT;
GO

