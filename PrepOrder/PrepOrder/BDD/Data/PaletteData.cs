using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.DTO;
using PrepOrder.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using 

namespace PrepOrder.BDD.Data
{
    internal class PaletteData
    {
        public async Task<List<Palette>> GetAllPalettesAsync(
            CancellationToken cancellationToken = default)
        {
            List<Palette> elements = new List<Palette>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_PALETTE", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Palette element = new Palette(
                    Convert.ToInt32(reader["idPalette"]),
                    Convert.ToInt32(reader["quantiteInitiale"]),
                    Convert.ToInt32(reader["quantiteRestante"]),
                    Convert.ToDateTime(reader["dateReception"]),
                    Convert.ToInt32(reader["idStatut"]),
                    Convert.ToInt32(reader["idProduit"]),
                    reader["idEmplacement"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["idEmplacement"])
                );

                elements.Add(element);
            }

            return elements;
        }

        //Fonction récupérant la liste des palettes disponibles pour le picking pour un produit donné
        public async Task<List<PaletteDisponible>> GetPalettesDisponiblesAsync(int idProduit)
        {
            List<PaletteDisponible> palettes = new();

            await using SqlConnection connection = await Connexion.OpenConnectionAsync(default);

            await using SqlCommand command = new SqlCommand(
                "PRC_GET_PALETTES_DISPONIBLES", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@idProduit", SqlDbType.Int).Value = idProduit;

            await using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                palettes.Add(new PaletteDisponible(
                    reader.GetInt32(0),    // IdPalette
                    reader.GetInt32(1),    // QuantiteRestante
                    reader.GetDateTime(2), // DateReception
                    reader.GetInt32(3),    // IdProduit
                    reader.GetInt32(5),    // IdEmplacement
                    reader.GetString(4),   // NomProduit
                    reader.GetInt32(6),    // NumeroAllee
                    reader.GetInt32(7),    // Etage
                    reader.GetInt32(8),    // NumeroEmplacement
                    reader.GetInt32(10),   // IdZone
                    reader.GetString(9)    // LibelleStatut
                ));
            }

            return palettes;
        }

    }
}
