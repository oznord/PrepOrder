using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Statut
    {
        //Attributs classiques
        private int idStatut;
        private string libelleStatut;

        //Attributs des autres classes
        private int idTypeStatut;

        public Statut(int unIdStatut, string unLibelleStatut, int unIdTypeStatut)
        {
            this.idStatut = unIdStatut;
            this.libelleStatut = unLibelleStatut;
            this.idTypeStatut = unIdTypeStatut;
        }

        //Getters
        public int getIdStatut() { return this.idStatut; }
        public string getLibelleStatut() { return this.libelleStatut; }
        public int getIdTypeStatut() { return this.idTypeStatut; }

        //Setters
        public void setIdStatut(int unIdStatut) { this.idStatut = unIdStatut; }
        public void setLibelleStatut(string unLibelleStatut) { this.libelleStatut = unLibelleStatut; }
        public void setIdTypeStatut(int unIdTypeStatut) { this.idTypeStatut = unIdTypeStatut; }
    }
}
