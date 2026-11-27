# Structure de l'éditeur de stratégie

## Organisation des fichiers

Tous les fichiers relatifs à la gestion des stratégies et des actions ont été regroupés dans le dossier `MecaSim/Strategy/` :

```
MecaSim/Strategy/
├── ActionFileItem.cs                    # Classe de gestion des fichiers d'actions (en Classes/)
├── ActionFilePickerWindow.xaml          # Interface pour sélectionner un fichier d'action
├── ActionFilePickerWindow.xaml.cs       # Logique de sélection de fichier
├── ActionFilesManagerWindow.xaml        # Interface de gestion des fichiers d'actions
├── ActionFilesManagerWindow.xaml.cs     # Logique de gestion des fichiers
├── ActionReferencePickerWindow.xaml     # Interface pour sélectionner les actions à autoriser/interdire
├── ActionReferencePickerWindow.xaml.cs # Logique de sélection d'actions
├── StrategyEditorWindow.xaml            # Interface principale de l'éditeur de stratégie
└── StrategyEditorWindow.xaml.cs         # Logique de l'éditeur de stratégie
```

## Namespaces

- `MecaSim.Strategy` : Contient toutes les fenêtres et logiques de stratégie
- `MecaSim.Classes` : Contient les classes utilitaires (ActionFileItem)

## Fonctionnalités

### 1. Éditeur de stratégie (StrategyEditorWindow)
- Ouvrir et enregistrer des fichiers de stratégie au format JSON
- Ajouter/supprimer des actions
- Modifier les propriétés des actions (ID, description, vertex ID, etc.)
- Sélectionner les actions à autoriser/interdire
- **NOUVEAU** : Sélectionner des fichiers texte comme pré-action et post-action

### 2. Gestionnaire de fichiers d'actions (ActionFilesManagerWindow)
- Charger des fichiers texte depuis le disque
- Créer de nouveaux fichiers texte vides
- Modifier le contenu des fichiers
- Enregistrer les modifications
- Supprimer les fichiers

### 3. Sélecteur de fichier d'action (ActionFilePickerWindow)
- Affiche une liste des fichiers d'action disponibles
- Permet de sélectionner "Aucune action"
- Affiche un aperçu en lecture seule du contenu du fichier
- Affiche le nom du fichier sans l'extension (.txt)

### 4. Classe de gestion de fichier (ActionFileItem - en Classes/)
- Crée et charge les fichiers d'action
- Gère la lecture/écriture des fichiers
- Valide les chemins de fichiers

## Répertoire d'actions

Les fichiers d'actions sont stockés dans : `{AppContext.BaseDirectory}/Actions/`

Cela crée automatiquement un dossier `Actions` à côté de l'exécutable.

## Utilisation

1. **Ouvrir le gestionnaire de fichiers** : Cliquer sur le bouton "Gérer les fichiers d'actions" dans l'éditeur de stratégie
2. **Charger des fichiers** : Utilisez "Charger des fichiers..." pour importer des fichiers texte
3. **Modifier les fichiers** : Sélectionnez un fichier dans la liste, modifiez son contenu, cliquez "Enregistrer"
4. **Sélectionner dans une action** : Cliquez sur le bouton "..." à côté de "Pré-action" ou "Post-action"
5. **Visualiser** : Un aperçu en lecture seule montre le contenu du fichier sélectionné

## Migration depuis l'ancienne version

La structure a été migré depuis :
- `MecaSim/ActionReferencePickerWindow.xaml(.cs)` → `MecaSim/Strategy/ActionReferencePickerWindow.xaml(.cs)`
- `MecaSim/ActionFilesManagerWindow.xaml(.cs)` → `MecaSim/Strategy/ActionFilesManagerWindow.xaml(.cs)`
- `MecaSim/StrategyEditorWindow.xaml(.cs)` → `MecaSim/Strategy/StrategyEditorWindow.xaml(.cs)`

Et trois nouveaux fichiers ont été créés :
- `MecaSim/Strategy/ActionFilePickerWindow.xaml(.cs)` - Pour sélectionner un fichier d'action
- `MecaSim/Classes/ActionFileItem.cs` - Classe utilitaire

## Mises à jour dans MainWindow.xaml.cs

L'importation du namespace a été mise à jour :
```csharp
using MecaSim.Strategy;
```

L'appel à `StrategyEditorWindow` reste inchangé dans le code qui appelle la fenêtre.
