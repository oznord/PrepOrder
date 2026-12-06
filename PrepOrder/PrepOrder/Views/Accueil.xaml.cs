using System.Globalization;
using System.Windows;
using System.Windows.Media;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.Models;

namespace PrepOrder.Views
{
    public partial class Accueil : Window
    {
        private Utilisateur? _utilisateurConnecte;

        public Accueil() : this(null)
        {
        }

        internal Accueil(Utilisateur? utilisateurConnecte)
        {
            InitializeComponent();
            _utilisateurConnecte = utilisateurConnecte;

            CultureInfo frenchCulture = CultureInfo.GetCultureInfo("fr-FR");
            string today = DateTime.Today.ToString("dddd d MMMM yyyy", frenchCulture);
            DateDuJourText.Text = char.ToUpper(today[0], frenchCulture) + today[1..];
            DateStatutText.Text = DateTime.Today.ToString("dd/MM/yyyy", frenchCulture);

            if (_utilisateurConnecte is not null)
            {
                string nomComplet = $"{_utilisateurConnecte.Prenom} {_utilisateurConnecte.Nom}";
                string role = $"Rôle #{_utilisateurConnecte.IdRole}";
                string zone = _utilisateurConnecte.IdZone.HasValue
                    ? $"Zone #{_utilisateurConnecte.IdZone.Value}"
                    : "Aucune zone associée";

                UserNameText.Text = nomComplet;
                SessionUserText.Text = nomComplet;
                SessionRoleText.Text = role;
                AccountNameText.Text = nomComplet;
                AccountLoginText.Text = _utilisateurConnecte.Login;
                AccountRoleText.Text = role;
                AccountZoneText.Text = zone;
            }
        }

        private async void Accueil_Loaded(object sender, RoutedEventArgs e)
        {

            // Vérification de la connexion à la base de données, purement esthétique

            try
            {
                await using SqlConnection connection = await Connexion.OpenConnectionAsync();
                ConnectionStatusText.Text = "Connecté au serveur";
                ConnectionStatusText.Foreground = new SolidColorBrush(Color.FromRgb(56, 120, 88));
                ConnectionStatusIndicator.Fill = new SolidColorBrush(Color.FromRgb(56, 120, 88));
            }
            catch (SqlException)
            {
                ConnectionStatusText.Text = "Non connecté au serveur";
                ConnectionStatusText.Foreground = new SolidColorBrush(Color.FromRgb(137, 144, 153));
                ConnectionStatusIndicator.Fill = new SolidColorBrush(Color.FromRgb(137, 144, 153));
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {

            // Déconnexion de l'utilisateur et retour à la fenêtre d'authentification

            _utilisateurConnecte = null;
            UserNameText.Text = "—";
            SessionUserText.Text = "—";
            SessionRoleText.Text = "—";
            AccountNameText.Text = "—";
            AccountLoginText.Text = "—";
            AccountRoleText.Text = "—";
            AccountZoneText.Text = "—";

            Authentification authentification = new Authentification();
            authentification.ResetCredentials();
            authentification.Show();
            Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DashboardContent.Visibility = Visibility.Visible;
        }

        private void PreparateurButton_Click(object sender, RoutedEventArgs e)
        {
            Preparateur preparateur = new Preparateur(_utilisateurConnecte.IdUtilisateur);
            preparateur.Show();
            Close();
        }
    }
}
