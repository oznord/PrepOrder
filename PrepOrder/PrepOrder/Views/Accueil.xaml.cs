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
        // Ces informations servent à personnaliser l'accueil et à adapter le menu au rôle.
        private Utilisateur? _utilisateurConnecte;
        private List<Role> _roles = new List<Role>();

        public Accueil()
        {
        }

        // Après la connexion, on reçoit le compte pour afficher son nom et sa zone.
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

		// À l'ouverture, on vérifie la base puis on prépare le menu selon le rôle.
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

        // Les rôles viennent de la base pour que leur nom affiché reste à jour.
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

        // On retrouve le rôle de la personne connectée parmi les rôles chargés.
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

        // Chaque bouton de module est affiché seulement au rôle qui peut l'utiliser.
        private async Task AfficherMenuSelon()
        {
            RoleData roleData = new RoleData();
            Role? roleUser = await roleData.GetRoleByUserIdAsync(_utilisateurConnecte.IdUtilisateur);

            if (roleUser != null)
            {
                // Utiliser le libellé du rôle depuis la BDD
                ResponsableButton.Visibility = (roleUser.IdRole == 1) ? Visibility.Visible : Visibility.Collapsed;
                PreparateurButton.Visibility = (roleUser.IdRole == 3) ? Visibility.Visible : Visibility.Collapsed;
                CaristerButton.Visibility = (roleUser.IdRole == 2) ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        // On efface les infos du compte avant de revenir à l'écran d'identification.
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
			// On vide le module affiché pour revenir au tableau de bord.
			PageContent.Content = null;
			PageContent.Visibility = Visibility.Collapsed;
			DashboardContent.Visibility = Visibility.Visible;
			ActiverMenu(AccueilButton);
		}

		// Bouton « Responsable »
		private void ResponsableButton_Click(object sender, RoutedEventArgs e)
		{
			// Le module prend la place du tableau d'accueil dans la même fenêtre.
			if (_utilisateurConnecte != null)
			{
				DashboardContent.Visibility = Visibility.Collapsed;
				PageContent.Content = new ResponsableView(_utilisateurConnecte.IdUtilisateur);
				PageContent.Visibility = Visibility.Visible;
				ActiverMenu(ResponsableButton);
			}
		}

		// Bouton « Préparateur de commandes »
		private void PreparateurButton_Click(object sender, RoutedEventArgs e)
		{
			// L'identifiant du compte permet au préparateur de charger ses commandes.
			if (_utilisateurConnecte != null)
			{
				DashboardContent.Visibility = Visibility.Collapsed;
				PageContent.Content = new PreparateurView(_utilisateurConnecte.IdUtilisateur);
				PageContent.Visibility = Visibility.Visible;
				ActiverMenu(PreparateurButton);
			}
		}

		// Met en évidence le bouton de la page affichée
		private void ActiverMenu(Button actif)
		{
			Brush fondActif = new SolidColorBrush(Color.FromRgb(0x37, 0x3B, 0x40));
			Brush texteActif = Brushes.White;
			Brush texteNormal = new SolidColorBrush(Color.FromRgb(0xD2, 0xD5, 0xD9));

			foreach (Button bouton in new[] { AccueilButton, ResponsableButton, PreparateurButton })
			{
				bool estActif = ReferenceEquals(bouton, actif);
				bouton.Background = estActif ? fondActif : Brushes.Transparent;
				bouton.Foreground = estActif ? texteActif : texteNormal;
			}
		}
	}
}
