using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class TypeStatut
    {
        private int idTypeStatut { get; set; }
        private string libelleTypeStatut { get; set; }

        public TypeStatut (int unIdTypeStatut, string unLibelleTypeStatut)
        {
            this.idTypeStatut = unIdTypeStatut;
            this.libelleTypeStatut = unLibelleTypeStatut;
        }
    }
}
