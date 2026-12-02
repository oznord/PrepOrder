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
    internal class MagasinData
    {
        public async Task<List<Magasin>> GetAllMagasinsAsync(
            CancellationToken cancellationToken = default)
        {
            List<Magasin> elements = new List<Magasin>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_MAGASIN", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Magasin element = new Magasin(
                    Convert.ToInt32(reader["idMagasin"]),
                    Convert.ToString(reader["nomMagasin"]) ?? string.Empty,
                    Convert.ToString(reader["adresse"]) ?? string.Empty,
                    Convert.ToString(reader["ville"]) ?? string.Empty
                );

                elements.Add(element);
            }

            return elements;
        }
    }
}
