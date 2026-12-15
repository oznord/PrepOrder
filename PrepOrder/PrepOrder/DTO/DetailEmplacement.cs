using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.DTO
{
	internal class DetailEmplacement
	{
		public int IdPalette { get; }
		public int QuantiteRestante { get; }
		public string NomProduit { get; }
		public string LibelleStatut { get; }

		public DetailEmplacement(int unIdPalette, int uneQuantiteRestante,
			string unNomProduit, string unLibelleStatut)
		{
			IdPalette = unIdPalette;
			QuantiteRestante = uneQuantiteRestante;
			NomProduit = unNomProduit;
			LibelleStatut = unLibelleStatut;
		}
	}
}
