using System.Windows;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD.Data;
using PrepOrder.DTO;

namespace PrepOrder.Views
{
    public partial class PalettesDisponiblesWindow : Window
    {
        private readonly int _idUtilisateur;

        public PalettesDisponiblesWindow(int idUtilisateur)
        {
            InitializeComponent();
            _idUtilisateur = idUtilisateur;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                List<PaletteDisponible> palettes =
                    await new PaletteData().GetPalettesDisponiblesAsync(_idUtilisateur);

                grillePalettes.ItemsSource = palettes;
                txtResume.Text = palettes.Count > 0
                    ? $"Palettes en stock pour votre zone : {palettes.Count}"
                    : "Aucune palette en stock pour votre zone.";
            }
            catch (SqlException exception)
            {
                txtResume.Text = "Chargement impossible.";
                MessageBox.Show(exception.Message, "Erreur de chargement",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
