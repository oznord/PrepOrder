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
    internal class ProduitData
    {
        public async Task<List<Produit>> GetAllProduitsAsync(
            CancellationToken cancellationToken = default)
        {
            List<Produit> elements = new List<Produit>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_PRODUIT", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Produit element = new Produit(
                    reader.GetInt32(reader.GetOrdinal("idProduit")),
                    Convert.ToString(reader["nomProduit"]) ?? string.Empty,
                    reader.GetInt32(reader.GetOrdinal("stockPicking"))
                );

                // La procédure renvoie également idEmplacement, mais le modèle Produit
                // actuel ne possède pas cet attribut ni de paramètre correspondant.
                elements.Add(element);
            }

            return elements;
        }
    }
}
