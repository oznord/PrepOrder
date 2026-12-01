using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Role
    {
        private int idRole { get; set; }
        private string libelleRole { get; set; }

        public Role (int unIdRole, string unLibelleRole)
        {
            this.idRole = unIdRole;
            this.libelleRole = unLibelleRole;
        }
    }
}
