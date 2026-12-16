using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.DTO;
using PrepOrder.Models;

namespace PrepOrder.BDD.Data
{
	internal class CommandeData
	{
		//Récupération de toutes les commandes
		public async Task<List<Commande>> GetAllCommandesAsync(
			CancellationToken cancellationToken = default)
		{
			List<Commande> elements = new List<Commande>();

			//Connexion à la base de données
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			//Préparation de la procédure stockée
			await using SqlCommand command =
				new SqlCommand("PRC_GET_COMMANDE", connection);

			command.CommandType = CommandType.StoredProcedure;

			//Exécution de la procédure stockée
			await using SqlDataReader reader =
				await command.ExecuteReaderAsync(cancellationToken);

			//Lecture des résultats
			while (await reader.ReadAsync(cancellationToken))
			{
				Commande element = new Commande(
					Convert.ToInt32(reader["idCommande"]),
					Convert.ToDateTime(reader["dateCommande"]),
					Convert.ToDateTime(reader["dateImport"]),
					Convert.ToString(reader["nomFichierCsv"]) ?? string.Empty,
					Convert.ToDateTime(reader["dateLivraisonPrevue"]),
					Convert.ToInt32(reader["idUtilisateur"]),
					Convert.ToInt32(reader["idMagasin"])
				);

				elements.Add(element);
			}

			return elements;
		}

		//Récupération du détail de la commande sélectionnée (Page Préparateur)
		public async Task<List<DetailCommande>> GetDetailCommandeAsync(
			int idCommande,
			int idUtilisateur,
			CancellationToken cancellationToken = default)
		{
			List<DetailCommande> elements = new List<DetailCommande>();

			//Connexion à la base de données
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			//Préparation de la procédure stockée
			await using SqlCommand command =
				new SqlCommand("PRC_GET_DETAIL_COMMANDE", connection);

			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add("@idCommande", SqlDbType.Int).Value = idCommande;
			command.Parameters.Add("@idUtilisateur", SqlDbType.Int).Value = idUtilisateur;

			//Exécution de la procédure stockée
			await using SqlDataReader reader =
				await command.ExecuteReaderAsync(cancellationToken);

			//Lecture des résultats
			while (await reader.ReadAsync(cancellationToken))
			{
				DetailCommande element = new DetailCommande(
					Convert.ToInt32(reader["idBon"]),
					reader["dateDebut"] == DBNull.Value
						? (DateTime?)null
						: Convert.ToDateTime(reader["dateDebut"]),		//Si la date n'a pas de valeur (NULL), on la met null sinon on prend sa valeur
					Convert.ToInt32(reader["quantiteDemandee"]),
					Convert.ToInt32(reader["quantitePreparee"]),
					Convert.ToInt32(reader["idProduit"]),
					Convert.ToString(reader["nomProduit"]) ?? string.Empty,
					Convert.ToInt32(reader["stockPicking"]),
					Convert.ToInt32(reader["numeroAllee"]),
					Convert.ToInt32(reader["etage"]),
					Convert.ToInt32(reader["numeroEmplacement"]),
					Convert.ToString(reader["codeEmplacement"]) ?? string.Empty
				);

				elements.Add(element);
			}

			return elements;
		}

		// Cette procedure enregistre une commande et la separe en bons par zone.
		public async Task<int> ImporterCommandeCsvAsync(
			string lignesXml,
			string nomFichierCsv,
			DateTime dateLivraisonPrevue,
			int idMagasin,
			int idUtilisateur,
			CancellationToken cancellationToken = default)
		{
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			await using SqlCommand command =
				new SqlCommand("PRC_IMPORTER_COMMANDE_CSV", connection);

			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add("@lignesXml", SqlDbType.Xml).Value = lignesXml;
			command.Parameters.Add("@nomFichierCsv", SqlDbType.NVarChar, 260).Value = nomFichierCsv;
			command.Parameters.Add("@dateLivraisonPrevue", SqlDbType.DateTime).Value = dateLivraisonPrevue;
			command.Parameters.Add("@idMagasin", SqlDbType.Int).Value = idMagasin;
			command.Parameters.Add("@idUtilisateur", SqlDbType.Int).Value = idUtilisateur;

			SqlParameter idCommande = command.Parameters.Add("@idCommande", SqlDbType.Int);
			idCommande.Direction = ParameterDirection.Output;

			await command.ExecuteNonQueryAsync(cancellationToken);
			return Convert.ToInt32(idCommande.Value);
		}

