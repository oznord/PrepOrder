using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Contenir
    {
        //Attributs des autres classes
        private int idBon { get; set; }
        private int idProduit { get; set; }

        //Attributs classiques
        private int quantiteDemandee { get; set; }
        private int quantitePreparee { get; set; }

        public Contenir(int unIdBon, int unIdProduit, int uneQuantiteDemandee, int uneQuantitePreparee)
        {
            this.idBon = unIdBon;
            this.idProduit = unIdProduit;
            this.quantiteDemandee = uneQuantiteDemandee;
            this.quantitePreparee = uneQuantitePreparee;
        }

    }
}
