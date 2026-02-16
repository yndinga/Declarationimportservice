-- =====================================================
-- Procédure stockée : Route les dossiers soumis vers VisaDossiers
-- en se basant sur RoutageVisas (position tarifaire + montant transaction).
-- À appeler lorsque le dossier passe à l'état "soumis".
--
-- Logique : Pour chaque Commande du dossier, on récupère le montant (ValeurFCFA)
--           et la position tarifaire (première ligne). On cherche une règle
--           RoutageVisa où position et montant matchent → création VisaDossier.
--
-- Partenaire : ID stocké tel quel. Les détails (nom, organisation) sont gérés
--              par un microservice Partenaires externe.
-- =====================================================

CREATE OR ALTER PROCEDURE [dbo].[usp_RoutageDossierVersVisa]
    @DossierId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Montant BIGINT;
    DECLARE @PositionTarifaire NVARCHAR(50);
    DECLARE @PartenaireCode NVARCHAR(50);
    DECLARE @CodeEtat NVARCHAR(50);

    -- Curseur : pour chaque commande du dossier
    DECLARE cmd_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT 
            ISNULL(CAST(c.ValeurFCFA AS BIGINT), 0),
            (SELECT TOP 1 CAST(l.PositionTarifaire AS NVARCHAR(50))
             FROM LignesCommandes l
             WHERE l.CommandeId = c.ID
             ORDER BY l.NoLigne)
        FROM Commandes c
        WHERE c.DossierId = @DossierId;

    OPEN cmd_cursor;

    DECLARE @MontantCur DECIMAL(18,5);
    DECLARE @PosCur NVARCHAR(50);

    FETCH NEXT FROM cmd_cursor INTO @MontantCur, @PosCur;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @Montant = ISNULL(CAST(@MontantCur AS BIGINT), 0);
        SET @PositionTarifaire = @PosCur;
        SET @PartenaireCode = NULL;

        -- Trouver la règle RoutageVisa correspondante :
        -- - Position tarifaire : égalité ou préfixe (pour grouper par chapitre)
        -- - Montant : entre ValeurMin et ValeurMax
        SELECT TOP 1 @PartenaireCode = rv.Partenaire, @CodeEtat = rv.CodeEtat
        FROM RoutageVisas rv
        WHERE rv.Actif = 1
          AND (rv.PositionTarifaire IS NULL OR rv.PositionTarifaire = '' 
               OR rv.PositionTarifaire = @PositionTarifaire
               OR @PositionTarifaire LIKE rv.PositionTarifaire + '%')
          AND (rv.ValeurMin IS NULL OR @Montant >= rv.ValeurMin)
          AND (rv.ValeurMax IS NULL OR @Montant <= rv.ValeurMax)
        ORDER BY rv.Id;

        IF @PartenaireCode IS NOT NULL
        BEGIN
            -- Partenaire = Code pour le microservice Partenaires (Organisation résolue côté API)
            INSERT INTO VisaDossiers (ID, DossierId, Partenaire, Organisation, VisaOK, Message, Timestamp, CreerLe, ModifierLe, CreerPar, ModifierPar)
            VALUES (
                NEWID(),
                @DossierId,
                @PartenaireCode,
                NULL,
                0,
                N'Routé automatiquement (position: ' + ISNULL(@PositionTarifaire, '') + N', montant: ' + CAST(@Montant AS NVARCHAR(20)) + N')',
                GETUTCDATE(),
                GETUTCDATE(),
                GETUTCDATE(),
                'usp_RoutageDossierVersVisa',
                'usp_RoutageDossierVersVisa'
            );
        END;

        FETCH NEXT FROM cmd_cursor INTO @MontantCur, @PosCur;
    END;

    CLOSE cmd_cursor;
    DEALLOCATE cmd_cursor;
END;
GO
