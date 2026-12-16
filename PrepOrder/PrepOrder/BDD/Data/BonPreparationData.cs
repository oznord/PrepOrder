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
    internal class BonPreparationData
    {
        //CancellationToken permet d'annuler le processus quand on clique sur un autre élément d'une
        //liste si le chargement du premier élément sélectionné n'est pas encore chargé'
        public async Task<List<BonPreparation>> GetAllBonsPreparationAsync(
            CancellationToken cancellationToken = default)
        {
            List<BonPreparation> elements = new List<BonPreparation>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

			//Création d'une commande s'appellant PRC_GET_BON_PREPARATION
			await using SqlCommand command =
                new SqlCommand("PRC_GET_BON_PREPARATION", connection);

            //On indique que la commande correspond à une procédure stockée (et non une requête SQL)
            command.CommandType = CommandType.StoredProcedure;

            //On exécute la commande et on récupère les résultats sous forme de lecteur de données
            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                BonPreparation element = new BonPreparation(
                    Convert.ToInt32(reader["idBon"]),
                    Convert.ToDateTime(reader["dateAssignation"]),
                    Convert.ToDateTime(reader["dateDebut"]),
                    Convert.ToDateTime(reader["dateFin"]),
                    Convert.ToInt32(reader["idZone"]),
                    Convert.ToInt32(reader["idCommande"]),
                    reader["idUtilisateur"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["idUtilisateur"]),
                    Convert.ToInt32(reader["idStatut"])
                );

                elements.Add(element);
            }

            return elements;
        }
    }
}
