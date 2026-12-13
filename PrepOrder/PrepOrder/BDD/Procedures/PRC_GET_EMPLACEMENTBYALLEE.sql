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
CREATE PROCEDURE PRC_GET_EMPLACEMENTBYALLEE (@idZone INT, @numeroAllee INT)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT idEmplacement, codeEmplacement, numeroAllee, etage, numeroEmplacement
	FROM EMPLACEMENT
	WHERE idZone = @idZone
	  AND numeroAllee = @numeroAllee
	  AND etage > 0
	ORDER BY etage, numeroEmplacement;
END
GO
