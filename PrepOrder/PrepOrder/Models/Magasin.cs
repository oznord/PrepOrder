using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Magasin
    {
        private int idMagasin;
        private string nomMagasin;
        private string adresse;
        private string ville;

        public Magasin(int unIdMagasin, string unNomMagasin, string uneAdresse, string uneVille)
        {
            this.idMagasin = unIdMagasin;
            this.nomMagasin = unNomMagasin;
            this.adresse = uneAdresse;
            this.ville = uneVille;
        }

        //Getters
        public int getIdMagasin() { return this.idMagasin; }
        public string getNomMagasin() { return this.nomMagasin; }
        public string getAdresse() { return this.adresse; }
        public string getVille() { return this.ville; }

        //Setters
        public void setIdMagasin(int unIdMagasin) { this.idMagasin = unIdMagasin; }
        public void setNomMagasin(string unNomMagasin) { this.nomMagasin = unNomMagasin; }
        public void setAdresse(string uneAdresse) { this.adresse = uneAdresse; }
        public void setVille(string uneVille) { this.ville = uneVille; }
    }
}
