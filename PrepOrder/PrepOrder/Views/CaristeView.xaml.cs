using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Data.SqlClient;
using PrepOrder.Models;
using PrepOrder.BDD.Data;
using PrepOrder.DTO;
using static PrepOrder.Views.PreparateurView;
using System.Threading.Tasks;

namespace PrepOrder.Views
{
    /// <summary>
    /// Logique d'interaction pour CaristeView.xaml
    /// </summary>
    public partial class CaristeView : UserControl
    {
		private readonly int? _idUtilisateurConnecte;
		//Pour accéder aux données de la classe DTO associée
		private readonly DemandePaletteData _demandePaletteData = new();
		//On stock la palette sélectionnée dans la page pour l'envoyer en paramètre dans la procédure
		//qui déplacera virtuellement une palette stockée vers le picking
		private int? _idPaletteSelectionnee;
		public CaristeView(int? utilisateurConnecte)
        {
            InitializeComponent();
			_idUtilisateurConnecte = utilisateurConnecte;
		}

		//On charge les zones
		public async void CaristeView_Loaded(object sender, RoutedEventArgs e)
		{
			await chargerZone();
			await ChargerDemandesAsync();
		}

		//Quand le cariste sélectionne une demande, on remplit le panneau de droite
		private async void grilleMouvements_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (grilleMouvements.SelectedItem is DemandeEnAttente demande)
			{
				try
				{
					PaletteData paletteData = new PaletteData();
					//On récupère les palettes disponibles car elles contiennent les données qu'on souhaite afficher à droite et qu'on n'a pas encore
					List<PaletteDisponible> palettes =
						await paletteData.GetPalettesDisponiblesAsync(demande.IdProduit);

					if (palettes.Count == 0)
					{
						//Aucune palette stockée pour ce produit
						txtNumPalette.Text = "Aucune palette stockée";
						txtEmplacementPrise.Text = "-";
					}
					else
					{
						//Les palettes sont triées par date de réception croissante : on prend donc la plus ancienne
						PaletteDisponible palette = palettes[0];
						//On stocke la valeur pour l'envoyer dans la procédure lors de la confirmation
						_idPaletteSelectionnee = palette.IdPalette;

						//Affichage
						txtNumPalette.Text = "N° " + palette.IdPalette;
						txtEmplacementPrise.Text =
							$"A{palette.NumeroAllee:D2}_E{palette.Etage:D2}_{palette.NumeroEmplacement:D2}";
					}

					//La destination est déjà dans la demande sélectionnée
					txtEmplacementDepose.Text = demande.CodeEmplacement;
				}
				catch (SqlException exception)
				{
					MessageBox.Show(
						$"Impossible de récupérer la palette à descendre.\n\n{exception.Message}",
						"Erreur de chargement de la palette",
						MessageBoxButton.OK,
						MessageBoxImage.Error);
				}
			}

			//Si aucune demande n'est sélectionnée (ex : liste rechargée), on vide le panneau
			else
			{
				ViderPanneau();
			}
		}

		// On recharge les demandes en fonction de la zone sélectionnée dans la combobox
		private async void btnFiltrer_Click(object sender, RoutedEventArgs e)
		{
			await ChargerDemandesAsync();
		}

