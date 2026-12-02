using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using PrepOrder.Models;

namespace PrepOrder.ViewModels
{
    public class AccueilViewModel : INotifyPropertyChanged
    {
        private int _commandesDuJour;
        private int _preparationsEnCours;
        private int _demandesPalette;
        private int _signalementsATraiter;
        private string _nomUtilisateur = "—";
        private string _profilUtilisateur = "—";
        private string _posteTravail = "—";
        private string _baseLogistique = "Heudebouville";
        private string _statutServeur = "En attente de connexion";
        private string _etatDonnees = "En attente des données";
        private string _baseDonnees = "prepOrder";
        private DateTime? _derniereActualisation;

        public event PropertyChangedEventHandler? PropertyChanged;

        public DateTime DateDuJour { get; } = DateTime.Today;

        public int CommandesDuJour
        {
            get => _commandesDuJour;
            set => SetProperty(ref _commandesDuJour, value);
        }

        public int PreparationsEnCours
        {
            get => _preparationsEnCours;
            set => SetProperty(ref _preparationsEnCours, value);
        }

        public int DemandesPalette
        {
            get => _demandesPalette;
            set => SetProperty(ref _demandesPalette, value);
        }

        public int SignalementsATraiter
        {
            get => _signalementsATraiter;
            set => SetProperty(ref _signalementsATraiter, value);
        }

        public string NomUtilisateur
        {
            get => _nomUtilisateur;
            set => SetProperty(ref _nomUtilisateur, value);
        }

        public string ProfilUtilisateur
        {
            get => _profilUtilisateur;
            set => SetProperty(ref _profilUtilisateur, value);
        }

        public string PosteTravail
        {
            get => _posteTravail;
            set => SetProperty(ref _posteTravail, value);
        }

        public string BaseLogistique
        {
            get => _baseLogistique;
            set => SetProperty(ref _baseLogistique, value);
        }

        public string StatutServeur
        {
            get => _statutServeur;
            set => SetProperty(ref _statutServeur, value);
        }

        public string EtatDonnees
        {
            get => _etatDonnees;
            set => SetProperty(ref _etatDonnees, value);
        }

        public string BaseDonnees
        {
            get => _baseDonnees;
            set => SetProperty(ref _baseDonnees, value);
        }

        public DateTime? DerniereActualisation
        {
            get => _derniereActualisation;
            set => SetProperty(ref _derniereActualisation, value);
        }

        public ObservableCollection<ActiviteRecente> ActivitesRecentes { get; } = new();

        private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
