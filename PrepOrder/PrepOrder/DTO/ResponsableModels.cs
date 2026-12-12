namespace PrepOrder.DTO
{
    // Ces petites classes servent à afficher les informations utiles au responsable.
    internal sealed class ZoneOption
    {
        public int IdZone { get; set; }
        public string LibelleZone { get; set; } = string.Empty;
    }

    internal sealed class PreparateurOption
    {
        public int IdUtilisateur { get; set; }
        public string NomComplet { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
    }

    internal sealed class BonSuivi
    {
        public int IdBon { get; set; }
        public int IdCommande { get; set; }
        public int IdZone { get; set; }
        public int? IdUtilisateur { get; set; }
        public string Zone { get; set; } = string.Empty;
        public string Preparateur { get; set; } = string.Empty;
        public string Magasin { get; set; } = string.Empty;
        public DateTime? DateLivraison { get; set; }
        public string Statut { get; set; } = string.Empty;
        public string StatutAffiche => IdStatut == 1 && Preparateur != "Non assigné" ? "Assigné / en attente" : Statut;
        public int IdStatut { get; set; }
        public int NombreProduits { get; set; }
        public int QuantiteDemandee { get; set; }
        public DateTime? DateAssignation { get; set; }
        public DateTime? DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
    }

    internal sealed class ActiviteAccueil
    {
        public DateTime Heure { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Evenement { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;
    }

    internal sealed class CompteUtilisateur
    {
        public int IdUtilisateur { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public bool Actif { get; set; }
        public int IdRole { get; set; }
        public string Role { get; set; } = string.Empty;
        public int? IdZone { get; set; }
        public string Zone { get; set; } = string.Empty;
        public string NomComplet => Prenom + " " + Nom;
    }
}
