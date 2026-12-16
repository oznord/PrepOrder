using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Emplacement
    {
        //Attributs classiques
        private int idEmplacement;
        private int numeroAllee { get; set; }
        private int etage { get; set; }
        private int numeroEmplacement { get; set; }

        //Attributs des autres classes
        private int? idPalette { get; set; }
        private int idZone { get; set; }

        public Emplacement(int unIdEmplacement, int unNumeroAllee, int unEtage, int unNumeroEmplacement, int? unIdPalette, int unIdZone)
        {
            this.idEmplacement = unIdEmplacement;
            this.numeroAllee = unNumeroAllee;
            this.etage = unEtage;
            this.numeroEmplacement = unNumeroEmplacement;
            this.idPalette = unIdPalette;
            this.idZone = unIdZone;
        }

        public int getIdEmplacement() { return this.idEmplacement; }
    }
}
