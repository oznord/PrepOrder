using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.BDD.Data;
using PrepOrder.DTO;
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

            // Afficher la date du jour, purement esthétique
            CultureInfo frenchCulture = CultureInfo.GetCultureInfo("fr-FR");
            string today = DateTime.Today.ToString("dddd d MMMM yyyy", frenchCulture);
            DateDuJourText.Text = char.ToUpper(today[0], frenchCulture) + today[1..];
            DateStatutText.Text = DateTime.Today.ToString("dd/MM/yyyy", frenchCulture);

            // Afficher les informations de l'utilisateur
            if (_utilisateurConnecte != null)
            {
                string nomComplet = _utilisateurConnecte.getPrenom() + " " + _utilisateurConnecte.getNom();
                string zone = "Zone #" + _utilisateurConnecte.getIdZone();
                if (!_utilisateurConnecte.getIdZone().HasValue)
                {
                    zone = "Aucune zone associée";
                }

				UserNameText.Text = nomComplet;
				SessionUserText.Text = nomComplet;
				AccountNameText.Text = nomComplet;
				AccountLoginText.Text = _utilisateurConnecte.getLogin();
				AccountZoneText.Text = zone;
			}
		}

		// À l'ouverture, on vérifie la base puis on prépare le menu et le suivi du rôle.
		private async void Accueil_Loaded(object sender, RoutedEventArgs e)
		{
			try
			{
				bool connexionOk = false;
				try
				{
					await using SqlConnection connection = await Connexion.OpenConnectionAsync();
					ConnectionStatusText.Text = "Connecté au serveur";
					ConnectionStatusText.Foreground = new SolidColorBrush(Color.FromRgb(56, 120, 88));
					ConnectionStatusIndicator.Fill = new SolidColorBrush(Color.FromRgb(56, 120, 88));
					connexionOk = true;
				}
				catch (SqlException ex)
				{
					ConnectionStatusText.Text = "Non connecté au serveur";
					ConnectionStatusText.Foreground = new SolidColorBrush(Color.FromRgb(137, 144, 153));
					ConnectionStatusIndicator.Fill = new SolidColorBrush(Color.FromRgb(137, 144, 153));
					DashboardSummaryText.Text = "Le suivi ne peut pas être chargé sans connexion à la base de données.";
					MessageBox.Show($"Erreur de connexion SQL: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
				}

				if (connexionOk)
				{
					await ChargerRoles();
					AfficherRoleUser();
					await AfficherMenuSelon();
					await ChargerTableauDeBordAsync();
				}
			}
			catch (SqlException ex)
			{
				DashboardSummaryText.Text = "Une erreur SQL empêche le chargement du tableau de bord.";
				MessageBox.Show($"Impossible de charger le tableau de bord.\n\n{ex.Message}", "Tableau de bord", MessageBoxButton.OK, MessageBoxImage.Error);
			}
			catch (Exception ex)
			{
				DashboardSummaryText.Text = "Le tableau de bord n'a pas pu être chargé.";
				MessageBox.Show($"Erreur lors du chargement: {ex.Message}\n\n{ex.StackTrace}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		// Les compteurs et les événements sont filtrés selon le rôle de la personne connectée.
		private async Task ChargerTableauDeBordAsync()
		{
			if (_utilisateurConnecte != null)
			{
				int idUtilisateur = _utilisateurConnecte.getIdUtilisateur();
				DashboardTitleText.Text = "Bonjour, " + _utilisateurConnecte.getPrenom();
				List<ActiviteAccueil> activites = new List<ActiviteAccueil>();
				ResponsableData responsableData = new ResponsableData();
				List<BonSuivi> tousLesBons = await responsableData.GetBonsAsync();
				List<BonSuivi> bonsVisibles = tousLesBons;

				if (_utilisateurConnecte.getIdRole() == 1)
				{
					DashboardRoleText.Text = "  /  Vue d'ensemble des préparations";
					DashboardKpi1Title.Text = "À affecter";
					DashboardKpi2Title.Text = "En cours";
					DashboardKpi3Title.Text = "En anomalie";
					DashboardKpi4Title.Text = "Terminées aujourd'hui";
					DashboardActionButton.Content = "Ouvrir l'espace Responsable";
					DashboardActionButton.IsEnabled = true;
					DashboardSummaryTitle.Text = "Gardez un œil sur les commandes";
					DashboardSummaryText.Text = "Les compteurs et les dernières étapes affichent les bons de toutes les zones.";
				}
				else if (_utilisateurConnecte.getIdRole() == 3)
				{
					bonsVisibles = tousLesBons.Where(bon => bon.IdUtilisateur == idUtilisateur).ToList();
					DashboardRoleText.Text = "  /  Suivi de vos préparations";
					DashboardKpi1Title.Text = "Mes bons en attente";
					DashboardKpi2Title.Text = "Mes bons en cours";
					DashboardKpi3Title.Text = "Mes bons en anomalie";
					DashboardKpi4Title.Text = "Terminés aujourd'hui";
					DashboardActionButton.Content = "Ouvrir mon espace Préparateur";
					DashboardActionButton.IsEnabled = true;
					DashboardSummaryTitle.Text = "Voici votre activité de préparation";
					DashboardSummaryText.Text = "Les bons affichés sont ceux qui vous sont affectés.";
				}
				else if (_utilisateurConnecte.getIdRole() == 2)
				{
					List<DemandePalette> demandes = await new DemandePaletteData().GetAllDemandesPaletteAsync();
					List<DemandePalette> demandesPourMoi = demandes
						.Where(demande => demande.getIdUtilisateurCariste() == idUtilisateur)
						.ToList();
					int demandesATraiter = demandes.Count(demande => demande.getIdStatut() == 5);
					int demandesTraitees = demandesPourMoi.Count(demande => demande.getDateTraitement() != DateTime.MinValue);

					DashboardRoleText.Text = "  /  Suivi des demandes de palettes";
					DashboardKpi1Title.Text = "À traiter";
					DashboardKpi1Value.Text = demandesATraiter.ToString();
					DashboardKpi2Title.Text = "Mes demandes";
					DashboardKpi2Value.Text = demandesPourMoi.Count.ToString();
					DashboardKpi3Title.Text = "Traitées par moi";
					DashboardKpi3Value.Text = demandesTraitees.ToString();
					DashboardKpi4Title.Text = "Nouvelles aujourd'hui";
					DashboardKpi4Value.Text = demandes.Count(demande => demande.getDateDemande().Date == DateTime.Today).ToString();
					DashboardActionButton.Content = "Ouvrir l'espace Cariste";
					DashboardActionButton.IsEnabled = true;
					DashboardSummaryTitle.Text = "Votre suivi Cariste";
					DashboardSummaryText.Text = "Les demandes de palettes en attente et celles qui vous sont attribuées apparaissent ci-dessous.";
					AjouterActivitesDemandes(demandes, idUtilisateur, activites);
					bonsVisibles = new List<BonSuivi>();
				}
				else
				{
					DashboardRoleText.Text = "  /  Suivi de l'activité";
					DashboardKpi1Title.Text = "Bons en attente";
					DashboardKpi2Title.Text = "En cours";
					DashboardKpi3Title.Text = "En anomalie";
					DashboardKpi4Title.Text = "Terminés aujourd'hui";
					DashboardSummaryTitle.Text = "Suivi disponible";
					DashboardSummaryText.Text = "Les indicateurs présentent les préparations actuellement enregistrées.";
					DashboardActionButton.IsEnabled = false;
				}

				if (_utilisateurConnecte.getIdRole() != 2)
				{
					int bonsEnAttente = _utilisateurConnecte.getIdRole() == 3
						? bonsVisibles.Count(bon => bon.IdStatut == 1)
						: bonsVisibles.Count(bon => bon.IdStatut == 1 && bon.Preparateur == "Non assigné");
					DashboardKpi1Value.Text = bonsEnAttente.ToString();
					DashboardKpi2Value.Text = bonsVisibles.Count(bon => bon.IdStatut == 2).ToString();
					DashboardKpi3Value.Text = bonsVisibles.Count(bon => bon.IdStatut == 4).ToString();
					DashboardKpi4Value.Text = bonsVisibles.Count(bon => bon.DateFin.HasValue && bon.DateFin.Value.Date == DateTime.Today).ToString();
					AjouterActivitesBons(bonsVisibles, activites);
				}

				List<ActiviteAccueil> activitesRecentes = activites.OrderByDescending(activite => activite.Heure).Take(8).ToList();
				DashboardActivitiesDataGrid.ItemsSource = activitesRecentes;
				DashboardEmptyActivityText.Visibility = activitesRecentes.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
				DashboardActivityCountText.Text = activitesRecentes.Count == 0 ? "Aucune mise à jour récente" : activitesRecentes.Count + " activité(s) récente(s)";
				string heureActualisation = DateTime.Now.ToString("HH:mm", CultureInfo.GetCultureInfo("fr-FR"));
				DashboardUpdateText.Text = "Actualisé à " + heureActualisation;
				DashboardFooterText.Text = "Suivi actualisé à " + heureActualisation;
			}
		}

		// Les dates de préparation servent à montrer les étapes réellement enregistrées.
		private void AjouterActivitesBons(List<BonSuivi> bons, List<ActiviteAccueil> activites)
		{
			foreach (BonSuivi bon in bons)
			{
				DateTime? heureActivite = null;
				string evenement = string.Empty;

				if (bon.DateFin.HasValue)
				{
					evenement = "Préparation terminée";
					heureActivite = bon.DateFin;
				}
				else if (bon.DateDebut.HasValue)
				{
					evenement = bon.IdStatut == 4 ? "Dernière étape avant anomalie" : "Préparation démarrée";
					heureActivite = bon.DateDebut;
				}
				else if (bon.DateAssignation.HasValue)
				{
					evenement = "Bon affecté";
					heureActivite = bon.DateAssignation;
				}

				if (heureActivite.HasValue)
				{
					activites.Add(new ActiviteAccueil
					{
						Heure = heureActivite.Value,
						Reference = "Bon n° " + bon.IdBon,
						Evenement = evenement,
						Detail = bon.Magasin + " - " + bon.Zone
					});
				}
			}
		}

		// Les demandes de palettes montrent leur création et leur traitement, sans inventer d'événement.
		private void AjouterActivitesDemandes(List<DemandePalette> demandes, int idUtilisateur, List<ActiviteAccueil> activites)
		{
			foreach (DemandePalette demande in demandes)
			{
				if (demande.getIdStatut() == 5)
				{
					activites.Add(new ActiviteAccueil
					{
						Heure = demande.getDateDemande(),
						Reference = "Demande n° " + demande.getIdDemande(),
						Evenement = "Palette à traiter",
						Detail = "Produit n° " + demande.getIdProduit()
					});
				}

				if (demande.getIdUtilisateurCariste() == idUtilisateur && demande.getDateTraitement() != DateTime.MinValue)
				{
					activites.Add(new ActiviteAccueil
					{
						Heure = demande.getDateTraitement(),
						Reference = "Demande n° " + demande.getIdDemande(),
						Evenement = "Demande traitée",
						Detail = "Produit n° " + demande.getIdProduit()
					});
				}
			}
		}

		private async void ActualiserDashboard_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				await ChargerTableauDeBordAsync();
			}
			catch (SqlException ex)
			{
				DashboardSummaryText.Text = "Le tableau de bord n'a pas pu être actualisé.";
				MessageBox.Show($"Impossible d'actualiser le tableau de bord.\n\n{ex.Message}", "Tableau de bord", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void DashboardAction_Click(object sender, RoutedEventArgs e)
		{
			if (_utilisateurConnecte != null && _utilisateurConnecte.getIdRole() == 1)
			{
				ResponsableButton_Click(sender, e);
			}
			else if (_utilisateurConnecte != null && _utilisateurConnecte.getIdRole() == 3)
			{
				PreparateurButton_Click(sender, e);
			}
			else if (_utilisateurConnecte != null && _utilisateurConnecte.getIdRole() == 2)
			{
				CaristeButton_Click(sender, e);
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
                if (_roles[i].getIdRole() == _utilisateurConnecte?.getIdRole())
                {
                    roleUser = _roles[i];
                    trouve = true;
                }
                i++;
            }

            // Afficher si on a trouvé
            if (roleUser != null && trouve)
            {
                SessionRoleText.Text = roleUser.getLibelleRole();
                AccountRoleText.Text = roleUser.getLibelleRole();
            }
        }

        // Chaque bouton de module est affiché seulement au rôle qui peut l'utiliser.
        private async Task AfficherMenuSelon()
        {
            RoleData roleData = new RoleData();
            Role? roleUser = await roleData.GetRoleByUserIdAsync(_utilisateurConnecte.getIdUtilisateur());

            if (roleUser != null)
            {
                // Utiliser le libellé du rôle depuis la BDD
                ResponsableButton.Visibility = (roleUser.getIdRole() == 1) ? Visibility.Visible : Visibility.Collapsed;
                PreparateurButton.Visibility = (roleUser.getIdRole() == 3) ? Visibility.Visible : Visibility.Collapsed;
                btnCariste.Visibility = (roleUser.getIdRole() == 2) ? Visibility.Visible : Visibility.Collapsed;
                btnRacks.Visibility = (roleUser.getIdRole() == 2) ? Visibility.Visible : Visibility.Collapsed;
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
		private async void Button_Click(object sender, RoutedEventArgs e)
		{
			// On vide le module affiché et on recharge le suivi pour retrouver les dernières données.
			PageContent.Content = null;
			PageContent.Visibility = Visibility.Collapsed;
			DashboardContent.Visibility = Visibility.Visible;
			ActiverMenu(AccueilButton);
			try
			{
				await ChargerTableauDeBordAsync();
			}
			catch (SqlException ex)
			{
				DashboardSummaryText.Text = "Le tableau de bord n'a pas pu être actualisé.";
				MessageBox.Show($"Impossible d'actualiser le tableau de bord.\n\n{ex.Message}", "Tableau de bord", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		// Bouton « Responsable »
		private void ResponsableButton_Click(object sender, RoutedEventArgs e)
		{
			// Le module prend la place du tableau d'accueil dans la même fenêtre.
			if (_utilisateurConnecte != null)
			{
				DashboardContent.Visibility = Visibility.Collapsed;
				PageContent.Content = new ResponsableView(_utilisateurConnecte.getIdUtilisateur());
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
				PageContent.Content = new PreparateurView(_utilisateurConnecte.getIdUtilisateur());
				PageContent.Visibility = Visibility.Visible;
				ActiverMenu(PreparateurButton);
			}
		}

		// Bouton « Cariste »
		private void RacksButton_Click(object sender, RoutedEventArgs e)
		{
			if (_utilisateurConnecte is not null)
			{
				DashboardContent.Visibility = Visibility.Collapsed;
				PageContent.Content = new RacksStockageView(_utilisateurConnecte.getIdUtilisateur());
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

			foreach (Button bouton in new[] { AccueilButton, ResponsableButton, PreparateurButton, btnCariste })
			{
				bool estActif = ReferenceEquals(bouton, actif);
				bouton.Background = estActif ? fondActif : Brushes.Transparent;
				bouton.Foreground = estActif ? texteActif : texteNormal;
			}
		}


        // Bouton « Cariste »
        private void CaristeButton_Click(object sender, RoutedEventArgs e)
        {

            if (_utilisateurConnecte != null)
            {
                DashboardContent.Visibility = Visibility.Collapsed;
                PageContent.Content = new CaristeView(_utilisateurConnecte.getIdUtilisateur());
                PageContent.Visibility = Visibility.Visible;
                ActiverMenu(btnCariste);
            }
        }
    }
}

