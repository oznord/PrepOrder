using System.Data;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.DTO;

namespace PrepOrder.BDD.Data
{
    // Cette classe rassemble les lectures et actions utilisées par les nouveaux écrans Responsable.
    internal sealed class ResponsableData
    {
        // Cette lecture sert à la fois au tableau de suivi et à la liste des bons à affecter.
        public async Task<List<BonSuivi>> GetBonsAsync(int? idZone = null, CancellationToken cancellationToken = default)
        {
            List<BonSuivi> bons = new List<BonSuivi>();
            await using SqlConnection connection = await Connexion.OpenConnectionAsync(cancellationToken);
            await using SqlCommand command = new SqlCommand("PRC_GET_SUIVI_RESPONSABLE", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@idZone", SqlDbType.Int).Value = idZone.HasValue ? idZone.Value : DBNull.Value;

            await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                bons.Add(new BonSuivi
                {
                    IdBon = Convert.ToInt32(reader["idBon"]),
                    IdCommande = Convert.ToInt32(reader["idCommande"]),
                    IdZone = Convert.ToInt32(reader["idZone"]),
                    IdUtilisateur = reader["idUtilisateur"] == DBNull.Value ? null : Convert.ToInt32(reader["idUtilisateur"]),
                    Zone = Convert.ToString(reader["libelleZone"]) ?? string.Empty,
                    Preparateur = Convert.ToString(reader["preparateur"]) ?? string.Empty,
                    Magasin = Convert.ToString(reader["nomMagasin"]) ?? string.Empty,
                    DateLivraison = reader["dateLivraisonPrevue"] == DBNull.Value ? null : Convert.ToDateTime(reader["dateLivraisonPrevue"]),
                    Statut = Convert.ToString(reader["libelleStatut"]) ?? string.Empty,
                    IdStatut = Convert.ToInt32(reader["idStatut"]),
                    NombreProduits = Convert.ToInt32(reader["nombreProduits"]),
                    QuantiteDemandee = Convert.ToInt32(reader["quantiteDemandee"]),
                    DateAssignation = reader["dateAssignation"] == DBNull.Value ? null : Convert.ToDateTime(reader["dateAssignation"]),
                    DateDebut = reader["dateDebut"] == DBNull.Value ? null : Convert.ToDateTime(reader["dateDebut"]),
                    DateFin = reader["dateFin"] == DBNull.Value ? null : Convert.ToDateTime(reader["dateFin"])
                });
            }

            return bons;
        }

        // La procédure ne renvoie que les comptes actifs dont le rôle et la zone correspondent.
        public async Task<List<PreparateurOption>> GetPreparateursAsync(int idZone, CancellationToken cancellationToken = default)
        {
            List<PreparateurOption> preparateurs = new List<PreparateurOption>();
            await using SqlConnection connection = await Connexion.OpenConnectionAsync(cancellationToken);
            await using SqlCommand command = new SqlCommand("PRC_GET_PREPARATEURS_ZONE", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@idZone", SqlDbType.Int).Value = idZone;

            await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                preparateurs.Add(new PreparateurOption
                {
                    IdUtilisateur = Convert.ToInt32(reader["idUtilisateur"]),
                    NomComplet = Convert.ToString(reader["nomComplet"]) ?? string.Empty,
                    Login = Convert.ToString(reader["login"]) ?? string.Empty
                });
            }

            return preparateurs;
        }

        // La règle de zone est revérifiée par SQL au moment de l'enregistrement.
        public async Task AssignerBonAsync(int idBon, int idUtilisateur, CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection = await Connexion.OpenConnectionAsync(cancellationToken);
            await using SqlCommand command = new SqlCommand("PRC_ASSIGNER_BON_PREPARATION", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@idBon", SqlDbType.Int).Value = idBon;
            command.Parameters.Add("@idUtilisateur", SqlDbType.Int).Value = idUtilisateur;
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        // Les mots de passe ne sont jamais renvoyés dans la liste des comptes.
        public async Task<List<CompteUtilisateur>> GetComptesAsync(CancellationToken cancellationToken = default)
        {
            List<CompteUtilisateur> comptes = new List<CompteUtilisateur>();
            await using SqlConnection connection = await Connexion.OpenConnectionAsync(cancellationToken);
            await using SqlCommand command = new SqlCommand("PRC_GET_UTILISATEURS_RESPONSABLE", connection);
            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                comptes.Add(new CompteUtilisateur
                {
                    IdUtilisateur = Convert.ToInt32(reader["idUtilisateur"]),
                    Nom = Convert.ToString(reader["nom"]) ?? string.Empty,
                    Prenom = Convert.ToString(reader["prenom"]) ?? string.Empty,
                    Login = Convert.ToString(reader["login"]) ?? string.Empty,
                    Actif = Convert.ToBoolean(reader["actifUtilisateur"]),
                    IdRole = Convert.ToInt32(reader["idRole"]),
                    Role = Convert.ToString(reader["libelleRole"]) ?? string.Empty,
                    IdZone = reader["idZone"] == DBNull.Value ? null : Convert.ToInt32(reader["idZone"]),
                    Zone = Convert.ToString(reader["libelleZone"]) ?? "Aucune zone"
                });
            }

            return comptes;
        }

        // Un mot de passe vide en modification signifie qu'on conserve le hash actuel.
        public async Task EnregistrerCompteAsync(CompteUtilisateur compte, string? hashMotDePasse, int idActeur, CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection = await Connexion.OpenConnectionAsync(cancellationToken);
            await using SqlCommand command = new SqlCommand("PRC_ENREGISTRER_UTILISATEUR", connection);
            command.CommandType = CommandType.StoredProcedure;
            SqlParameter idUtilisateur = command.Parameters.Add("@idUtilisateur", SqlDbType.Int);
            idUtilisateur.Direction = ParameterDirection.InputOutput;
            idUtilisateur.Value = compte.IdUtilisateur;
            command.Parameters.Add("@nom", SqlDbType.NVarChar, 50).Value = compte.Nom;
            command.Parameters.Add("@prenom", SqlDbType.NVarChar, 50).Value = compte.Prenom;
            command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = compte.Login;
            command.Parameters.Add("@hashMotDePasse", SqlDbType.VarChar, 255).Value = string.IsNullOrWhiteSpace(hashMotDePasse) ? DBNull.Value : hashMotDePasse;
            command.Parameters.Add("@actifUtilisateur", SqlDbType.Bit).Value = compte.Actif;
            command.Parameters.Add("@idActeur", SqlDbType.Int).Value = idActeur;
            command.Parameters.Add("@idRole", SqlDbType.Int).Value = compte.IdRole;
            command.Parameters.Add("@idZone", SqlDbType.Int).Value = compte.IdZone.HasValue ? compte.IdZone.Value : DBNull.Value;
            await command.ExecuteNonQueryAsync(cancellationToken);
            compte.IdUtilisateur = Convert.ToInt32(idUtilisateur.Value);
        }

        // La désactivation garde les liens historiques avec les commandes.
        public async Task DesactiverCompteAsync(int idUtilisateur, int idActeur, CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection = await Connexion.OpenConnectionAsync(cancellationToken);
            await using SqlCommand command = new SqlCommand("PRC_DESACTIVER_UTILISATEUR", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@idUtilisateur", SqlDbType.Int).Value = idUtilisateur;
            command.Parameters.Add("@idActeur", SqlDbType.Int).Value = idActeur;
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
