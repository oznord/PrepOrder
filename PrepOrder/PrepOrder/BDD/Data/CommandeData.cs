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
    internal class CommandeData
    {
        public async Task<List<Commande>> GetAllCommandesAsync(
            CancellationToken cancellationToken = default)
        {
            List<Commande> elements = new List<Commande>();

            //Connexion à la base de données
            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            //Préparation de la procédure stockée
            await using SqlCommand command =
                new SqlCommand("PRC_GET_COMMANDE", connection);

            command.CommandType = CommandType.StoredProcedure;

            //Exécution de la procédure stockée
            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            //Lecture des résultats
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

		public async Task<List<DetailCommande>> GetDetailCommandeAsync(
			int idCommande,
			CancellationToken cancellationToken = default)
		{
			List<DetailCommande> elements = new List<DetailCommande>();

			//Connexion à la base de données
			await using SqlConnection connection =
				await Connexion.OpenConnectionAsync(cancellationToken);

			//Préparation de la procédure stockée
			await using SqlCommand command =
				new SqlCommand("PRC_GET_DETAIL_COMMANDE", connection);

			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add("@idCommande", SqlDbType.Int).Value = idCommande;

			//Exécution de la procédure stockée
			await using SqlDataReader reader =
				await command.ExecuteReaderAsync(cancellationToken);

			//Lecture des résultats
			while (await reader.ReadAsync(cancellationToken))
			{
				DetailCommande element = new DetailCommande(
					Convert.ToInt32(reader["idBon"]),
					reader["dateDebut"] == DBNull.Value
						? (DateTime?)null
						: Convert.ToDateTime(reader["dateDebut"]),
					Convert.ToInt32(reader["quantiteDemandee"]),
					Convert.ToInt32(reader["quantitePreparee"]),
					Convert.ToInt32(reader["idProduit"]),
					Convert.ToString(reader["nomProduit"]) ?? string.Empty,
					Convert.ToInt32(reader["stockPicking"]),
					Convert.ToInt32(reader["numeroAllee"]),
					Convert.ToInt32(reader["etage"]),
					Convert.ToInt32(reader["numeroEmplacement"]),
					Convert.ToString(reader["codeEmplacement"]) ?? string.Empty
				);

				elements.Add(element);
			}

			return elements;
		}
	}
