# Capteurs — votre solution, étape par étape

Au départ, la solution ne contient que le projet `src/Capteurs.Domaine`, **vide** : c'est vous qui écrivez les classes. Les projets `Capteurs.Infrastructure`, `Capteurs.Application` et `Capteurs.Presentation` existent déjà dans `src/`, mais ne sont pas encore dans la solution : vous les ajouterez au palier 3.

Les tests sont déjà écrits, un projet par étape, dans le dossier `tests/`. **Ils ne sont pas encore dans la solution** : vous ajoutez le projet de l'étape **au début** de cette étape. Ainsi, la solution compile toujours.

## À chaque étape

1. Depuis le dossier `Capteurs`, ajoutez ce que le tableau indique, par exemple :

   ```bash
   dotnet sln add tests/01-Etape1-Constructeur
   ```

2. Lancez les tests : `dotnet test Capteurs.slnx`. **Rouge, ou « ne compile pas » : c'est normal** (on écrit le test d'abord).
3. Écrivez le code de l'étape, relancez : vert.

Règles : une classe = un fichier, du même nom que la classe. Chaque fichier commence par l'espace de noms de son projet (`namespace Capteurs.Domaine;`, `namespace Capteurs.Infrastructure;`…).

| Étape | Ce que vous codez | À ajouter à la solution | Après l'ajout | Après votre code |
|---|---|---|---|---|
| 0 | Releve et le squelette de Capteur | rien | la solution compile | — |
| 1 | le constructeur | `tests/01-Etape1-Constructeur` | 0 verts, 3 rouges | 3 verts, 0 rouges |
| 2 | Releves (vraie lecture seule) | `tests/02-Etape2-Releves` | 3 verts, 2 rouges | 5 verts, 0 rouges |
| 3 | DernierReleve | `tests/03-Etape3-DernierReleve` | 5 verts, 1 rouges | 6 verts, 0 rouges |
| 4 | Enregistrer | `tests/04-Etape4-Enregistrer` | 6 verts, 3 rouges | 9 verts, 0 rouges |
| 5 | EstEnAlerte | `tests/05-Etape5-EstEnAlerte` | 9 verts, 3 rouges | 12 verts, 0 rouges |
| H1 | CapteurTemperature (SeuilBas) | `tests/06-H1-CapteurTemperature` | ne compile pas (CS0246 : type inconnu) | 14 verts, 0 rouges |
| H2 | CapteurHumidite (Decalage) | `tests/07-H2-CapteurHumidite` | ne compile pas (CS0246 : type inconnu) | 17 verts, 0 rouges |
| H2 | CapteurCO2 (TailleFenetre) | `tests/08-H2-CapteurCO2` | ne compile pas (CS0246 : type inconnu) | 19 verts, 0 rouges |
| H3 | une règle propre à chaque capteur | `tests/09-H3-ReglesPropres` | 19 verts, 3 rouges | — |
| P0 | le squelette de Station | rien | 19 verts, 3 rouges | — |
| P1 | CapteursEnAlerte | `tests/10-P1-Station` | 19 verts, 5 rouges | 21 verts, 3 rouges |
| P2 | la station réelle (rouge voulu) | `tests/11-P2-StationReelle` | 21 verts, 4 rouges | — |
| P3 | virtual, puis override (température) | `tests/12-P3-Temperature` | 24 verts, 5 rouges | 26 verts, 3 rouges |
| P4 | override (humidité) | `tests/13-P4-Humidite` | 27 verts, 4 rouges | 29 verts, 2 rouges |
| P4 | override (CO₂) | `tests/14-P4-CO2` | 30 verts, 3 rouges | 33 verts, 0 rouges |
| C1 | Outils : MinimumInt, MinimumString | `tests/15-C1-MinimumIntString` | ne compile pas (CS0103 : nom inconnu) | 35 verts, 0 rouges |
| C2 | Outils : MinimumComparable (IComparable) | `tests/16-C2-MinimumComparable` | ne compile pas (CS0117 : méthode absente de Outils) | 37 verts, 0 rouges |
| C3 | Outils : Minimum<T> (généricité) | `tests/17-C3-MinimumGenerique` | ne compile pas (CS0117 : méthode absente de Outils) | 40 verts, 0 rouges |
| C4 | Capteur : IComparable<Capteur>, puis CompareTo | `tests/18-C4-CapteurComparable` | ne compile pas (CS0311 : Capteur ne promet pas encore IComparable<Capteur>) | 42 verts, 0 rouges |
| G1 | Historique<T> | `tests/19-G1-Historique` | ne compile pas (CS0246 : type inconnu) | 47 verts, 0 rouges |
| G2 | Capteur range ses relevés dans un Historique<Releve> | rien | ne compile pas (CS0029 : le champ a changé de type, CS1061 : méthode à adapter) | 47 verts, 0 rouges |
| I1 | IEntite, puis Capteur : IEntite | `tests/20-I1-IEntite` | ne compile pas (CS0246 : type inconnu) | 48 verts, 0 rouges |
| I2 | les constructeurs par défaut : this(…) | `tests/21-I2-ConstructeursParDefaut` | ne compile pas (CS7036 : constructeur à 2 paramètres absent) | 51 verts, 0 rouges |
| I3 | IDepot<T> (Domaine), DepotEnMemoire<T> (Infrastructure) | `src/Capteurs.Infrastructure` + `tests/22-I3-DepotEnMemoire` | ne compile pas (CS0234 : espace de noms encore vide) | 55 verts, 0 rouges |
| I4 | ServiceDeSupervision (Application) | `src/Capteurs.Application` + `tests/23-I4-ServiceDeSupervision` | ne compile pas (CS0234 : espace de noms encore vide) | 59 verts, 0 rouges |
| I5 | Program.cs : la racine de composition | `src/Capteurs.Presentation` | 59 verts, 0 rouges | — |
| I6 | les tests du service avec NSubstitute (rien à coder) | `tests/24-I6-ServiceAvecNSubstitute` | 63 verts, 0 rouges | — |
| O/F | CapteurBruit (SeuilNuit) | `tests/25-OF-CapteurBruit` | ne compile pas (CS0246 : type inconnu) | 70 verts, 0 rouges |

À l'étape 0, un avertissement CS0169 (« le champ _releves n'est jamais utilisé ») est normal : il disparaît à l'étape 1.
Les rouges de H3 et de P2 sont **voulus** : ils deviennent verts avec le polymorphisme (P3 et P4).
En G2, on ne touche à aucun test : le total reste le même (refactoring sous tests verts).
À l'étape I5, `dotnet run --project src/Capteurs.Presentation` affiche :

```
Salle B12 : capteurs en alerte
  T-01 (fenêtre) : 3 °C
  C-01 (fond de la salle) : 1250 ppm
```
