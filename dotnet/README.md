# Akoho Cinema .NET

Migration Cinema isolée du projet Java existant.

- `ejb/Models/` : une classe C# par entité Cinema. Les entités simples héritent de `ClassMAPTable`, les classes liées à des enfants héritent de `ClassMere`, et leurs lignes héritent de `ClassFille`. Les noms de table, préfixes de clé et fonctions de séquence restent alignés sur les classes Java.
- `war/Pages/` : les vues Razor directes du framework. Chaque domaine dispose de pages séparées `-liste`, `-saisie` et `-fiche`; les écritures passent par `apresTarif.cshtml` ou `apresMultiple.cshtml`, comme dans le projet Java.
- Aucun controller MVC, repository, service applicatif ou ViewModel n’est utilisé dans le chemin actif.
- `sql/data/` et `sql/page/` : copies des scripts SQL Cinema d'origine. Le déploiement ne les exécute pas.
- Les fichiers du premier essai MVC sont conservés sous `archive/legacy-mvc/` mais ne sont pas référencés par la solution active.

## Oracle

Configurer une chaîne Oracle sans la committer :

```bash
export CINEMA_ORACLE_CONNECTION_STRING='User Id=akoho;Password=...;Data Source=localhost:1521/EE'
```

Créer d'abord le schéma avec `sql/data/ddl.sql`, puis charger les données voulues avec `alea-data.sql` et `alea-remise.sql`. Pour le déploiement autonome .NET, exécuter ensuite `dotnet-invoice-extension.sql` afin de créer `cinema_paiement` lié à `cinema_facture_client`. Les scripts `migr1.sql` et `page/insert.sql` sont les variantes de l'application Akoho historique; `migr1.sql` crée une table de paiement avec une autre FK, il ne faut donc pas l'exécuter en plus de l'extension .NET. `drop.sql` et `undo-migr1.sql` sont destructifs/inverses : ne pas les lancer pour une première installation.

## Build et lancement

Depuis la racine du dépôt :

```bash
./dotnet/dotnet.sh build
./dotnet/dotnet.sh deploy
```

Kestrel écoute sur `http://localhost:5180` par défaut. `ASPNETCORE_URLS` permet de changer l'adresse/port. `dotnet.sh deploy` publie puis démarre l'application; il ne lance aucun SQL.
