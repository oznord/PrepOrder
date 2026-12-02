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
    internal class SignalementData
    {
        public async Task<List<Signalement>> GetAllSignalementsAsync(
            CancellationToken cancellationToken = default)
        {
            List<Signalement> elements = new List<Signalement>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_SIGNALEMENT", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Signalement element = new Signalement(
                    Convert.ToInt32(reader["idSignalement"]),
                    Convert.ToDateTime(reader["dateSignalement"]),
                    Convert.ToString(reader["commentaire"]) ?? string.Empty,
                    Convert.ToString(reader["typeProbleme"]) ?? string.Empty,
                    Convert.ToInt32(reader["idUtilisateur"]),
                    Convert.ToInt32(reader["idBon"]),
                    Convert.ToInt32(reader["idProduit"])
                );

                elements.Add(element);
            }

            return elements;
        }
    }
}
