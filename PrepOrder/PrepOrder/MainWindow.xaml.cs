using System.Windows;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.Views;

namespace PrepOrder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // MainWindow est le point d'entrée : on ouvre l'identification si la base répond.
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await using SqlConnection connection = await Connexion.OpenConnectionAsync();
                Authentification authentification = new Authentification();
                authentification.Show();
                Close();
            }
            catch (SqlException exception)
            {
                ConnectionStatusLabel.Content = "La connexion à la base de données n'a pas fonctionné.";
                MessageBox.Show(
                    $"Impossible de se connecter à la base de données.\n\n{exception.Message}",
                    "Connexion impossible",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

		private void Button_Click(
			object sender,
			RoutedEventArgs e)
		{
			// Action du bouton Accueil
		}

		private void LogoutButton_Click(
			object sender,
			RoutedEventArgs e)
		{
			// Fermer l'application complètement, pas seulement la fenêtre actuelle.
			Application.Current.Shutdown();
		}
	}
}
