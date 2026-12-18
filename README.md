# Prep'Order
 
> Application de gestion et de suivi des préparations de commandes
 
---
 
## Informations générales
 
**Prep'Order** est une application de gestion et de suivi des préparations de commandes développée dans le cadre d'un projet de BTS SIO.
 
L'application est destinée au personnel de la base logistique **Intermarché de Heudebouville**. Elle a pour objectif de faciliter et d'optimiser la gestion des commandes, la préparation des palettes et le réapprovisionnement des zones de picking.
 
Elle centralise les informations relatives aux **commandes**, aux **produits**, aux **utilisateurs** et aux **emplacements de stockage** afin d'assurer un suivi efficace des opérations logistiques. L'application fonctionne selon une architecture client/serveur et utilise une base de données SQL Server pour stocker et gérer les différentes informations.
 
L'objectif est de proposer un outil adapté aux besoins de chaque utilisateur, permettant notamment de répartir les commandes par zone, d'affecter les préparateurs et de suivre l'avancement des préparations jusqu'à leur finalisation.
 
 
## Fonctionnalités
 
L'application propose trois espaces distincts correspondant aux différents profils utilisateurs de la base logistique : le **responsable**, le **préparateur** et le **cariste**.
 
### Module Responsable
 
Le responsable dispose d'une interface lui permettant de gérer l'ensemble des commandes et des utilisateurs. Il peut notamment :
 
- **Importer des commandes** depuis un fichier CSV.
 
- Consulter des commandes importées.
 
- Répartir automatiquement des produits par zone (Sec, DPH, Liquide).
 
- **Affecter des commandes** aux préparateurs selon leur zone.
 
- Suivre l'état d'avancement des préparations.
 
- Gérer les comptes utilisateurs, leurs rôles et leurs zones d'affectation.
 
### Module Préparateur
 
Le préparateur accède uniquement aux commandes qui lui sont affectées. Il peut consulter le détail des produits à préparer, leurs quantités ainsi que leurs emplacements dans l'entrepôt.
 
Au cours de la préparation, il dispose des fonctionnalités suivantes :
 
- Mettre à jour le statut des commandes (**en cours** ou **terminée**).
 
- Signaler les problèmes rencontrés, comme un produit manquant ou endommagé.
 
- **Notifier le cariste** en cas de rupture de stock dans la zone de picking.
 
- Consulter les palettes disponibles pour faciliter le réapprovisionnement.
 
### Module Cariste
 
Le cariste est chargé du **réapprovisionnement des zones de picking**. Son interface lui permet de consulter les demandes transmises par les préparateurs et d'obtenir les informations nécessaires sur les produits et les quantités à déplacer.
 
Il dispose notamment des fonctionnalités suivantes :
 
- Consultation des demandes de réapprovisionnement.
 
- Affichage des détails des palettes demandées.
 
- Consultation des produits et des quantités à déplacer.
 
- **Confirmation du déplacement** d'une palette vers la zone de picking.
 
- Consulter l'état des racks de stockage et suivre les emplacements ainsi que les quantités disponibles.
 
## Technologies utilisées
 
| Technologie | Utilisation |
|-------------|-------------|
| **C# / .NET 10** | Langage de programmation principal et plateforme de l'application |
| **WPF** | Création de l'application de bureau Windows |
| **BCrypt** | Hachage des mots de passe des utilisateurs |
| **XAML** | Création des interfaces graphiques |
| **SQL Server** | Gestion de la base de données |
| **SQL** | Interrogation et manipulation des données |
| **Procédures stockées** | Exécution des requêtes côté base de données |
| **Triggers SQL** | Automatisation de certaines opérations |
| **Visual Studio** | Environnement de développement |
| **Git / GitHub** | Gestion du code source et du versionnement |
 
## Architecture et organisation du projet
 
Le projet est organisé selon une **architecture orientée objet** afin de séparer les différentes responsabilités de l'application.
 
Organisation des principaux dossiers :
 
```text
PrepOrder/
│
├── Dépendances/
│
├── Assets/
│
├── BDD/
│   ├── Data/
│   ├── Procedures/
│   ├── Triggers/
│   └── Connexion.cs
│
├── DTO/
│
├── Models/
│
├── Views/
│   ├── Accueil.xaml
│   ├── Authentification.xaml
│   ├── CaristeView.xaml
│   ├── PalettesDisponiblesWindow.xaml
│   ├── PreparateurView.xaml
│   ├── RackStockageView.xaml
│   │   └── RackStockageView.xaml.cs
│   └── SignalementWindow.xaml
│
├── App.xaml
├── AssemblyInfo.cs
└── MainWindow.xaml
```
 
Les différents dossiers ont chacun un rôle précis :
 
- **Assets** : regroupe les ressources graphiques utilisées dans l'application.
 
