using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class BonPreparation
    {
        //Attributs classiques
        private int idBon;
        private DateTime dateAssignation;
        private DateTime dateDebut;
        private DateTime dateFin;

        //Attributs des autres classes
        private int idZone;
        private int idCommande;
        private int? idUtilisateur;
        private int idStatut;

        public BonPreparation(int unIdBon, DateTime uneDateAssignation, DateTime uneDateDebut, DateTime uneDateFin,
            int unIdZone, int unIdCommande, int? unIdUtilisateur, int unIdStatut)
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

        //Getters
        public int getIdBon() { return this.idBon; }
        public DateTime getDateAssignation() { return this.dateAssignation; }
        public DateTime getDateDebut() { return this.dateDebut; }
        public DateTime getDateFin() { return this.dateFin; }
        public int getIdZone() { return this.idZone; }
        public int getIdCommande() { return this.idCommande; }
        public int? getIdUtilisateur() { return this.idUtilisateur; }
        public int getIdStatut() { return this.idStatut; }

        //Setters
        public void setIdBon(int unIdBon) { this.idBon = unIdBon; }
        public void setDateAssignation(DateTime uneDateAssignation) { this.dateAssignation = uneDateAssignation; }
        public void setDateDebut(DateTime uneDateDebut) { this.dateDebut = uneDateDebut; }
        public void setDateFin(DateTime uneDateFin) { this.dateFin = uneDateFin; }
        public void setIdZone(int unIdZone) { this.idZone = unIdZone; }
        public void setIdCommande(int unIdCommande) { this.idCommande = unIdCommande; }
        public void setIdUtilisateur(int? unIdUtilisateur) { this.idUtilisateur = unIdUtilisateur; }
        public void setIdStatut(int unIdStatut) { this.idStatut = unIdStatut; }
    }
}
