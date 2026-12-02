
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using PrepOrder.Models;

namespace PrepOrder.BDD.Data
{
	internal class UtilisateurData
	{
		public async Task<List<Utilisateur>> GetAllUtilisateursAsync(
			CancellationToken cancellationToken = default)
		{
			List<Utilisateur> utilisateurs = new List<Utilisateur>();

			// Ouvrir la connexion
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			// Appeler la procédure stockée
			await using SqlCommand command =
				new SqlCommand("PRC_GET_UTILISATEUR", connection);

			command.CommandType = CommandType.StoredProcedure;

			// Exécuter la procédure
			await using SqlDataReader reader =
				await command.ExecuteReaderAsync(cancellationToken);

			// Parcourir les résultats
			while (await reader.ReadAsync(cancellationToken))
			{
				Utilisateur utilisateur = new Utilisateur(
					Convert.ToInt32(reader["idUtilisateur"]),
					Convert.ToString(reader["nom"]) ?? string.Empty,
					Convert.ToString(reader["prenom"]) ?? string.Empty,
					Convert.ToString(reader["login"]) ?? string.Empty,
					Convert.ToString(reader["mdp"]) ?? string.Empty,
					Convert.ToBoolean(reader["actifUtilisateur"]),
					Convert.ToInt32(reader["idRole"]),
					reader["idZone"] == DBNull.Value
						? null
						: Convert.ToInt32(reader["idZone"])
				);

				utilisateurs.Add(utilisateur);
			}

			return utilisateurs;
		}
	}
}
