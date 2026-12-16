using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Contenir
    {
        //Attributs des autres classes
        private int idBon;
        private int idProduit;

        //Attributs classiques
        private int quantiteDemandee;
        private int quantitePreparee;

        public Contenir(int unIdBon, int unIdProduit, int uneQuantiteDemandee, int uneQuantitePreparee)
        {
            this.idBon = unIdBon;
            this.idProduit = unIdProduit;
            this.quantiteDemandee = uneQuantiteDemandee;
            this.quantitePreparee = uneQuantitePreparee;
        }

        //Getters
        public int getIdBon() { return this.idBon; }
        public int getIdProduit() { return this.idProduit; }
        public int getQuantiteDemandee() { return this.quantiteDemandee; }
        public int getQuantitePreparee() { return this.quantitePreparee; }

        //Setters
        public void setIdBon(int unIdBon) { this.idBon = unIdBon; }
        public void setIdProduit(int unIdProduit) { this.idProduit = unIdProduit; }
        public void setQuantiteDemandee(int uneQuantiteDemandee) { this.quantiteDemandee = uneQuantiteDemandee; }
        public void setQuantitePreparee(int uneQuantitePreparee) { this.quantitePreparee = uneQuantitePreparee; }
    }
}
