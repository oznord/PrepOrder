-- Procédures de suivi, d'affectation et de gestion des comptes pour le module Responsable.
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER PROCEDURE dbo.PRC_GET_SUIVI_RESPONSABLE
	@idZone INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		bon.idBon,
		bon.idCommande,
		bon.idZone,
		zone.libelleZone,
		bon.idUtilisateur,
		COALESCE(utilisateur.prenom + N' ' + utilisateur.nom, N'Non assigné') AS preparateur,
		magasin.nomMagasin,
		commande.dateLivraisonPrevue,
		statut.idStatut,
		statut.libelleStatut,
		COUNT(contenir.idProduit) AS nombreProduits,
		COALESCE(SUM(contenir.quantiteDemandee), 0) AS quantiteDemandee,
		bon.dateAssignation,
		bon.dateDebut,
		bon.dateFin
	FROM dbo.BON_PREPARATION AS bon
	INNER JOIN dbo.ZONE AS zone ON zone.idZone = bon.idZone
	INNER JOIN dbo.COMMANDE AS commande ON commande.idCommande = bon.idCommande
	INNER JOIN dbo.MAGASIN AS magasin ON magasin.idMagasin = commande.idMagasin
	INNER JOIN dbo.STATUT AS statut ON statut.idStatut = bon.idStatut
	LEFT JOIN dbo.UTILISATEUR AS utilisateur ON utilisateur.idUtilisateur = bon.idUtilisateur
	LEFT JOIN dbo.CONTENIR AS contenir ON contenir.idBon = bon.idBon
	WHERE @idZone IS NULL OR bon.idZone = @idZone
	GROUP BY
		bon.idBon, bon.idCommande, bon.idZone, zone.libelleZone,
		bon.idUtilisateur, utilisateur.prenom, utilisateur.nom,
		magasin.nomMagasin, commande.dateLivraisonPrevue,
		statut.idStatut, statut.libelleStatut,
		bon.dateAssignation, bon.dateDebut, bon.dateFin
	ORDER BY commande.dateLivraisonPrevue, bon.idCommande, zone.libelleZone;
END;
GO
CREATE OR ALTER PROCEDURE dbo.PRC_GET_PREPARATEURS_ZONE
	@idZone INT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT utilisateur.idUtilisateur,
		   utilisateur.prenom + N' ' + utilisateur.nom AS nomComplet,
		   utilisateur.login
	FROM dbo.UTILISATEUR AS utilisateur
	INNER JOIN dbo.ROLE AS role ON role.idRole = utilisateur.idRole
	WHERE utilisateur.actifUtilisateur = 1
	  AND utilisateur.idZone = @idZone
	  AND LOWER(LTRIM(RTRIM(role.libelleRole))) COLLATE Latin1_General_100_CI_AI = N'preparateur'
	ORDER BY utilisateur.nom, utilisateur.prenom;
