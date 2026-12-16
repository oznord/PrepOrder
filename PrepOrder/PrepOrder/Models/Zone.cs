using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Zone
    {
        private int idZone;
        private string libelleZone;

        public Zone(int unIdZone, string unLibelleZone)
        {
            this.idZone = unIdZone;
            this.libelleZone = unLibelleZone;
        }

        //Getters
        public int getIdZone() { return this.idZone; }
        public string getLibelleZone() { return this.libelleZone; }

        //Setters
        public void setIdZone(int unIdZone) { this.idZone = unIdZone; }
        public void setLibelleZone(string unLibelleZone) { this.libelleZone = unLibelleZone; }

        public override string ToString()
        {
            return "Zone : " + this.libelleZone;
        }
    }
}
