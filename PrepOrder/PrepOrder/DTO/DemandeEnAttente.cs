using System;
using System.Collections.Generic;
using System.Text;
using PrepOrder.Models;

namespace PrepOrder.DTO
{
	internal class DemandeEnAttente
	{
		public int IdDemande { get ; }
		public DateTime DateDemande { get; }
		public int IdProduit { get; }
		public int IdStatut { get; }
		public string LibelleStatut { get; }
		public string NomProduit { get; }
		public int IdZone { get; }
		public string CodeEmplacement{ get; }
		public string LibelleZone { get; }
		public int? QuantitePalette { get ; }

		public DemandeEnAttente(
			int idDemande, DateTime dateDemande, int idProduit, int idStatut, string libelleStatut,
			string nomProduit, int idZone, string codeEmplacement, string libelleZone, int? quantitePalette)
		{
			IdDemande = idDemande;
			DateDemande = dateDemande;
			IdProduit = idProduit;
			IdStatut = idStatut;
			LibelleStatut = libelleStatut;
			NomProduit = nomProduit;
			IdZone = idZone;
			CodeEmplacement = codeEmplacement;
			LibelleZone = libelleZone;
			QuantitePalette = quantitePalette;
		}
	}
}