- **BDD** : contient les éléments liés à la base de données, notamment les données, les procédures stockées, les triggers et la classe de connexion.
 
- **DTO** : regroupe les objets de transfert de données.
 
- **Models** : contient les classes représentant les différentes entités métier.
 
- **Views** : rassemble les interfaces graphiques développées en **XAML** ainsi que les fichiers associés à leur fonctionnement.
 
## Règles de gestion et conventions de développement
 
### Zones
 
Les produits sont répartis dans trois zones de stockage :
 
- **Sec** : produits alimentaires et produits secs.
 
- **DPH** : droguerie, parfumerie et hygiène.
 
- **Liquide** : boissons et autres produits liquides.
 
Chaque préparateur est affecté à une zone spécifique et travaille sur les commandes correspondant à celle-ci.
 
### Gestion des emplacements
 
Le stockage est organisé par zones et par emplacements. Les allées sont numérotées de **1 à 64**, les allées impaires étant situées à gauche et les allées paires à droite.
 
Chaque emplacement est identifié par un code respectant le format suivant :
 
**A04_E00_12**
 
Ce code se décompose en trois parties :
 
- **A04** : numéro de l'allée.
 
- **E00** : étage (0 représente le picking)
 
- **12** : numéro de l'emplacement.

## Documentation des triggers SQL Server

### Principe général

PrepOrder automatise les mises à jour de la base par trois triggers SQL Server,
situés dans `PrepOrder/PrepOrder/BDD/Triggers/`. Ils prennent le relais des procédures stockées :
l'application enregistre une action métier (prélèvement, signalement,
confirmation de dépose) et le trigger met à jour les données liées, sans que
l'écran ait à enchaîner plusieurs écritures. C'est ce qui garantit la cohérence
entre les trois modules Responsable, Préparateur et Cariste.

La chaîne complète est la suivante : le préparateur prélève ou signale un
manquant, le cariste est sollicité automatiquement, sa confirmation de dépose
remet le stock picking à jour, et le responsable voit l'avancement dans son suivi.

### 1. `TRG_CONTENIR_MAJ_BON` — avancement du bon de préparation

- **Déclenchement :** mise à jour des lignes de contenu d'un bon de préparation,
  quand le préparateur valide un prélèvement.
- **Effet :** le statut du bon est recalculé automatiquement. Le bon passe
  « en cours » dès le premier prélèvement, puis « terminé » quand toutes ses
  lignes sont complètes. Les dates de début et de fin de préparation sont
  renseignées au passage.
- **Intérêt :** le suivi du responsable reflète l'avancement réel sans action
  supplémentaire du préparateur, et aucun bon ne peut rester dans un statut
  incohérent avec ses lignes.
- **Test de validation :** valider un prélèvement partiel et vérifier le passage
  « en cours » ; terminer toutes les lignes et vérifier le passage « terminé »
  avec les deux dates.

### 2. `TRG_SIGNALEMENT_DEMANDE_PALETTE` — rupture de stock picking

- **Déclenchement :** insertion d'un signalement de type « Manquant » par le
  préparateur, quand le stock picking d'un produit est épuisé.
- **Effet :** une demande de palette en attente est créée automatiquement pour
  le cariste, avec protection contre les doublons : un même produit déjà en
  attente ne génère pas une deuxième demande.
- **Intérêt :** le préparateur n'a qu'à signaler ; la sollicitation du cariste
  est immédiate et ne dépend d'aucun écran. C'est le lien automatisé entre le
  module Préparateur et le module Cariste.
- **Limite connue :** pas de notification poussée ; le cariste voit la demande
  en rechargeant ou en filtrant sa liste.
- **Test de validation :** signaler un manquant et vérifier l'apparition de la
  demande côté Cariste ; signaler deux fois le même produit et vérifier
  l'absence de doublon.

### 3. `TRG_DEMANDE_PALETTE_TRAITEE` — confirmation de dépose

- **Déclenchement :** passage d'une demande de palette à l'état « traitée »,
  quand le cariste confirme la dépose (procédure `PRC_CONFIRMER_DEPOSE`, qui
  vérifie au préalable que la demande est toujours en attente et la palette
  toujours disponible, contre les doubles confirmations).
- **Effet :** la palette est passée en picking, son emplacement est mis à jour
  et le stock picking du produit est augmenté de la quantité déposée.
- **Intérêt :** le préparateur retrouve du stock disponible sans ressaisie, et
  la localisation des palettes reste cohérente avec le terrain.
- **Test de validation :** confirmer une dépose et vérifier l'augmentation du
  stock picking et le nouvel emplacement de la palette ; tenter une seconde
  confirmation de la même demande et vérifier qu'elle est refusée.

### Points de vigilance

