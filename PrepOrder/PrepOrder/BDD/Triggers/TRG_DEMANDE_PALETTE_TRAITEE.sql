-- ================================================
-- Template generated from Template Explorer using:
-- Create Trigger (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- See additional Create Trigger templates for more
-- examples of different Trigger statements.
--
-- This block of comments will not be included in
-- the definition of the function.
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
CREATE TRIGGER TRG_DEMANDE_PALETTE_TRAITEE
   ON DEMANDE_PALETTE
   AFTER UPDATE
AS 
BEGIN
    SET NOCOUNT ON;

    -- 1) Mettre la palette en picking et modifier son emplacement
    UPDATE PALETTE
    SET idStatut = 9,
        idEmplacement = (
            SELECT idEmplacement FROM PRODUIT
            WHERE PRODUIT.idProduit = PALETTE.idProduit
        )
    WHERE idPalette IN
    (
        SELECT i.idPalette FROM inserted i
        -- on lie les tables inserted et deleted pour pouvoir comparer les valeurs
        -- on cible la palette qui vient de changer de statut pour modifier les valeurs de la bonne palette
        INNER JOIN deleted d ON i.idDemande = d.idDemande
        WHERE d.idStatut = 5 AND i.idStatut = 6
    );

    -- 2) Augmenter le stock de picking du produit
    UPDATE PRODUIT
    SET stockPicking +=
    (
        -- On utilise SUM au cas où plusieurs demande seraient réalisées au même moment pour faire la somme totale des quantités
        SELECT SUM(p.quantiteRestante)
        FROM inserted i
        INNER JOIN deleted d ON i.idDemande = d.idDemande
        INNER JOIN PALETTE p ON p.idPalette = i.idPalette
        -- on cible la palette ET le produit qui viennent de changer de statut pour modifier la quantité du bon produit
        WHERE d.idStatut = 5 
          AND i.idStatut = 6
          AND i.idProduit = PRODUIT.idProduit
    )
    WHERE idProduit IN
    (
        -- on cible le produit qui vient de changer de statut pour modifier les valeurs du bon produit
        SELECT i.idProduit FROM inserted i
        INNER JOIN deleted d ON i.idDemande = d.idDemande
        WHERE d.idStatut = 5 AND i.idStatut = 6
    );

END
GO
