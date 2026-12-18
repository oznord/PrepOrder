using Microsoft.Win32;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD.Data;
using PrepOrder.Models;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Xml.Linq;
using PrepOrder.DTO;

namespace PrepOrder.Views
{
    public partial class ResponsableView : UserControl
    {
        // La base associe la commande au responsable qui a lancé l'import.
        private int _idUtilisateur;
        private readonly ResponsableData _responsableData = new ResponsableData();
        private readonly DispatcherTimer _actualisationSuivi = new DispatcherTimer();
        private List<ZoneOption> _zones = new List<ZoneOption>();
        private bool _chargementEnCours;

        // Cette liste garde en mémoire les produits lus dans le dernier fichier choisi.
        private List<ProduitImporte> _produits = new List<ProduitImporte>();
        private string _nomFichierCsv = string.Empty;
        private bool _importPret;

        public ResponsableView(int idUtilisateur)
        {
            InitializeComponent();
            _idUtilisateur = idUtilisateur;
            GestionUtilisateursView.IdActeur = idUtilisateur;
            DateLivraisonPicker.SelectedDate = DateTime.Today;
            _actualisationSuivi.Interval = TimeSpan.FromSeconds(30);
            _actualisationSuivi.Tick += ActualisationSuivi_Tick;
        }

        // À l'ouverture, on charge les magasins et les zones utilisées dans les autres onglets.
        private async void Responsable_Loaded(object sender, RoutedEventArgs e)
        {
            FiltrerProduits();
            await ChargerMagasinsAsync();
            await ChargerZonesAsync();
            await ChargerSuiviAsync();
            _actualisationSuivi.Start();
        }

        private void Responsable_Unloaded(object sender, RoutedEventArgs e)
        {
            _actualisationSuivi.Stop();
        }

