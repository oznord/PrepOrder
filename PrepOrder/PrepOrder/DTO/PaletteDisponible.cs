using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.DTO
{
    internal class PaletteDisponible
    {
        public int IdPalette { get; }
        public int QuantiteRestante { get; }
        public DateTime DateReception { get; }
        public int IdProduit { get; } 
        public int IdEmplacement { get; }
        public string NomProduit { get; }
        public int NumeroAllee { get; }
        public int Etage { get; }
        public int NumeroEmplacement { get; }
        public int IdZone { get; }
        public string LibelleStatut { get; }


        public PaletteDisponible(int idPalette, int quantiteRestante, DateTime dateReception, int idProduit,
            int idEmplacement, string nomProduit, int numeroAllee, int etage, int numeroEmplacement, int idZone, string libelleStatut)
        {
            IdPalette = idPalette;
            QuantiteRestante = quantiteRestante;
            DateReception = dateReception;
            IdProduit = idProduit;
            IdEmplacement = idEmplacement;
            NomProduit = nomProduit;
            NumeroAllee = numeroAllee;
            Etage = etage;
            NumeroEmplacement = numeroEmplacement;
            IdZone = idZone;
            LibelleStatut = libelleStatut;
        }

    }
}
