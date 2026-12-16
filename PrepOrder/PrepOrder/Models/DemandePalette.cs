using System;
using System.Collections.Generic;
using System.Printing;
using System.Text;

namespace PrepOrder.Models
{
    internal class DemandePalette
    {
        private int idDemande;
        private DateTime dateDemande;
        private DateTime dateTraitement;
        private int idUtilisateurDemandeur;
        private int? idUtilisateurCariste;
        private int idStatut;
        private int idProduit;
        private int? idPalette;

        public DemandePalette(int unIdDemande, DateTime uneDateDemande, DateTime uneDateTraitement,
            int unIdUtilisateurDemande, int? unIdUtilisateurTraiter, int unIdStatut, int unIdProduit, int? unIdPalette)
        {
            this.idDemande = unIdDemande;
            this.dateDemande = uneDateDemande;
            this.dateTraitement = uneDateTraitement;
            this.idUtilisateurDemandeur = unIdUtilisateurDemande;
            this.idUtilisateurCariste = unIdUtilisateurTraiter;
            this.idStatut = unIdStatut;
            this.idProduit = unIdProduit;
            this.idPalette = unIdPalette;
        }

        //Getters
        public int getIdDemande() { return this.idDemande; }
        public DateTime getDateDemande() { return this.dateDemande; }
        public DateTime getDateTraitement() { return this.dateTraitement; }
        public int getIdUtilisateurDemandeur() { return this.idUtilisateurDemandeur; }
        public int? getIdUtilisateurCariste() { return this.idUtilisateurCariste; }
        public int getIdStatut() { return this.idStatut; }
        public int getIdProduit() { return this.idProduit; }
        public int? getIdPalette() { return this.idPalette; }

        //Setters
        public void setIdDemande(int unIdDemande) { this.idDemande = unIdDemande; }
        public void setDateDemande(DateTime uneDateDemande) { this.dateDemande = uneDateDemande; }
        public void setDateTraitement(DateTime uneDateTraitement) { this.dateTraitement = uneDateTraitement; }
        public void setIdUtilisateurDemandeur(int unIdUtilisateurDemandeur) { this.idUtilisateurDemandeur = unIdUtilisateurDemandeur; }
        public void setIdUtilisateurCariste(int? unIdUtilisateurCariste) { this.idUtilisateurCariste = unIdUtilisateurCariste; }
        public void setIdStatut(int unIdStatut) { this.idStatut = unIdStatut; }
        public void setIdProduit(int unIdProduit) { this.idProduit = unIdProduit; }
        public void setIdPalette(int? unIdPalette) { this.idPalette = unIdPalette; }
    }
}
