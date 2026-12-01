using System;
using System.Collections.Generic;
using System.Printing;
using System.Text;

namespace PrepOrder.Models
{
    internal class Signalement
    {
        //Attributs classiques
        private int idSignalement { get; set; }
        private DateTime dateSignalement { get; set; }
        private string commentaire { get; set; }
        private string typeProbleme { get; set; }

        //Attributs des autres classes
        private int idUtilisateur { get; set; }
        private int idBonPreparation { get; set; }
        private int idProduit { get; set; }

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
    }
}
