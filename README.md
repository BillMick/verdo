# Verdo
Verdo est une expérience de réalité virtuelle musicale et relaxante. Le joueur explore un environnement apaisant où il peut interagir avec des verres musicaux.

## Guide de l'Expérience
### 1. Démarrage : La Table Tutoriel

Au lancement, vous faites face à la Table Tutoriel. 7 verres préremplis sont disposés devant vous, formant la gamme (Do à Si).

#### Jouer une note :

Pointez le rayon laser de n'importe quelle manette sur un verre pour déclencher le son.

#### Modifier le niveau d'eau :

Visez les boutons + ou - situés au-dessus d'un verre.

Appuyez sur la Gâchette Index pour ajouter ou retirer du liquide du verre correspondant, testez le changement de la note musicale.

#### Attraper un verre :

Visez un verre et maintenez lae Trigger (Gâchette Index).

### 2. Déplacement vers l'Atelier

La téléportation est désactivée.

Pour bouger, marchez physiquement dans votre espace ou utilisez le Joystick de la manette gauche pour glisser au sol.

La Table Atelier se trouve derrière vous, sur votre droite. Retournez-vous et avacnez vers la droite.

### 3. La Table Atelier

#### Remplissage par bouteille

Repérer la bouteille de lait sur l'étagère, comportant une étiquette "vache".

Saisissez la bouteille avec la gâchette.

Approchez ou éloignez-la de vous en utilisant le joystick de la manette.

Placez-la au-dessus du verre ne comportant pas de boutons (+ et -) se trouvant ur la table.

Effectuez une rotation du poignet pour incliner la bouteille vers le verre.

Le niveau de liquide est modifié dans le verre. Reproduire les étapes ci-dessus pour le remplir davantage.

#### Créer un nouveau verre vide :

Visez le bouton rouge se trouvant à gauche sur la table.

Cliquez avec la Gâchette Index. Un nouveau verre apparaît.

#### Jeter un verre :

Attrapez le verre avec la Gâchette Index.

Déplacez-le au-dessus de la poubelle (située à droite de la table).

Relâchez la gâchette pour le laisser tomber dedans.

#### Utiliser les couverts :

Repérez le mug sur l'étagère contenant des couverts.

Attraper : Utilisez cette fois le Bouton Prise/Gâchette Latérale (Grip).

Ajuster la distance : Une fois le couvert en main, utilisez le Joystick de cette même main pour rapprocher ou éloigner l'objet de vous.

Jouer : Utilisez le couvert physiquement pour "taper" sur les verres. Un bruit de collision réaliste (chink) se produira.

## Dépannage

Si vous rencontrez l'erreur suivante :

    An error occurred while resolving packages:
      Project has invalid dependencies:
        com.unity.xr.openxr.picoxr: The file [Unity OpenXR IntegrationSDK-1.4.0-20250407/package.json] cannot be found

Vous devez modifier manuellement le chemin (voir l'exemple de ligne ci-dessous) dans le fichier `Packages/manifest.json` en fonction de l'emplacement du paquet sur votre système.

```json
"com.unity.xr.openxr.picoxr": "file:./config/Unity OpenXR IntegrationSDK-1.4.0-20250407",
```
