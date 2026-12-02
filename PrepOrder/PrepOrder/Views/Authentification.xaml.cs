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
using System.Windows.Shapes;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;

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
            IdentifierPlaceholder.Visibility = tb_id.Text == null || tb_id.Text == ""
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordPlaceholder.Visibility = tb_mdp.Password == null || tb_mdp.Password == ""
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Accueil accueil = new Accueil();
            accueil.Show();
            this.Close();
        }
    }
}
