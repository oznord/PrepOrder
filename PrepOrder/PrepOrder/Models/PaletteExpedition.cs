using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class PaletteExpedition
    {
        //Attributs classiques
        private int idPaletteExp;
        private string numeroPaletteExp;
        private DateTime dateCreation;

        //Attributs des autres classes
        private int idStatut;
        private int idBon;

        public PaletteExpedition(int unIdPaletteExp, string unNumeroPaletteExp, DateTime uneDateCreation, int unIdStatut,
            int unIdBon)
        {
            this.idPaletteExp = unIdPaletteExp;
            this.numeroPaletteExp = unNumeroPaletteExp;
            this.dateCreation = uneDateCreation;
            this.idStatut = unIdStatut;
            this.idBon = unIdBon;
        }

        //Getters
        public int getIdPaletteExp() { return this.idPaletteExp; }
        public string getNumeroPaletteExp() { return this.numeroPaletteExp; }
        public DateTime getDateCreation() { return this.dateCreation; }
        public int getIdStatut() { return this.idStatut; }
        public int getIdBon() { return this.idBon; }

        //Setters
        public void setIdPaletteExp(int unIdPaletteExp) { this.idPaletteExp = unIdPaletteExp; }
        public void setNumeroPaletteExp(string unNumeroPaletteExp) { this.numeroPaletteExp = unNumeroPaletteExp; }
        public void setDateCreation(DateTime uneDateCreation) { this.dateCreation = uneDateCreation; }
        public void setIdStatut(int unIdStatut) { this.idStatut = unIdStatut; }
        public void setIdBon(int unIdBon) { this.idBon = unIdBon; }
    }
}
