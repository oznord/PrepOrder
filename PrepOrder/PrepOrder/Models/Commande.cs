using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Commande
    {
        //Attributs classiques
        private int idCommande;
        private DateTime dateCommande;
        private DateTime dateImport;
        private string nomFichierCsv;
        private DateTime dateLivraisonPrevue;

        //Attributs des autres classes
        private int idUtilisateur;
        private int idMagasin;

        public Commande (int unIdCommande, DateTime uneDateCommande, DateTime uneDateImport, string unNomFichierCsv,
            DateTime uneDateLivraisonPrevue, int unIdUtilisateur, int unIdMagasin)
        {
            this.idCommande = unIdCommande;
            this.dateCommande = uneDateCommande;
            this.dateImport = uneDateImport;
            this.nomFichierCsv = unNomFichierCsv;
            this.dateLivraisonPrevue = uneDateLivraisonPrevue;
            this.idUtilisateur = unIdUtilisateur;
            this.idMagasin = unIdMagasin;
        }

        //Getters
        public int getIdCommande() { return this.idCommande; }
        public DateTime getDateCommande() { return this.dateCommande; }
		public DateTime getDateImport() { return this.dateImport; }
		public string getNomFichierCsv() { return this.nomFichierCsv; }
		public DateTime getDateLivraisonPrevue() { return this.dateLivraisonPrevue; }
		public int getIdUtilisateur() { return this.idUtilisateur; }
		public int getIdMagasin() { return this.idMagasin; }

        //Setters
		public void setIdCommande(int unidCommande) { this.idCommande = unidCommande; }
		public void setDateCommande(DateTime uneDateCommande) { this.dateCommande = uneDateCommande; }
		public void setDateImport(DateTime uneDateImport) { this.dateImport = uneDateImport; }
		public void setNomFichierCsv(string unNomFichierCsv) { this.nomFichierCsv = unNomFichierCsv; }
		public void setDateLivraisonPrevue(DateTime uneDateLivraisonPrevue) { this.dateLivraisonPrevue = uneDateLivraisonPrevue; }
		public void setIdUtilisateur(int unIdUtilisateur) { this.idUtilisateur = unIdUtilisateur; }
		public void setIdMagasin(int unIdMagasin) { this.idMagasin = unIdMagasin; }

	}
}
