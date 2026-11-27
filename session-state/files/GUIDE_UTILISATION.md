# Guide d'utilisation - Éditeur de stratégie avec fichiers d'actions

## 🎯 Objectif

Remplacer les champs texte simples de "pré-action" et "post-action" par des **références à des fichiers texte** stockés dans un répertoire centralisé.

## 📂 Structure de fichiers

### Répertoire des actions

Les fichiers d'actions sont localisés dans : `{répertoire d'exécution}/Actions/`

Exemple: `Debug/Actions/`

Les fichiers doivent être au format `.txt` et portent des noms explicites :
- `demarrage.txt`
- `stop.txt`
- `recharge.txt`
- `calibration.txt`
- etc.

### Affichage dans l'interface

Dans les cellules de la grille, seul le **nom sans extension** s'affiche :
- Fichier `demarrage.txt` → Affiche "demarrage"
- Fichier `stop.txt` → Affiche "stop"

## 🚀 Utilisation

### Ouvrir le gestionnaire de fichiers

1. Ouvrez l'**éditeur de stratégie**
2. Cliquez sur le bouton **"Gérer les fichiers d'actions"**
3. La fenêtre de gestion s'ouvre

### Gestionnaire de fichiers

#### Charger des fichiers texte
1. Cliquez sur **"Charger des fichiers..."**
2. Sélectionnez un ou plusieurs fichiers `.txt` sur votre ordinateur
3. Les fichiers sont copiés dans le répertoire `Actions/`

#### Créer un nouveau fichier
1. Cliquez sur **"Nouveau fichier..."**
2. Nommez votre fichier (`.txt` est ajouté automatiquement)
3. Le fichier vide est créé et devient immédiatement éditable

#### Modifier un fichier
1. Sélectionnez un fichier dans la liste
2. Modifiez le contenu dans la zone d'édition
3. Cliquez sur **"Enregistrer"** pour sauvegarder

#### Supprimer un fichier
1. Sélectionnez le fichier à supprimer
2. Cliquez sur **"Supprimer"**
3. Confirmez la suppression

### Sélectionner un fichier dans une action

Pour **pré-action** :
1. Dans la grille, trouvez la colonne "Pré-action"
2. Cliquez sur le bouton **"..."** à droite du nom du fichier
3. Une fenêtre s'ouvre avec la liste des fichiers disponibles
4. Sélectionnez un fichier ou "(Aucune action)"
5. Un aperçu du contenu s'affiche en lecture seule
6. Cliquez **"Valider"** pour confirmer

Pour **post-action** :
- Même processus, mais colonne "Post-action"

## 💾 Stockage des stratégies

Les fichiers de stratégie JSON conservent les **noms de fichiers** (pas les chemins complets) :

```json
{
  "date": "2026-11-27T12:00:00Z",
  "actions": [
	{
	  "ID": 1,
	  "desc": "Prise du 1er élément",
	  "pre": "demarrage.txt",
	  "post": "stop.txt",
	  ...
	}
  ]
}
```

Cela rend les stratégies **portables** : elles fonctionnent sur différents ordinateurs tant que les fichiers d'actions sont présents dans le répertoire `Actions/`.

## ⚠️ Points importants

### Validation des noms de fichiers
- Les noms de fichiers ne doivent pas contenir : `* ? < > : \ / " | ..`
- Les noms ne peuvent pas commencer ou finir par un point
- L'extension `.txt` est automatiquement gérée

### Fichiers manquants
Si une stratégie contient une référence à un fichier qui n'existe plus :
- L'action s'affiche toujours
- Mais le fichier ne sera pas trouvé
- Un message d'erreur s'affiche lors de la sélection

### Aperçu en lecture seule
L'aperçu du contenu du fichier lors de la sélection est **en lecture seule**. Pour modifier :
1. Accédez au gestionnaire de fichiers
2. Ouvrez et modifiez le fichier là-bas

## 🔄 Workflow recommandé

```
1. Préparer les fichiers d'actions
   ↓
2. Charger les fichiers via le gestionnaire
   ↓
3. Créer une stratégie
   ↓
4. Sélectionner les fichiers d'actions pour chaque étape
   ↓
5. Enregistrer la stratégie
   ↓
6. Modifier les fichiers d'actions au besoin
   ↓
7. Réutiliser la même stratégie
```

## 📝 Exemple complet

**Fichiers créés :**
- `demarrage.txt` : Instructions d'initialisation
- `saisir.txt` : Instructions pour prendre un objet
- `deposer.txt` : Instructions pour déposer un objet
- `fin.txt` : Instructions de terminaison

**Stratégie JSON :**
```json
{
  "actions": [
	{
	  "ID": 1,
	  "desc": "Prise du 1er élément",
	  "pre": "demarrage.txt",
	  "post": "saisir.txt"
	},
	{
	  "ID": 2,
	  "desc": "Dépôt du 1er élément",
	  "pre": "saisir.txt",
	  "post": "deposer.txt"
	},
	{
	  "ID": 3,
	  "desc": "Fin de stratégie",
	  "pre": "fin.txt"
	}
  ]
}
```

## ❓ FAQ

**Q: Puis-je utiliser le même fichier pour plusieurs actions ?**
R: Oui, sans problème. Plusieurs actions peuvent référencer le même fichier.

**Q: Que se passe-t-il si je supprime un fichier utilisé dans une stratégie ?**
R: La stratégie garde la référence, mais le fichier ne sera pas trouvé. Vous recevrez une erreur si vous essayez d'éditer l'action.

**Q: Puis-je déplacer le répertoire Actions ?**
R: Non, il doit rester dans le répertoire d'exécution de l'application.

**Q: Puis-je utiliser des sous-dossiers dans Actions/ ?**
R: Non, seuls les fichiers `.txt` directement dans le répertoire sont reconnus.

**Q: Puis-je éditer les fichiers texte externes et les recharger ?**
R: Oui, utilisez "Charger des fichiers..." pour importer une version modifiée.
