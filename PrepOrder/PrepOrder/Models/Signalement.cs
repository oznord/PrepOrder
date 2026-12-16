using System;
using System.Collections.Generic;
using System.Printing;
using System.Text;

namespace PrepOrder.Models
{
    internal class Signalement
    {
        //Attributs classiques
        private int idSignalement;
        private DateTime dateSignalement;
        private string commentaire;
        private string typeProbleme;

        //Attributs des autres classes
        private int idUtilisateur;
        private int idBonPreparation;
        private int idProduit;

        public Signalement(int unIdSignalement, DateTime uneDateSignalement, string unCommentaire, string unTypeProbleme,
            int unIdUtilisateur, int unIdBonPreparation, int unIdProduit)
        {
            this.idSignalement = unIdSignalement;
            this.dateSignalement = uneDateSignalement;
            this.commentaire = unCommentaire;
            this.typeProbleme = unTypeProbleme;
            this.idUtilisateur = unIdUtilisateur;
            this.idBonPreparation = unIdBonPreparation;
            this.idProduit = unIdProduit;
        }

        //Getters
        public int getIdSignalement() { return this.idSignalement; }
        public DateTime getDateSignalement() { return this.dateSignalement; }
        public string getCommentaire() { return this.commentaire; }
        public string getTypeProbleme() { return this.typeProbleme; }
        public int getIdUtilisateur() { return this.idUtilisateur; }
        public int getIdBonPreparation() { return this.idBonPreparation; }
        public int getIdProduit() { return this.idProduit; }

        //Setters
        public void setIdSignalement(int unIdSignalement) { this.idSignalement = unIdSignalement; }
        public void setDateSignalement(DateTime uneDateSignalement) { this.dateSignalement = uneDateSignalement; }
        public void setCommentaire(string unCommentaire) { this.commentaire = unCommentaire; }
        public void setTypeProbleme(string unTypeProbleme) { this.typeProbleme = unTypeProbleme; }
        public void setIdUtilisateur(int unIdUtilisateur) { this.idUtilisateur = unIdUtilisateur; }
        public void setIdBonPreparation(int unIdBonPreparation) { this.idBonPreparation = unIdBonPreparation; }
        public void setIdProduit(int unIdProduit) { this.idProduit = unIdProduit; }
    }
}
