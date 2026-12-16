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
using System.Linq;
using PrepOrder.DTO;
using PrepOrder.PresentationModels;

namespace PrepOrder.Views
{
	/// <summary>
	/// Logique d'interaction pour PreparateurView.xaml
	/// </summary>
	public partial class PreparateurView : UserControl, INotifyPropertyChanged
	{
		private CommandePresentation? _commandeSelectionnee;		//On garde en mémoire la commande sélectionnée par l'utilisateur
		private int? _idUtilisateurConnecte;                        //On garde en mémoire l'id de l'utilisateur connecté

		//Variable détectant les changements de propriété pour prévenir l'interface graphique
		public event PropertyChangedEventHandler? PropertyChanged;	

		public PreparateurView(int? utilisateurConnecte)
		{
			InitializeComponent();
			_idUtilisateurConnecte = utilisateurConnecte;

			// ↓ On indique que la source des données utilisées pour alimenter l'interface graphique est l'objet PreparateurView
			// ↓ Cela permet ensuite d'accéder à certaines propriétés de la page directement depuis le XAML avec les bindings
			// ↓ Binding va chercher les propriétés dans DataContext
			DataContext = this;	
		}

		private async void Preparateur_Loaded(object sender, RoutedEventArgs e)
		{
			await ChargerCommandesAsync();
		}

		// ObservableCollection actualise automatiquement la ListBox (uniquement lisible {get})
		public ObservableCollection<CommandePresentation> Commandes { get; } = new();
		public ObservableCollection<PrelevementPresentation> DerniersPrelevements { get; } = new();

		// Variable qui va ABRITER LA COMMANDE SELECTIONNEE par l'utilisateur
		// get -> la variable qu'on montre
		// set -> Met les informations à jour à chaque changement de commande sélectionnée
		public CommandePresentation? CommandeSelectionnee
		{
			get => _commandeSelectionnee;           //On renvoie la valeur de _commandeSelectionnee lorsqu'on demande la valeur de CommandeSelectionnee
			set
			{
				// ↓ On vérifie que la commande sélectionnée est bien une autre que celle actuellement sélectionnée
				// ↓	pour appliquer les modifications des informations de la commande sélectionnée
				// ↓ Attention : On vérifie UNIQUEMENT que la valeur de la commande sélectionnée est différente
				// ↓	de l'ancienne, pas qu'elle soit nulle !
				// ↓ Et _commandeSelectionnee représente l'ancienne commande et value celle vennant d'être sélectionnée
				if (!ReferenceEquals(_commandeSelectionnee, value))
				{
                    _commandeSelectionnee = value;				//On mémorise la commande dans _commandeSelectionnee
					
					// Invoke déclenche un événement prévenant l'interface graphique qu'une propriété vient de changer
					// nameof crée un objet contenant le nom de la propriété qui vient de changer
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CommandeSelectionnee)));

                    DerniersPrelevements.Clear();				//On clear les derniers prélèvements à chaque changement pour ne pas les cumuler

