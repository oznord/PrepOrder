using System.Windows;
using PrepOrder.ViewModels;

namespace PrepOrder.Views
{
    public partial class Accueil : Window
    {
        public Accueil() : this(new AccueilViewModel())
        {
        }

        public Accueil(AccueilViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
