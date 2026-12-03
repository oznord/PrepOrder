using System.Globalization;
using System.Windows;
using System.Windows.Media;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.Views;

namespace PrepOrder.Views
{
    public partial class Accueil : Window
    {
        public Accueil()
        {
            InitializeComponent();

            // Récupération de la date du jour en français, avec la bonne mise en forme

            CultureInfo frenchCulture = CultureInfo.GetCultureInfo("fr-FR");
            string today = DateTime.Today.ToString("dddd d MMMM yyyy", frenchCulture);
            DateDuJourText.Text = char.ToUpper(today[0], frenchCulture) + today[1..];
            DateStatutText.Text = DateTime.Today.ToString("dd/MM/yyyy", frenchCulture);
        }

        private async void Accueil_Loaded(object sender, RoutedEventArgs e)
        {

            // Vérification de la connexion à la base de données, purement esthétique

            try
            {
                await using SqlConnection connection = await Connexion.OpenConnectionAsync();
                ConnectionStatusText.Text = "Connecté au serveur";
                ConnectionStatusText.Foreground = new SolidColorBrush(Color.FromRgb(56, 120, 88));
                ConnectionStatusIndicator.Fill = new SolidColorBrush(Color.FromRgb(56, 120, 88));
            }
            catch (SqlException)
            {
                ConnectionStatusText.Text = "Non connecté au serveur";
                ConnectionStatusText.Foreground = new SolidColorBrush(Color.FromRgb(137, 144, 153));
                ConnectionStatusIndicator.Fill = new SolidColorBrush(Color.FromRgb(137, 144, 153));
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {

            // Déconnexion de l'utilisateur et retour à la fenêtre d'authentification

            Authentification authentification = new Authentification();
            authentification.ResetCredentials();
            authentification.Show();
            this.Close();
        }
    }
}