- Les identifiants de statuts utilisés par les triggers sont codés en dur dans
  le SQL : ils supposent les données initiales correspondantes en base
  (rôles, zones, statuts). Toute modification de ces référentiels doit être
  répercutée dans les triggers.
- Les triggers font partie des objets à installer avec la base, au même titre
  que les procédures stockées : un poste de recette sans les triggers donnerait
  une application qui semble fonctionner mais ne met plus les stocks à jour.
 
## Conventions de développement
 
Les conventions suivantes sont utilisées afin de garantir la lisibilité et la cohérence du code :
 
- **PascalCase** pour le nommage des classes et des pages de l'application.
 
- Séparation des **interfaces graphiques** et de la **logique métier**.
 
- Respect de la structure de l'application
 
- Centralisation des requêtes SQL dans des **procédures stockées**.
 
- Commentaires sur les traitements complexes.
 
## Démarrage et installation
 
### Prérequis
 
Pour développer et exécuter le projet, les éléments suivants sont nécessaires :
 
- **Visual Studio** avec la prise en charge du développement Desktop .NET
 
- **.NET 10**, version utilisée par le projet.
 
- **SQL Server** pour héberger la base de données.
 
- **SQL Server Management Studio (SSMS)** pour administrer la base.
 
- **Git** pour récupérer le projet
 
### Récupération du projet
 
Pour récupérer le projet depuis GitHub, il suffit de cloner le dépôt à l'aide de la commande suivante :
 
git clone https://github.com/oznord/PrepOrder.git
 
Ouvrir ensuite la solution dans **Visual Studio** afin d'accéder à l'ensemble des fichiers et pouvoir lancer l'application.
 
### Configuration de la base de données
 
1. Installer et démarrer SQL Server.
 
2. Créer la base de données PrepOrder.
 
3. Exécuter les scripts SQL fournis dans le dossier `PrepOrder/PrepOrder/BDD` (procédures stockées et triggers), ainsi que le script `script.sql` situé à la racine du dépôt pour la création de la base.
 
4. Vérifier la connexion entre l'application et la base de données.
 
5. Configurer la chaîne de connexion selon l'environnement utilisé.
 
## Compilation
 
La compilation du projet peut être réalisée directement depuis **Visual Studio**. Après avoir ouvert la solution, restaurez les packages NuGet si nécessaire, puis sélectionnez la configuration souhaitée (**Debug** ou **Release**).
 
Il suffit ensuite de lancer la génération de la solution depuis le menu **Générer → Générer la solution***.
 
Il est également possible de compiler le projet avec la commande :
 
- dotnet build
 
Ou directement dans Visual Studio à l'aide du raccourci clavier **Ctrl + Shift + B**.
 
## Exécution et tests
 
L'application est destinée à être utilisée par le personnel technique de la base logistique. Son bon fonctionnement repose notamment sur la fiabilité des échanges entre les interfaces graphiques et la base de données **SQL Server**.
 
Les tests permettent de vérifier plusieurs aspects essentiels de l'application :
 
- L'**authentification** des utilisateurs.
 
- L'**importation des fichiers** CSV.
 
- La répartition des produits par zone.
 
- L'**affectation des commandes** aux préparateurs.
 
- La mise à jour des statuts de préparation.
 
- Le **signalement des ruptures** de stock.
 
- La gestion des demandes de réapprovisionnement.
 
- La confirmation du déplacement des palettes.
 
- La cohérence des données enregistrées dans SQL Server.
 
Ces vérifications sont réalisées au fur et à mesure du développement afin de détecter et de corriger les éventuels dysfonctionnements.
 
## Déploiement
 
L'application a vocation à être installée sur les différents postes informatiques de la base logistique. Son déploiement doit permettre à chaque utilisateur d'accéder aux fonctionnalités correspondant à son rôle, tout en utilisant une **base de données centralisée**.
 
L'installation nécessite la configuration de la connexion au serveur SQL Server ainsi que la préparation de l'application pour son utilisation sur les postes concernés. Les modalités précises d'installation et de configuration seront définies lors de la finalisation du projet.
 
## Gestion du versionnement
 
Le projet utilise **Git et GitHub** pour assurer le suivi des modifications et centraliser le code source.
 
Les principales branches utilisées sont :
 
- **master** : branche principale contenant les versions stables et finalisées du projet.
 
- **dev** : branche de développement regroupant les nouvelles fonctionnalités et les corrections avant leur intégration dans master.
 
