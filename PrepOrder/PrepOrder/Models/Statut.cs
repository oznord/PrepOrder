using System;

using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Statut
    {
        //Attributs classiques 
        private int idStatut { get; set; }
        private string libelleStatut { get; set; }

        //Attributs des autres classes
        private int idTypeStatut { get; set; }

        public Statut (int unIdStatut, string unLibelleStatut, int unIdTypeStatut)
        {
            this.idStatut = unIdStatut;
            this.libelleStatut = unLibelleStatut;
            this.idTypeStatut = unIdTypeStatut;
        }

    }
}
