using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.DTO
{
	internal class EmplacementParAllee
	{
		public int IdEmplacement { get; }
		public string CodeEmplacement { get; }
		public int NumeroAllee { get; }
		public int Etage { get; }
		public int NumeroEmplacement { get; }
		public string LibelleStatut { get; }

		public EmplacementParAllee(int unIdEmplacement, string unCodeEmplacement,
			int unNumeroAllee, int unEtage, int unNumeroEmplacement, string unLibelleStatut)
		{
			IdEmplacement = unIdEmplacement;
			CodeEmplacement = unCodeEmplacement;
			NumeroAllee = unNumeroAllee;
			Etage = unEtage;
			NumeroEmplacement = unNumeroEmplacement;
			LibelleStatut = string.IsNullOrEmpty(unLibelleStatut) ? "Libre" : unLibelleStatut;
		}
	}
}
