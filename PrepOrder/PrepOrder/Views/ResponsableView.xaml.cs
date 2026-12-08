using System.Windows;

namespace PrepOrder.Views
{
    public partial class ResponsableView : Window
    {
        public ResponsableView()
        {
            InitializeComponent();
        }

        private void ResponsableView_Loaded(object sender, RoutedEventArgs e)
        {
            // Initialiser les statistiques 
            StatsAffecter.Text = "-";
            StatsEnCours.Text = "-";
            StatsTerminees.Text = "-";
            StatsAnomalie.Text = "-";
        }

        private void FermerButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
