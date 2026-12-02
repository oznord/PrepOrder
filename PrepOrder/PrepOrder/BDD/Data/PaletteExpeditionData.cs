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
    internal class PaletteExpeditionData
    {
        public async Task<List<PaletteExpedition>> GetAllPalettesExpeditionAsync(
            CancellationToken cancellationToken = default)
        {
            List<PaletteExpedition> elements = new List<PaletteExpedition>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_PALETTE_EXPEDITION", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                PaletteExpedition element = new PaletteExpedition(
                    Convert.ToInt32(reader["idPaletteExp"]),
                    Convert.ToString(reader["numero"]) ?? string.Empty,
                    Convert.ToDateTime(reader["dateCreation"]),
                    Convert.ToInt32(reader["idStatut"]),
                    Convert.ToInt32(reader["idBon"])
                );

                elements.Add(element);
            }

            return elements;
        }
    }
}
