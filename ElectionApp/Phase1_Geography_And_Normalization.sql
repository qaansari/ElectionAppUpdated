BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    ALTER TABLE [ElectionTemplates] ADD [ElectionID] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    ALTER TABLE [Constituencies] ADD [CityID] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE TABLE [CandidateConstituencyItems] (
        [CandidateConstituencyItemID] int NOT NULL IDENTITY,
        [CandidateConstituencyID] int NOT NULL,
        [CandidateID] int NOT NULL,
        CONSTRAINT [PK_CandidateConstituencyItems] PRIMARY KEY ([CandidateConstituencyItemID]),
        CONSTRAINT [FK_CandidateConstituencyItems_CandidateConstituenciesMappings_CandidateConstituencyID] FOREIGN KEY ([CandidateConstituencyID]) REFERENCES [CandidateConstituenciesMappings] ([CandidateConstituencyID]),
        CONSTRAINT [FK_CandidateConstituencyItems_Candidates_CandidateID] FOREIGN KEY ([CandidateID]) REFERENCES [Candidates] ([CandidateID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE TABLE [Countries] (
        [CountryID] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [UrduName] nvarchar(max) NULL,
        [IsoCode] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedDateTime] datetime2 NOT NULL,
        [UpdatedDateTime] datetime2 NULL,
        [DeletedDateTime] datetime2 NULL,
        [CreatedByUserID] int NOT NULL,
        [UpdatedByUserID] int NULL,
        [DeletedByUserID] int NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Countries] PRIMARY KEY ([CountryID]),
        CONSTRAINT [FK_Countries_Users_CreatedByUserID] FOREIGN KEY ([CreatedByUserID]) REFERENCES [Users] ([UserID]),
        CONSTRAINT [FK_Countries_Users_DeletedByUserID] FOREIGN KEY ([DeletedByUserID]) REFERENCES [Users] ([UserID]),
        CONSTRAINT [FK_Countries_Users_UpdatedByUserID] FOREIGN KEY ([UpdatedByUserID]) REFERENCES [Users] ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE TABLE [ElectionTemplateCandidates] (
        [ElectionTemplateCandidateID] int NOT NULL IDENTITY,
        [ElectionTemplateID] int NOT NULL,
        [CandidateID] int NOT NULL,
        CONSTRAINT [PK_ElectionTemplateCandidates] PRIMARY KEY ([ElectionTemplateCandidateID]),
        CONSTRAINT [FK_ElectionTemplateCandidates_Candidates_CandidateID] FOREIGN KEY ([CandidateID]) REFERENCES [Candidates] ([CandidateID]),
        CONSTRAINT [FK_ElectionTemplateCandidates_ElectionTemplates_ElectionTemplateID] FOREIGN KEY ([ElectionTemplateID]) REFERENCES [ElectionTemplates] ([ElectionTemplateID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE TABLE [Elections] (
        [ElectionID] int NOT NULL IDENTITY,
        [CountryID] int NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [UrduTitle] nvarchar(max) NULL,
        [ElectionDate] datetime2 NOT NULL,
        [IsCurrent] bit NOT NULL,
        [CreatedDateTime] datetime2 NOT NULL,
        [UpdatedDateTime] datetime2 NULL,
        [DeletedDateTime] datetime2 NULL,
        [CreatedByUserID] int NOT NULL,
        [UpdatedByUserID] int NULL,
        [DeletedByUserID] int NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Elections] PRIMARY KEY ([ElectionID]),
        CONSTRAINT [FK_Elections_Countries_CountryID] FOREIGN KEY ([CountryID]) REFERENCES [Countries] ([CountryID]),
        CONSTRAINT [FK_Elections_Users_CreatedByUserID] FOREIGN KEY ([CreatedByUserID]) REFERENCES [Users] ([UserID]),
        CONSTRAINT [FK_Elections_Users_DeletedByUserID] FOREIGN KEY ([DeletedByUserID]) REFERENCES [Users] ([UserID]),
        CONSTRAINT [FK_Elections_Users_UpdatedByUserID] FOREIGN KEY ([UpdatedByUserID]) REFERENCES [Users] ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE TABLE [ProvinceStates] (
        [ProvinceStateID] int NOT NULL IDENTITY,
        [CountryID] int NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [UrduName] nvarchar(max) NULL,
        [ShortCode] nvarchar(max) NULL,
        [CreatedDateTime] datetime2 NOT NULL,
        [UpdatedDateTime] datetime2 NULL,
        [DeletedDateTime] datetime2 NULL,
        [CreatedByUserID] int NOT NULL,
        [UpdatedByUserID] int NULL,
        [DeletedByUserID] int NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_ProvinceStates] PRIMARY KEY ([ProvinceStateID]),
        CONSTRAINT [FK_ProvinceStates_Countries_CountryID] FOREIGN KEY ([CountryID]) REFERENCES [Countries] ([CountryID]),
        CONSTRAINT [FK_ProvinceStates_Users_CreatedByUserID] FOREIGN KEY ([CreatedByUserID]) REFERENCES [Users] ([UserID]),
        CONSTRAINT [FK_ProvinceStates_Users_DeletedByUserID] FOREIGN KEY ([DeletedByUserID]) REFERENCES [Users] ([UserID]),
        CONSTRAINT [FK_ProvinceStates_Users_UpdatedByUserID] FOREIGN KEY ([UpdatedByUserID]) REFERENCES [Users] ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE TABLE [Cities] (
        [CityID] int NOT NULL IDENTITY,
        [CountryID] int NOT NULL,
        [ProvinceStateID] int NULL,
        [Name] nvarchar(max) NOT NULL,
        [UrduName] nvarchar(max) NULL,
        [CreatedDateTime] datetime2 NOT NULL,
        [UpdatedDateTime] datetime2 NULL,
        [DeletedDateTime] datetime2 NULL,
        [CreatedByUserID] int NOT NULL,
        [UpdatedByUserID] int NULL,
        [DeletedByUserID] int NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Cities] PRIMARY KEY ([CityID]),
        CONSTRAINT [FK_Cities_Countries_CountryID] FOREIGN KEY ([CountryID]) REFERENCES [Countries] ([CountryID]),
        CONSTRAINT [FK_Cities_ProvinceStates_ProvinceStateID] FOREIGN KEY ([ProvinceStateID]) REFERENCES [ProvinceStates] ([ProvinceStateID]),
        CONSTRAINT [FK_Cities_Users_CreatedByUserID] FOREIGN KEY ([CreatedByUserID]) REFERENCES [Users] ([UserID]),
        CONSTRAINT [FK_Cities_Users_DeletedByUserID] FOREIGN KEY ([DeletedByUserID]) REFERENCES [Users] ([UserID]),
        CONSTRAINT [FK_Cities_Users_UpdatedByUserID] FOREIGN KEY ([UpdatedByUserID]) REFERENCES [Users] ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CountryID', N'CreatedByUserID', N'CreatedDateTime', N'DeletedByUserID', N'DeletedDateTime', N'IsActive', N'IsDeleted', N'IsoCode', N'Name', N'UpdatedByUserID', N'UpdatedDateTime', N'UrduName') AND [object_id] = OBJECT_ID(N'[Countries]'))
        SET IDENTITY_INSERT [Countries] ON;
    EXEC(N'INSERT INTO [Countries] ([CountryID], [CreatedByUserID], [CreatedDateTime], [DeletedByUserID], [DeletedDateTime], [IsActive], [IsDeleted], [IsoCode], [Name], [UpdatedByUserID], [UpdatedDateTime], [UrduName])
    VALUES (1, 1, ''2024-01-01T00:00:00.0000000Z'', NULL, NULL, CAST(1 AS bit), CAST(0 AS bit), N''PK'', N''Pakistan'', NULL, NULL, N''پاکستان'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CountryID', N'CreatedByUserID', N'CreatedDateTime', N'DeletedByUserID', N'DeletedDateTime', N'IsActive', N'IsDeleted', N'IsoCode', N'Name', N'UpdatedByUserID', N'UpdatedDateTime', N'UrduName') AND [object_id] = OBJECT_ID(N'[Countries]'))
        SET IDENTITY_INSERT [Countries] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [CreatedDateTime] = ''2026-12-02T13:27:46.8866650Z''
    WHERE [RoleID] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [CreatedDateTime] = ''2026-12-02T13:27:46.8867190Z''
    WHERE [RoleID] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [CreatedDateTime] = ''2026-12-02T13:27:46.9669552Z''
    WHERE [UserID] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CityID', N'CountryID', N'CreatedByUserID', N'CreatedDateTime', N'DeletedByUserID', N'DeletedDateTime', N'IsDeleted', N'Name', N'ProvinceStateID', N'UpdatedByUserID', N'UpdatedDateTime', N'UrduName') AND [object_id] = OBJECT_ID(N'[Cities]'))
        SET IDENTITY_INSERT [Cities] ON;
    EXEC(N'INSERT INTO [Cities] ([CityID], [CountryID], [CreatedByUserID], [CreatedDateTime], [DeletedByUserID], [DeletedDateTime], [IsDeleted], [Name], [ProvinceStateID], [UpdatedByUserID], [UpdatedDateTime], [UrduName])
    VALUES (1, 1, 1, ''2024-01-01T00:00:00.0000000Z'', NULL, NULL, CAST(0 AS bit), N''General / Unassigned'', NULL, NULL, NULL, N''عمومی'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CityID', N'CountryID', N'CreatedByUserID', N'CreatedDateTime', N'DeletedByUserID', N'DeletedDateTime', N'IsDeleted', N'Name', N'ProvinceStateID', N'UpdatedByUserID', N'UpdatedDateTime', N'UrduName') AND [object_id] = OBJECT_ID(N'[Cities]'))
        SET IDENTITY_INSERT [Cities] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ElectionID', N'CountryID', N'CreatedByUserID', N'CreatedDateTime', N'DeletedByUserID', N'DeletedDateTime', N'ElectionDate', N'IsCurrent', N'IsDeleted', N'Title', N'UpdatedByUserID', N'UpdatedDateTime', N'UrduTitle') AND [object_id] = OBJECT_ID(N'[Elections]'))
        SET IDENTITY_INSERT [Elections] ON;
    EXEC(N'INSERT INTO [Elections] ([ElectionID], [CountryID], [CreatedByUserID], [CreatedDateTime], [DeletedByUserID], [DeletedDateTime], [ElectionDate], [IsCurrent], [IsDeleted], [Title], [UpdatedByUserID], [UpdatedDateTime], [UrduTitle])
    VALUES (1, 1, 1, ''2024-01-01T00:00:00.0000000Z'', NULL, NULL, ''2024-02-08T00:00:00.0000000'', CAST(1 AS bit), CAST(0 AS bit), N''General Election 2024'', NULL, NULL, N''عام انتخابات 2024'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ElectionID', N'CountryID', N'CreatedByUserID', N'CreatedDateTime', N'DeletedByUserID', N'DeletedDateTime', N'ElectionDate', N'IsCurrent', N'IsDeleted', N'Title', N'UpdatedByUserID', N'UpdatedDateTime', N'UrduTitle') AND [object_id] = OBJECT_ID(N'[Elections]'))
        SET IDENTITY_INSERT [Elections] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProvinceStateID', N'CountryID', N'CreatedByUserID', N'CreatedDateTime', N'DeletedByUserID', N'DeletedDateTime', N'IsDeleted', N'Name', N'ShortCode', N'UpdatedByUserID', N'UpdatedDateTime', N'UrduName') AND [object_id] = OBJECT_ID(N'[ProvinceStates]'))
        SET IDENTITY_INSERT [ProvinceStates] ON;
    EXEC(N'INSERT INTO [ProvinceStates] ([ProvinceStateID], [CountryID], [CreatedByUserID], [CreatedDateTime], [DeletedByUserID], [DeletedDateTime], [IsDeleted], [Name], [ShortCode], [UpdatedByUserID], [UpdatedDateTime], [UrduName])
    VALUES (1, 1, 1, ''2024-01-01T00:00:00.0000000Z'', NULL, NULL, CAST(0 AS bit), N''Punjab'', N''PB'', NULL, NULL, N''پنجاب''),
    (2, 1, 1, ''2024-01-01T00:00:00.0000000Z'', NULL, NULL, CAST(0 AS bit), N''Sindh'', N''SD'', NULL, NULL, N''سندھ''),
    (3, 1, 1, ''2024-01-01T00:00:00.0000000Z'', NULL, NULL, CAST(0 AS bit), N''Khyber Pakhtunkhwa'', N''KP'', NULL, NULL, N''خیبر پختونخوا''),
    (4, 1, 1, ''2024-01-01T00:00:00.0000000Z'', NULL, NULL, CAST(0 AS bit), N''Balochistan'', N''BA'', NULL, NULL, N''بلوچستان''),
    (5, 1, 1, ''2024-01-01T00:00:00.0000000Z'', NULL, NULL, CAST(0 AS bit), N''Islamabad Capital Territory'', N''ICT'', NULL, NULL, N''اسلام آباد'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProvinceStateID', N'CountryID', N'CreatedByUserID', N'CreatedDateTime', N'DeletedByUserID', N'DeletedDateTime', N'IsDeleted', N'Name', N'ShortCode', N'UpdatedByUserID', N'UpdatedDateTime', N'UrduName') AND [object_id] = OBJECT_ID(N'[ProvinceStates]'))
        SET IDENTITY_INSERT [ProvinceStates] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_ElectionTemplates_ElectionID] ON [ElectionTemplates] ([ElectionID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Constituencies_CityID] ON [Constituencies] ([CityID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CandidateConstituencyItems_CandidateConstituencyID_CandidateID] ON [CandidateConstituencyItems] ([CandidateConstituencyID], [CandidateID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_CandidateConstituencyItems_CandidateID] ON [CandidateConstituencyItems] ([CandidateID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Cities_CountryID] ON [Cities] ([CountryID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Cities_CreatedByUserID] ON [Cities] ([CreatedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Cities_DeletedByUserID] ON [Cities] ([DeletedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Cities_ProvinceStateID] ON [Cities] ([ProvinceStateID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Cities_UpdatedByUserID] ON [Cities] ([UpdatedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Countries_CreatedByUserID] ON [Countries] ([CreatedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Countries_DeletedByUserID] ON [Countries] ([DeletedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Countries_UpdatedByUserID] ON [Countries] ([UpdatedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Elections_CountryID] ON [Elections] ([CountryID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Elections_CreatedByUserID] ON [Elections] ([CreatedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Elections_DeletedByUserID] ON [Elections] ([DeletedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_Elections_UpdatedByUserID] ON [Elections] ([UpdatedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_ElectionTemplateCandidates_CandidateID] ON [ElectionTemplateCandidates] ([CandidateID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ElectionTemplateCandidates_ElectionTemplateID_CandidateID] ON [ElectionTemplateCandidates] ([ElectionTemplateID], [CandidateID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_ProvinceStates_CountryID] ON [ProvinceStates] ([CountryID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_ProvinceStates_CreatedByUserID] ON [ProvinceStates] ([CreatedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_ProvinceStates_DeletedByUserID] ON [ProvinceStates] ([DeletedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    CREATE INDEX [IX_ProvinceStates_UpdatedByUserID] ON [ProvinceStates] ([UpdatedByUserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    ALTER TABLE [Constituencies] ADD CONSTRAINT [FK_Constituencies_Cities_CityID] FOREIGN KEY ([CityID]) REFERENCES [Cities] ([CityID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    ALTER TABLE [ElectionTemplates] ADD CONSTRAINT [FK_ElectionTemplates_Elections_ElectionID] FOREIGN KEY ([ElectionID]) REFERENCES [Elections] ([ElectionID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    EXEC(N'UPDATE Constituencies SET CityID = 1 WHERE CityID IS NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    EXEC(N'UPDATE ElectionTemplates SET ElectionID = 1 WHERE ElectionID IS NULL;');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN

                    INSERT INTO CandidateConstituencyItems (CandidateConstituencyID, CandidateID)
                    SELECT DISTINCT cc.CandidateConstituencyID, TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
                    FROM CandidateConstituenciesMappings cc
                    CROSS APPLY STRING_SPLIT(cc.CandidatesIDs, ',') s
                    INNER JOIN Candidates c ON c.CandidateID = TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
                    WHERE cc.IsDeleted = 0 AND TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) IS NOT NULL;
                
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN

                    INSERT INTO ElectionTemplateCandidates (ElectionTemplateID, CandidateID)
                    SELECT DISTINCT et.ElectionTemplateID, TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
                    FROM ElectionTemplates et
                    CROSS APPLY STRING_SPLIT(et.CandidatesIDs, ',') s
                    INNER JOIN Candidates c ON c.CandidateID = TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
                    WHERE et.IsDeleted = 0 AND TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) IS NOT NULL;
                
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202132749_Phase1_Geography_And_Normalization'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202132749_Phase1_Geography_And_Normalization', N'10.0.15');
END;

COMMIT;
GO

