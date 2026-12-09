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

namespace PrepOrder.Views
{
    /// <summary>
    /// Logique d'interaction pour CaristeView.xaml
    /// </summary>
    public partial class CaristeView : UserControl
    {
		private readonly int? _idUtilisateurConnecte;
		public CaristeView(int? utilisateurConnecte)
        {
            InitializeComponent();
			_idUtilisateurConnecte = utilisateurConnecte;
			Loaded += CaristeView_Loaded;
		}

		//On charge les zones
		public async void CaristeView_Loaded(object sender, RoutedEventArgs e)
		{
			await chargerZone();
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
	}
}
