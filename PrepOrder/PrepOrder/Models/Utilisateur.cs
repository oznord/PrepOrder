namespace PrepOrder.Models
{
    internal class Utilisateur
    {
        private int idUtilisateur;
        private string nom;
        private string prenom;
        private string login;
        private int idRole;
        private int? idZone;

        public Utilisateur(int unIdUtilisateur, string unNom, string unPrenom, string unLogin, int unIdRole, int? unIdZone = null)
        {
            this.idUtilisateur = unIdUtilisateur;
            this.nom = unNom;
            this.prenom = unPrenom;
            this.login = unLogin;
            this.idRole = unIdRole;
            this.idZone = unIdZone;
        }

        //Getters
        public int getIdUtilisateur() { return this.idUtilisateur; }
        public string getNom() { return this.nom; }
        public string getPrenom() { return this.prenom; }
        public string getLogin() { return this.login; }
        public int getIdRole() { return this.idRole; }
        public int? getIdZone() { return this.idZone; }

        //Setters
        public void setIdUtilisateur(int unIdUtilisateur) { this.idUtilisateur = unIdUtilisateur; }
        public void setNom(string unNom) { this.nom = unNom; }
        public void setPrenom(string unPrenom) { this.prenom = unPrenom; }
        public void setLogin(string unLogin) { this.login = unLogin; }
        public void setIdRole(int unIdRole) { this.idRole = unIdRole; }
        public void setIdZone(int? unIdZone) { this.idZone = unIdZone; }
    }
}
