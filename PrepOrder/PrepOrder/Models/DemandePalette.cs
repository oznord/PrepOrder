using System;
using System.Collections.Generic;
using System.Printing;
using System.Text;

namespace PrepOrder.Models
{
    internal class DemandePalette
    {
        public int IdDemande { get; }
        public DateTime DateDemande { get; }
        public DateTime DateTraitement { get; }
        public int IdUtilisateurDemandeur { get; }
        public int? IdUtilisateurCariste { get; }
        public int IdStatut { get; }
        public int IdProduit { get; }
        public int? IdPalette { get; }

        public DemandePalette(int unIdDemande, DateTime uneDateDemande, DateTime uneDateTraitement, int unIdUtilisateurDemande,
            int? unIdUtilisateurTraiter, int unIdStatut, int unIdProduit, int? unIdPalette)
        {
            IdDemande = unIdDemande;
            DateDemande = uneDateDemande;
            DateTraitement = uneDateTraitement;
            IdUtilisateurDemandeur = unIdUtilisateurDemande;
            IdUtilisateurCariste = unIdUtilisateurTraiter;
            IdStatut = unIdStatut;
            IdProduit = unIdProduit;
            IdPalette = unIdPalette;
        }
    }
}
