using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;

namespace PrepOrder.Models
{
    internal class Utilisateur
    {
        //Attributs classiques
        private int idUtilisateur { get; set; }
        private string nom { get; set; }
        private string prenom { get; set; }
        private string login { get; set; }

        private string mdp { get; set; }
        private bool actifUtilisateur { get; set; }

        //Attributs des autres classes
        private int idRole { get; set; }
        private int? idZone { get; set; }

        //Constructeur classique
        public Utilisateur(int unIdUtilisateur, string unNom, string unPrenom, string unLogin, 
            string unMdp, bool unActifUtilisateur, int unIdRole, int? unIdZone = null)
        {
            this.idUtilisateur = unIdUtilisateur;
            this.nom = unNom;
            this.prenom = unPrenom;
            this.login = unLogin;
            this.mdp = unMdp;
            this.actifUtilisateur = unActifUtilisateur;
            this.idRole = unIdRole;
            this.idZone = unIdZone;
        }

		// Constructeur sans mot de passe
		public Utilisateur(int unIdUtilisateur, string unNom, string unPrenom,
			string unLogin, bool unActifUtilisateur, int unIdRole,
			int? unIdZone = null)
		{
			this.idUtilisateur = unIdUtilisateur;
			this.nom = unNom;
			this.prenom = unPrenom;
			this.login = unLogin;
			this.mdp = string.Empty;
			this.actifUtilisateur = unActifUtilisateur;
			this.idRole = unIdRole;
			this.idZone = unIdZone;
		}



	}
}
