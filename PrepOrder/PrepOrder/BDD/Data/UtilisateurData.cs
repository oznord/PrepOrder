using System.Data;
using Microsoft.Data.SqlClient;
using PrepOrder.Models;

namespace PrepOrder.BDD.Data
{
	internal class UtilisateurData
	{
		public async Task<(int IdUtilisateur, string HashMotDePasse)?> GetIdentifiantsAsync(
			string login,
			CancellationToken cancellationToken = default)
		{
			await using SqlConnection connection = await Connexion.OpenConnectionAsync(cancellationToken);
			await using SqlCommand command = new SqlCommand("PRC_GET_AUTHUTILI", connection);
			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add("@login", SqlDbType.VarChar, 50).Value = login;

			await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
			if (!await reader.ReadAsync(cancellationToken))
			{
				return null;
			}

			int idUtilisateur = reader.GetInt32(reader.GetOrdinal("idUtilisateur"));
			int hashOrdinal = reader.GetOrdinal("mdp");
			if (reader.IsDBNull(hashOrdinal))
			{
				return null;
			}

			string hashMotDePasse = reader.GetString(hashOrdinal);
			return (idUtilisateur, hashMotDePasse);
		}

		public async Task<Utilisateur?> GetUtilisateurAuthentifieAsync(
			int idUtilisateur,
			string login,
			CancellationToken cancellationToken = default)
		{
			await using SqlConnection connection = await Connexion.OpenConnectionAsync(cancellationToken);
			await using SqlCommand command = new SqlCommand("PRC_GET_DATAAUTH", connection);
			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add("@id", SqlDbType.Int).Value = idUtilisateur;

			await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
			if (!await reader.ReadAsync(cancellationToken))
			{
				return null;
			}

			string nom = reader.GetString(reader.GetOrdinal("nom"));
			string prenom = reader.GetString(reader.GetOrdinal("prenom"));
			int idRole = reader.GetInt32(reader.GetOrdinal("idRole"));
			int? idZone = reader.IsDBNull(reader.GetOrdinal("idZone"))
				? null
				: reader.GetInt32(reader.GetOrdinal("idZone"));

			return new Utilisateur(idUtilisateur, nom, prenom, login, idRole, idZone);
		}
	}
}
