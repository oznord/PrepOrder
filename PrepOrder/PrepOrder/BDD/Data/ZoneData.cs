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
	internal class ZoneData
	{
		public async Task<List<Zone>> GetAllZonesAsync(
				CancellationToken cancellationToken = default)
		{
			List<Zone> zones = new List<Zone>();

			// Utilisation de ta classe Connexion
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			await using SqlCommand command =
				new SqlCommand("PRC_GET_ZONE", connection);

			// Indiquer que l'on utilise une procédure stockée
			command.CommandType = CommandType.StoredProcedure;

			// Exécuter la procédure stockée
			await using SqlDataReader reader =
				await command.ExecuteReaderAsync(cancellationToken);

			// Parcourir les résultats
			while (await reader.ReadAsync(cancellationToken))
			{
				Zone zone = new Zone
				(
					Convert.ToInt32(reader["idZone"]),
					reader["libelleZone"].ToString()
				);


				zones.Add(zone);
			}

			return zones;
		}
	}
}
