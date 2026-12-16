using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.PresentationModels
{
	// Classe gérant la présentation des données des derniers prélèvements validés page Preparateur
	public sealed class PrelevementPresentation
	{
		public string Heure { get; init; } = string.Empty;
		public string Article { get; init; } = string.Empty;
		public string Emplacement { get; init; } = string.Empty;
		public string Quantite { get; init; } = string.Empty;
		public string Controle { get; init; } = string.Empty;
	}
}
