namespace PrepOrder.Models
{
	internal class Utilisateur
	{
		public int IdUtilisateur { get; }
		public string Nom { get; }
		public string Prenom { get; }
		public string Login { get; }
		public int IdRole { get; }
		public int? IdZone { get; }

		public Utilisateur(int idUtilisateur, string nom, string prenom, string login,
			int idRole, int? idZone = null)
		{
			IdUtilisateur = idUtilisateur;
			Nom = nom;
			Prenom = prenom;
			Login = login;
			IdRole = idRole;
			IdZone = idZone;
		}
	}
}
