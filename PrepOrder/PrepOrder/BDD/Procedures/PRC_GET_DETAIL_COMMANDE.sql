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
CREATE PROCEDURE PRC_GET_DETAIL_COMMANDE (@idCommande int)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT b.idBon, b.dateDebut, c.quantiteDemandee, c.quantitePreparee, p.idProduit, p.nomProduit,
	p.stockPicking, e.numeroAllee, e.etage, e.numeroEmplacement, e.codeEmplacement
	FROM BON_PREPARATION b
	INNER JOIN CONTENIR c on c.idBon = b.idBon
	INNER JOIN PRODUIT p on p.idProduit = c.idProduit
	INNER JOIN EMPLACEMENT e on e.idEmplacement = p.idEmplacement
	WHERE b.idCommande = @idCommande
	ORDER BY e.numeroAllee, e.etage, e.numeroEmplacement
END
GO
