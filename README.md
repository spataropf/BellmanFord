# Livrable Bellman-Ford

Application C# native et modulaire qui calcule les plus courts chemins d'un graphe orienté pondéré. Elle fournit une interface en ligne de commande et une interface web ASP.NET Core en HTML/CSS/JavaScript, sans dépendance externe.

## Prérequis

- SDK .NET 8 ou plus récent.

## Utilisation en ligne de commande

Depuis ce dossier :

```powershell
dotnet run --project BellmanFord.App -- graphes/exemple-pdf.txt A
```

Le premier argument est le chemin du fichier. Le second est la source facultative ; sans source, le premier sommet par ordre alphabétique est utilisé. Codes de sortie : `0` succès, `1` erreur d'entrée, `2` cycle négatif accessible détecté.

## Interface web

```powershell
dotnet run --project BellmanFord.App -- --web
```

Ouvrir ensuite l'adresse affichée dans le terminal (généralement `http://localhost:5000`). L'interface accepte le graphe sous forme de texte, valide l'entrée et présente distances, chemins, sommets inaccessibles et sommets affectés par un cycle négatif.

## Format des graphes

Une arête par ligne, séparée par espaces ou tabulations :

```text
A B 4
B C -2.5
```

- Les poids utilisent le point comme séparateur décimal.
- Les lignes vides et celles commençant par `#` sont ignorées.
- Extension documentée pour un sommet isolé : `VERTEX Z`.
- Un graphe sans arête et sans déclaration `VERTEX` est vide et produit une erreur claire.

## Résultats et cas limites

- Les chemins sont reconstruits depuis les prédécesseurs.
- Un sommet inaccessible affiche une distance infinie / `inaccessible`.
- Seuls les cycles négatifs accessibles depuis la source déclenchent une alerte.
- Tous les sommets atteignables depuis un tel cycle sont marqués avec une distance indéfinie.
- Un cycle négatif dans une composante inaccessible n'altère pas les résultats de la source.

L'exemple de l'énoncé est cohérent : le cycle `B -> C -> D -> B` pèse `-3 + 3 + 1 = 1`. Depuis A, les résultats corrects sont B = 4, C = 1 et D = 4.

## Tests

```powershell
dotnet run --project BellmanFord.Tests
```

Les tests couvrent l'exemple du PDF, un cycle négatif accessible, un cycle négatif inaccessible, un sommet isolé, un graphe vide et une entrée invalide. Les fichiers du dossier `graphes` offrent au moins trois graphes reproductibles.

## Conception et complexité

- `GraphParser` lit et valide les entrées.
- `BellmanFordSolver` contient l'algorithme natif et la propagation des sommets affectés.
- `ResultFormatter` formate la sortie CLI.
- `wwwroot` contient l'interface web.

La relaxation coûte `O(V × E)` en temps et les structures principales utilisent `O(V + E)` en mémoire. L'arrêt anticipé évite les passes restantes lorsqu'aucune distance ne change.

## Remise

Date attendue : **18 décembre 2026**. Format demandé : lien vers un dépôt GitHub.
