using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.DTO
{
	internal class CommandeAssignee
	{
		public int IdCommande { get; }
		public DateTime? DateLivraisonPrevue { get; }
		public int IdMagasin { get; }
		public string NomMagasin { get; }
		public string Ville { get; }
		public int IdBon { get; }
		public int IdStatut { get; }
		public string LibelleStatut { get; }

		public CommandeAssignee(
			int idCommande, DateTime? dateLivraisonPrevue,
			int idMagasin, string nomMagasin, string ville,
			int idBon, int idStatut, string libelleStatut)
		{
			IdCommande = idCommande;
			DateLivraisonPrevue = dateLivraisonPrevue;
			IdMagasin = idMagasin;
			NomMagasin = nomMagasin;
			Ville = ville;
			IdBon = idBon;
			IdStatut = idStatut;
			LibelleStatut = libelleStatut;
		}
	}
}
