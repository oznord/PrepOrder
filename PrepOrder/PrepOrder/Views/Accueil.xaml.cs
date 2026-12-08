using System.Globalization;
using System.Windows;
using System.Windows.Controls;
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

            //On rend Accueil actif au chargement de la page
			ActiverMenu(btnAccueil);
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

		// Bouton « Accueil » de la barre latérale (déjà relié à Button_Click)
		private void Button_Click(object sender, RoutedEventArgs e)
		{
			PageContent.Content = null;
			PageContent.Visibility = Visibility.Collapsed;
			DashboardContent.Visibility = Visibility.Visible;
			ActiverMenu(btnAccueil);
		}

		// Bouton « Préparateur de commandes »
		private void PreparateurButton_Click(object sender, RoutedEventArgs e)
		{
			if (_utilisateurConnecte is null) return;

			DashboardContent.Visibility = Visibility.Collapsed;
			PageContent.Content = new PreparateurView(_utilisateurConnecte.IdUtilisateur);
			PageContent.Visibility = Visibility.Visible;
			ActiverMenu(btnPreparateur);
		}

		// Bouton « Cariste »
		private void CaristeButton_Click(object sender, RoutedEventArgs e)
		{
			if (_utilisateurConnecte is null) return;

			DashboardContent.Visibility = Visibility.Collapsed;
			PageContent.Content = new CaristeView(_utilisateurConnecte.IdUtilisateur);
			PageContent.Visibility = Visibility.Visible;
			ActiverMenu(btnCariste);
		}

		// Met en évidence le bouton de la page affichée
		private void ActiverMenu(Button actif)
		{
			Brush fondActif = new SolidColorBrush(Color.FromRgb(0x37, 0x3B, 0x40));
			Brush texteActif = Brushes.White;
			Brush texteNormal = new SolidColorBrush(Color.FromRgb(0xD2, 0xD5, 0xD9));

			foreach (Button bouton in new[] { btnAccueil, btnPreparateur, btnCariste })
			{
				bool estActif = ReferenceEquals(bouton, actif);
				bouton.Background = estActif ? fondActif : Brushes.Transparent;
				bouton.Foreground = estActif ? texteActif : texteNormal;
			}
		}
	}
}
