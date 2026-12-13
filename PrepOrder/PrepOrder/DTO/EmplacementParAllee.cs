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

		public EmplacementParAllee(int unIdEmplacement, string unCodeEmplacement,
			int unNumeroAllee, int unEtage, int unNumeroEmplacement)
		{
			IdEmplacement = unIdEmplacement;
			CodeEmplacement = unCodeEmplacement;
			NumeroAllee = unNumeroAllee;
			Etage = unEtage;
			NumeroEmplacement = unNumeroEmplacement;
		}
	}
}