		// ↓ Lorsque le cariste confirme la dépose, on va faire plein de vérifications pour que tout soit ok,
		// ↓	ensuite on affiche une petite fenêtre de validation pour confirmer définitivement la dépose
		private async void btnConfirmerDepose_Click(object sender, RoutedEventArgs e)
		{
			// Vérification qu'une demande est bien sélectionnée
			if (grilleMouvements.SelectedItem is DemandeEnAttente demande)
			{
				// Vérification qu'un cariste est bien connecté
				if (_idUtilisateurConnecte.HasValue)
				{
					// Vérification qu'une palette est disponible
					if (_idPaletteSelectionnee.HasValue)
					{
						// On demande confirmation avant de traiter la demande
						MessageBoxResult resultat = MessageBox.Show(
							"Voulez-vous confirmer la dépose de cette palette ?",
							"Confirmation de dépose",
							MessageBoxButton.YesNo,
							MessageBoxImage.Question);

						// Cas où l'utilisateur confirme définitivement la dépose
						if (resultat == MessageBoxResult.Yes)
						{
							try
							{
								// Création de l'objet de la classe DTO pour l'envoyer ensuite dans la méthode exécutant la procédure
								ConfirmationDepose confirmation = new ConfirmationDepose(
									demande.IdDemande,
									_idUtilisateurConnecte.Value,
									_idPaletteSelectionnee.Value
								);

								// Appel de la méthode qui exécute la procédure SQL
								await _demandePaletteData.ConfirmerDeposeAsync(confirmation);

								MessageBox.Show(
									"La dépose a été confirmée avec succès.",
									"Dépose confirmée",
									MessageBoxButton.OK,
									MessageBoxImage.Information);

								// Recharger les demandes pour retirer celle qui vient d'être traitée
								await ChargerDemandesAsync();
							}
							catch (SqlException exception)
							{
								MessageBox.Show(
									$"Impossible de confirmer la dépose.\n\n{exception.Message}",
									"Erreur de confirmation",
									MessageBoxButton.OK,
									MessageBoxImage.Error);
							}
						}
					}
					else
					{
						MessageBox.Show(
							"Aucune palette disponible pour cette demande.",
							"Palette indisponible",
							MessageBoxButton.OK,
							MessageBoxImage.Warning);
					}
				}
				else
				{
					MessageBox.Show(
						"Impossible de récupérer l'identifiant du cariste connecté.",
						"Erreur",
						MessageBoxButton.OK,
						MessageBoxImage.Error);
				}
			}
			else
			{
				MessageBox.Show(
					"Veuillez sélectionner une demande.",
					"Aucune demande sélectionnée",
					MessageBoxButton.OK,
					MessageBoxImage.Warning);
			}
		}

		//Remet le panneau de droite à vide
		private void ViderPanneau()
		{
			_idPaletteSelectionnee = null;          //reset de la variable
			txtNumPalette.Text = "-";
			txtEmplacementPrise.Text = "-";
			txtEmplacementDepose.Text = "-";
		}

		//On récupère les zones pour les afficher dans la combobox
		public async Task chargerZone()
		{
			try
			{
				ZoneData zoneData = new ZoneData();
				List<Zone> lesZones = await zoneData.GetAllZonesAsync();
				cboZone.Items.Clear();

				foreach (Zone uneZone in lesZones)
				{
					cboZone.Items.Add(uneZone);
				}

				// Sélectionne la première zone par défaut
				if (cboZone.Items.Count > 0)
				{
					cboZone.SelectedIndex = 0;
				}
			}
			catch (SqlException exception)
			{
				MessageBox.Show(
					$"Impossible de récupérer les zones depuis la base de données.\n\n{exception.Message}",
					"Erreur de chargement des zones",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		//On charge les demandes de palettes en attente, filtrées sur la zone choisie
		private async Task ChargerDemandesAsync()
		{
			try
			{
				// null = toutes les zones
				int? idZone = null;
				// ↓ Si l'élément est bien un objet Zone, on le stocke dans la variable zoneChoisie
				if (cboZone.SelectedItem is Zone zoneChoisie && zoneChoisie.getIdZone() != 4)
				{
					idZone = zoneChoisie.getIdZone();
				}

				//Récupération des demandes en attentes
				List<DemandeEnAttente> demandes =
					await _demandePaletteData.GetDemandesEnAttenteAsync(idZone);

				// On affiche dans la grille toutes les demandes
				grilleMouvements.ItemsSource = demandes;
				//On sélectionne la première demande pour remplir directement le panneau
				if (demandes.Count > 0)
				{
					grilleMouvements.SelectedIndex = 0;
				}
			}
			catch (SqlException exception)
			{
				MessageBox.Show(
					$"Impossible de récupérer les demandes de palettes.\n\n{exception.Message}",
					"Erreur de chargement des demandes",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}
	}
}
