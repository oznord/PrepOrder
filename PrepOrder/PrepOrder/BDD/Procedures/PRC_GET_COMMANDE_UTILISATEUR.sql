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
CREATE PROCEDURE PRC_GET_COMMANDE_UTILISATEUR (@idUtilisateur INT)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.idCommande, c.dateLivraisonPrevue, m.idMagasin, m.nomMagasin, m.ville,
           b.idBon, s.idStatut, s.libelleStatut
    FROM BON_PREPARATION b
    INNER JOIN COMMANDE c ON c.idCommande = b.idCommande
    INNER JOIN MAGASIN m ON m.idMagasin = c.idMagasin
    INNER JOIN STATUT s ON s.idStatut = b.idStatut
    WHERE b.idUtilisateur = @idUtilisateur
    AND s.idTypeStatut = 1
    ORDER BY c.dateLivraisonPrevue, c.idCommande
END
GO
