using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Commande
    {
        //Attributs classiques
        private int idCommande { get; set; }
        private DateTime dateCommande { get; set; }
        private DateTime dateImport { get; set; }
        private string nomFichierCsv { get; set; }
        private DateTime dateLivraisonPrevue { get; set; }

        //Attributs des autres classes
        private int idUtilisateur { get; set; }
        private int idMagasin { get; set; }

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

    }
}
