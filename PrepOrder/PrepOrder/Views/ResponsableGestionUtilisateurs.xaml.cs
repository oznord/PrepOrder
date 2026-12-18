using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD.Data;
using PrepOrder.DTO;
using PrepOrder.Models;

namespace PrepOrder.Views
{
    public partial class ResponsableGestionUtilisateurs : UserControl
    {
        private readonly ResponsableData _responsableData = new ResponsableData();
        private List<Role> _roles = new List<Role>();
        private List<ZoneOption> _zones = new List<ZoneOption>();
        private int _idCompteEnCours;

        public int IdActeur { get; set; }

        public ResponsableGestionUtilisateurs()
        {
            InitializeComponent();
        }

        // À l'ouverture, les choix de rôles, de zones et les comptes sont chargés depuis la base.
        private async void GestionUtilisateurs_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                RoleData roleData = new RoleData();
                ZoneData zoneData = new ZoneData();
                _roles = await roleData.GetAllRolesAsync();
                List<Zone> zonesBase = await zoneData.GetAllZonesAsync();
                _zones.Clear();
                foreach (Zone zone in zonesBase)
                {
                    _zones.Add(new ZoneOption { IdZone = zone.getIdZone(), LibelleZone = zone.getLibelleZone() });
                }

                CompteRoleComboBox.ItemsSource = _roles;
                CompteZoneComboBox.ItemsSource = _zones;
                if (_roles.Count > 0)
                {
                    CompteRoleComboBox.SelectedIndex = 0;
                }

