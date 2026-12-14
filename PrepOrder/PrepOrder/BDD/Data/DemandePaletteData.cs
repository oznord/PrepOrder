using System;
using System.Collections.Generic;
using System.Data;
using System.Net.NetworkInformation;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.DTO;
using PrepOrder.Models;

namespace PrepOrder.BDD.Data
{
    internal class DemandePaletteData
    {
        //Récupérer toutes les palettes de la table
        public async Task<List<DemandePalette>> GetAllDemandesPaletteAsync(
            CancellationToken cancellationToken = default)
        {
            List<DemandePalette> elements = new List<DemandePalette>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_DEMANDE_PALETTE", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                int ordinalDateTraitement = reader.GetOrdinal("dateTraitement");
                DateTime dateTraitement = reader.IsDBNull(ordinalDateTraitement)
                    ? DateTime.MinValue
                    : reader.GetDateTime(ordinalDateTraitement);

                int ordinalUtilisateurCariste = reader.GetOrdinal("idUtilisateurCariste");
                int? idUtilisateurCariste = reader.IsDBNull(ordinalUtilisateurCariste)
                    ? (int?)null
                    : reader.GetInt32(ordinalUtilisateurCariste);

				int ordinalPalette = reader.GetOrdinal("idPalette");
				int? idPalette = reader.IsDBNull(ordinalPalette)
					? (int?)null
					: reader.GetInt32(ordinalPalette);

                DemandePalette element = new DemandePalette(
                    reader.GetInt32(reader.GetOrdinal("idDemande")),
                    reader.GetDateTime(reader.GetOrdinal("dateDemande")),
                    dateTraitement,
                    reader.GetInt32(reader.GetOrdinal("idUtilisateurDemandeur")),
                    idUtilisateurCariste,
                    reader.GetInt32(reader.GetOrdinal("idStatut")),
                    reader.GetInt32(reader.GetOrdinal("idProduit")),
                    idPalette
                );

                elements.Add(element);
            }

            return elements;
        }

        //Fonction récupérant les demandes en attente pour le cariste
		public async Task<List<DemandeEnAttente>> GetDemandesEnAttenteAsync(
	        int? idZone = null, CancellationToken cancellationToken = default)
		{
			List<DemandeEnAttente> demandes = new List<DemandeEnAttente>();

			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			await using SqlCommand command =
				new SqlCommand("PRC_GET_DEMANDE_PALETTE_EN_ATTENTE", connection);
			command.CommandType = CommandType.StoredProcedure;

			// NULL côté SQL = "toutes les zones"
			command.Parameters.Add("@idZone", SqlDbType.Int).Value = (object?)idZone ?? DBNull.Value;

			await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

			while (await reader.ReadAsync(cancellationToken))
			{
				int ordQuantite = reader.GetOrdinal("quantitePalette"); //Recup de la quantite pour alléger code juste après

				demandes.Add(new DemandeEnAttente
				(
					reader.GetInt32(reader.GetOrdinal("idDemande")),
					reader.GetDateTime(reader.GetOrdinal("dateDemande")),
					reader.GetInt32(reader.GetOrdinal("idProduit")),
					reader.GetInt32(reader.GetOrdinal("idStatut")),
					reader.GetString(reader.GetOrdinal("libelleStatut")),
					reader.GetString(reader.GetOrdinal("nomProduit")),
					reader.GetInt32(reader.GetOrdinal("idZone")), 
					reader.GetString(reader.GetOrdinal("codeDestination")),
					reader.GetString(reader.GetOrdinal("libelleZone")),
					reader.IsDBNull(ordQuantite) ? (int?)null : reader.GetInt32(ordQuantite)
				));
			}

			return demandes;
		}

		// Confirmer la dépose d'une palette
		public async Task ConfirmerDeposeAsync(ConfirmationDepose confirmation)
		{
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync();

			await using SqlCommand command =
				new SqlCommand("PRC_CONFIRMER_DEPOSE", connection);

			command.CommandType = CommandType.StoredProcedure;

			//On ajoute les paramètres pour les envoyer dans la procédure
			command.Parameters.Add("@idDemande", SqlDbType.Int).Value = confirmation.IdDemande;
			command.Parameters.Add("@idUtilisateurCariste", SqlDbType.Int).Value = confirmation.IdUtilisateurCariste;
			command.Parameters.Add("@idPalette", SqlDbType.Int).Value = confirmation.IdPalette;

			//Exécute la requête sans retourner les lignes de résultat
			await command.ExecuteNonQueryAsync();
		}





	}
}