		//Récupération des commandes du préparateur connecté (Page Préparateur)
		public async Task<List<CommandeAssignee>> GetCommandesUtilisateurAsync(
			int idUtilisateur,
			CancellationToken cancellationToken = default)
		{
			List<CommandeAssignee> elements = new List<CommandeAssignee>();

			//Connexion à la base de données
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			//Préparation de la procédure stockée
			await using SqlCommand command =
				new SqlCommand("PRC_GET_COMMANDE_UTILISATEUR", connection);

			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add("@idUtilisateur", SqlDbType.Int).Value = idUtilisateur;

			//Exécution de la procédure stockée
			await using SqlDataReader reader =
				await command.ExecuteReaderAsync(cancellationToken);

			//Lecture des résultats
			while (await reader.ReadAsync(cancellationToken))
			{
				CommandeAssignee element = new CommandeAssignee(
					Convert.ToInt32(reader["idCommande"]),
					reader["dateLivraisonPrevue"] == DBNull.Value
						? (DateTime?)null
						: Convert.ToDateTime(reader["dateLivraisonPrevue"]),
					Convert.ToInt32(reader["idMagasin"]),
					Convert.ToString(reader["nomMagasin"]) ?? string.Empty,
					Convert.ToString(reader["ville"]) ?? string.Empty,
					Convert.ToInt32(reader["idBon"]),
					Convert.ToInt32(reader["idStatut"]),
					Convert.ToString(reader["libelleStatut"]) ?? string.Empty
				);

				elements.Add(element);
			}

			return elements;
		}
		
		//Validation du prélèvement (quantité préparée) (page Preparateur)
		public async Task ValiderPrelevementAsync(
			int idBon, int idProduit, int quantite,
			CancellationToken cancellationToken = default)
		{
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			await using SqlCommand command =
				new SqlCommand("PRC_VALIDER_PRELEVEMENT", connection);

			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add("@idBon", SqlDbType.Int).Value = idBon;
			command.Parameters.Add("@idProduit", SqlDbType.Int).Value = idProduit;
			command.Parameters.Add("@quantite", SqlDbType.Int).Value = quantite;

			await command.ExecuteNonQueryAsync(cancellationToken);
		}

		//On veut réaliser un signalement grâce à la procédure PRC_AJOUT_SIGNALEMENT
		//et grâce aux paramètres d'entrées correspondant aux champs du signalement
		public async Task AjouterSignalementAsync(
			int idBon, int idProduit, int idUtilisateur,
			string typeProbleme, string? commentaire,
			CancellationToken cancellationToken = default)
		{
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			await using SqlCommand command =
				new SqlCommand("PRC_AJOUTER_SIGNALEMENT", connection);

			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add("@idBon", SqlDbType.Int).Value = idBon;
			command.Parameters.Add("@idProduit", SqlDbType.Int).Value = idProduit;
			command.Parameters.Add("@idUtilisateur", SqlDbType.Int).Value = idUtilisateur;
			command.Parameters.Add("@typeProbleme", SqlDbType.NVarChar, 30).Value = typeProbleme;
			command.Parameters.Add("@commentaire", SqlDbType.NVarChar, 500).Value =
				string.IsNullOrWhiteSpace(commentaire) ? DBNull.Value : (object)commentaire;

			await command.ExecuteNonQueryAsync(cancellationToken);
		}

	}
}