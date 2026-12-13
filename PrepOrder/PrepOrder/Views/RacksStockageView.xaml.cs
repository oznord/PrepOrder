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
using PrepOrder.BDD.Data;
using PrepOrder.DTO;
using PrepOrder.Models;

namespace PrepOrder.Views
{
    /// <summary>
    /// Logique d'interaction pour RacksStockageView.xaml
    /// </summary>
    public partial class RacksStockageView : UserControl
    {
		private readonly int? _idUtilisateurConnecte;
		//Pour accéder aux données de la classe DTO associée
		private readonly EmplacementData _emplacementData = new();
		public RacksStockageView(int? utilisateurConnecte)
        {
            InitializeComponent();
			_idUtilisateurConnecte = utilisateurConnecte;
        }

		// Au chargement de la page : remplir les ComboBox et charger les emplacements
		private async void RacksStockageView_Loaded(object sender, RoutedEventArgs e) 
		{
			await chargerZone();
		}

		//Actions à réaliser lorsqu'on sélectionne une zone
		private async void cboZone_SelectionChanged(object sender, SelectionChangedEventArgs e) 
		{
			// Tout ce qui dépendait de l'ancienne zone disparaît
			cboAllee.Items.Clear();
			ReinitialiserAffichage();
			//Si l'élément choisi est bien de type Zone, on le met dans zoneChoisie
			if (cboZone.SelectedItem is Zone zoneChoisie)
			{
				await chargerAllee(zoneChoisie);
				cboAllee.IsEnabled = cboAllee.Items.Count > 0;
			}
			else
				cboAllee.IsEnabled = false;

		}

		//Actions à réaliser lorsqu'on sélectionne une allée
		private async void cboAllee_SelectionChanged(object sender, SelectionChangedEventArgs e) 
		{
			listeBulles.ItemsSource = null;
			ViderDetail();

			// Il faut une zone ET une allée choisies (l'événement se déclenche aussi
			// avec une sélection nulle quand on vide la ComboBox)
			if (cboZone.SelectedItem is not Zone zoneChoisie
				|| cboAllee.SelectedItem is not AlleeParZone alleeChoisie)
			{
				txtTitreAllee.Text = "Choisis une zone, puis une allée";
				txtNbEmplacements.Text = "0";
				txtResume.Text = "";
			}

			else {
				try
				{
					List<EmplacementParAllee> lesEmplacements =
						await _emplacementData.GetEmplacementsByAlleeAsync(zoneChoisie, alleeChoisie);

					listeBulles.ItemsSource = lesEmplacements;

					txtTitreAllee.Text = $"{zoneChoisie} · Allée {alleeChoisie.Allee:D2}";
					txtNbEmplacements.Text = lesEmplacements.Count.ToString();

					//On affiche le nombre d'emplacements qui sont occupés ou libres ainsi que les palettes épuisées
					txtNbOccupes.Text = lesEmplacements.Count(unEmplacement => unEmplacement.LibelleStatut != "Libre").ToString();
					txtNbLibres.Text = lesEmplacements.Count(unEmplacement => unEmplacement.LibelleStatut == "Libre").ToString();
					txtNbEpuisees.Text = lesEmplacements.Count(unEmplacement => unEmplacement.LibelleStatut == "Épuisée").ToString();

					txtResume.Text = lesEmplacements.Count == 0
						? "Aucun emplacement en hauteur dans cette allée."
						: $"{lesEmplacements.Count} emplacement(s) en hauteur affiché(s).";
				}
				catch (SqlException exception)
				{
					MessageBox.Show(
						$"Impossible de récupérer les emplacements depuis la base de données.\n\n{exception.Message}",
						"Erreur de chargement des emplacements",
						MessageBoxButton.OK,
						MessageBoxImage.Error);
				}
			}
		}
		private void btnReinitialiser_Click(object sender, RoutedEventArgs e)
		{
			// Désélectionner la zone déclenche cboZone_SelectionChanged, qui remet tout à zéro
			cboZone.SelectedIndex = -1;
		}
		private async void caseEmplacement_Click(object sender, RoutedEventArgs e) 
		{

			// On retrouve l'objet derrière la bulle cliquée
			if (sender is FrameworkElement bulle && bulle.DataContext is EmplacementParAllee emplacement)
			{
				await AfficherDetailAsync(emplacement);
			}
		}

		public async Task chargerZone()
		{
			try
			{
				ZoneData zoneData = new ZoneData();
				List<Zone> lesZones = await zoneData.GetAllZonesAsync();
				cboZone.Items.Clear();

				foreach (Zone uneZone in lesZones)
				{
					//On ne veut pas sélectionner la zone "Toutes les zones" d'id 4
					if (uneZone.getIdZone() < 4)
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

		private async Task chargerAllee(Zone uneZone) 
		{
			try
			{
				EmplacementData emplacementData = new EmplacementData();
				List<AlleeParZone> lesAllees = await emplacementData.GetAlleesByZoneAsync(uneZone);
				cboAllee.Items.Clear();

				foreach (AlleeParZone uneAllee in lesAllees)
				{
					cboAllee.Items.Add(uneAllee);
				}

				// Sélectionne la première zone par défaut
				if (cboAllee.Items.Count > 0)
				{
					cboAllee.SelectedIndex = 0;
				}

			}
			catch (SqlException exception)
			{
				MessageBox.Show(
					$"Impossible de récupérer les allées depuis la base de données.\n\n{exception.Message}",
					"Erreur de chargement des zones",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		// ====== MÉTHODES D'AFFICHAGE ======

		private async Task AfficherDetailAsync(EmplacementParAllee emplacement)
		{
			// Ce qu'on sait déjà, sans requête
			txtDetailCode.Text = emplacement.CodeEmplacement;
			txtDetailCote.Text = emplacement.NumeroEmplacement % 2 == 0 ? "Côté droit" : "Côté gauche";
			txtDetailZone.Text = cboZone.SelectedItem?.ToString() ?? "-";

			try
			{
				DetailEmplacement? detail = await _emplacementData.GetDetailEmplacementAsync(emplacement.IdEmplacement);

				//Affichage des informations lors du clic sur les emplacements
				if (detail == null)
				{
					// Aucune palette sur cet emplacement : il est libre
					txtDetailProduit.Text = "-";
					txtDetailPalette.Text = "-";
					txtDetailQuantite.Text = "-";
					txtDetailStatut.Text = "Libre";
				}
				else
				{
					txtDetailProduit.Text = detail.NomProduit;
					txtDetailPalette.Text = "N° " + detail.IdPalette;
					txtDetailQuantite.Text = detail.QuantiteRestante.ToString();
					txtDetailStatut.Text = detail.LibelleStatut;
				}
			}
			catch (SqlException exception)
			{
				MessageBox.Show(
					$"Impossible de récupérer le détail de l'emplacement.\n\n{exception.Message}",
					"Erreur de chargement du détail",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		// Remet la page à son état de départ (sans toucher aux ComboBox)
		private void ReinitialiserAffichage()
		{
			listeBulles.ItemsSource = null;
			txtTitreAllee.Text = "Choisis une zone, puis une allée";
			txtNbEmplacements.Text = "0";
			txtResume.Text = "";
			ViderDetail();
		}
		private void ViderDetail()
		{
			txtDetailCode.Text = "-";
			txtDetailCote.Text = "-";
			txtDetailProduit.Text = "-";
			txtDetailPalette.Text = "-";
			txtDetailQuantite.Text = "-";
			txtDetailZone.Text = "-";
			txtDetailStatut.Text = "-";
		}

	}
}
