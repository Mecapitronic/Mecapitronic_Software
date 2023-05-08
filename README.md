# Mecapitronic_Software

Logiciel de :
 - communication avec le robot
 - simulation du firmeware robot PILOT
 - affichage des données Lidar LD06

## Projets
La solution est composées de 4 projets
 - `Firmware` le code du robot qui peut être compilé en tant que bibliothèque pour le simulateur (submodule git)
 - `LidarLD06` une interface pour visualiser les données en sortie du Lidar (nuage de points)
 - `MecAppli` [DEPRECATED] Le simulateur du robot Legacy
 - `MecaSim` le simulateur de robot avec interface graphique et communication avec le robot


## Démarrer
Pour commencer à developper vous devez installer Visual Studio sur un Poste Windows.
Importez le fichier vsconfig dans Visual Studio Installer afin d'installer tous les composants nécessaires à ce projet.

Vous pouvez lancer le simulateur du robot sur votre poste:
 * clique droit sur le projet `Firmware` dans l'explorateur à droite
 * sélectionnez "Propritétés"
 * sélectionnez "Propriétés de configuration / Général"
 * changer l'option "Type de configuration" en "Bibliothèque Dynamique (.dll)"
 * appliquez
 * vous pouvez générer et exectuer le projet `MecaSim`
 