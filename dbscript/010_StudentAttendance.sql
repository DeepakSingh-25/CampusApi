BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050410_StudentAttendance'
)
BEGIN
    CREATE TABLE [dbo].[tb_attendance_codes] (
        [Id] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NULL,
        [Code] nvarchar(12) NOT NULL,
        [Meaning] nvarchar(100) NOT NULL,
        [Credit] decimal(3,2) NOT NULL,
        [Category] nvarchar(16) NOT NULL,
        CONSTRAINT [PK_tb_attendance_codes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_tb_attendance_codes_tb_companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[tb_companies] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050410_StudentAttendance'
)
BEGIN
    CREATE TABLE [dbo].[tb_student_attendance_months] (
        [CompanyId] uniqueidentifier NOT NULL,
        [Month] date NOT NULL,
        [Revision] uniqueidentifier NOT NULL,
        [Locked] bit NOT NULL,
        CONSTRAINT [PK_tb_student_attendance_months] PRIMARY KEY ([CompanyId], [Month]),
        CONSTRAINT [FK_tb_student_attendance_months_tb_companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[tb_companies] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050410_StudentAttendance'
)
BEGIN
    CREATE TABLE [dbo].[tb_student_attendance_marks] (
        [StudentId] uniqueidentifier NOT NULL,
        [Day] date NOT NULL,
        [CodeId] uniqueidentifier NOT NULL,
        [RecordedBy] uniqueidentifier NOT NULL,
        [RecordedOn] datetime2 NOT NULL,
        CONSTRAINT [PK_tb_student_attendance_marks] PRIMARY KEY ([StudentId], [Day]),
        CONSTRAINT [FK_tb_student_attendance_marks_tb_attendance_codes_CodeId] FOREIGN KEY ([CodeId]) REFERENCES [dbo].[tb_attendance_codes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_tb_student_attendance_marks_tb_students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [dbo].[tb_students] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050410_StudentAttendance'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'Code', N'CompanyId', N'Credit', N'Meaning') AND [object_id] = OBJECT_ID(N'[dbo].[tb_attendance_codes]'))
        SET IDENTITY_INSERT [dbo].[tb_attendance_codes] ON;
    EXEC(N'INSERT INTO [dbo].[tb_attendance_codes] ([Id], [Category], [Code], [CompanyId], [Credit], [Meaning])
    VALUES (''e20bc0de-0000-4000-8000-000000000001'', N''Working'', N''PR'', NULL, 1.0, N''Present''),
    (''e20bc0de-0000-4000-8000-000000000002'', N''Absence'', N''AB'', NULL, 0.0, N''Absent''),
    (''e20bc0de-0000-4000-8000-000000000003'', N''Leave'', N''LV'', NULL, 0.0, N''Leave''),
    (''e20bc0de-0000-4000-8000-000000000004'', N''Leave'', N''SL'', NULL, 0.0, N''Sick leave''),
    (''e20bc0de-0000-4000-8000-000000000005'', N''Leave'', N''CL'', NULL, 0.0, N''Casual leave''),
    (''e20bc0de-0000-4000-8000-000000000006'', N''Leave'', N''ML'', NULL, 0.0, N''Medical leave''),
    (''e20bc0de-0000-4000-8000-000000000007'', N''Working'', N''HD'', NULL, 0.5, N''Half day''),
    (''e20bc0de-0000-4000-8000-000000000008'', N''Working'', N''LT'', NULL, 1.0, N''Late''),
    (''e20bc0de-0000-4000-8000-000000000009'', N''Working'', N''EE'', NULL, 1.0, N''Early exit''),
    (''e20bc0de-0000-4000-8000-000000000010'', N''Working'', N''SP'', NULL, 1.0, N''Sports''),
    (''e20bc0de-0000-4000-8000-000000000011'', N''Working'', N''FT'', NULL, 1.0, N''Field trip''),
    (''e20bc0de-0000-4000-8000-000000000012'', N''Working'', N''OD'', NULL, 1.0, N''On duty''),
    (''e20bc0de-0000-4000-8000-000000000013'', N''Non-working'', N''WO'', NULL, 0.0, N''Week off''),
    (''e20bc0de-0000-4000-8000-000000000014'', N''Non-working'', N''PH'', NULL, 0.0, N''Public holiday''),
    (''e20bc0de-0000-4000-8000-000000000015'', N''Non-working'', N''HO'', NULL, 0.0, N''Holiday''),
    (''e20bc0de-0000-4000-8000-000000000016'', N''Absence'', N''UA'', NULL, 0.0, N''Unauthorised absence'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'Code', N'CompanyId', N'Credit', N'Meaning') AND [object_id] = OBJECT_ID(N'[dbo].[tb_attendance_codes]'))
        SET IDENTITY_INSERT [dbo].[tb_attendance_codes] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050410_StudentAttendance'
)
BEGIN
    CREATE UNIQUE INDEX [IX_tb_attendance_codes_CompanyId_Code] ON [dbo].[tb_attendance_codes] ([CompanyId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050410_StudentAttendance'
)
BEGIN
    CREATE INDEX [IX_tb_student_attendance_marks_CodeId] ON [dbo].[tb_student_attendance_marks] ([CodeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050410_StudentAttendance'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127050410_StudentAttendance', N'10.0.14');
END;

COMMIT;
GO

