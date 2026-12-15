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

namespace PrepOrder.Views
{
	/// <summary>
	/// Logique d'interaction pour PreparateurView.xaml
	/// </summary>
	public partial class PreparateurView : UserControl, INotifyPropertyChanged
	{
		private CommandePresentation? _commandeSelectionnee;
		private int? _idUtilisateurConnecte;

		public PreparateurView(int? utilisateurConnecte)
		{
			InitializeComponent();
			_idUtilisateurConnecte = utilisateurConnecte;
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
				if (!ReferenceEquals(_commandeSelectionnee, value))
				{
                    _commandeSelectionnee = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CommandeSelectionnee)));

                    DerniersPrelevements.Clear();

                    if (value != null)
                    {
                        _ = ChargerDetailAsync(value);
                    }
                }
			}
		}

		private void btnMoins_Click(object sender, RoutedEventArgs e)
		{
			CommandeSelectionnee?.ChangerQuantite(-1);
		}

		private void btnPlus_Click(object sender, RoutedEventArgs e)
		{
			CommandeSelectionnee?.ChangerQuantite(1);
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public sealed class CommandePresentation : INotifyPropertyChanged
		{
			public event PropertyChangedEventHandler? PropertyChanged;

			// Données connues dès le chargement de la liste
			// Données connues dès le chargement de la liste
			public int IdCommande { get; init; }
			public string NumeroCommande { get; init; } = string.Empty;
			public string HeureDepart { get; init; } = string.Empty;
			public string Magasin { get; init; } = string.Empty;
			public int IdBon { get; init; }
			public int IdStatut { get; init; }
			public string Statut { get; init; } = string.Empty;

			// Données remplies au clic sur la commande
			public string ProgressionTexte { get; private set; } = string.Empty;
			public string LigneEnCoursTexte { get; private set; } = string.Empty;
			public string Emplacement { get; private set; } = string.Empty;
			public string EmplacementDescription { get; private set; } = string.Empty;
			public string ArticleReference { get; private set; } = string.Empty;
			public string ArticleNom { get; private set; } = string.Empty;
			public string ArticleDescription { get; private set; } = string.Empty;
			public string CodeBarresTexte { get; private set; } = "Scanner ou saisir le code EAN...";
			public string MessageScan { get; private set; } = string.Empty;
			public int QuantitePrelevee { get; private set; }
			public int QuantiteMax { get; private set; }
			public bool PeutValider => LigneEnCours != null && QuantitePrelevee > 0;
			public bool PeutSignaler => LigneEnCours != null;       //variable déterminant si on peut faire un signalement

			// internal : DetailCommande est une classe internal
			internal List<DetailCommande> Validees { get; private set; } = new();
			internal DetailCommande? LigneEnCours { get; private set; }

			//Modifier la quantité prélevée
			internal void ChangerQuantite(int delta)
			{
				if (LigneEnCours == null)
				{
					return;
				}

				// La quantité reste entre 0 et la quantité demandée
				int nouvelle = Math.Clamp(QuantitePrelevee + delta, 0, QuantiteMax);

				if (nouvelle == QuantitePrelevee)
				{
					return;
				}

				QuantitePrelevee = nouvelle;
				//On prévient l'interface graphique du changement
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(QuantitePrelevee)));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PeutValider)));
			}


			internal void DefinirMessageScan(string message)
			{
				MessageScan = message;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MessageScan)));
			}


			internal void AppliquerDetail(List<DetailCommande> lignes)
			{
				// Une ligne est validée si elle a été préparée
				Validees = lignes.Where(l => l.QuantitePreparee == l.QuantiteDemandee).ToList();
				DetailCommande? prochaine = lignes.FirstOrDefault(l => l.QuantitePreparee < l.QuantiteDemandee);

				LigneEnCours = prochaine;

				ProgressionTexte = $"{Validees.Count} / {lignes.Count} lignes validées";

				if (prochaine != null)
				{
					LigneEnCoursTexte = $"Ligne {lignes.IndexOf(prochaine) + 1} sur {lignes.Count} · À prélever";
					Emplacement = prochaine.CodeEmplacement;
					EmplacementDescription =
						$"Allée {prochaine.NumeroAllee} / Étage {prochaine.Etage} / Emplacement {prochaine.NumeroEmplacement}";
					ArticleReference = prochaine.IdProduit.ToString();
					ArticleNom = prochaine.NomProduit;

					QuantiteMax = prochaine.QuantiteDemandee - prochaine.QuantitePreparee;
					QuantitePrelevee = QuantiteMax;

					MessageScan = "En attente du scan de l'article. La validation sera disponible après contrôle.";
				}
				else
				{
					LigneEnCoursTexte = "Terminé";
					Emplacement = "—";
					EmplacementDescription = string.Empty;
					ArticleReference = string.Empty;
					ArticleNom = string.Empty;

					QuantiteMax = 0;
					QuantitePrelevee = 0;

					MessageScan = "Toutes les lignes de cette commande sont validées.";
				}

				// Chaîne vide = « toutes les propriétés ont changé »
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
			}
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

		public async Task ChargerDetailAsync(CommandePresentation commande)
		{
			try
			{
				CommandeData commandeData = new CommandeData();
				List<DetailCommande> lignes =
					await commandeData.GetDetailCommandeAsync(commande.IdCommande, (int)_idUtilisateurConnecte);

				commande.AppliquerDetail(lignes);
				txtCodeBarres.Clear();
				txtCodeBarres.Focus();

				// L'utilisateur a peut-être cliqué sur une autre commande pendant le chargement
				if (!ReferenceEquals(commande, CommandeSelectionnee))
				{
					return;
				}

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
			catch (SqlException exception)
			{
				MessageBox.Show(
					$"Impossible de récupérer le détail de la commande.\n\n{exception.Message}",
					"Erreur de chargement du détail",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		//Pour envoyer le code barre quand on clique sur entrée
		private void txtCodeBarres_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key != Key.Enter ||
				CommandeSelectionnee?.LigneEnCours is not DetailCommande ligne)
			{
				return;
			}

			string saisi = txtCodeBarres.Text.Trim();

			// Provisoire : le MCD n'a pas de code EAN, on compare à l'idProduit
			if (saisi == ligne.IdProduit.ToString())
			{
				CommandeSelectionnee.DefinirMessageScan("Article conforme. Tu peux valider le prélèvement.");
			}
			else
			{
				CommandeSelectionnee.DefinirMessageScan("Code incorrect : ce n'est pas l'article attendu.");
			}

			txtCodeBarres.Clear();
		}

		//Action du bouton "Valider le prélèvement"
		private async void btnValider_Click(object sender, RoutedEventArgs e)
		{
			if (CommandeSelectionnee?.LigneEnCours is not DetailCommande ligne ||
				CommandeSelectionnee.QuantitePrelevee <= 0)
			{
				return;
			}

			try
			{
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

		//Action du bouton "Signaler une rupture"
		private async void btnSignaler_Click(object sender, RoutedEventArgs e)
		{
			//On évite les erreurs de type NullReferenceException
			if (CommandeSelectionnee?.LigneEnCours is not DetailCommande ligne ||
				_idUtilisateurConnecte is not int idUtilisateur)
			{
				return;
			}

			SignalementWindow fenetre =
				new SignalementWindow($"{ligne.NomProduit} · {ligne.CodeEmplacement}", ligne.IdProduit)

                {
					Owner = Window.GetWindow(this)
				};

			if (fenetre.ShowDialog() != true)
			{
				return;
			}

			try
			{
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
			catch (SqlException exception) when (exception.Number == 2627 || exception.Number == 2601)
			{
				MessageBox.Show("Cette ligne a déjà été signalée.", "Signalement existant",
					MessageBoxButton.OK,
					MessageBoxImage.Information);
			}
			catch (SqlException exception)
			{
				MessageBox.Show(
					$"Impossible d'enregistrer le signalement.\n\n{exception.Message}",
					"Erreur de signalement",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		//Action du bouton "Voir les palettes"
        private void btnPalettes_Click(object sender, RoutedEventArgs e)
        {
            if (_idUtilisateurConnecte is not int idUtilisateur) return;

            new PalettesDisponiblesWindow(idUtilisateur)
            {
                Owner = Window.GetWindow(this)
            }.ShowDialog();
        }





    }
}