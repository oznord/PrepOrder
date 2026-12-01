using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Palette
    {
        //Attributs classiques
        private int idPalette { get; set; }
        private int quantiteInitiale { get; set; }
        private int quantiteRestante { get; set; }
        private DateTime dateReception { get; set; }

        //Attributs des autres classes
        private int idStatut { get; set; }
        private int idProduit { get; set; }
        private int? idEmplacement { get; set; }

        public Palette(int unIdPalette, int uneQuantiteInitiale, int uneQuantiteRestante, DateTime uneDateReception,
            int unIdStatut, int unIdProduit, int? unIdEmplacement)
        {
            this.idPalette = unIdPalette;
            this.quantiteInitiale = uneQuantiteInitiale;
            this.quantiteRestante = uneQuantiteRestante;
            this.dateReception = uneDateReception;
            this.idStatut = unIdStatut;
            this.idProduit = unIdProduit;
            this.idEmplacement = unIdEmplacement;
        }

    }
}