- **Feature/*** : branches dédiées au développement de nouvelles fonctionnalités. Elles sont créées à partir de dev, puis fusionnées dans `dev` une fois le développement terminé.
 
- **release/*** : branches destinées à préparer une nouvelle version du projet. Elles permettent d'effectuer les dernières vérifications et corrections avant la fusion dans master et dev.
 
Les modifications sont enregistrées à l'aide de **commits** décrivant les évolutions apportées.
 
Exemple :
 
git add .
git commit -m "description de ce qui vient d'être réalisé"
git push
 
### Exemple de workflow
 
1. Créer une branche Feature à partir de dev.
 
2. Développer la fonctionnalité et enregistrer les modifications avec des commits.
 
3. Fusionner la branche Feature dans dev après validation.
 
4. Créer une branche release lorsque le développement est suffisamment avancé.
 
5. Effectuer les dernières vérifications et corrections.
 
6. Fusionner la release dans master, puis dans dev.
 
**Exemple de commandes Git**
 
Récupérer les dernières modifications :
- git fetch --all
 
Se placer sur la branche dev :
- git switch dev
- git pull origin dev
 
Créer une branche pour une fonctionnalité :
- git switch -c Feature/nom-fonctionnalite
 
Enregistrer les modifications :
- git add .
- git commit -m "Ajout du module préparateur"
 
Envoyer la branche sur GitHub :
- git push -u origin Feature/nom-fonctionnalite
 
## Contribution au projet
 
Toute modification apportée au projet doit respecter les **conventions de développement** définies par l'équipe ainsi que l'organisation générale du code.
 
Pour participer au développement, il est recommandé de récupérer la dernière version du dépôt, puis de se placer sur la branche dev afin de créer une branche Feature/* dédiée à la fonctionnalité souhaitée.
 
Les modifications doivent être réalisées en respectant les conventions de nommage et la structure existante. Avant leur intégration, les fonctionnalités développées doivent être testées et les changements enregistrés dans des commits explicites.
 
Une fois le travail terminé, les modifications peuvent être proposées pour intégration dans la branche dev.
 
## Auteurs
 
Projet réalisé dans le cadre du **BTS SIO** au **Campus Carlo Acutis** (Ensemble scolaire de Saint-Adjutor)
 
Équipe de développement :
 
- **Gratien Kylian** – Développeur
 
- **Delahousse-Blanchard Maéven** – Développeur
 
**Année** : 2026
 
## Licence
 
**Projet pédagogique** réalisé dans le cadre de la formation BTS SIO.
 
Les conditions de réutilisation et de diffusion du code source restent à définir par l'équipe et l'établissement.
 
## Crédits
 
Ce projet a été réalisé à partir du cahier des charges Prep'Order, en tenant compte du contexte métier et logistique de l'entreprise **Intermarché**, ainsi que des connaissances acquises dans le cadre de la formation **BTS SIO**. L'intelligence artificielle a également été utilisée comme outil d'assistance pour faciliter la compréhension de certaines notions techniques, aider à la résolution de problèmes et contribuer à la rédaction de la documentation du projet.
 
## Visualisation de l'application
 
### Écran d'accueil
![Écran d'accueil de PrepOrder](PrepOrder/PrepOrder/Assets/screens/Accueil.png)
 
### Authentification
![Écran d'authentification](PrepOrder/PrepOrder/Assets/screens/Authentification.png)
 
### Interface du préparateur
![Interface du préparateur](PrepOrder/PrepOrder/Assets/screens/TabPreparateur.png)
 
### Interfaces du cariste
 
![Gestion des palettes](PrepOrder/PrepOrder/Assets/screens/TabCaristePalettes.png)
 
![Gestion des emplacements](PrepOrder/PrepOrder/Assets/screens/TabCaristeEmplacements.png)
 
### Interfaces du responsable
 
![Importer un fichier CSV](PrepOrder/PrepOrder/Assets/screens/TabResponsableImport.png)
 
![Suivi des préparations](PrepOrder/PrepOrder/Assets/screens/TabResponsableSuivi.png)
 
![Gestion des comptes](PrepOrder/PrepOrder/Assets/screens/TabResponsableComptes.png)
 
# Lien du projet
 
**Dépôt GitHub** : https://github.com/oznord/PrepOrder
 
**Prep'Order – Gestion et suivi des préparations de commandes**
 
*Projet BTS SIO – 2026*
 
---
 
# Notes pour l'examen
 
- Profil **Preparateur** :
 
*Identifiant* : ttest
 
*Mot de passe* : Test123!
 
- Profil **Cariste** :
 
*Identifiant* : ttiti
 
*Mot de passe* : Test123!
 
- Profil **Responsable** :
 
*Identifiant* : ttoto
 
*Mot de passe* : Test123!



# Notes pour l'examen bis (Données de la BDD script.sql)
 
- Profil **Preparateur** :
 
*Identifiant* : hpetit
 
*Mot de passe* : Test123!
 
- Profil **Cariste** :
 
*Identifiant* : lgirard
 
*Mot de passe* : Test123!
 
- Profil **Responsable** :
 
*Identifiant* : smartin
 
*Mot de passe* : Test123!