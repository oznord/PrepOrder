using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Zone
    {
        // Ces propriétés sont publiques pour pouvoir afficher une zone dans les listes déroulantes.
        public int IdZone { get; private set;  }
        public string LibelleZone { get; private set;  }


        public Zone(int unIdZone, string unLibelleZone)
        {
            IdZone = unIdZone;
            LibelleZone = unLibelleZone;
        }

        //Getters (utilisés notamment par le module Cariste)
        public int getIdZone() { return IdZone; }
        public string getLibelleZone() { return LibelleZone; }

        //Setters
        public void setIdZone(int unIdZone) { IdZone = unIdZone; }
		public void setLibelleZone(string unLibelleZone) { LibelleZone = unLibelleZone; }


		public override string ToString()
		{
			return "Zone : " + LibelleZone;
		}
	}
}
