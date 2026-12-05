using Microsoft.Data.SqlClient;
using PrepOrder.BDD.Data;
using PrepOrder.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Threading.Tasks;

namespace PrepOrder.Views
{
    /// <summary>
    /// Logique d'interaction pour Preparateur.xaml
    /// </summary>
	public partial class Preparateur : Window, INotifyPropertyChanged
	{
		private CommandePresentation? _commandeSelectionnee;

		public Preparateur()
		{
			InitializeComponent();
			DataContext = this;
		}

		private async void Preparateur_Loaded(object sender, RoutedEventArgs e)
		{
			await ChargerCommandesAsync();
		}

		//ObservableCollection actualise automatiquement la ListBox
		public ObservableCollection<CommandePresentation> Commandes { get; } = new();

        public ObservableCollection<PrelevementPresentation> DerniersPrelevements { get; } = new();

        //On regarde quelle commande est sélectionnée pour afficher les informations propres à celle-ci
        public CommandePresentation? CommandeSelectionnee
        {
            get => _commandeSelectionnee;
            set
            {
                if (ReferenceEquals(_commandeSelectionnee, value))
                {
                    return;
                }

                _commandeSelectionnee = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CommandeSelectionnee)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public sealed class CommandePresentation
        {
            public string NumeroCommande { get; init; } = string.Empty;
            public string HeureDepart { get; init; } = string.Empty;
            public string Magasin { get; init; } = string.Empty;
            public string ProgressionTexte { get; init; } = string.Empty;
            public string LigneEnCoursTexte { get; init; } = string.Empty;
            public string Emplacement { get; init; } = string.Empty;
            public string EmplacementDescription { get; init; } = string.Empty;
            public string ArticleReference { get; init; } = string.Empty;
            public string ArticleNom { get; init; } = string.Empty;
            public string ArticleDescription { get; init; } = string.Empty;
            public string CodeBarresTexte { get; init; } = string.Empty;
            public string QuantitePreleveeTexte { get; init; } = string.Empty;
            public string QuantiteTotaleTexte { get; init; } = string.Empty;
            public string MessageScan { get; init; } = string.Empty;
        }

        public sealed class PrelevementPresentation
        {
            public string Heure { get; init; } = string.Empty;
            public string Article { get; init; } = string.Empty;
            public string Emplacement { get; init; } = string.Empty;
            public string Quantite { get; init; } = string.Empty;
            public string Controle { get; init; } = string.Empty;
        }

		public async Task ChargerCommandesAsync()
		{
			try
			{
				CommandeData commandeData = new CommandeData();
				List<Commande> commandesData =
					await commandeData.GetAllCommandesAsync();

				Commandes.Clear();

				foreach (Commande commande in commandesData)
				{
					Commandes.Add(new CommandePresentation
					{
						NumeroCommande = commande.getIdCommande().ToString(),
						HeureDepart = commande.getDateLivraisonPrevue().ToString("HH:mm")
					});
				}

				CommandeSelectionnee = Commandes.Count > 0 ? Commandes[0] : null;
			}
			catch (SqlException exception)
			{
				MessageBox.Show(
					$"Impossible de récupérer les commandes depuis la base de données.\n\n{exception.Message}",
					"Erreur de chargement des commandes",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}






    }
}
