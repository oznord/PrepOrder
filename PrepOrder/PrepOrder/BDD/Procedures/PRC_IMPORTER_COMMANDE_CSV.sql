-- Cette procedure cree une commande et un bon de preparation pour chaque zone du CSV.
-- La transaction evite de garder une commande incomplete si une ligne est incorrecte.
-- CREATE OR ALTER permet de relancer le script pour mettre a jour la procedure existante.
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER PROCEDURE dbo.PRC_IMPORTER_COMMANDE_CSV
	@lignesXml XML,
	@nomFichierCsv NVARCHAR(260),
	@dateLivraisonPrevue DATETIME,
	@idMagasin INT,
	@idUtilisateur INT,
	@idCommande INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	BEGIN TRY
		BEGIN TRANSACTION;

		-- La migration doit avoir ajoute la cle texte CSV a la table PRODUIT.
		IF COL_LENGTH(N'dbo.PRODUIT', N'cleProduit') IS NULL
		BEGIN
			;THROW 50000, 'La migration MIGRATION_PRODUIT_CLE doit etre executee avant cette procedure.', 1;
		END;

		-- Le magasin et le responsable doivent deja exister dans la base.
		IF NOT EXISTS (SELECT 1 FROM dbo.MAGASIN WHERE idMagasin = @idMagasin)
		BEGIN
			;THROW 50001, 'Le magasin choisi n existe pas.', 1;
		END;

		IF NOT EXISTS (SELECT 1 FROM dbo.UTILISATEUR WHERE idUtilisateur = @idUtilisateur)
		BEGIN
			;THROW 50002, 'Le compte responsable n existe pas.', 1;
		END;

		IF @lignesXml IS NULL OR @lignesXml.exist('/Produits/Produit[1]') = 0
		BEGIN
			;THROW 50003, 'Le fichier ne contient aucun produit.', 1;
		END;

		-- On lit le XML construit a partir des lignes controlees par l application.
		DECLARE @lignes TABLE
		(
			cleProduit NVARCHAR(50) NOT NULL,
			nomProduit NVARCHAR(200) NOT NULL,
			quantite INT NOT NULL,
			libelleZone NVARCHAR(30) NOT NULL,
			idProduit INT NULL,
			idZone INT NULL,
			nombreCorrespondances INT NOT NULL DEFAULT 0
		);

		INSERT INTO @lignes (cleProduit, nomProduit, quantite, libelleZone)
		SELECT
			ligne.value('@CleProduit', 'NVARCHAR(50)'),
			ligne.value('@NomProduit', 'NVARCHAR(200)'),
			ligne.value('@Quantite', 'INT'),
			ligne.value('@Zone', 'NVARCHAR(30)')
		FROM @lignesXml.nodes('/Produits/Produit') AS fichier(ligne);

		-- Chaque cle doit identifier une seule ligne du fichier et chaque quantite doit etre positive.
		IF EXISTS
		(
			SELECT cleProduit
			FROM @lignes
			GROUP BY cleProduit
			HAVING COUNT(*) > 1
		)
		BEGIN
			;THROW 50004, 'Une cle produit apparait plusieurs fois dans le fichier.', 1;
		END;

		IF EXISTS
		(
			SELECT 1
			FROM @lignes
			WHERE cleProduit = N''
			   OR nomProduit = N''
			   OR quantite <= 0
			   OR LOWER(libelleZone) NOT IN (N'sec', N'dph', N'liquide')
		)
		BEGIN
			;THROW 50005, 'Une ligne du fichier contient une cle, un nom, une quantite ou une zone invalide.', 1;
		END;

		-- Une commande peut contenir uniquement des produits deja enregistres dans le catalogue.
		-- La cle CSV est utilisee en priorite; les produits historiques sans cle sont retrouves par nom.
		UPDATE ligne
		SET
			idProduit = produitTrouve.idProduit,
			idZone = produitTrouve.idZone,
			nombreCorrespondances = produitTrouve.nombreCorrespondances
		FROM @lignes AS ligne
		CROSS APPLY
		(
			SELECT
				MIN(produit.idProduit) AS idProduit,
				MIN(zone.idZone) AS idZone,
				COUNT(*) AS nombreCorrespondances
			FROM dbo.PRODUIT AS produit
			INNER JOIN dbo.EMPLACEMENT AS emplacement
				ON emplacement.idEmplacement = produit.idEmplacement
			INNER JOIN dbo.ZONE AS zone
				ON zone.idZone = emplacement.idZone
			WHERE LOWER(LTRIM(RTRIM(zone.libelleZone))) = LOWER(LTRIM(RTRIM(ligne.libelleZone)))
			  AND
			  (
				  produit.cleProduit = ligne.cleProduit
				  OR
				  (
					  produit.cleProduit IS NULL
					  AND LTRIM(RTRIM(produit.nomProduit)) = LTRIM(RTRIM(ligne.nomProduit))
				  )
			  )
		) AS produitTrouve;

		-- Une reference absente ou ambigue bloque la commande, sans creer ni modifier de produit.
		IF EXISTS (SELECT 1 FROM @lignes WHERE nombreCorrespondances <> 1)
		BEGIN
			;THROW 50006, 'Un produit du CSV est introuvable ou existe plusieurs fois dans cette zone.', 1;
		END;

		-- Le meme produit ne peut apparaitre qu'une fois dans un bon de preparation.
		IF EXISTS
		(
			SELECT idProduit
			FROM @lignes
			GROUP BY idProduit
			HAVING COUNT(*) > 1
		)
		BEGIN
			;THROW 50008, 'Plusieurs lignes du fichier correspondent au meme produit de la base.', 1;
		END;

		-- Les triggers existants utilisent les statuts 2 (en cours) et 3 (termine).
		-- Le statut 1 represente donc le bon qui attend son affectation.
		IF NOT EXISTS (SELECT 1 FROM dbo.STATUT WHERE idStatut = 1)
		BEGIN
			;THROW 50007, 'Le statut initial (idStatut = 1) doit exister avant l import.', 1;
		END;

		-- La commande est associee au magasin choisi et au responsable qui fait l'import.
		INSERT INTO dbo.COMMANDE
			(dateCommande, dateImport, nomFichierCsv, dateLivraisonPrevue, idUtilisateur, idMagasin)
		VALUES
			(GETDATE(), GETDATE(), @nomFichierCsv, @dateLivraisonPrevue, @idUtilisateur, @idMagasin);

		SET @idCommande = CONVERT(INT, SCOPE_IDENTITY());

		-- Un bon non affecte est cree pour chacune des zones presentes dans le fichier.
		DECLARE @bons TABLE (idBon INT NOT NULL, idZone INT NOT NULL);

		INSERT INTO dbo.BON_PREPARATION
			(dateAssignation, dateDebut, dateFin, idCommande, idZone, idUtilisateur, idStatut)
		OUTPUT inserted.idBon, inserted.idZone INTO @bons (idBon, idZone)
		SELECT
			GETDATE(), NULL, NULL, @idCommande, ligne.idZone, NULL, 1
		FROM @lignes AS ligne
		GROUP BY ligne.idZone;

		-- Les produits sont ajoutes au bon de leur zone; les doublons eventuels sont additionnes.
		INSERT INTO dbo.CONTENIR (idBon, idProduit, quantiteDemandee, quantitePreparee)
		SELECT
			bons.idBon,
			ligne.idProduit,
			SUM(ligne.quantite),
			0
		FROM @lignes AS ligne
		INNER JOIN @bons AS bons ON bons.idZone = ligne.idZone
		GROUP BY bons.idBon, ligne.idProduit;

		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		IF XACT_STATE() <> 0
		BEGIN
			ROLLBACK TRANSACTION;
		END;

		;THROW;
	END CATCH;
END;
GO
