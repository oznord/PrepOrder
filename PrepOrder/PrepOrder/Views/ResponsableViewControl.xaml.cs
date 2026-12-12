using System.Windows.Controls;

namespace PrepOrder.Views
{
    public partial class ResponsableViewControl : UserControl
    {
        public ResponsableViewControl()
        {
            InitializeComponent();

            // Initialiser les statistiques
            StatsAffecter.Text = "-";
            StatsEnCours.Text = "-";
            StatsTerminees.Text = "-";
            StatsAnomalie.Text = "-";
        }
    }
}
