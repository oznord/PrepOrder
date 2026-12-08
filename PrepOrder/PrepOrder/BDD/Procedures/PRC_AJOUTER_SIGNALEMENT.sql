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
CREATE PROCEDURE PRC_AJOUTER_SIGNALEMENT
    (@idBon INT, @idProduit INT, @idUtilisateur INT,
     @typeProbleme NVARCHAR(30), @commentaire NVARCHAR(500))
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO SIGNALEMENT (dateSignalement, commentaire, typeProbleme, idUtilisateur, idBon, idProduit)
    VALUES (GETDATE(), @commentaire, @typeProbleme, @idUtilisateur, @idBon, @idProduit)
END
GO
