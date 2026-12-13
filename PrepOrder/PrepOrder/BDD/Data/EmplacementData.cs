using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.DTO;
using PrepOrder.Models;

namespace PrepOrder.BDD.Data
{
    internal class EmplacementData
    {
        public async Task<List<Emplacement>> GetAllEmplacementsAsync(
            CancellationToken cancellationToken = default)
        {
            List<Emplacement> elements = new List<Emplacement>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_EMPLACEMENT", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                // La procédure renvoie codeEmplacement, alors que le modèle attend
                // idPalette. Ces deux champs ne correspondent pas : idPalette reste null.
                int? idPalette = null;

                Emplacement element = new Emplacement(
                    reader.GetInt32(reader.GetOrdinal("idEmplacement")),
                    reader.GetInt32(reader.GetOrdinal("numeroAllee")),
                    reader.GetInt32(reader.GetOrdinal("etage")),
                    reader.GetInt32(reader.GetOrdinal("numeroEmplacement")),
                    idPalette,
                    reader.GetInt32(reader.GetOrdinal("idZone"))
                );

                elements.Add(element);
            }

            return elements;
        }


        public async Task<List<AlleeParZone>> GetAlleesByZoneAsync(
            Zone uneZone, CancellationToken cancellationToken = default)
        {
            List<AlleeParZone> elements = new List<AlleeParZone>();

            await using SqlConnection connection = await Connexion.OpenConnectionAsync(cancellationToken);
            await using SqlCommand command = new SqlCommand("PRC_GET_ALLEEBYZONE", connection);
            command.CommandType = CommandType.StoredProcedure;
			//On ajoute les paramètres pour les envoyer dans la procédure
			command.Parameters.Add("@idZone", SqlDbType.Int).Value = uneZone.getIdZone();

			await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                AlleeParZone element = new AlleeParZone(
                    Convert.ToInt32(reader["numeroAllee"])
                );

                elements.Add(element);
            }

            return elements;
        }

	}
}
