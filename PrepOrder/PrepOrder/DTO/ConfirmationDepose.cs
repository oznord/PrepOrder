using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.DTO
{
    internal class ConfirmationDepose
    {
		public int IdDemande { get; set; }
		public int IdUtilisateurCariste { get; set; }
		public int IdPalette { get; set; }

		public ConfirmationDepose (int idDemande, int idUtilisateurCariste, int idPalette) 
		{
			IdDemande = idDemande;
			IdUtilisateurCariste = idUtilisateurCariste;
			IdPalette = idPalette;
		}
	}
}
