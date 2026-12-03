using PrepOrder.BDD.Data;
using PrepOrder.Models;
using System.Windows;
using System.Windows.Controls;

namespace PrepOrder.Views
{

    public partial class Authentification : Window
    {
        public Authentification()
        {
            InitializeComponent();
        }

        public void ResetCredentials()
        {

            // Réinitialisation des champs d'identifiant et de mot de passe, ainsi que de la visibilité des placeholders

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

            // Gestion de la visibilité du placeholder de l'identifiant en fonction de la saisie de l'utilisateur

            IdentifierPlaceholder.Visibility = tb_id.Text == null || tb_id.Text == ""
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {

            // Gestion de la visibilité du placeholder du mot de passe en fonction de la saisie de l'utilisateur

            PasswordPlaceholder.Visibility = tb_mdp.Password == null || tb_mdp.Password == ""
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            // Vérification des identifiants de l'utilisateur et ouverture de la fenêtre d'accueil si les identifiants sont corrects

            UtilisateurData utilisateurData = new UtilisateurData();
            List<Utilisateur> listUtil = new List<Utilisateur>();

            listUtil = utilisateurData.GetAllUtilisateursAsync().Result;

            
            bool trouve = false;
            int i = 0;

            while (!trouve && i < listUtil.Count)
            {
                if (listUtil[i] != null && listUtil[i].login.get() == tb_id.Text && listUtil[i].mdp == tb_mdp.Password)
                {
                    trouve = true;
                }
                else
                {
                    i++;
                }

            }


            if (listUtil)
            {
                Accueil accueil = new Accueil();
                accueil.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Identifiant ou mot de passe incorrect.");
                ResetCredentials();
            }



        }
    }
}
