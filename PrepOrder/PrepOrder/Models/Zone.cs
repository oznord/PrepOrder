using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Zone
    {
        private int idZone { get; set; }
        private string libelleZone { get; set; }

        public Zone(int unIdZone, string unLibelleZone)
        {
            this.idZone = unIdZone;
            this.libelleZone = unLibelleZone;
        }
    }
}
