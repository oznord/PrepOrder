using Microsoft.Data.SqlClient;
using PrepOrder.BDD.Data;
using PrepOrder.Models;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace PrepOrder.Views
{
    public partial class Authentification : Window
    {
        private readonly UtilisateurData _utilisateurData = new UtilisateurData();

        public Authentification()
        {
            InitializeComponent();
        }

        public void ResetCredentials()
        {
            tb_id.Clear();
            tb_mdp.Clear();
            IdentifierPlaceholder.Visibility = Visibility.Visible;
            PasswordPlaceholder.Visibility = Visibility.Visible;
        }

        private void Authentification_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void IdentifierTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            IdentifierPlaceholder.Visibility = string.IsNullOrWhiteSpace(tb_id.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordPlaceholder.Visibility = string.IsNullOrEmpty(tb_mdp.Password)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            SeConnecter();
        }

        private async void Button_TouchEnter(object sender, System.Windows.Input.TouchEventArgs e)
        {
            SeConnecter();
        }

        private async void SeConnecter()
        {
            btn_login.IsEnabled = false;

            try
            {
                string login = tb_id.Text.Trim();
                string motDePasse = tb_mdp.Password;

                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(motDePasse))
                {
                    MessageBox.Show("Saisissez votre identifiant et votre mot de passe.",
                        "Authentification", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    (int IdUtilisateur, string HashMotDePasse)? identifiants =
                        await _utilisateurData.GetIdentifiantsAsync(login);

                    if (identifiants is null)
                    {
                        tb_mdp.Clear();
                        MessageBox.Show("Identifiant ou mot de passe incorrect.",
                            "Authentification", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        bool motDePasseValide = BCrypt.Net.BCrypt.Verify(
                            motDePasse, identifiants.Value.HashMotDePasse);
                        motDePasse = string.Empty;
                        tb_mdp.Clear();

                        if (!motDePasseValide)
                        {
                            MessageBox.Show("Identifiant ou mot de passe incorrect.",
                                "Authentification", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        else
                        {
                            Utilisateur? utilisateur = await _utilisateurData.GetUtilisateurAuthentifieAsync(
                                identifiants.Value.IdUtilisateur, login);

                            if (utilisateur is null)
                            {
                                MessageBox.Show("Les informations du compte n'ont pas pu être récupérées.",
                                    "Authentification", MessageBoxButton.OK, MessageBoxImage.Warning);
                            }
                            else
                            {
                                Accueil accueil = new Accueil(utilisateur);
                                accueil.Show();
                                Close();
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                tb_mdp.Clear();
                MessageBox.Show("Impossible de communiquer avec la base de données.",
                    "Erreur de connexion", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                tb_mdp.Clear();
                MessageBox.Show("Le hash du mot de passe du compte est invalide.",
                    "Erreur d'authentification", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btn_login.IsEnabled = true;
            }
        }

        private void PART_ContentHost_TouchEnter(object sender, System.Windows.Input.TouchEventArgs e)
        {
            
        }

        private void PART_ContentHost_TouchEnter_1(object sender, System.Windows.Input.TouchEventArgs e)
        {
            
        }

        private void Window_TouchEnter(object sender, System.Windows.Input.TouchEventArgs e)
        {
            
        }

        private void tb_mdp_TouchEnter(object sender, System.Windows.Input.TouchEventArgs e)
        {
            
        }

        private void tb_mdp_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Return)
            {
                SeConnecter();
                e.Handled = true;
            }
        }

        private void tb_id_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Return)
            {
                SeConnecter();
                e.Handled = true;
            }
        }
    }
}
