using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class PaletteExpedition
    {
        //Attributs classiques
        private int idPaletteExp { get; set; }
        private string numeroPaletteExp { get; set; }
        private DateTime dateCreation { get; set; }

        //Attributs des autres classes
        private int idStatut { get; set; }
        private int idBon { get; set; }

        public PaletteExpedition(int unIdPaletteExp, string unNumeroPaletteExp, DateTime uneDateCreation, int unIdStatut, int unIdBon)
        {
            this.idPaletteExp = unIdPaletteExp;
            this.numeroPaletteExp = unNumeroPaletteExp;
            this.dateCreation = uneDateCreation;
            this.idStatut = unIdStatut;
            this.idBon = unIdBon;
        }
    }
}
