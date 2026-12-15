using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.BDD.Data;
using PrepOrder.Models;

namespace PrepOrder.Views
{
    public partial class Accueil : Window
    {
        private Utilisateur? _utilisateurConnecte;
        private List<Role> _roles = new List<Role>();

        public Accueil()
        {
        }

        internal Accueil(Utilisateur? utilisateurConnecte)
        {
            InitializeComponent();
            _utilisateurConnecte = utilisateurConnecte;

			// Afficher la date du jour
			CultureInfo frenchCulture = CultureInfo.GetCultureInfo("fr-FR");
            string today = DateTime.Today.ToString("dddd d MMMM yyyy", frenchCulture);
            DateDuJourText.Text = char.ToUpper(today[0], frenchCulture) + today[1..];
            DateStatutText.Text = DateTime.Today.ToString("dd/MM/yyyy", frenchCulture);

            // Afficher les informations de l'utilisateur
            if (_utilisateurConnecte != null)
            {
                string nomComplet = _utilisateurConnecte.Prenom + " " + _utilisateurConnecte.Nom;
                string zone = "Zone #" + _utilisateurConnecte.IdZone;
                if (!_utilisateurConnecte.IdZone.HasValue)
                {
                    zone = "Aucune zone associée";
                }

				UserNameText.Text = nomComplet;
				SessionUserText.Text = nomComplet;
				AccountNameText.Text = nomComplet;
				AccountLoginText.Text = _utilisateurConnecte.Login;
				AccountZoneText.Text = zone;
			}
		}

		private async void Accueil_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Vérifier la connexion à la base de données
                try
                {
                    SqlConnection connection = await Connexion.OpenConnectionAsync();
                    ConnectionStatusText.Text = "Connecté au serveur";
                    ConnectionStatusText.Foreground = new SolidColorBrush(Color.FromRgb(56, 120, 88));
                    ConnectionStatusIndicator.Fill = new SolidColorBrush(Color.FromRgb(56, 120, 88));
                    connection.Close();
                }
                catch (SqlException ex)
                {
                    ConnectionStatusText.Text = "Non connecté au serveur";
                    ConnectionStatusText.Foreground = new SolidColorBrush(Color.FromRgb(137, 144, 153));
                    ConnectionStatusIndicator.Fill = new SolidColorBrush(Color.FromRgb(137, 144, 153));
                    MessageBox.Show($"Erreur de connexion SQL: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Charger les rôles depuis la BDD
                await ChargerRoles();

                // Afficher le rôle de l'utilisateur
                AfficherRoleUser();

                // Afficher/masquer le menu selon le rôle
                await AfficherMenuSelon();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement: {ex.Message}\n\n{ex.StackTrace}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ChargerRoles()
        {
            try
            {
                RoleData roleData = new RoleData();
                _roles = await roleData.GetAllRolesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }
        }

        private void AfficherRoleUser()
        {
            Role roleUser = null;
            bool trouve = false;
            int i = 0;

            // Chercher le rôle dans la boucle
            while (i < _roles.Count && !trouve)
            {
                if (_roles[i].IdRole == _utilisateurConnecte?.IdRole)
                {
                    roleUser = _roles[i];
                    trouve = true;
                }
                i++;
            }

            // Afficher si on a trouvé
            if (roleUser != null)
            {
                SessionRoleText.Text = roleUser.LibelleRole;
                AccountRoleText.Text = roleUser.LibelleRole;
            }
        }

        private async Task AfficherMenuSelon()
        {
            RoleData roleData = new RoleData();
            Role? roleUser = await roleData.GetRoleByUserIdAsync(_utilisateurConnecte.IdUtilisateur);

            if (roleUser != null)
            {
                // Utiliser le libellé du rôle depuis la BDD
                //btnResponsable.Visibility = (roleUser.IdRole == 1) ? Visibility.Visible : Visibility.Collapsed;
                btnPreparateur.Visibility = (roleUser.IdRole == 3) ? Visibility.Visible : Visibility.Collapsed;
                btnCariste.Visibility = (roleUser.IdRole == 2) ? Visibility.Visible : Visibility.Collapsed;
                btnRacks.Visibility = (roleUser.IdRole == 2) ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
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

		// Bouton « Accueil » de la barre latérale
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
			if (_utilisateurConnecte is not null)
            {
				DashboardContent.Visibility = Visibility.Collapsed;
				PageContent.Content = new PreparateurView(_utilisateurConnecte.IdUtilisateur);
				PageContent.Visibility = Visibility.Visible;
				ActiverMenu(btnPreparateur);
			}			
		}

		// Bouton « Cariste »
		private void CaristeButton_Click(object sender, RoutedEventArgs e)
		{
			if (_utilisateurConnecte is not null) 
            {
				DashboardContent.Visibility = Visibility.Collapsed;
				PageContent.Content = new CaristeView(_utilisateurConnecte.IdUtilisateur);
				PageContent.Visibility = Visibility.Visible;
				ActiverMenu(btnCariste);
			}
		}

		// Bouton « Cariste »
		private void RacksButton_Click(object sender, RoutedEventArgs e)
		{
			if (_utilisateurConnecte is not null)
			{
				DashboardContent.Visibility = Visibility.Collapsed;
				PageContent.Content = new RacksStockageView(_utilisateurConnecte.IdUtilisateur);
				PageContent.Visibility = Visibility.Visible;
				ActiverMenu(btnRacks);
			}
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
