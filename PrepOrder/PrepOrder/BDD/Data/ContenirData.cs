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
    internal class ContenirData
    {
        public async Task<List<Contenir>> GetAllContenusAsync(
            CancellationToken cancellationToken = default)
        {
            List<Contenir> elements = new List<Contenir>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_CONTENIR", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Contenir element = new Contenir(
                    Convert.ToInt32(reader["idBon"]),
                    Convert.ToInt32(reader["idProduit"]),
                    Convert.ToInt32(reader["quantiteDemandee"]),
                    Convert.ToInt32(reader["quantitePreparee"])
                );

                elements.Add(element);
            }

            return elements;
        }
    }
}
