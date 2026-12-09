-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================

CREATE PROCEDURE PRC_CONFIRMER_DEPOSE 
    (@idDemande int, @idUtilisateurCariste int, @idPalette int)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @idProduit INT;

    -- La demande doit exister et être encore en attente
    -- On récupère l'id du produit correspondant à la demande
    SELECT @idProduit = idProduit
    FROM DEMANDE_PALETTE
    WHERE idDemande = @idDemande AND idStatut = 5;

    IF @idProduit IS NULL
    BEGIN
        RAISERROR('Cette demande n''est plus en attente.', 16, 1);
        RETURN;
    END

    -- On vérifie que la palette sélectionnée est toujours disponible
    -- Ca peut arriver dans le cas où un cariste sélectionne une palette mais qu'un 
    -- autre cariste choisit la même et appuie avant sur Confirmer
    IF NOT EXISTS
    (
        -- On vérifie simplement qu'il y ait au moins un résultat
        SELECT 1 FROM PALETTE
        WHERE idPalette = @idPalette
          AND idProduit = @idProduit
          AND idStatut = 7
          AND quantiteRestante > 0
          AND idEmplacement IS NOT NULL
    )
    BEGIN
        RAISERROR('La palette sélectionnée n''est plus disponible.', 16, 1);
        RETURN;
    END

    -- Mise à jour de la demande
    UPDATE DEMANDE_PALETTE
    SET idPalette = @idPalette,
        idUtilisateurCariste = @idUtilisateurCariste,
        dateTraitement = GETDATE(),
        idStatut = 6
    WHERE idDemande = @idDemande;
END

GO
