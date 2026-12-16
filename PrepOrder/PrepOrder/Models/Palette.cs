using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Palette
    {
        //Attributs classiques
        private int idPalette;
        private int quantiteInitiale;
        private int quantiteRestante;
        private DateTime dateReception;

        //Attributs des autres classes
        private int idStatut;
        private int idProduit;
        private int? idEmplacement;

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

        //Getters
        public int getIdPalette() { return this.idPalette; }
        public int getQuantiteInitiale() { return this.quantiteInitiale; }
        public int getQuantiteRestante() { return this.quantiteRestante; }
        public DateTime getDateReception() { return this.dateReception; }
        public int getIdStatut() { return this.idStatut; }
        public int getIdProduit() { return this.idProduit; }
        public int? getIdEmplacement() { return this.idEmplacement; }

        //Setters
        public void setIdPalette(int unIdPalette) { this.idPalette = unIdPalette; }
        public void setQuantiteInitiale(int uneQuantiteInitiale) { this.quantiteInitiale = uneQuantiteInitiale; }
        public void setQuantiteRestante(int uneQuantiteRestante) { this.quantiteRestante = uneQuantiteRestante; }
        public void setDateReception(DateTime uneDateReception) { this.dateReception = uneDateReception; }
        public void setIdStatut(int unIdStatut) { this.idStatut = unIdStatut; }
        public void setIdProduit(int unIdProduit) { this.idProduit = unIdProduit; }
        public void setIdEmplacement(int? unIdEmplacement) { this.idEmplacement = unIdEmplacement; }
    }
}
