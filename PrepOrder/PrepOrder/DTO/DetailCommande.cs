using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.DTO
{
	internal class DetailCommande
	{
		public int IdBon { get; }
		public DateTime? DateDebut { get; }
		public int QuantiteDemandee { get; }
		public int QuantitePreparee { get; }
		public int IdProduit { get; }
		public string NomProduit { get; }
		public int StockPicking { get; }
		public int NumeroAllee { get; }
		public int Etage { get; }
		public int NumeroEmplacement { get; }
		public string CodeEmplacement { get; }

		public DetailCommande(int idBon, DateTime? dateDebut, int quantiteDemandee, int quantitePreparee,
			int idProduit, string nomProduit, int stockPicking, int numeroAllee, int etage, int numeroEmplacement,
			string codeEmplacement)
		{
			IdBon = idBon;
			DateDebut = dateDebut;
			QuantiteDemandee = quantiteDemandee;
			QuantitePreparee = quantitePreparee;
			IdProduit = idProduit;
			NomProduit = nomProduit;
			StockPicking = stockPicking;
			NumeroAllee = numeroAllee;
			Etage = etage;
			NumeroEmplacement = numeroEmplacement;
			CodeEmplacement = codeEmplacement;
		}
	}

}
