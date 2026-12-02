namespace PrepOrder.Models
{
    public class ActiviteRecente
    {
        public DateTime Heure { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Evenement { get; set; } = string.Empty;
        public string Utilisateur { get; set; } = string.Empty;
    }
}
