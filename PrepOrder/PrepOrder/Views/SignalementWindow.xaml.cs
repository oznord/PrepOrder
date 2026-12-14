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

		// Ces propriétés transmettent le choix et le texte saisis à la page appelante.
		public string TypeProbleme =>
			((ComboBoxItem)cboType.SelectedItem).Content.ToString() ?? "Autre";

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

		public SignalementWindow(string article) : this(article, 0)
		{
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
					return;
				}

				List<PaletteDisponible> palettes =
					await paletteData.GetPalettesDisponiblesAsync(_idProduit.Value);

				grillePalettes.ItemsSource = palettes;

				txtResumePalettes.Text = palettes.Count > 0
					? $"{palettes.Count} palette(s) disponible(s)"
					: "Aucune palette disponible pour ce produit.";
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
				return;
			}

			DialogResult = true;
		}
	}
}
