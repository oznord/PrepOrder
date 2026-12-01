using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class BonPreparation
    {
        //Attributs classiques
        private int idBon { get; set; }
        private DateTime dateAssignation { get; set; }
        private DateTime dateDebut { get; set; }
        private DateTime dateFin { get; set; }

        //Attributs des autres classes
        private int idZone { get; set; }
        private int idCommande { get; set; }
        private int? idUtilisateur { get; set; }
        private int idStatut { get; set; }
        
        public BonPreparation(int unIdBon, DateTime uneDateAssignation, DateTime uneDateDebut, 
            DateTime uneDateFin, int unIdZone, int unIdCommande, int? unIdUtilisateur, int unIdStatut)
        {
            this.idBon = unIdBon;
            this.dateAssignation = uneDateAssignation;
            this.dateDebut = uneDateDebut;
            this.dateFin = uneDateFin;
            this.idZone = unIdZone;
            this.idCommande = unIdCommande;
            this.idUtilisateur = unIdUtilisateur;
            this.idStatut = unIdStatut;
        }
    }
}
