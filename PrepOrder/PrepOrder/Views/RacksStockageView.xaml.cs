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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PrepOrder.Views
{
    /// <summary>
    /// Logique d'interaction pour RacksStockageView.xaml
    /// </summary>
    public partial class RacksStockageView : UserControl
    {
		private readonly int? _idUtilisateurConnecte;
		public RacksStockageView(int? utilisateurConnecte)
        {
            InitializeComponent();
			_idUtilisateurConnecte = utilisateurConnecte;
        }

		// Au chargement de la page : remplir les ComboBox et charger les emplacements
		private void RacksStockageView_Loaded(object sender, RoutedEventArgs e)
		{
		}

		// Bouton « Filtrer » : relire les emplacements selon zone / allée / étage / statut
		private void btnFiltrer_Click(object sender, RoutedEventArgs e)
		{
		}

		// Bouton « Réinitialiser » : remettre les filtres sur « Toutes/Tous » puis recharger
		private void btnReinitialiser_Click(object sender, RoutedEventArgs e)
		{
		}

		// Ligne sélectionnée dans la liste : remplir le panneau de détail à droite
		private void grilleEmplacements_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
		}

		// Clic sur une case de la vue allée : même panneau de détail
		private void caseEmplacement_Click(object sender, MouseButtonEventArgs e)
		{
		}
	}
}
