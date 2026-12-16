using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Role
    {
        private int idRole;
        private string libelleRole;

        public Role(int unIdRole, string unLibelleRole)
        {
            this.idRole = unIdRole;
            this.libelleRole = unLibelleRole;
        }

        //Getters
        public int getIdRole() { return this.idRole; }
        public string getLibelleRole() { return this.libelleRole; }

        //Setters
        public void setIdRole(int unIdRole) { this.idRole = unIdRole; }
        public void setLibelleRole(string unLibelleRole) { this.libelleRole = unLibelleRole; }

		//Méthodes
		public override string ToString()
        {
            return this.libelleRole;
        }

    }
}
