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
CREATE TRIGGER TRG_CONTENIR_MAJ_BON
ON CONTENIR
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Le bon passe « En cours » dès qu'une quantité est préparée
    UPDATE BON_PREPARATION
    SET dateDebut = GETDATE(), idStatut = 2
    WHERE dateDebut IS NULL
      AND idBon IN (SELECT idBon FROM inserted WHERE quantitePreparee > 0);

    -- Le bon passe « Terminé » quand toutes ses lignes sont complètes
    UPDATE BON_PREPARATION
    SET dateFin = GETDATE(), idStatut = 3
    WHERE dateFin IS NULL
      AND idBon IN (SELECT idBon FROM inserted)
      AND idBon NOT IN (SELECT idBon FROM CONTENIR
                        WHERE quantitePreparee < quantiteDemandee);
END
GO
