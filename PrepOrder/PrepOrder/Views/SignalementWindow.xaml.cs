using Microsoft.Data.SqlClient;
using PrepOrder.BDD.Data;
using System;
using System.Windows;
using System.Windows.Controls;
using PrepOrder.DTO;

namespace PrepOrder.Views
{
	public partial class SignalementWindow : Window
	{
		private readonly int? _idProduit;

		// On convertit le choix de l'utilisateur ou on met "Autre" si c'est null
		public string TypeProbleme =>
			((ComboBoxItem)cboType.SelectedItem).Content.ToString() ?? "Autre";
		//Si le commentaire est vide, on enregistre null, sinon on l'enregistre en supprimant les espaces au début et à la fin
		public string? Commentaire =>
			string.IsNullOrWhiteSpace(txtCommentaire.Text) ? null : txtCommentaire.Text.Trim();

		// Le nom de l'article reçu permet de le rappeler dans la fenêtre de signalement.
		public SignalementWindow(string informationsProduit, int idProduit)
		{
			InitializeComponent();
			// On conserve l'id du produit dans la fenêtre.
			_idProduit = idProduit;
			txtArticle.Text = informationsProduit;
		}

		// Fonction qui récupère la liste des palettes disponibles pour le picking au chargement de la fenêtre.
		private async void Window_Loaded(object sender, RoutedEventArgs e)
		{
			try
			{
				PaletteData paletteData = new PaletteData();

				if (!_idProduit.HasValue || _idProduit.Value == 0)
				{
					txtResumePalettes.Text = "Aucune palette disponible pour ce produit.";
					grillePalettes.ItemsSource = Array.Empty<PaletteDisponible>();
				}
				else {
					List<PaletteDisponible> palettes =
					await paletteData.GetPalettesDisponiblesAsync(_idProduit.Value);

					// On affiche les palettes dans la grille
					grillePalettes.ItemsSource = palettes;

					// Si le nombre de palettes est > 0 on affiche le nombre sinon on affiche l'autre message
					txtResumePalettes.Text = palettes.Count > 0
						? $"{palettes.Count} palette(s) disponible(s)"
						: "Aucune palette disponible pour ce produit.";
				}
			}
			catch (SqlException exception)
			{
				txtResumePalettes.Text = "Impossible de charger les palettes.";

				MessageBox.Show(exception.Message, "Erreur de chargement",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void btnEnvoyer_Click(object sender, RoutedEventArgs e)
		{
			// Pour « Autre », on exige une explication.
			if (TypeProbleme == "Autre" && Commentaire == null)
			{
				MessageBox.Show("Précise le problème dans le commentaire.",
					"Signalement incomplet",
					MessageBoxButton.OK,
					MessageBoxImage.Warning);
			}
			else
			{
				//Cela indique à l'utilisateur que l'utilisateur a validé
				DialogResult = true;
			}
		}
	}
}
