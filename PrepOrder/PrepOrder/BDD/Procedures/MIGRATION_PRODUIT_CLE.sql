-- Le CSV possede une cle texte (par exemple P001), alors que PRODUIT utilise un id numerique.
-- Cette colonne conserve la cle du fichier sans remplacer l'identifiant deja utilise par l'application.
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
IF COL_LENGTH(N'dbo.PRODUIT', N'cleProduit') IS NULL
BEGIN
	ALTER TABLE dbo.PRODUIT
	ADD cleProduit NVARCHAR(50) NULL;
END;
GO

-- On remplace l'index s'il porte le bon nom mais protege une autre colonne.
IF EXISTS
(
	SELECT 1
	FROM sys.indexes AS indexProduit
	WHERE indexProduit.name = N'UX_PRODUIT_cleProduit'
	  AND indexProduit.object_id = OBJECT_ID(N'dbo.PRODUIT')
	  AND
	  (
		  indexProduit.is_unique = 0
		  OR indexProduit.is_disabled = 1
		  OR indexProduit.filter_definition IS NULL
		  OR indexProduit.filter_definition NOT LIKE N'%cleProduit%IS NOT NULL%'
		  OR NOT EXISTS
		  (
			  SELECT 1
			  FROM sys.index_columns AS indexColonne
			  INNER JOIN sys.columns AS colonne
				  ON colonne.object_id = indexColonne.object_id
				 AND colonne.column_id = indexColonne.column_id
			  WHERE indexColonne.object_id = indexProduit.object_id
				AND indexColonne.index_id = indexProduit.index_id
				AND indexColonne.key_ordinal = 1
				AND colonne.name = N'cleProduit'
		  )
	  )
)
BEGIN
	DROP INDEX UX_PRODUIT_cleProduit ON dbo.PRODUIT;
END;
GO

-- Les anciens produits peuvent garder une cle NULL, mais une cle CSV est unique.
IF NOT EXISTS
(
	SELECT 1
	FROM sys.indexes AS indexProduit
	INNER JOIN sys.index_columns AS indexColonne
		ON indexColonne.object_id = indexProduit.object_id
	   AND indexColonne.index_id = indexProduit.index_id
	INNER JOIN sys.columns AS colonne
		ON colonne.object_id = indexColonne.object_id
	   AND colonne.column_id = indexColonne.column_id
	WHERE indexProduit.name = N'UX_PRODUIT_cleProduit'
	  AND indexProduit.object_id = OBJECT_ID(N'dbo.PRODUIT')
	  AND indexProduit.is_unique = 1
	  AND indexProduit.is_disabled = 0
	  AND indexProduit.filter_definition LIKE N'%cleProduit%IS NOT NULL%'
	  AND indexColonne.key_ordinal = 1
	  AND colonne.name = N'cleProduit'
)
BEGIN
	CREATE UNIQUE INDEX UX_PRODUIT_cleProduit
	ON dbo.PRODUIT (cleProduit)
	WHERE cleProduit IS NOT NULL;
END;
GO
