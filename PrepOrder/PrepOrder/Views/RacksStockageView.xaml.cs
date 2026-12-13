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

		private void cboZone_SelectionChanged(object sender, SelectionChangedEventArgs e) 
		{
			//Si l'élément choisi est bien de type Zone, on le met dans zoneChoisie
			if (cboZone.SelectedItem is Zone zoneChoisie)
			{
				chargerAllee(zoneChoisie);
				cboAllee.IsEnabled = true;
			}
			else
				cboAllee.IsEnabled = false;

		}
		private void cboAllee_SelectionChanged(object sender, SelectionChangedEventArgs e) 
		{ 
		
		}
		private void cboEtage_SelectionChanged(object sender, SelectionChangedEventArgs e) 
		{ 
		
		}
		private void btnReinitialiser_Click(object sender, RoutedEventArgs e) 
		{ 
		
		}
		private void caseEmplacement_Click(object sender, RoutedEventArgs e) 
		{ 
		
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
				cboEtage.Items.Clear();		//Les étages dépendent des allées disponibles donc on reset aussi les étages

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




	}
}
