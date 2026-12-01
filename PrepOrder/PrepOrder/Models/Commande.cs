using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Commande
    {
        //Attributs classiques
        private int idCommande { get; set; }
        private DateTime dateCommande { get; set; }
        private DateTime dateImport { get; set; }
        private string nomFichierCsv { get; set; }
        private DateTime dateLivraisonPrevue { get; set; }

        //Attributs des autres classes
        private int idUtilisateur { get; set; }
        private int idMagasin { get; set; }


    }
}
