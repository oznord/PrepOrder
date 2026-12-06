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
-- Description:	
-- =============================================

-- Lorsque le signalement signale un produit "Manquant", on fait automatique une demande de palette
-- et on vérifie qu'une demande poru le même produit n'existe pas déjà
CREATE TRIGGER TRG_SIGNALEMENT_DEMANDE_PALETTE
ON SIGNALEMENT
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DEMANDE_PALETTE (dateDemande, idUtilisateurDemandeur, idProduit, idStatut)
    SELECT GETDATE(), i.idUtilisateur, i.idProduit, 5
    FROM inserted i
    WHERE i.typeProbleme = N'Manquant'
      AND NOT EXISTS (SELECT 1 FROM DEMANDE_PALETTE d
                      WHERE d.idProduit = i.idProduit AND d.idStatut = 5)
END
GO
