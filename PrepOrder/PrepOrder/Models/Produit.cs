using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Produit
    {
        private int idProduit;
        private string libelleProduit;
        private int stockPicking;

        public Produit(int unIdProduit, string unLibelleProduit, int unStockPicking)
        {
            this.idProduit = unIdProduit;
            this.libelleProduit = unLibelleProduit;
            this.stockPicking = unStockPicking;
        }

        //Getters
        public int getIdProduit() { return this.idProduit; }
        public string getLibelleProduit() { return this.libelleProduit; }
        public int getStockPicking() { return this.stockPicking; }

        //Setters
        public void setIdProduit(int unIdProduit) { this.idProduit = unIdProduit; }
        public void setLibelleProduit(string unLibelleProduit) { this.libelleProduit = unLibelleProduit; }
        public void setStockPicking(int unStockPicking) { this.stockPicking = unStockPicking; }
    }
}
