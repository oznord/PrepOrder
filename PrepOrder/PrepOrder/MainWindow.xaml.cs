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

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await using SqlConnection connection = await Connexion.OpenConnectionAsync();
                Authentification authentification = new Authentification();
                authentification.Show();
                Close();
            }
            catch (SqlException)
            {
                ConnectionStatusLabel.Content = "La connexion à la base de données n'a pas fonctionné.";
            }
        }

		private void Button_Click(
			object sender,
			RoutedEventArgs e)
		{
            // Action du bouton Accueil
            return;
		}

		private void LogoutButton_Click(
			object sender,
			RoutedEventArgs e)
		{
			// Fermer l'application
			Application.Current.Shutdown();
		}
	}
}
