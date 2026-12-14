using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Magasin
    {
        private int idMagasin { get; set; }
        private string nomMagasin { get; set; }
        private string adresse { get; set; }
        private string ville { get; set; }

        public Magasin (int unIdMagasin, string unNomMagasin, string uneAdresse, string uneVille)
        {
            this.idMagasin = unIdMagasin;
            this.nomMagasin = unNomMagasin;
            this.adresse = uneAdresse;
            this.ville = uneVille;
        }

        // Ces valeurs permettent notamment de proposer les magasins au responsable.
        public int IdMagasin => idMagasin;
        public string NomMagasin => nomMagasin;
        public string Ville => ville;
    }
}
