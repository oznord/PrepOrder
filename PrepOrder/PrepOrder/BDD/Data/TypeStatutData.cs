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
    internal class TypeStatutData
    {
        public async Task<List<TypeStatut>> GetAllTypesStatutAsync(
            CancellationToken cancellationToken = default)
        {
            List<TypeStatut> elements = new List<TypeStatut>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_TYPE_STATUT", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                TypeStatut element = new TypeStatut(
                    Convert.ToInt32(reader["idTypeStatut"]),
                    Convert.ToString(reader["libelleTypeStatut"]) ?? string.Empty
                );

                elements.Add(element);
            }

            return elements;
        }
    }
}
