# THE DRUNK PALADIN IS DREAMING

Jeu de plateforme 3D vertical (*Death Run*) réalisé sous Unity dans le cadre d'un projet de Master 2.  
Vous incarnez un paladin éméché coincé dans son rêve, qui doit grimper un parcours médiéval suspendu dans les airs le plus rapidement possible. À chaque tour terminé, vous repartez du début avec de nouveaux malus cumulés.

## Lancement du projet

1. Cloner le dépôt :
```bash
git clone [https://github.com/Valentin-Ledur/unityM2.git](https://github.com/Valentin-Ledur/unityM2.git)
```
2. Ouvrir le projet avec **Unity 6 (`6000.3.6f1`)** via Unity Hub.
3. Charger la scène principale : **`Assets/Scenes/SampleScene.unity`** *(au premier démarrage après un clone, Unity ouvre une scène vide par défaut)*.
4. Lancer le jeu avec le bouton **Play**.

## Commandes

| Touche | Action |
| :--- | :--- |
| **Z / Q / S / D** | Se déplacer |
| **Souris** | Orienter la caméra / compenser l'ivresse |
| **Espace** | Sauter |
| **Échap** | Mettre en pause |

## Mécaniques principales

* **Boucle à difficulté croissante :** atteindre le château au sommet renvoie le joueur au départ avec des malus supplémentaires ; tomber dans le vide téléporte simplement au départ du tour en cours.
* **Ivresse de la caméra :** dérive diagonale et roulis d'horizon amplifiés à chaque tour.
* **Filtres visuels (URP) :** application progressive de filtres plein écran en HLSL (*Sépia*, *Noir & Blanc*, *Sobel*).
* **Hallucinations :** à partir du tour 2, certaines plateformes tremblent légèrement et deviennent intangibles selon un tirage aléatoire (pair/impair).
* **Obstacles & HUD :** générateurs de projectiles, chronomètre en direct, affichage des malus actifs et historique des temps par tour.

## Outils utilisés

* **Moteur :** Unity `6000.3.6f1` (URP)
* **Packages :** Cinemachine 3, New Input System, TextMeshPro

## Auteur

Valentin LEDUR