					// On vérifie bien que la valeur de la commande n'est pas null pour charger les données d'une vraie commande
                    if (value != null)
                    {
						// Le _ active la fonction sans rien enregistrer et sans attendre le résultat. En temps
						//	normal on mettrait un await mais on est dans le set d'une propriété donc on ne peut pas
                        _ = ChargerDetailAsync(_commandeSelectionnee);
                    }
                }
			}
		}

		//Gestion de la quantité (btnMoins -> Soustraire 1 / btnPlus -> Ajouter 1)
		private void btnMoins_Click(object sender, RoutedEventArgs e)
		{
			CommandeSelectionnee?.ChangerQuantite(-1);
		}

		private void btnPlus_Click(object sender, RoutedEventArgs e)
		{
			CommandeSelectionnee?.ChangerQuantite(1);
		}


		//Validation du prélèvement
		private async void btnValider_Click(object sender, RoutedEventArgs e)
		{
			// ↓ On vérifie que la quantité prélevée est supérieure à 0 sinon ça sert à rien
			// ↓ On vérifie que la ligne en cours est bien sous la forme d'un objet DetailCommande
			//		et on la met dans une variable ligne
			if (CommandeSelectionnee?.LigneEnCours is DetailCommande ligne &&
				CommandeSelectionnee.QuantitePrelevee > 0)
			{
				try
				{
					//On valide le prélèvement
					CommandeData commandeData = new CommandeData();
					await commandeData.ValiderPrelevementAsync(
						ligne.IdBon, ligne.IdProduit, CommandeSelectionnee.QuantitePrelevee);

					// On recharge le détail : la ligne suivante s'affiche
					await ChargerDetailAsync(CommandeSelectionnee);

					MessageBox.Show("Prélèvement enregistré.", "Validation",
						MessageBoxButton.OK,
						MessageBoxImage.Information);
				}
				catch (SqlException exception)
				{
					MessageBox.Show(
						$"Impossible d'enregistrer le prélèvement.\n\n{exception.Message}",
						"Erreur de validation",
						MessageBoxButton.OK,
						MessageBoxImage.Error
					);
				}
			}
		}

		// Lorsque l'utilsiateur souhaite emettre un signalement
		private async void btnSignaler_Click(object sender, RoutedEventArgs e)
		{
			// On évite les erreurs de type NullReferenceException
			if (CommandeSelectionnee?.LigneEnCours is DetailCommande ligne &&
				_idUtilisateurConnecte is int idUtilisateur)
			{
				// On crée une instance de la fenêtre permettant de faire un signalement
				SignalementWindow fenetre =
					new SignalementWindow($"{ligne.NomProduit} · {ligne.CodeEmplacement}", ligne.IdProduit)
				{
					Owner = Window.GetWindow(this)
				};
				
				// Si l'utilisateur valide le signalement
				if (fenetre.ShowDialog() == true)
				{
					try
					{
						// On ajoute le signalement
						CommandeData commandeData = new CommandeData();
						await commandeData.AjouterSignalementAsync(
							ligne.IdBon, ligne.IdProduit, idUtilisateur,
							fenetre.TypeProbleme, fenetre.Commentaire);

						// Message de validation (affiché seulement si l'enregistrement a réussi)
						string confirmation = fenetre.TypeProbleme == "Manquant"
							? "Rupture signalée. Le cariste a été prévenu."
							: "Signalement enregistré.";

						MessageBox.Show(confirmation, "Signalement",
							MessageBoxButton.OK,
							MessageBoxImage.Information);
					}
					// On check si la ligne ne fait pas doublon dans la base de données, sinon on annule l'opération
					catch (SqlException exception) when (exception.Number == 2627 || exception.Number == 2601)
					{
						MessageBox.Show("Cette ligne a déjà été signalée.", "Signalement existant",
							MessageBoxButton.OK,
							MessageBoxImage.Information);
					}
					// Problème divers
					catch (SqlException exception)
					{
						MessageBox.Show(
							$"Impossible d'enregistrer le signalement.\n\n{exception.Message}",
							"Erreur de signalement",
							MessageBoxButton.OK,
							MessageBoxImage.Error);
					}
				}
			}
			else
			{
				MessageBox.Show(
					"Impossible de signaler : aucune ligne sélectionnée ou utilisateur non connecté.",
					"Signalement impossible",
					MessageBoxButton.OK,
					MessageBoxImage.Warning);
			}
		}

		// Méthodes de chargement

		// On récupère la liste des commandes assignées au préparateur connecté et correspondant à sa zone
		public async Task ChargerCommandesAsync()
		{
			try
			{
				CommandeData commandeData = new CommandeData();
				List<CommandeAssignee> commandesData =
					await commandeData.GetCommandesUtilisateurAsync((int)_idUtilisateurConnecte);

				Commandes.Clear();

				foreach (CommandeAssignee commande in commandesData)
				{
					Commandes.Add(new CommandePresentation
					{
						IdCommande = commande.IdCommande,
						NumeroCommande = commande.IdCommande.ToString(),
						HeureDepart = commande.DateLivraisonPrevue?.ToString("dd/MM") ?? "—",
						Magasin = commande.Ville,
						IdBon = commande.IdBon,
						IdStatut = commande.IdStatut,
						Statut = commande.LibelleStatut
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

		// On récupère les détails de la commande sélectionnée pour les afficher à droite de l'interface
		public async Task ChargerDetailAsync(CommandePresentation commande)
		{
			try
			{
				CommandeData commandeData = new CommandeData();
				List<DetailCommande> lignes =
					await commandeData.GetDetailCommandeAsync(commande.IdCommande, (int)_idUtilisateurConnecte);

				commande.AppliquerDetail(lignes);

				// L'utilisateur a peut-être cliqué sur une autre commande pendant le chargement
				if (ReferenceEquals(commande, CommandeSelectionnee))
				{
                    DerniersPrelevements.Clear();

                    // 3 dernières lignes validées, la plus récente en premier
                    foreach (DetailCommande ligne in Enumerable.Reverse(commande.Validees.TakeLast(3)))
                    {
                        DerniersPrelevements.Add(new PrelevementPresentation
                        {
                            Heure = "—",
                            Article = ligne.NomProduit,
                            Emplacement = ligne.CodeEmplacement,
                            Quantite = $"{ligne.QuantitePreparee} colis",
                            Controle = ligne.QuantitePreparee == ligne.QuantiteDemandee ? "Conforme" : "Écart"
                        });
                    }
                }
			}
			catch (SqlException exception)
			{
				MessageBox.Show(
					$"Impossible de récupérer le détail de la commande.\n\n{exception.Message}",
					"Erreur de chargement du détail",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}
    }
}