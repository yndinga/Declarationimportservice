SET XACT_ABORT ON;

BEGIN TRY
BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106085945_AddDiModeSecondaire'
)
BEGIN
    ALTER TABLE [Dossiers] ADD [Multimodal] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106085945_AddDiModeSecondaire'
)
BEGIN
    EXEC(N'UPDATE [Dossiers] SET [Multimodal] = 1 WHERE UPPER(LTRIM(RTRIM([ModeDeTransport]))) = ''MM''');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106085945_AddDiModeSecondaire'
)
BEGIN
    CREATE TABLE [DiModeSecondaire] (
        [DossierId] uniqueidentifier NOT NULL,
        [CodeModeTransport] nvarchar(3) NOT NULL,
        CONSTRAINT [PK_DiModeSecondaire] PRIMARY KEY ([DossierId]),
        CONSTRAINT [FK_DiModeSecondaire_Dossiers_DossierId] FOREIGN KEY ([DossierId]) REFERENCES [Dossiers] ([ID]) ON DELETE CASCADE,
        CONSTRAINT [FK_DiModeSecondaire_ModeDeTransports_CodeModeTransport] FOREIGN KEY ([CodeModeTransport]) REFERENCES [ModeDeTransports] ([Code]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106085945_AddDiModeSecondaire'
)
BEGIN
    CREATE INDEX [IX_DiModeSecondaire_CodeModeTransport] ON [DiModeSecondaire] ([CodeModeTransport]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106085945_AddDiModeSecondaire'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261106085945_AddDiModeSecondaire', N'10.0.8');
END;

COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
GO