                await ChargerComptesAsync();
            }
            catch (SqlException exception)
            {
                AfficherErreur("Le chargement des comptes a échoué.", exception);
            }
        }

        // Après chaque action, on recharge les comptes pour afficher l'état réellement enregistré.
        private async Task ChargerComptesAsync(int? idSelectionner = null)
        {
            List<CompteUtilisateur> comptes = await _responsableData.GetComptesAsync();
            ComptesDataGrid.ItemsSource = comptes;
            ComptesDataGrid.SelectedItem = null;

            if (idSelectionner.HasValue)
            {
                int i = 0;
                bool trouve = false;

                while(i < comptes.Count && !trouve)
                {
                    if (comptes[i].IdUtilisateur == idSelectionner.Value)
                    {
                        ComptesDataGrid.SelectedItem = comptes[i];
                        trouve = true;
                    }
                    i++;
                }

            }

        }

        // Ce bouton prépare un formulaire vide sans changer les comptes déjà enregistrés.
        private void NouveauCompte_Click(object sender, RoutedEventArgs e)
        {
            _idCompteEnCours = 0;
            CompteFormTitre.Text = "Créer un compte";
            CompteNomTextBox.Clear();
            ComptePrenomTextBox.Clear();
            CompteLoginTextBox.Clear();
            CompteMotDePasseBox.Clear();
            CompteActifCheckBox.IsChecked = true;
            CompteZoneComboBox.SelectedIndex = -1;
            DesactiverCompteButton.IsEnabled = false;
            CompteStatutText.Text = "Le mot de passe est obligatoire pour un nouveau compte.";
            if (_roles.Count > 0)
            {
                CompteRoleComboBox.SelectedIndex = 0;
            }
        }

        // Choisir un compte remplit le formulaire pour pouvoir le modifier ou le désactiver.
        private void CompteSelection_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (ComptesDataGrid.SelectedItem is CompteUtilisateur compte)
            {
                _idCompteEnCours = compte.IdUtilisateur;
                CompteFormTitre.Text = "Modifier le compte de " + compte.NomComplet;
                CompteNomTextBox.Text = compte.Nom;
                ComptePrenomTextBox.Text = compte.Prenom;
                CompteLoginTextBox.Text = compte.Login;
                CompteMotDePasseBox.Clear();
                CompteActifCheckBox.IsChecked = compte.Actif;
                CompteRoleComboBox.SelectedItem = _roles.FirstOrDefault(role => role.getIdRole() == compte.IdRole); // Plus court que le while pour retrouver le rôle du compte (Le fonctionnement propre est proche du foreach).
                CompteZoneComboBox.SelectedItem = _zones.FirstOrDefault(zone => zone.IdZone == compte.IdZone);
                DesactiverCompteButton.IsEnabled = compte.Actif && compte.IdUtilisateur != IdActeur;
                CompteStatutText.Text = "Laissez le mot de passe vide pour conserver le mot de passe actuel.";
            }
        }

        // La zone est sélectionnable uniquement pour un compte ayant le rôle Préparateur.
        private void CompteRole_Changed(object sender, SelectionChangedEventArgs e)
        {
            Role? role = CompteRoleComboBox.SelectedItem as Role;
            bool estPreparateur = role != null
                && role.getLibelleRole().Trim().Equals("Préparateur", StringComparison.OrdinalIgnoreCase);  // Equals permet de comparer sans tenir compte de la casse et des espaces.
            CompteZoneComboBox.IsEnabled = estPreparateur;
            if (estPreparateur && CompteZoneComboBox.SelectedItem == null && _zones.Count > 0)
            {
                CompteZoneComboBox.SelectedIndex = 0;
            }
            if (!estPreparateur)
            {
                CompteZoneComboBox.SelectedIndex = -1;
            }
        }

        // Le mot de passe est transformé en hash avant d'être envoyé à la procédure stockée.
        private async void EnregistrerCompte_Click(object sender, RoutedEventArgs e)
        {
            Role? role = CompteRoleComboBox.SelectedItem as Role;
            bool estPreparateur = role != null
                && role.getLibelleRole().Trim().Equals("Préparateur", StringComparison.OrdinalIgnoreCase);
            ZoneOption? zone = CompteZoneComboBox.SelectedItem as ZoneOption;
            string motDePasse = CompteMotDePasseBox.Password;

            if (string.IsNullOrWhiteSpace(CompteNomTextBox.Text)
                || string.IsNullOrWhiteSpace(ComptePrenomTextBox.Text)
                || string.IsNullOrWhiteSpace(CompteLoginTextBox.Text)
                || role == null
                || (estPreparateur && zone == null)
                || (_idCompteEnCours == 0 && string.IsNullOrWhiteSpace(motDePasse)))
            {
                CompteStatutText.Text = "Complétez le nom, le prénom, l'identifiant, le rôle et la zone si le compte est préparateur. Un nouveau compte a aussi besoin d'un mot de passe.";
            }
            else
            {
                try
                {
                    CompteUtilisateur compte = new CompteUtilisateur
                    {
                        IdUtilisateur = _idCompteEnCours,
                        Nom = CompteNomTextBox.Text.Trim(),
                        Prenom = ComptePrenomTextBox.Text.Trim(),
                        Login = CompteLoginTextBox.Text.Trim(),
                        Actif = CompteActifCheckBox.IsChecked == true,
                        IdRole = role.getIdRole(),
                        IdZone = estPreparateur ? zone!.IdZone : null
                    };
                    string? hash = string.IsNullOrWhiteSpace(motDePasse)
                        ? null
                        : BCrypt.Net.BCrypt.HashPassword(motDePasse);

                    await _responsableData.EnregistrerCompteAsync(compte, hash, IdActeur);
                    CompteMotDePasseBox.Clear();
                    CompteStatutText.Text = "Le compte a bien été enregistré.";
                    await ChargerComptesAsync(compte.IdUtilisateur);
                }
                catch (SqlException exception)
                {
                    AfficherErreur("Le compte n'a pas pu être enregistré.", exception);
                }
                catch (ArgumentException exception)
                {
                    AfficherErreur("Le mot de passe n'a pas pu être traité.", exception);
                }
            }
        }

        // La désactivation conserve l'historique et évite de supprimer un compte lié aux commandes.
        private async void DesactiverCompte_Click(object sender, RoutedEventArgs e)
        {
            if (ComptesDataGrid.SelectedItem is CompteUtilisateur compte)
            {
                MessageBoxResult confirmation = MessageBox.Show(
                    $"Désactiver le compte de {compte.NomComplet} ? Il ne pourra plus se connecter.",
                    "Confirmer la désactivation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (confirmation == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _responsableData.DesactiverCompteAsync(compte.IdUtilisateur, IdActeur);
                        CompteStatutText.Text = "Le compte a été désactivé. Son historique est conservé.";
                        await ChargerComptesAsync();
                        NouveauCompte_Click(sender, e);
                    }
                    catch (SqlException exception)
                    {
                        AfficherErreur("Le compte n'a pas pu être désactivé.", exception);
                    }
                }
            }
        }

        // Le détail de l'erreur aide à corriger les informations saisies ou le problème SQL.
        private void AfficherErreur(string message, Exception exception)
        {
            CompteStatutText.Text = message;
            MessageBox.Show($"{message}\n\n{exception.Message}", "Gestion des comptes", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