        // Le choix des zones vient de la même procédure stockée que les autres écrans.
        private async Task ChargerZonesAsync()
        {
            try
            {
                ZoneData zoneData = new ZoneData();
                List<Zone> zonesBase = await zoneData.GetAllZonesAsync();
                _zones.Clear();
                foreach (Zone zone in zonesBase)
                {
                    _zones.Add(new ZoneOption { IdZone = zone.getIdZone(), LibelleZone = zone.getLibelleZone() });
                }

                _chargementEnCours = true;
                AffectationZoneComboBox.ItemsSource = _zones;
                AffectationZoneComboBox.SelectedIndex = _zones.Count > 0 ? 0 : -1;
                List<ZoneOption> filtresSuivi = new List<ZoneOption>
                {
                    new ZoneOption { IdZone = 0, LibelleZone = "Toutes les zones" }
                };
                filtresSuivi.AddRange(_zones);
                SuiviZoneComboBox.ItemsSource = filtresSuivi;
                SuiviZoneComboBox.SelectedIndex = 0;
                _chargementEnCours = false;

                await ChargerBonsAffectablesAsync();
            }
            catch (SqlException exception)
            {
                _chargementEnCours = false;
                AffectationStatutText.Text = "Les zones n'ont pas pu être chargées.";
                MessageBox.Show($"Impossible de charger les zones.\n\n{exception.Message}", "Module Responsable", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Les bons sans préparateur apparaissent selon la zone choisie.
        private async Task ChargerBonsAffectablesAsync()
        {
            ZoneOption? zone = AffectationZoneComboBox.SelectedItem as ZoneOption;
            if (zone != null)
            {
                try
                {
                    List<BonSuivi> bons = await _responsableData.GetBonsAsync(zone.IdZone);
                    List<BonSuivi> bonsEnAttente = new List<BonSuivi>();
                    foreach (BonSuivi bon in bons)
                    {
                        if (bon.IdStatut == 1 && bon.Preparateur == "Non assigné")
                        {
                            bonsEnAttente.Add(bon);
                        }
                    }

                    BonsAffectationDataGrid.ItemsSource = bonsEnAttente;
                    AffectationPreparateurComboBox.ItemsSource = null;
                    AffectationPreparateurComboBox.IsEnabled = false;
                    AssignerBonButton.IsEnabled = false;
                    if (bonsEnAttente.Count > 0)
                    {
                        AffectationStatutText.Text = "Choisissez un bon pour afficher les préparateurs de sa zone.";
                    }
                    else
                    {
                        AffectationStatutText.Text = "Aucun bon en attente d'affectation dans cette zone.";
                    }
                }
                catch (SqlException exception)
                {
                    AffectationStatutText.Text = "Les bons à affecter n'ont pas pu être chargés.";
                    MessageBox.Show($"Impossible de charger les bons.\n\n{exception.Message}", "Assignation", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                BonsAffectationDataGrid.ItemsSource = null;
                AffectationStatutText.Text = "Aucune zone n'est disponible.";
            }
        }

        // Le préparateur est recherché à partir de la zone du bon sélectionné.
        private async Task ChargerPreparateursBonSelectionneAsync()
        {
            BonSuivi? bon = BonsAffectationDataGrid.SelectedItem as BonSuivi;
            if (bon != null)
            {
                try
                {
                    int idBonSelectionne = bon.IdBon;
                    List<PreparateurOption> preparateurs = await _responsableData.GetPreparateursAsync(bon.IdZone);
                    BonSuivi? selectionActuelle = BonsAffectationDataGrid.SelectedItem as BonSuivi;
                    if (selectionActuelle != null && selectionActuelle.IdBon == idBonSelectionne)
                    {
                        AffectationPreparateurComboBox.ItemsSource = preparateurs;
                        AffectationPreparateurComboBox.IsEnabled = preparateurs.Count > 0;
                        if (preparateurs.Count > 0)
                        {
                            AffectationPreparateurComboBox.SelectedIndex = 0;
                            AssignerBonButton.IsEnabled = true;
                            AffectationStatutText.Text = $"Bon n° {bon.IdBon} sélectionné : {preparateurs.Count} préparateur(s) actif(s) dans la zone {bon.Zone}.";
                        }
                        else
                        {
                            AssignerBonButton.IsEnabled = false;
                            AffectationStatutText.Text = $"Aucun préparateur actif n'est affecté à la zone {bon.Zone}.";
                        }
                    }
                }
                catch (SqlException exception)
                {
                    AssignerBonButton.IsEnabled = false;
                    AffectationStatutText.Text = "La liste des préparateurs n'a pas pu être chargée.";
                    MessageBox.Show($"Impossible de charger les préparateurs.\n\n{exception.Message}", "Assignation", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                AffectationPreparateurComboBox.ItemsSource = null;
                AffectationPreparateurComboBox.IsEnabled = false;
                AssignerBonButton.IsEnabled = false;
                AffectationStatutText.Text = "Sélectionnez un bon à affecter.";
            }
        }

        // Le tableau réunit le statut, le préparateur, la zone et les dates de chaque bon.
        private async Task ChargerSuiviAsync()
        {
            try
            {
                ZoneOption? filtre = SuiviZoneComboBox.SelectedItem as ZoneOption;
                int? idZone;
                if (filtre == null || filtre.IdZone == 0)
                {
                    idZone = null;
                }
                else
                {
                    idZone = filtre.IdZone;
                }

                List<BonSuivi> bons = await _responsableData.GetBonsAsync(idZone);
                SuiviBonsDataGrid.ItemsSource = bons;

                int totalAffecter = 0;
                int totalAttente = 0;
                int totalEnCours = 0;
                int totalProbleme = 0;
                int totalTermine = 0;

                foreach (BonSuivi bon in bons)
                {

                    switch(bon.IdStatut)
                    {
                        
                        case 1:
                            if(bon.Preparateur == "Non assigné")
                            {
                                totalAffecter++;
                            }
                            else
                            {
                                totalAttente++;
                            }
                            break;

                        case 2:
                            totalEnCours++;
                            break;

                        case 3:
                            totalTermine++;
                            break;

                        case 4:
                            totalProbleme++;
                            break;

                    }

                }

                SuiviAffecterTotalText.Text = totalAffecter.ToString();
                SuiviAttenteTotalText.Text = totalAttente.ToString();
                SuiviEnCoursTotalText.Text = totalEnCours.ToString();
                SuiviProblemeTotalText.Text = totalProbleme.ToString();
                SuiviTermineTotalText.Text = totalTermine.ToString();
                SuiviMajText.Text = "Mise à jour : " + DateTime.Now.ToString("HH:mm:ss", CultureInfo.GetCultureInfo("fr-FR"));
            }
            catch (SqlException exception)
            {
                SuiviMajText.Text = "Le suivi n'a pas pu être actualisé.";
                MessageBox.Show($"Impossible de charger le suivi des commandes.\n\n{exception.Message}", "Suivi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void OngletResponsable_Changed(object sender, SelectionChangedEventArgs e)
        {
            // Les sélections dans la grille et les listes remontent aussi ici; seul l'onglet lui-même nous intéresse.
            if (sender == OngletsResponsable && IsLoaded)
            {
                if (OngletsResponsable.SelectedIndex == 1)
                {
                    await ChargerBonsAffectablesAsync();
                }
                else if (OngletsResponsable.SelectedIndex == 2)
                {
                    await ChargerSuiviAsync();
                }
            }
        }

        private async void AffectationZone_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!_chargementEnCours && IsLoaded)
            {
                await ChargerBonsAffectablesAsync();
            }
        }

        private async void BonAffectation_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                AffectationStatutText.Text = "Chargement des préparateurs de cette zone...";
                await ChargerPreparateursBonSelectionneAsync();
            }
        }

        // Ce bouton permet de demander explicitement les préparateurs du bon choisi.
        private async void ChoisirBon_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;
            BonSuivi? bon = bouton.DataContext as BonSuivi;
            if (bon != null)
            {
                BonSuivi? bonSelectionne = BonsAffectationDataGrid.SelectedItem as BonSuivi;
                bool bonDejaSelectionne = bonSelectionne != null && bonSelectionne.IdBon == bon.IdBon;

                BonsAffectationDataGrid.SelectedItem = bon;
                BonsAffectationDataGrid.ScrollIntoView(bon);
                AffectationStatutText.Text = $"Bon n° {bon.IdBon} sélectionné : chargement des préparateurs de la zone {bon.Zone}...";

                if (bonDejaSelectionne)
                {
                    await ChargerPreparateursBonSelectionneAsync();
                }
            }
        }

        private async void AssignerBon_Click(object sender, RoutedEventArgs e)
        {
            BonSuivi? bon = BonsAffectationDataGrid.SelectedItem as BonSuivi;
            PreparateurOption? preparateur = AffectationPreparateurComboBox.SelectedItem as PreparateurOption;
            if (bon == null || preparateur == null)
            {
                AffectationStatutText.Text = "Sélectionnez un bon et un préparateur de la zone.";
            }
            else
            {
                MessageBoxResult confirmation = MessageBox.Show(
                    $"Assigner le bon n° {bon.IdBon} de la zone {bon.Zone} à {preparateur.NomComplet} ?",
                    "Confirmer l'assignation", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirmation == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _responsableData.AssignerBonAsync(bon.IdBon, preparateur.IdUtilisateur);
                        AffectationStatutText.Text = $"Le bon n° {bon.IdBon} a été confié à {preparateur.NomComplet}.";
                        await ChargerBonsAffectablesAsync();
                        await ChargerSuiviAsync();
                    }
                    catch (SqlException exception)
                    {
                        AffectationStatutText.Text = "L'assignation n'a pas été enregistrée.";
                        MessageBox.Show($"Impossible d'assigner ce bon.\n\n{exception.Message}", "Assignation", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void SuiviZone_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!_chargementEnCours && IsLoaded && SuiviZoneComboBox.SelectedItem != null)
            {
                await ChargerSuiviAsync();
            }
        }

        private async void ActualiserSuivi_Click(object sender, RoutedEventArgs e)
        {
            await ChargerSuiviAsync();
        }

        private async void ActualisationSuivi_Tick(object? sender, EventArgs e)
        {
            if (OngletsResponsable.SelectedIndex == 2)
            {
                await ChargerSuiviAsync();
            }
        }

        // Le choix des magasins passe par la procédure de lecture existante.
        private async Task ChargerMagasinsAsync()
        {
            try
            {
                MagasinData magasinData = new MagasinData();
                List<Magasin> magasins = await magasinData.GetAllMagasinsAsync();
                List<MagasinPresentation> magasinsAffiches = new List<MagasinPresentation>();

                foreach (Magasin magasin in magasins)
                {
                    magasinsAffiches.Add(new MagasinPresentation
                    {
                        IdMagasin = magasin.getIdMagasin(),
                        NomVille = magasin.getNomMagasin() + " — " + magasin.getVille()
					});
                }

                MagasinComboBox.ItemsSource = magasinsAffiches;
                if (magasinsAffiches.Count > 0)
                {
                    MagasinComboBox.SelectedIndex = 0;
                }
                else
                {
                    StatutImportText.Text = "Aucun magasin n'est enregistré dans la base de données.";
                }
            }
            catch (SqlException exception)
            {
                StatutImportText.Text = "La liste des magasins n'a pas pu être chargée.";
                MessageBox.Show(
                    $"Impossible de récupérer les magasins.\n\n{exception.Message}",
                    "Erreur de chargement",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Le bouton ouvre le sélecteur et affiche les lignes de commande du CSV

        private async void ImporterCsv_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog boiteDialogue = new OpenFileDialog();
            boiteDialogue.Filter = "Fichiers CSV (*.csv)|*.csv|Tous les fichiers (*.*)|*.*";
            boiteDialogue.Title = "Importer un fichier de produits CSV";

            bool? fichierChoisi = boiteDialogue.ShowDialog(Window.GetWindow(this));
            if (fichierChoisi == true)
            {
                _importPret = false;
                ValiderImportButton.IsEnabled = false;
                try
                {
                    string[] lignes = File.ReadAllLines(boiteDialogue.FileName, Encoding.UTF8);
                    List<ProduitImporte> nouveauxProduits = new List<ProduitImporte>();
                    int lignesIgnorees = 0;

                    // La première ligne contient les noms des colonnes, donc on commence à la suivante.
                    for (int i = 1; i < lignes.Length; i++)
                    {
                        string ligne = lignes[i].Trim();
                        if (!string.IsNullOrWhiteSpace(ligne))
                        {
                            // L'export entoure les champs de guillemets : on les lit en respectant le format CSV.
                            List<string> colonnes = LireColonnesCsv(ligne);
                            int quantite = 0;
                            bool ligneValide = colonnes.Count == 4
                                && int.TryParse(colonnes[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out quantite);

                            if (ligneValide)
                            {
                                string zone = NormaliserZone(colonnes[3]);
                                if (!string.IsNullOrWhiteSpace(colonnes[0])
                                    && !string.IsNullOrWhiteSpace(colonnes[1])
                                    && quantite > 0
                                    && !string.IsNullOrWhiteSpace(zone))
                                {
                                    nouveauxProduits.Add(new ProduitImporte
                                    {
                                        CleProduit = colonnes[0].Trim(),
                                        NomProduit = colonnes[1].Trim(),
                                        Quantite = quantite,
                                        Zone = zone
                                    });
                                }
                                else
                                {
                                    lignesIgnorees++;
                                }
                            }
                            else
                            {
                                lignesIgnorees++;
                            }
                        }
                    }

                    if (nouveauxProduits.Count > 0)
                    {
                        _produits.Clear();
                        _produits.AddRange(nouveauxProduits);
                        _nomFichierCsv = Path.GetFileName(boiteDialogue.FileName);
                        MettreAJourResume();
                        FiltrerProduits();

                        string texteImport = $"{_nomFichierCsv} : {_produits.Count} produits lus."
                            + (lignesIgnorees > 0 ? $" {lignesIgnorees} ligne(s) ignorée(s)." : string.Empty);

                        // La lecture prépare seulement l'aperçu; l'enregistrement attend la validation de l'utilisateur.
                        _importPret = true;
                        ValiderImportButton.IsEnabled = true;
                        StatutImportText.Text = $"{texteImport} Vérifiez le magasin et la date, puis cliquez sur « Valider l'import ».";
                    }
                    else
                    {
                        StatutImportText.Text = "Aucun produit valide trouvé. Vérifiez les colonnes : clé, nom, quantité, zone";
                        MessageBox.Show(
                            StatutImportText.Text,
                            "Import CSV impossible",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    }
                }
                catch (Exception exception)
                {
                    _importPret = false;
                    ValiderImportButton.IsEnabled = false;
                    StatutImportText.Text = "Le fichier n'a pas pu être lu.";
                    MessageBox.Show(
                        $"Impossible de lire le fichier CSV.\n\n{exception.Message}",
                        "Erreur d'import",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        // Cette action crée la commande seulement après vérification par le responsable.
        private async void ValiderImport_Click(object sender, RoutedEventArgs e)
        {
            MagasinPresentation? magasin = MagasinComboBox.SelectedItem as MagasinPresentation;
            DateTime? dateLivraison = DateLivraisonPicker.SelectedDate;

            if (!_importPret || _produits.Count == 0)
            {
                MessageBox.Show(
                    "Importez d'abord un fichier CSV contenant des lignes valides.",
                    "Aucun import à valider",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            else if (magasin == null || !dateLivraison.HasValue)
            {
                MessageBox.Show(
                    "Choisissez un magasin et une date de livraison.",
                    "Informations manquantes",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            else
            {
                MessageBoxResult confirmation = MessageBox.Show(
                    $"Confirmez-vous l'enregistrement de {_produits.Count} produits pour {magasin.NomVille}, avec une livraison prévue le {dateLivraison.Value:d} ?",
                    "Confirmer la commande",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (confirmation == MessageBoxResult.Yes)
                {
                    try
                    {
                        XElement lignesXml = new XElement("Produits",
                            _produits.Select(produit => new XElement("Produit",
                                new XAttribute("CleProduit", produit.CleProduit),
                                new XAttribute("NomProduit", produit.NomProduit),
                                new XAttribute("Quantite", produit.Quantite),
                                new XAttribute("Zone", produit.Zone))));

                        CommandeData commandeData = new CommandeData();
                        int idCommande = await commandeData.ImporterCommandeCsvAsync(
                            lignesXml.ToString(SaveOptions.DisableFormatting),
                            _nomFichierCsv,
                            dateLivraison.Value,
                            magasin.IdMagasin,
                            _idUtilisateur);

                        _importPret = false;
                        ValiderImportButton.IsEnabled = false;
                        StatutImportText.Text = $"Commande n° {idCommande} enregistrée pour {magasin.NomVille}.";

                        MessageBox.Show(
                            $"Import réussi : commande n° {idCommande} enregistrée pour {magasin.NomVille}.",
                            "Import CSV",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                    }
                    catch (SqlException exception)
                    {
                        StatutImportText.Text = "La commande n'a pas été enregistrée.";
                        MessageBox.Show(
                            $"La commande n'a pas pu être enregistrée.\n\n{exception.Message}",
                            "Erreur d'enregistrement",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
            }
        }

        // Les guillemets autour des champs et les virgules dans un nom ne coupent pas la ligne en deux.
        private List<string> LireColonnesCsv(string ligne)
        {
            List<string> colonnes = new List<string>();
            StringBuilder valeur = new StringBuilder();
            bool dansGuillemets = false;

            for (int i = 0; i < ligne.Length; i++)
            {
                char caractere = ligne[i];
                if (caractere == '\"')
                {
                    if (dansGuillemets && i + 1 < ligne.Length && ligne[i + 1] == '\"')
                    {
                        valeur.Append('\"');
                        i++;
                    }
                    else
                    {
                        dansGuillemets = !dansGuillemets;
                    }
                }
                else if (caractere == ',' && !dansGuillemets)
                {
                    colonnes.Add(valeur.ToString());
                    valeur.Clear();
                }
                else
                {
                    valeur.Append(caractere);
                }
            }

            if (dansGuillemets)
            {
                throw new FormatException("Une ligne du CSV contient des guillemets non terminés.");
            }

            colonnes.Add(valeur.ToString());
            return colonnes;
        }

        // On écrit les zones toujours de la même façon, même si le CSV change les majuscules.
        private string NormaliserZone(string zoneLue)
        {
            string zone = zoneLue.Trim().ToLowerInvariant();
            string zoneAffichee = string.Empty;

            if (zone == "sec")
            {
                zoneAffichee = "Sec";
            }
            else if (zone == "dph")
            {
                zoneAffichee = "DPH";
            }
            else if (zone == "liquide" || zone == "liquides")
            {
                zoneAffichee = "Liquide";
            }

            return zoneAffichee;
        }

        // Les nombres affichés en haut sont recalculés à partir des produits importés.
        private void MettreAJourResume()
        {
            TotalProduitsText.Text = _produits.Count.ToString(CultureInfo.GetCultureInfo("fr-FR"));
            TotalSecText.Text = _produits.Count(produit => produit.Zone == "Sec").ToString(CultureInfo.GetCultureInfo("fr-FR"));
            TotalDphText.Text = _produits.Count(produit => produit.Zone == "DPH").ToString(CultureInfo.GetCultureInfo("fr-FR"));
            TotalLiquideText.Text = _produits.Count(produit => produit.Zone == "Liquide").ToString(CultureInfo.GetCultureInfo("fr-FR"));
        }

        private void Filtres_Changed(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
            {
                FiltrerProduits();
            }
        }

        // On ne garde dans le tableau que les lignes qui correspondent aux deux filtres.
        private void FiltrerProduits()
        {
            string recherche = RechercheTextBox.Text.Trim();
            ComboBoxItem zoneSelectionnee = ZoneComboBox.SelectedItem as ComboBoxItem;
            string zone = zoneSelectionnee == null ? "Toutes les zones" : zoneSelectionnee.Content.ToString() ?? "Toutes les zones";
            List<ProduitImporte> produitsFiltres = new List<ProduitImporte>();

            foreach (ProduitImporte produit in _produits)
            {
                bool correspondRecherche = string.IsNullOrWhiteSpace(recherche)
                    || produit.CleProduit.Contains(recherche, StringComparison.OrdinalIgnoreCase)
                    || produit.NomProduit.Contains(recherche, StringComparison.OrdinalIgnoreCase);
                bool correspondZone = zone == "Toutes les zones" || produit.Zone == zone;

                if (correspondRecherche && correspondZone)
                {
                    produitsFiltres.Add(produit);
                }
            }

            ProduitsDataGrid.ItemsSource = produitsFiltres;
            ResultatsText.Text = $"{produitsFiltres.Count} produit(s)";
            ProduitsDataGrid.SelectedItem = null;
            AfficherDetail(null);
        }

        // Quand une autre ligne est choisie, on actualise le panneau de détail.
        private void ProduitsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ProduitImporte? produit = ProduitsDataGrid.SelectedItem as ProduitImporte;
            AfficherDetail(produit);
        }

        // S'il n'y a pas de sélection, on remet des tirets plutôt que d'afficher de vieilles infos.
        private void AfficherDetail(ProduitImporte? produit)
        {
            if (produit == null)
            {
                DetailNomText.Text = "Sélectionnez un produit";
                DetailReferenceText.Text = "Aucune référence sélectionnée";
                DetailZoneText.Text = "—";
                DetailQuantiteText.Text = "—";
            }
            else
            {
                DetailNomText.Text = produit.NomProduit;
                DetailReferenceText.Text = produit.CleProduit;
                DetailZoneText.Text = produit.Zone;
                DetailQuantiteText.Text = produit.Quantite.ToString(CultureInfo.GetCultureInfo("fr-FR"));
            }
        }

        // Le bouton remet la recherche à zéro et réaffiche toutes les zones.
        private void EffacerFiltres_Click(object sender, RoutedEventArgs e)
        {
            RechercheTextBox.Clear();
            ZoneComboBox.SelectedIndex = 0;
            FiltrerProduits();
        }

        // L'export reprend les lignes visibles, donc il respecte aussi les filtres appliqués.
        private void Exporter_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog boiteDialogue = new SaveFileDialog();
            boiteDialogue.Filter = "Fichier CSV (*.csv)|*.csv";
            boiteDialogue.FileName = "produits_par_zone.csv";
            boiteDialogue.Title = "Exporter les produits affichés";

            bool? emplacementChoisi = boiteDialogue.ShowDialog(Window.GetWindow(this));
            if (emplacementChoisi == true)
            {
                try
                {
                    List<ProduitImporte> produitsFiltres = ProduitsDataGrid.ItemsSource as List<ProduitImporte>
                        ?? new List<ProduitImporte>();
                    List<string> lignes = new List<string>
                    {
                        "Clé produit,Nom du produit,Quantité,Zone"
                    };

                    foreach (ProduitImporte produit in produitsFiltres)
                    {
                        lignes.Add(string.Join(",",
                            EchapperCsv(produit.CleProduit),
                            EchapperCsv(produit.NomProduit),
                            produit.Quantite.ToString(CultureInfo.InvariantCulture),
                            EchapperCsv(produit.Zone)));
                    }

                    File.WriteAllLines(boiteDialogue.FileName, lignes, new UTF8Encoding(true));
                    StatutImportText.Text = $"Export terminé : {Path.GetFileName(boiteDialogue.FileName)}.";
                }
                catch (Exception exception)
                {
                    MessageBox.Show(
                        $"Impossible d'exporter le tableau.\n\n{exception.Message}",
                        "Erreur d'export",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        // Les guillemets évitent qu'une virgule dans un nom coupe la colonne en deux.
        private string EchapperCsv(string valeur)
        {
            return "\"" + valeur.Replace("\"", "\"\"") + "\"";
        }

        // Cette classe donne au menu déroulant un nom lisible et l'identifiant attendu par la base.
        private sealed class MagasinPresentation
        {
            public int IdMagasin { get; set; }
            public string NomVille { get; set; } = string.Empty;
        }

        // Cette petite classe représente une ligne du fichier affichée dans le tableau.
        private sealed class ProduitImporte
        {
            public string CleProduit { get; set; } = string.Empty;
            public string NomProduit { get; set; } = string.Empty;
            public int Quantite { get; set; }
            public string Zone { get; set; } = string.Empty;
        }
    }
}
