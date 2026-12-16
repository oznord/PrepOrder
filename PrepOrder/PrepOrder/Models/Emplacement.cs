using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Emplacement
    {
        //Attributs classiques
        private int idEmplacement;
        private int numeroAllee;
        private int etage;
        private int numeroEmplacement;

        //Attributs des autres classes
        private int? idPalette;
        private int idZone;

        public Emplacement(int unIdEmplacement, int unNumeroAllee, int unEtage, int unNumeroEmplacement, int? unIdPalette,
            int unIdZone)
        {
            this.idEmplacement = unIdEmplacement;
            this.numeroAllee = unNumeroAllee;
            this.etage = unEtage;
            this.numeroEmplacement = unNumeroEmplacement;
            this.idPalette = unIdPalette;
            this.idZone = unIdZone;
        }

        //Getters
        public int getIdEmplacement() { return this.idEmplacement; }
        public int getNumeroAllee() { return this.numeroAllee; }
        public int getEtage() { return this.etage; }
        public int getNumeroEmplacement() { return this.numeroEmplacement; }
        public int? getIdPalette() { return this.idPalette; }
        public int getIdZone() { return this.idZone; }

        //Setters
        public void setIdEmplacement(int unIdEmplacement) { this.idEmplacement = unIdEmplacement; }
        public void setNumeroAllee(int unNumeroAllee) { this.numeroAllee = unNumeroAllee; }
        public void setEtage(int unEtage) { this.etage = unEtage; }
        public void setNumeroEmplacement(int unNumeroEmplacement) { this.numeroEmplacement = unNumeroEmplacement; }
        public void setIdPalette(int? unIdPalette) { this.idPalette = unIdPalette; }
        public void setIdZone(int unIdZone) { this.idZone = unIdZone; }
    }
}
