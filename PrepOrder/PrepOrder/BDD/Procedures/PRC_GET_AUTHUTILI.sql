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
CREATE PROCEDURE PRC_GET_AUTHUTILI @login varchar(50)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	-- Vérification de l'existence du compte
        IF NOT EXISTS
        (
            SELECT idUtilisateur
            FROM UTILISATEUR
            WHERE login = @login
        )
        BEGIN

            RETURN
        END

    -- Insert statements for procedure here
	SELECT mdp FROM UTILISATEUR WHERE login = @login
END
GO
