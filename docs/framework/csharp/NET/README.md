# ApjCore — portage .NET du cœur du framework APJ

Portage du cœur des JAR `apj-core.jar` (197 classes) et `apj-core2.jar`
(98 classes) vers **.NET 10 LTS / C# 14**.

Le périmètre est le **socle P0 uniquement** : les classes de base, les
utilitaires, l'historique, la configuration et les exceptions. Les entités
métier (`arbiochem-ejb`), les couches web/JSP, JasperReports, Apache POI,
l'envoi de mail, les QR codes et les EJB Java EE ne sont **pas** portés ici.

## Cible et conventions

| Élément | Choix |
|---|---|
| Framework | `net10.0` (.NET 10 LTS) |
| Langage | C# 14 |
| Nullable | `disable` (fidélité Java 8) |
| ImplicitUsings | `disable` |
| Namespaces | `ApjCore.Bean`, `ApjCore.Utilitaire`, `ApjCore.Historique`, `ApjCore.Constante`, `ApjCore.Configuration`, `ApjCore.Abstractions`, `ApjCore.Exceptions`, … |
| Style | classes et getters/setters `getX`/`setX` conservés, pas de `record` |

## Build

Le SDK n'est pas dans le `PATH` :

```bash
/home/itu/.dotnet/dotnet build .NET/ApjCore.sln
```

Aucun package NuGet n'est requis. Le provider PostgreSQL est résolu à
l'exécution par `UtilDB` :

1. `UtilDB.ConnectionFactory` (injection applicative) ;
2. `DbProviderFactories` (`Npgsql`) ;
3. chargement réflexif de `Npgsql.NpgsqlConnection`.

## Arborescence

```
.NET/
  ApjCore.sln
  Directory.Build.props
  src/ApjCore/
    Abstractions/     interfaces de découplage (utilisateur, config, log)
    Affichage/        enum partagé (DashboardGraphType)
    Configuration/    CynthiaConf, Parametre, Table, ClasseEtFiche, Config
    Constants/        ConstanteEtat, ConstanteAffichage, ConstanteDashboard
    Entities/         socle bean.* (ClassMAPTable, CGenUtil, GenUtil, …)
    Evenement/        Evenement
    Exceptions/       AlertException, ClassMAPTableException, ErreurDAO, ValidationException
    Fichiers/         Lecture
    History/          historique.* (MapHistorique, HistoriqueUtil, …)
    I18n/             I18nProperties
    ImportUtils/      Importable, InputStreamTranslater
    Notification/     Notification, NotificationLibelle
    Utilities/        utilitaire.* (Utilitaire, UtilDB, Parametre, …)
```

## État d'avancement

### Porté (111 fichiers)

- **Abstractions** : `IApjContracts` (`ICurrentUser`, `IUserEjb`,
  `IUserEjbBean`, `IApjConfiguration`, `IApjLogger`).
- **Entities** : `ClassMAPTable`, `ClassEtat`, `ClassEjb`, `ClassMere`,
  `ClassFille`, `CGenUtil`, `GenUtil`, `Champ`, `Table`,
  `ListeColonneTable`, `ClassUser`, `ClassCarte`, `ClassGeom`, `AdminGen`,
  `AdminProcess`, `AnalyseLien`, `Annotation`, `AssociationTable`,
  `AssociationTableUtil`, `CaractTable`, `CaractTableUtil`, `Constante`,
  `EtiquetteLigneCol`, `FicheAnnee`, `FicheAnneeEtat`, `LienIntraTable`,
  `LigneCroises`, `ObjetCroise`, `Process`, `RejetTable`, `ResultatEtSomme`,
  `ResultatGroupe`, `RgMultiple`, `RoleValidation`, `SituationUnion`,
  `SituationUnionUtil`, `TypeObjet*`, `UnionIntraTable`,
  `UnionIntraTableUtil`, `UploadCv`, `UploadPj`, `ValeurCroises`,
  `ValeurEtiquette`.
- **History** : `MapHistorique`, `Historique_valeur`, `HistoriqueUtil`,
  `HistoriqueEtat`, `HistoInsert`, `MapRoles`, `MapUtilisateur`, `Objet`,
  `ObjetUtil`, `ParamCrypt`, `ParamCryptUtil`, `RoleUtil`,
  `AnnulationUtilisateur`, `AnnulationUtilisateurUtil`.
- **Utilities** : `Utilitaire`, `UtilitaireDate`, `UtilitaireString`,
  `UtilitaireMetier`, `UtilitaireExcelMa`, `UtilDB`, `Parametre`, `Log`,
  `ConsoleApjLogger`, `PropertiesLoader`, `ConnectionProxy`, `AlphaUtils`,
  `AlphaIterator`, `ChiffreLettre`, `AlerteMessage`, `MultiLangue`,
  `UtilDownload`, `FilesLog`, `CaisseEnum`, `ExecCREnum`,
  `ModePaiementEnum`, `TypeAPayerEnum`, `ConstanteCompta`,
  `ConstanteComptabilite`, `ConstanteRecette`, `ConstanteUser`.
