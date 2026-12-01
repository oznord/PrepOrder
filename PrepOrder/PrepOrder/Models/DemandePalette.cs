using System;
using System.Collections.Generic;
using System.Printing;
using System.Text;

namespace PrepOrder.Models
{
    internal class DemandePalette
    {
        //Attributs classiques
        private int idDemande { get; set; }
        private DateTime dateDemande { get; set; }
        private DateTime dateTraitement { get; set; }

        //Attributs des autres classes
        private int idUtilisateurDemande { get; set; }
        private int? idUtilisateurTraiter { get; set; }
        private int idStatut { get; set; }
        private int idProduit { get; set; }
        private int idPalette { get; set; }

        public DemandePalette(int unIdDemande, DateTime uneDateDemande, DateTime uneDateTraitement, int unIdUtilisateurDemande,
            int? unIdUtilisateurTraiter, int unIdStatut, int unIdProduit, int unIdPalette)
        {
            this.idDemande = unIdDemande;
            this.dateDemande = uneDateDemande;
            this.dateTraitement = uneDateTraitement;
            this.idUtilisateurDemande = unIdUtilisateurDemande;
            this.idUtilisateurTraiter = unIdUtilisateurTraiter;
            this.idStatut = unIdStatut;
            this.idProduit = unIdProduit;
            this.idPalette = unIdPalette;
        }


    }
}
