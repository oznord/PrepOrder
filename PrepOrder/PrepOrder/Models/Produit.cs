using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Produit
    {
        private int idProduit { get; set; }
        private string libelleProduit { get; set; }
        private int stockPicking { get; set; }

        public Produit(int unIdProduit, string unLibelleProduit, int unStockPicking)
        {
            this.idProduit = unIdProduit;
            this.libelleProduit = unLibelleProduit;
            this.stockPicking = unStockPicking;
        }
    }
}
