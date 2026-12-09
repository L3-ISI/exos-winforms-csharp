# Exercices Windows Forms (C#)

Exercices 1 à 6 du support « Base C# Windows Forms » (M. Thioye), L3 Génie Logiciel, ISI.

**Outils :** Visual Studio 2026 avec la charge « Développement .NET Desktop », .NET 10.

## Contenu

| Formulaire | Exercice | Fichiers |
|---|---|---|
| `frmMenu` | Menu d'accueil (un bouton par exo) | `frmMenu.cs` |
| `frmVilles` | Exo 1 : ListBox de villes (Ajouter / Supprimer) | `frmVilles.cs` |
| `frmCombo` | Exo 2 : ComboBox (Ajouter, Supprimer, Tout supprimer, Quitter) | `frmCombo.cs` |
| `frmFiche` | Exo 3 : cases à cocher et résumé des champs cochés | `frmFiche.cs` |
| `frmBienvenue` | Exo 4 : saisie du nom et message de bienvenue | `frmBienvenue.cs` |
| `Exo5_frmInterets` | Exo 5 : calcul d'intérêts (Calculer, Initialisation, Aide, Fin) | `Exo5_frmInterets.cs` |
| `frmAide` | Exo 5 : fenêtre d'aide ouverte par le bouton Aide | `frmAide.cs` |
| `frmCouleurs` | Exo 6 : RadioButton qui changent la couleur de fond | `frmCouleurs.cs` |

## Comment participer

1. **Cloner** : Visual Studio > *Cloner un dépôt* > coller l'URL du dépôt.
2. **Créer sa branche** (en bas à droite, menu Git > *Nouvelle branche*), à partir de `main` :
   `exo1-<ton-pseudo>`, `exo2-<ton-pseudo>`…
3. Ouvrir **seulement le formulaire de ton exo** (double-clic dans l'Explorateur de solutions),
   placer les contrôles avec les noms (`Name`) de l'énoncé, puis écrire le code.
4. Tester avec **F5** (le menu s'ouvre, cliquer sur le bouton de ton exo).
5. **Commit + Push** (fenêtre *Modifications Git*), puis ouvrir une **Pull Request** vers `main` sur GitHub.

⚠️ Ne modifiez pas les fichiers des autres exercices. Chaque exo ajoute son bouton dans `frmMenu` :
pour éviter les conflits, faites **Extraire** sur `main` avant de créer votre branche, et faites
fusionner votre PR avant de commencer l'exo suivant.

## Règles de nommage (préfixes)

`frm` Form · `lbl` Label · `txt` TextBox · `btn` Button · `lst` ListBox · `cmb` ComboBox · `chk` CheckBox · `rdb` RadioButton · `mnu` Menu
