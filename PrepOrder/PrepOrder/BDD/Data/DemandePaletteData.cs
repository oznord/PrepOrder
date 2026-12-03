using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.Models;

namespace PrepOrder.BDD.Data
{
    internal class DemandePaletteData
    {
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

                DemandePalette element = new DemandePalette(
                    reader.GetInt32(reader.GetOrdinal("idDemande")),
                    reader.GetDateTime(reader.GetOrdinal("dateDemande")),
                    dateTraitement,
                    reader.GetInt32(reader.GetOrdinal("idUtilisateurDemandeur")),
                    idUtilisateurCariste,
                    reader.GetInt32(reader.GetOrdinal("idStatut")),
                    reader.GetInt32(reader.GetOrdinal("idProduit")),
                    reader.GetInt32(reader.GetOrdinal("idPalette"))
                );

                elements.Add(element);
            }

            return elements;
        }
    }
}
