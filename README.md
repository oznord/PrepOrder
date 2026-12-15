# PrepOrder






# PrepOrder — documentation des triggers SQL Server

Brouillon préparé le 14 décembre 2026 à partir de l'audit du code, pour la carte
« Triggers SQL Server & Documentation technique ». Rien n'a été écrit dans le
dépôt. À relire et corriger par Kylian en comparant avec les fichiers SQL avant
de l'intégrer au livrable : les noms de tables, colonnes et identifiants de
statuts doivent être confirmés dans le code source.

## Principe général

PrepOrder automatise les mises à jour de la base par trois triggers SQL Server,
situés dans `BDD/Triggers/`. Ils prennent le relais des procédures stockées :
l'application enregistre une action métier (prélèvement, signalement,
confirmation de dépose) et le trigger met à jour les données liées, sans que
l'écran ait à enchaîner plusieurs écritures. C'est ce qui garantit la cohérence
entre les trois modules Responsable, Préparateur et Cariste.

La chaîne complète est la suivante : le préparateur prélève ou signale un
manquant, le cariste est sollicité automatiquement, sa confirmation de dépose
remet le stock picking à jour, et le responsable voit l'avancement dans son suivi.

## 1. `TRG_CONTENIR_MAJ_BON` — avancement du bon de préparation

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

## 2. `TRG_SIGNALEMENT_DEMANDE_PALETTE` — rupture de stock picking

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

## 3. `TRG_DEMANDE_PALETTE_TRAITEE` — confirmation de dépose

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

## Points de vigilance

- Les identifiants de statuts utilisés par les triggers sont codés en dur dans
  le SQL : ils supposent les données initiales correspondantes en base
  (rôles, zones, statuts). Toute modification de ces référentiels doit être
  répercutée dans les triggers.
- Les triggers font partie des objets à installer avec la base, au même titre
  que les procédures stockées : un poste de recette sans les triggers donnerait
  une application qui semble fonctionner mais ne met plus les stocks à jour.

