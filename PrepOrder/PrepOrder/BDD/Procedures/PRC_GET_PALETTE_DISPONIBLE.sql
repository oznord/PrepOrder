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
CREATE PROCEDURE PRC_GET_PALETTE_DISPONIBLE(@idProduit INT)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT P.idPalette, P.quantiteRestante, P.dateReception, P.idProduit, P.idEmplacement,
        PR.nomProduit,
        E.numeroAllee, E.etage, E.numeroEmplacement, E.idZone,
        S.libelleStatut
    FROM PALETTE P
    INNER JOIN PRODUIT PR ON PR.idProduit = P.idProduit
    INNER JOIN EMPLACEMENT E ON E.idEmplacement = P.idEmplacement
    INNER JOIN STATUT S ON S.idStatut = P.idStatut
    WHERE P.idProduit = @idProduit AND P.idStatut = 7 AND P.quantiteRestante > 0
    ORDER BY P.dateReception;
END
GO