END;
GO
CREATE OR ALTER PROCEDURE dbo.PRC_ASSIGNER_BON_PREPARATION
	@idBon INT,
	@idUtilisateur INT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	BEGIN TRY
		BEGIN TRANSACTION;

		IF NOT EXISTS
		(
			SELECT 1
			FROM dbo.BON_PREPARATION AS bon WITH (UPDLOCK, ROWLOCK)
			INNER JOIN dbo.UTILISATEUR AS utilisateur ON utilisateur.idUtilisateur = @idUtilisateur
			INNER JOIN dbo.ROLE AS role ON role.idRole = utilisateur.idRole
			WHERE bon.idBon = @idBon
			  AND bon.idUtilisateur IS NULL
			  AND bon.idStatut = 1
			  AND utilisateur.actifUtilisateur = 1
			  AND utilisateur.idZone = bon.idZone
			  AND LOWER(LTRIM(RTRIM(role.libelleRole))) COLLATE Latin1_General_100_CI_AI = N'preparateur'
		)
		BEGIN
			;THROW 52001, 'Ce bon ne peut pas être affecté à ce préparateur. Vérifiez la zone, le rôle et le statut.', 1;
		END;

		UPDATE dbo.BON_PREPARATION
		SET idUtilisateur = @idUtilisateur,
			dateAssignation = GETDATE()
		WHERE idBon = @idBon
		  AND idUtilisateur IS NULL
		  AND idStatut = 1;

		IF @@ROWCOUNT <> 1
		BEGIN
			;THROW 52002, 'Le bon a déjà été affecté ou son statut a changé.', 1;
		END;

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
CREATE OR ALTER PROCEDURE dbo.PRC_GET_UTILISATEURS_RESPONSABLE
AS
BEGIN
	SET NOCOUNT ON;

	SELECT utilisateur.idUtilisateur, utilisateur.nom, utilisateur.prenom,
		   utilisateur.login, utilisateur.actifUtilisateur, utilisateur.idRole,
		   role.libelleRole, utilisateur.idZone,
		   COALESCE(zone.libelleZone, N'Aucune zone') AS libelleZone
	FROM dbo.UTILISATEUR AS utilisateur
	INNER JOIN dbo.ROLE AS role ON role.idRole = utilisateur.idRole
	LEFT JOIN dbo.ZONE AS zone ON zone.idZone = utilisateur.idZone
	ORDER BY utilisateur.actifUtilisateur DESC, utilisateur.nom, utilisateur.prenom;
