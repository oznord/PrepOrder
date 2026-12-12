using Microsoft.Data.SqlClient;
using PrepOrder.BDD.Data;
using System.Windows;
using System.Windows.Controls;
using PrepOrder.DTO;

namespace PrepOrder.Views
{
	public partial class SignalementWindow : Window
	{
        private readonly int _idProduit;
        public string TypeProbleme =>
			((ComboBoxItem)cboType.SelectedItem).Content.ToString() ?? "Autre";

		public string? Commentaire =>
			string.IsNullOrWhiteSpace(txtCommentaire.Text) ? null : txtCommentaire.Text.Trim();

		public SignalementWindow(string informationsProduit, int idProduit)
		{
			InitializeComponent();
			//On conserve l'id du produit dans la fenêtre
            _idProduit = idProduit;
        }

        //Fonciton qui récupère la liste des palettes disponibles pour le picking au chargement de la fenêtre
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                PaletteData paletteData = new PaletteData();

                List<PaletteDisponible> palettes =
                    await paletteData.GetPalettesDisponiblesAsync(_idProduit);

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
			// Pour « Autre », on exige une explication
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