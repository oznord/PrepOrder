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
                "PRC_GET_PALETTE_DISPONIBLE", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@idProduit", SqlDbType.Int).Value = idProduit;

            await using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                PaletteDisponible element = new PaletteDisponible(
			        Convert.ToInt32(reader["idPalette"]),
			        Convert.ToInt32(reader["quantiteRestante"]),
			        Convert.ToDateTime(reader["dateReception"]),
			        Convert.ToInt32(reader["idProduit"]),
			        Convert.ToInt32(reader["idEmplacement"]),
			        Convert.ToString(reader["nomProduit"]),
			        Convert.ToInt32(reader["numeroAllee"]),
			        Convert.ToInt32(reader["etage"]),
			        Convert.ToInt32(reader["numeroEmplacement"]),
			        Convert.ToInt32(reader["idZone"]),
			        Convert.ToString(reader["libelleStatut"])
		        );

				//Ajout de l'objet à la liste
				palettes.Add(element);

			}

			return palettes;
        }

    }
}
