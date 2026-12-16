using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using PrepOrder.DTO;

namespace PrepOrder.PresentationModels
{
	//sealed empêche les autres classes d'hériter de cette classe
	public sealed class CommandePresentation : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler? PropertyChanged;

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

		// internal car DetailCommande est une classe internal
		// Liste des lignes déjà terminées (pour compter les lignes validées et afficher les derniers prélèvements
		internal List<DetailCommande> Validees { get; private set; } = new();
		// Ligne que le préparateur doit prélever maintenant
		internal DetailCommande? LigneEnCours { get; private set; }

		//Modifier la quantité prélevée
		internal void ChangerQuantite(int delta)
		{
			if (LigneEnCours != null)
			{
				// La quantité reste entre 0 et la quantité demandée
				int nouvelle = Math.Clamp(QuantitePrelevee + delta, 0, QuantiteMax);

				if (nouvelle != QuantitePrelevee)
				{
					QuantitePrelevee = nouvelle;
					//On prévient l'interface graphique du changement
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(QuantitePrelevee)));
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PeutValider)));
				}
			}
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
}
