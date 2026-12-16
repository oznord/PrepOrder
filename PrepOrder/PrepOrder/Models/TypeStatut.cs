using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class TypeStatut
    {
        private int idTypeStatut;
        private string libelleTypeStatut;

        public TypeStatut(int unIdTypeStatut, string unLibelleTypeStatut)
        {
            this.idTypeStatut = unIdTypeStatut;
            this.libelleTypeStatut = unLibelleTypeStatut;
        }

        //Getters
        public int getIdTypeStatut() { return this.idTypeStatut; }
        public string getLibelleTypeStatut() { return this.libelleTypeStatut; }

        //Setters
        public void setIdTypeStatut(int unIdTypeStatut) { this.idTypeStatut = unIdTypeStatut; }
        public void setLibelleTypeStatut(string unLibelleTypeStatut) { this.libelleTypeStatut = unLibelleTypeStatut; }
    }
}