END;
GO
CREATE OR ALTER PROCEDURE dbo.PRC_ENREGISTRER_UTILISATEUR
	@idUtilisateur INT OUTPUT,
	@nom NVARCHAR(50),
	@prenom NVARCHAR(50),
	@login NVARCHAR(50),
	@hashMotDePasse VARCHAR(255) = NULL,
	@actifUtilisateur BIT,
	@idActeur INT,
	@idRole INT,
	@idZone INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	BEGIN TRY
		BEGIN TRANSACTION;

		IF NULLIF(LTRIM(RTRIM(@nom)), N'') IS NULL
		   OR NULLIF(LTRIM(RTRIM(@prenom)), N'') IS NULL
		   OR NULLIF(LTRIM(RTRIM(@login)), N'') IS NULL
		BEGIN
			;THROW 52003, 'Le nom, le prénom et l’identifiant sont obligatoires.', 1;
		END;

		IF NOT EXISTS (SELECT 1 FROM dbo.ROLE WHERE idRole = @idRole)
		BEGIN
			;THROW 52004, 'Le rôle sélectionné n’existe pas.', 1;
		END;

		IF EXISTS
		(
			SELECT 1 FROM dbo.ROLE
			WHERE idRole = @idRole
			  AND LOWER(LTRIM(RTRIM(libelleRole))) COLLATE Latin1_General_100_CI_AI = N'preparateur'
		) AND (@idZone IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.ZONE WHERE idZone = @idZone))
		BEGIN
			;THROW 52005, 'Un préparateur doit être affecté à une zone existante.', 1;
		END;

		IF NOT EXISTS
		(
			SELECT 1 FROM dbo.ROLE
			WHERE idRole = @idRole
			  AND LOWER(LTRIM(RTRIM(libelleRole))) COLLATE Latin1_General_100_CI_AI = N'preparateur'
		) AND @idZone IS NOT NULL
		BEGIN
			;THROW 52006, 'Seul un préparateur peut être associé à une zone.', 1;
		END;

		IF EXISTS (SELECT 1 FROM dbo.UTILISATEUR WHERE login = @login AND idUtilisateur <> @idUtilisateur)
		BEGIN
			;THROW 52007, 'Cet identifiant est déjà utilisé par un autre compte.', 1;
		END;

		IF @idUtilisateur = @idActeur AND @actifUtilisateur = 0
		BEGIN
			;THROW 52011, 'Vous ne pouvez pas désactiver votre propre compte.', 1;
		END;

		IF @idUtilisateur = 0
		BEGIN
			IF @hashMotDePasse IS NULL
			BEGIN
				;THROW 52008, 'Un mot de passe est obligatoire pour créer un compte.', 1;
			END;

			INSERT INTO dbo.UTILISATEUR (nom, prenom, login, mdp, actifUtilisateur, idRole, idZone)
			VALUES (LTRIM(RTRIM(@nom)), LTRIM(RTRIM(@prenom)), LTRIM(RTRIM(@login)), @hashMotDePasse,
					@actifUtilisateur, @idRole, @idZone);
			SET @idUtilisateur = CONVERT(INT, SCOPE_IDENTITY());
		END
		ELSE
		BEGIN
			IF NOT EXISTS (SELECT 1 FROM dbo.UTILISATEUR WHERE idUtilisateur = @idUtilisateur)
			BEGIN
				;THROW 52009, 'Le compte à modifier n’existe plus.', 1;
			END;

			IF @actifUtilisateur = 0 AND EXISTS
			(
				SELECT 1 FROM dbo.BON_PREPARATION
				WHERE idUtilisateur = @idUtilisateur AND idStatut <> 3
			)
			BEGIN
				;THROW 52013, 'Réaffectez les bons non terminés avant de désactiver ce compte.', 1;
			END;

			IF EXISTS
			(
				SELECT 1
				FROM dbo.BON_PREPARATION AS bon
				INNER JOIN dbo.UTILISATEUR AS ancien ON ancien.idUtilisateur = bon.idUtilisateur
				INNER JOIN dbo.ROLE AS ancienRole ON ancienRole.idRole = ancien.idRole
				WHERE bon.idUtilisateur = @idUtilisateur
				  AND bon.idStatut <> 3
				  AND (ancien.idZone <> @idZone OR @idZone IS NULL
					   OR LOWER(LTRIM(RTRIM(ancienRole.libelleRole))) COLLATE Latin1_General_100_CI_AI <> N'preparateur'
					   OR LOWER(LTRIM(RTRIM((SELECT libelleRole FROM dbo.ROLE WHERE idRole = @idRole)))) COLLATE Latin1_General_100_CI_AI <> N'preparateur')
			)
			BEGIN
				;THROW 52010, 'Réaffectez les bons non terminés avant de changer le rôle ou la zone de ce compte.', 1;
			END;

			UPDATE dbo.UTILISATEUR
			SET nom = LTRIM(RTRIM(@nom)),
				prenom = LTRIM(RTRIM(@prenom)),
				login = LTRIM(RTRIM(@login)),
				mdp = COALESCE(@hashMotDePasse, mdp),
				actifUtilisateur = @actifUtilisateur,
				idRole = @idRole,
				idZone = @idZone
			WHERE idUtilisateur = @idUtilisateur;
		END;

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
CREATE OR ALTER PROCEDURE dbo.PRC_DESACTIVER_UTILISATEUR
	@idUtilisateur INT,
	@idActeur INT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	BEGIN TRY
		BEGIN TRANSACTION;

		IF @idUtilisateur = @idActeur
		BEGIN
			;THROW 52011, 'Vous ne pouvez pas désactiver votre propre compte.', 1;
		END;

		IF NOT EXISTS (SELECT 1 FROM dbo.UTILISATEUR WHERE idUtilisateur = @idUtilisateur AND actifUtilisateur = 1)
		BEGIN
			;THROW 52012, 'Ce compte est introuvable ou déjà désactivé.', 1;
		END;

		IF EXISTS (SELECT 1 FROM dbo.BON_PREPARATION WHERE idUtilisateur = @idUtilisateur AND idStatut <> 3)
		BEGIN
			;THROW 52013, 'Réaffectez les bons non terminés avant de désactiver ce compte.', 1;
		END;

		UPDATE dbo.UTILISATEUR
		SET actifUtilisateur = 0
		WHERE idUtilisateur = @idUtilisateur;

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
