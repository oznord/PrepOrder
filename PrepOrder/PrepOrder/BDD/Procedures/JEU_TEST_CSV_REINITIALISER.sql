-- ATTENTION : ce script efface les commandes, les preparatifs, les palettes,
-- les produits et les emplacements actuels de prepOrder, puis installe les 150 produits du CSV.
-- Il conserve les utilisateurs, les magasins, les zones et les statuts.
-- Les emplacements generes sont fictifs et servent uniquement au jeu de test.
-- Ne lancez pas ce script sur une base de production.
USE [prepOrder];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
SET XACT_ABORT ON;

BEGIN TRY
	BEGIN TRANSACTION;

	IF COL_LENGTH(N'dbo.PRODUIT', N'cleProduit') IS NULL
	BEGIN
		;THROW 51000, 'Lancez d abord MIGRATION_PRODUIT_CLE.sql.', 1;
	END;

	IF NOT EXISTS (SELECT 1 FROM dbo.ZONE WHERE libelleZone = N'Sec')
	   OR NOT EXISTS (SELECT 1 FROM dbo.ZONE WHERE libelleZone = N'DPH')
	   OR NOT EXISTS (SELECT 1 FROM dbo.ZONE WHERE libelleZone = N'Liquide')
	BEGIN
		;THROW 51001, 'Les trois zones Sec, DPH et Liquide doivent exister dans la base.', 1;
	END;

	DECLARE @ProduitsCsv TABLE
	(
		cleProduit NVARCHAR(50) NOT NULL PRIMARY KEY,
		nomProduit NVARCHAR(100) NOT NULL,
		quantite INT NOT NULL,
		libelleZone NVARCHAR(30) NOT NULL
	);

	-- Ces quantites deviennent aussi le stock de picking de depart, pour tester les preparateurs.
	INSERT INTO @ProduitsCsv (cleProduit, nomProduit, quantite, libelleZone)
	VALUES
		(N'P001', N'Nutella', 124, N'Sec'),
		(N'P002', N'Lessive OMO', 21, N'DPH'),
		(N'P003', N'Shampooing Dove', 120, N'DPH'),
		(N'P004', N'Jus d''orange Tropicana', 31, N'Liquide'),
		(N'P005', N'Pâtes Barilla', 37, N'Sec'),
		(N'P006', N'Riz Uncle Ben''s', 189, N'Sec'),
		(N'P007', N'Eau minérale Evian', 137, N'Liquide'),
		(N'P008', N'Biscottes Heudebert', 118, N'Sec'),
		(N'P009', N'Confiture Bonne Maman', 200, N'Sec'),
		(N'P010', N'Café Nespresso', 92, N'Liquide'),
		(N'P011', N'Lait demi-écrémé Candia', 16, N'Liquide'),
		(N'P012', N'Chocolat Lindt', 124, N'Sec'),
		(N'P013', N'Farine Francine', 41, N'Sec'),
		(N'P014', N'Savon Le Petit Marseillais', 103, N'DPH'),
		(N'P015', N'Dentifrice Colgate', 176, N'DPH'),
		(N'P016', N'Gel douche Axe', 43, N'DPH'),
		(N'P017', N'Thé Lipton', 139, N'Liquide'),
		(N'P018', N'Bière Heineken', 173, N'Liquide'),
		(N'P019', N'Fromage Président', 162, N'Sec'),
		(N'P020', N'Yaourts Activia', 167, N'Sec'),
		(N'P021', N'Compote Andros', 190, N'Sec'),
		(N'P022', N'Huile d''olive Puget', 55, N'Sec'),
		(N'P023', N'Saucisson Cochonou', 30, N'Sec'),
		(N'P024', N'Sirop Teisseire', 87, N'Sec'),
		(N'P025', N'Miel Lune de Miel', 110, N'Sec'),
		(N'P026', N'Soda Coca-Cola', 142, N'Liquide'),
		(N'P027', N'Papier toilette Lotus', 126, N'DPH'),
		(N'P028', N'Eau gazeuse Perrier', 165, N'Liquide'),
		(N'P029', N'Lessive Ariel', 126, N'DPH'),
		(N'P030', N'Savon de Marseille', 160, N'DPH'),
		(N'P031', N'Nutriscore Biscuits', 31, N'Sec'),
		(N'P032', N'Corn Flakes Kellogg''s', 43, N'Sec'),
		(N'P033', N'Poisson Pané Findus', 69, N'Sec'),
		(N'P034', N'Céréales Fitness', 60, N'Sec'),
		(N'P035', N'Bonbons Haribo', 30, N'Sec'),
		(N'P036', N'Purée Mousline', 147, N'Sec'),
		(N'P037', N'Petits pois Cassegrain', 137, N'Sec'),
		(N'P038', N'Tomate pelée Mutti', 174, N'Sec'),
		(N'P039', N'Conserves de thon Saupiquet', 187, N'Sec'),
		(N'P040', N'Chips Lays', 168, N'Sec'),
		(N'P041', N'Mayonnaise Amora', 67, N'Sec'),
		(N'P042', N'Bière Kronenbourg', 194, N'Liquide'),
		(N'P043', N'Vin rouge Bordeaux', 83, N'Liquide'),
		(N'P044', N'Moutarde de Dijon Maille', 196, N'Sec'),
		(N'P045', N'Vinaigre balsamique', 138, N'Liquide'),
		(N'P046', N'Eau de Javel', 46, N'Liquide'),
		(N'P047', N'Liquide vaisselle Paic', 32, N'DPH'),
		(N'P048', N'Beurre doux Président', 73, N'Sec'),
		(N'P049', N'Crème fraîche Elle & Vire', 115, N'Sec'),
		(N'P050', N'Yaourts Danone', 100, N'Sec'),
		(N'P051', N'Saucisses Herta', 169, N'Sec'),
		(N'P052', N'Jambon Madrange', 12, N'Sec'),
		(N'P053', N'Crème dessert Mont Blanc', 63, N'Sec'),
		(N'P054', N'Fromage râpé Emmental', 173, N'Sec'),
		(N'P055', N'Pizza surgelée Buitoni', 85, N'Sec'),
		(N'P056', N'Cordon bleu Père Dodu', 149, N'Sec'),
		(N'P057', N'Steak haché Charal', 80, N'Sec'),
		(N'P058', N'Glace Ben & Jerry''s', 15, N'Sec'),
		(N'P059', N'Nuggets de poulet', 155, N'Sec'),
		(N'P060', N'Baguette précuite Pasquier', 38, N'Sec'),
		(N'P061', N'Galettes St Michel', 111, N'Sec'),
		(N'P062', N'Gâteau marbré Savane', 85, N'Sec'),
		(N'P063', N'Pain de mie Harrys', 21, N'Sec'),
		(N'P064', N'Sauce bolognaise Panzani', 107, N'Sec'),
		(N'P065', N'Yaourt grec', 24, N'Sec'),
		(N'P066', N'Légumes grillés Bonduelle', 99, N'Sec'),
		(N'P067', N'Soupe Royco', 134, N'Sec'),
		(N'P068', N'Tartines craquantes Wasa', 195, N'Sec'),
		(N'P069', N'Poisson surgelé Iglo', 112, N'Sec'),
		(N'P070', N'Thon en boîte Petit Navire', 146, N'Sec'),
		(N'P071', N'Soda Fanta', 75, N'Liquide'),
		(N'P072', N'Thé glacé Arizona', 44, N'Sec'),
		(N'P073', N'Jus de pomme Andros', 133, N'Liquide'),
		(N'P074', N'Lentilles cuisinées', 81, N'Sec'),
		(N'P075', N'Haricots verts Bonduelle', 51, N'Sec'),
		(N'P076', N'Pâté Hénaff', 191, N'Sec'),
		(N'P077', N'Petit pot de bébé Blédina', 56, N'Sec'),
		(N'P078', N'Bouillon Kub Maggi', 130, N'DPH'),
		(N'P079', N'Chocolat Milka', 53, N'Sec'),
		(N'P080', N'Glace Magnum', 16, N'Sec'),
		(N'P081', N'Biscuits Oréo', 124, N'Sec'),
		(N'P082', N'Sirop d''érable Maple Joe', 135, N'Sec'),
		(N'P083', N'Crackers Ritz', 143, N'Sec'),
		(N'P084', N'Pâtes Lustucru', 21, N'Sec'),
		(N'P085', N'Bâtonnets de crabe Coraya', 179, N'Sec'),
		(N'P086', N'Fromage Babybel', 13, N'Sec'),
		(N'P087', N'Dessert au soja Sojasun', 104, N'Sec'),
		(N'P088', N'Salade verte', 175, N'Sec'),
		(N'P089', N'Coca-Cola Light', 150, N'Sec'),
		(N'P090', N'Sardines Connétable', 123, N'Sec'),
		(N'P091', N'Crème de marrons Clément Faugier', 66, N'Sec'),
		(N'P092', N'Huile Isio 4', 106, N'Sec'),
		(N'P093', N'Rillettes de poulet', 191, N'Sec'),
		(N'P094', N'Sucre en poudre Saint Louis', 85, N'Sec'),
		(N'P095', N'Confiture d''abricots Bonne Maman', 111, N'Sec'),
		(N'P096', N'Pains au lait Pasquier', 51, N'Sec'),
		(N'P097', N'Lait de coco Thaï Kitchen', 65, N'Liquide'),
		(N'P098', N'Beurre de cacahuète Skippy', 31, N'Sec'),
		(N'P099', N'Mélange de fruits secs', 103, N'Sec'),
		(N'P100', N'Chocolat noir Nestlé', 80, N'Sec'),
		(N'P101', N'Jambon bio Madrange', 108, N'Sec'),
		(N'P102', N'Pâte à tartiner Nutella', 116, N'Sec'),
		(N'P103', N'Poudre à lever Alsa', 179, N'DPH'),
		(N'P104', N'Herbes de Provence Ducros', 41, N'Sec'),
		(N'P105', N'Sablés pur beurre Michel et Augustin', 193, N'Sec'),
		(N'P106', N'Tortillas Old El Paso', 121, N'Sec'),
		(N'P107', N'Café soluble Nescafé', 189, N'Liquide'),
		(N'P108', N'Couscous Tipiak', 25, N'Sec'),
		(N'P109', N'Fromage à raclette RichesMonts', 147, N'Sec'),
		(N'P110', N'Sauce soja Kikkoman', 183, N'Sec'),
		(N'P111', N'Nems au poulet', 10, N'Sec'),
		(N'P112', N'Pop-corn micro-ondes Act II', 111, N'Sec'),
		(N'P113', N'Thé vert Twinnings', 111, N'Liquide'),
		(N'P114', N'Ketchup Heinz', 60, N'Sec'),
		(N'P115', N'Mélange de légumes Picard', 15, N'Sec'),
		(N'P116', N'Surgelés Findus', 172, N'Sec'),
		(N'P117', N'Poisson fumé Labeyrie', 44, N'Sec'),
		(N'P118', N'Tofu bio', 83, N'Sec'),
		(N'P119', N'Barres chocolatées Mars', 185, N'Sec'),
		(N'P120', N'Pâte à pizza Herta', 118, N'Sec'),
		(N'P121', N'Yaourt nature Danone', 93, N'Sec'),
		(N'P122', N'Fromage Saint Agur', 104, N'Sec'),
		(N'P123', N'Miel bio Lune de Miel', 53, N'Sec'),
		(N'P124', N'Pâte feuilletée Croustipate', 79, N'Sec'),
		(N'P125', N'Mélange apéritif Croustilles', 25, N'Sec'),
		(N'P126', N'Crème dessert Danette', 153, N'Sec'),
		(N'P127', N'Salade composée Florette', 76, N'Sec'),
		(N'P128', N'Pain grillé Monoprix', 111, N'Sec'),
		(N'P129', N'Vin blanc Chardonnay', 101, N'Liquide'),
		(N'P130', N'Rosé de Provence', 182, N'Sec'),
		(N'P131', N'Champagne Moët & Chandon', 86, N'Liquide'),
		(N'P132', N'Tartare de saumon', 135, N'Sec'),
		(N'P133', N'Saumon fumé norvégien', 10, N'Sec'),
		(N'P134', N'Thon mariné', 131, N'Sec'),
		(N'P135', N'Rillettes de thon', 70, N'Sec'),
		(N'P136', N'Cornichons Maille', 58, N'Sec'),
		(N'P137', N'Crème liquide Président', 75, N'Sec'),
		(N'P138', N'Haricots en conserve', 153, N'Sec'),
		(N'P139', N'Frites surgelées McCain', 191, N'Sec'),
		(N'P140', N'Riz basmati Tilda', 95, N'Sec'),
		(N'P141', N'Gnocchis à poêler Lustucru', 14, N'Sec'),
		(N'P142', N'Spaghettis complètes Bio', 145, N'Sec'),
		(N'P143', N'Fruits en compote Andros', 149, N'Sec'),
		(N'P144', N'Purée bio Topinambour', 58, N'Sec'),
		(N'P145', N'Jus multifruits Pago', 55, N'Liquide'),
		(N'P146', N'Glace carte d''or', 154, N'Sec'),
		(N'P147', N'Brownie industriel', 175, N'Sec'),
		(N'P148', N'Tarte aux fraises Marie', 67, N'Sec'),
		(N'P149', N'Yaourt à boire Yoplait', 122, N'Liquide'),
		(N'P150', N'Crème glacée Mövenpick', 115, N'Sec');

	IF (SELECT COUNT(*) FROM @ProduitsCsv) <> 150
	BEGIN
		;THROW 51002, 'Le jeu de test ne contient pas les 150 references attendues.', 1;
	END;

	-- On vide dans l'ordre des dependances pour respecter les cles etrangeres.
	DELETE FROM dbo.SIGNALEMENT;
	DELETE FROM dbo.PALETTE_EXPEDITION;
	DELETE FROM dbo.DEMANDE_PALETTE;
	DELETE FROM dbo.CONTENIR;
	DELETE FROM dbo.PALETTE;
	DELETE FROM dbo.BON_PREPARATION;
	DELETE FROM dbo.COMMANDE;
	DELETE FROM dbo.PRODUIT;
	DELETE FROM dbo.EMPLACEMENT;

	-- On remet les compteurs des donnees effacees a zero pour faciliter les tests.
	DBCC CHECKIDENT (N'dbo.SIGNALEMENT', RESEED, 0);
	DBCC CHECKIDENT (N'dbo.PALETTE_EXPEDITION', RESEED, 0);
	DBCC CHECKIDENT (N'dbo.DEMANDE_PALETTE', RESEED, 0);
	DBCC CHECKIDENT (N'dbo.PALETTE', RESEED, 0);
	DBCC CHECKIDENT (N'dbo.BON_PREPARATION', RESEED, 0);
	DBCC CHECKIDENT (N'dbo.COMMANDE', RESEED, 0);
	DBCC CHECKIDENT (N'dbo.PRODUIT', RESEED, 0);
	DBCC CHECKIDENT (N'dbo.EMPLACEMENT', RESEED, 0);

	DECLARE @SecteursTest TABLE
	(
		libelleZone NVARCHAR(30) NOT NULL PRIMARY KEY,
		premiereAllee INT NOT NULL
	);

	-- Ces allees sont fictives pour un environnement de test, pas une carte de l'entrepot.
	INSERT INTO @SecteursTest (libelleZone, premiereAllee)
	VALUES (N'Sec', 1), (N'DPH', 17), (N'Liquide', 33);

	DECLARE @PositionsTest TABLE
	(
		cleProduit NVARCHAR(50) NOT NULL PRIMARY KEY,
		nomProduit NVARCHAR(100) NOT NULL,
		stockPicking INT NOT NULL,
		idZone INT NOT NULL,
		numeroAllee TINYINT NOT NULL,
		etage TINYINT NOT NULL,
		numeroEmplacement TINYINT NOT NULL
	);

	;WITH produitsNumerotes AS
	(
		SELECT
			produits.cleProduit,
			produits.nomProduit,
			produits.quantite,
			zone.idZone,
			secteur.premiereAllee,
			ROW_NUMBER() OVER
			(
				PARTITION BY produits.libelleZone
				ORDER BY produits.cleProduit
			) - 1 AS numeroProduitZone
		FROM @ProduitsCsv AS produits
		INNER JOIN @SecteursTest AS secteur
			ON secteur.libelleZone = produits.libelleZone
		INNER JOIN dbo.ZONE AS zone
			ON zone.libelleZone = produits.libelleZone
	)
	INSERT INTO @PositionsTest
		(cleProduit, nomProduit, stockPicking, idZone, numeroAllee, etage, numeroEmplacement)
	SELECT
		cleProduit,
		nomProduit,
		quantite,
		idZone,
		CONVERT(TINYINT, premiereAllee + (numeroProduitZone / 60)),
		CONVERT(TINYINT, (numeroProduitZone % 60) / 12),
		CONVERT(TINYINT, (numeroProduitZone % 12) + 1)
	FROM produitsNumerotes;

	INSERT INTO dbo.EMPLACEMENT (numeroAllee, etage, numeroEmplacement, idZone)
	SELECT numeroAllee, etage, numeroEmplacement, idZone
	FROM @PositionsTest;

	-- Le stock de picking de depart est mis a la quantite demandee du CSV, pour faciliter les essais.
	INSERT INTO dbo.PRODUIT (nomProduit, stockPicking, idEmplacement, cleProduit)
	SELECT
		position.nomProduit,
		position.stockPicking,
		emplacement.idEmplacement,
		position.cleProduit
	FROM @PositionsTest AS position
	INNER JOIN dbo.EMPLACEMENT AS emplacement
		ON emplacement.numeroAllee = position.numeroAllee
	   AND emplacement.etage = position.etage
	   AND emplacement.numeroEmplacement = position.numeroEmplacement
	   AND emplacement.idZone = position.idZone;

	COMMIT TRANSACTION;

	SELECT N'Jeu de test chargé' AS resultat, COUNT(*) AS nombreProduits
	FROM dbo.PRODUIT;

	SELECT zone.libelleZone, COUNT(*) AS nombreProduits
	FROM dbo.PRODUIT AS produit
	INNER JOIN dbo.EMPLACEMENT AS emplacement
		ON emplacement.idEmplacement = produit.idEmplacement
	INNER JOIN dbo.ZONE AS zone
		ON zone.idZone = emplacement.idZone
	GROUP BY zone.libelleZone
	ORDER BY zone.libelleZone;

	SELECT TOP (10)
		produit.cleProduit,
		produit.nomProduit,
		produit.stockPicking,
		emplacement.codeEmplacement,
		zone.libelleZone
	FROM dbo.PRODUIT AS produit
	INNER JOIN dbo.EMPLACEMENT AS emplacement
		ON emplacement.idEmplacement = produit.idEmplacement
	INNER JOIN dbo.ZONE AS zone
		ON zone.idZone = emplacement.idZone
	ORDER BY produit.cleProduit;
END TRY
BEGIN CATCH
	IF XACT_STATE() <> 0
	BEGIN
		ROLLBACK TRANSACTION;
	END;

	;THROW;
END CATCH;
GO
