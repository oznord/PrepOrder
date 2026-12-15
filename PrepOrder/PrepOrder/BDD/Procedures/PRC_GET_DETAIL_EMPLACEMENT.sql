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
CREATE PROCEDURE PRC_GET_DETAIL_EMPLACEMENT (@idEmplacement INT)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT p.idPalette, p.quantiteRestante,
		   pr.nomProduit,
		   s.libelleStatut
	FROM PALETTE p
	JOIN PRODUIT pr ON pr.idProduit = p.idProduit
	JOIN STATUT s   ON s.idStatut = p.idStatut
	WHERE p.idEmplacement = @idEmplacement;
END
GO
