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
    internal class CommandeData
    {
        public async Task<List<Commande>> GetAllCommandesAsync(
            CancellationToken cancellationToken = default)
        {
            List<Commande> elements = new List<Commande>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_COMMANDE", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Commande element = new Commande(
                    Convert.ToInt32(reader["idCommande"]),
                    Convert.ToDateTime(reader["dateCommande"]),
                    Convert.ToDateTime(reader["dateImport"]),
                    Convert.ToString(reader["nomFichierCsv"]) ?? string.Empty,
                    Convert.ToDateTime(reader["dateLivraisonPrevue"]),
                    Convert.ToInt32(reader["idUtilisateur"]),
                    Convert.ToInt32(reader["idMagasin"])
                );

                elements.Add(element);
            }

            return elements;
        }
    }
}
