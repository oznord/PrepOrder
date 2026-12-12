using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Zone
    {
        // Ces propriétés sont publiques pour pouvoir afficher une zone dans les listes déroulantes.
        public int IdZone { get; }
        public string LibelleZone { get; }

        public Zone(int unIdZone, string unLibelleZone)
        {
            IdZone = unIdZone;
            LibelleZone = unLibelleZone;
        }
    }
}
