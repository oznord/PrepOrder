using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Correspondre
    {
        //Attributs des autres classes
        private int idProduit { get; set; }
        private int idEmplacement { get; set; }

        public Correspondre(int unIdProduit, int unIdEmplacement)
        {
            this.idProduit = unIdProduit;
            this.idEmplacement = unIdEmplacement;
        }
    }
}
