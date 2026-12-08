using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Models
{
    internal class Role
    {
        public int IdRole { get; set; }
        public string LibelleRole { get; set; }

        public Role(int unIdRole, string unLibelleRole)
        {
            this.IdRole = unIdRole;
            this.LibelleRole = unLibelleRole;
        }
    }
}