- **Constants** : `ConstanteEtat` (fusion des deux variantes),
  `ConstanteAffichage`, `ConstanteDashboard`.
- **Configuration** : `CynthiaConf`, `Parametre`, `Table`, `ClasseEtFiche`,
  `Config`.
- **Autres** : `Evenement`, `Lecture`, `Notification`, `NotificationLibelle`,
  `I18nProperties`, `Importable`, `InputStreamTranslater`,
  `DashboardGraphType`.

### Différé (dépendances externes ou hors socle)

| Package / classe | Raison |
|---|---|
| `historique.Historique*`, `HistoriqueEJBClient`, `HistoriqueBean` | Interfaces/EJB `javax.ejb` |
| `EnvoiMailService`, `reporting.mail.*` | `javax.mail`, `javax.activation` |
| `UtilExcel`, `WordUtil`, `XlsImport`, `InputStreamTranslater.XlsTranslater` | Apache POI |
| `UtilUpload`, `web.*`, `ImportUtilServlet` | `javax.servlet` |
| `qrcode.*` | ZXing + images |
| `reporting.*` (Jasper/ServeurPDF/CR) | JasperReports, POI |
| `utilisateur.*`, `lc.*`, `responsable.*`, `mg.*`, `menu.*`, `modules.*` | Entités / domaine métier |
| `UtilitaireFormule` | `jeval` + `mg.cnaps.configuration` |
| `service.*`, `files`, `web` | Domaine / Servlet |

## Découplage réalisé

Le socle Java référençait des classes métier (`user.UserEJB`,
`utilisateur.Utilisateur`, `mg.cnaps.*`, `CynthiaConf`). Ces dépendances ont
été remplacées par des abstractions :

- `ICurrentUser`, `IUserEjb`, `IUserEjbBean` ;
- `IApjConfiguration`, `IApjLogger`.

`bean.ClassMAPTable`, `bean.ClassEtat` et `Utilitaire` ne dépendent donc plus
des entités métier.

## Choix de portage notables

- **Réflexion sur propriétés** : `ClassMAPTable`/`Champ`/`GenUtil` utilisent
  `PropertyInfo` (et non les champs), pour permettre un portage idiomatique
  des futures entités métier.
- **Dates** : `java.sql.Date`/`java.util.Date` → `DateTime?` (fidélité Java 8).
- **Base de données** : `Connection` → `DbConnection`, `PreparedStatement` →
  `DbCommand` + `DbParameter`, `ResultSet` → `DbDataReader`.
- **Pagination** : syntaxe PostgreSQL `LIMIT/OFFSET` (au lieu de `ROWNUM`).
- **Métadonnées colonnes** : `DbConnection.GetSchema("Columns")` avec repli
  `information_schema.columns` (au lieu de `USER_TAB_COLUMNS`).
- **`LibelleAffichage`** : émulée par `LibelleAffichageAttribute` (utilisable
  comme `[LibelleAffichage("…")]`).
- **Enums Java** : traduits en `enum` C# + méthodes d'extension
  (`idcaisse()`, `id()`, `val()`, `montant()`, `path()`).

## Limites de fidélité connues

1. **Exceptions vérifiées** : absentes en .NET ; `ClassMAPTableException`,
   `AlertException`, etc. héritent de `Exception`.
2. **Type erasure** : les génériques sont réifiés en .NET ; les tableaux
   retournés sont typés via `Array.CreateInstance`.
3. **`==` sur `String`** : en C# la comparaison porte sur la valeur (en Java
   sur la référence) ; les comparaisons sensibles utilisent
   `string.Equals(..., StringComparison.Ordinal)`.
4. **Transactions** : ADO.NET n'expose pas `Connection.rollback()` ; le
   rollback est porté par une `DbTransaction` explicite (à fournir par la
   couche appelante). Les méthodes de `UtilDB` restent compatibles d'API.
5. **`java.awt.SystemTray`** (`Notification.notifSys`) : remplacé par une
   écriture console.

## Prochaines étapes

1. Ajouter une couche `ApjCore.EFCore`/`Npgsql` optionnelle (hors P0).
2. Porter les utilitaires à dépendance externe au fur et à mesure
   (POI, mail, servlet) ou via des abstractions.
3. Écrire des tests de non-régression sur `CGenUtil`, `GenUtil`, `Utilitaire`
   et `ClassMAPTable` (CRUD, historique, sommes, pagination).
