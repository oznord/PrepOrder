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
    internal class StatutData
    {
        public async Task<List<Statut>> GetAllStatutsAsync(
            CancellationToken cancellationToken = default)
        {
            List<Statut> elements = new List<Statut>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_STATUT", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Statut element = new Statut(
                    Convert.ToInt32(reader["idStatut"]),
                    Convert.ToString(reader["libelleStatut"]) ?? string.Empty,
                    Convert.ToInt32(reader["idTypeStatut"])
                );

                elements.Add(element);
            }

            return elements;
        }
    }
}
