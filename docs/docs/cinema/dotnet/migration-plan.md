
**Règle** : on ne porte pas un Tier N avant que le Tier N-1 ne compile et soit testé.

---

## FOCUS IMPORTANT
### Modèle et mapping table

| Besoin | Classes Java (probables) | Équivalent C# |
|---|---|---|
| Modèle et mapping table | `ClassMAPTable`, `ClassEtat`, `ClassMere`, `ClassFille` | classe de base `EntiteTable` + attributs |

### Accès aux données

| Besoin | Classes Java (probables) | Équivalent C# |
|---|---|---|
| Accès aux données | `CGenUtil` (rechercher, insert, update, delete) | `Donnees` avec requêtes paramétrées |

### Formulaires

| Besoin | Classes Java (probables) | Équivalent C# |
|---|---|---|
| Formulaires | `Champ`, `Formulaire`, `Liste`, `PageInsert`, `PageUpdate`, `PageInsertMultiple` | mêmes noms avec le suffixe `NET` |

### Fiche

| Besoin | Classes Java (probables) | Équivalent C# |
|---|---|---|
| Fiche | `PageConsulte` | `PageConsulteNET` |

### Liste avec filtres

| Besoin | Classes Java (probables) | Équivalent C# |
|---|---|---|
| Liste avec filtres | page de recherche + tableau paginé | `PageRechercheNET` |

### Listes de référence

| Besoin | Classes Java (probables) | Équivalent C# |
|---|---|---|
| Listes de référence | `TypeObjet` (ID, VAL, DESCE) | classe simple |

### Utilisateur et menu

| Besoin | Classes Java (probables) | Équivalent C# |
|---|---|---|
| Utilisateur et menu | `UserEJB`, `MenuPage` | session ASP.NET + table des menus |

### Utilitaires

| Besoin | Classes Java (probables) | Équivalent C# |
|---|---|---|
| Utilitaires | `Utilitaire` (dates, `champNull`...) | méthodes statiques |

## Tier 0 — Fondation (BLOQUANT — à porter en premier)

> Sans ces classes, **rien ne compile**. C'est l'équivalent de `java.lang.Object` pour le framework.

| Priorité | Fichier Java | Rôle | Effort |
|---|---|---|---|
| **P0** | `utilitaire/UtilDB.java` | Connexion Oracle (JNDI → `Oracle.ManagedDataAccess.Core` en C#) | 1-2 j |
| **P0** | `utilitaire/Utilitaire.java` | **ÉNORME** (~3000 lignes). Ne porter que les ~50 méthodes réellement appelées : `formaterAr`, `dateDuJour`, `dateDuJourSql`, `string_date`, `stringToDouble/Int/Float`, `doubleWithoutExponential`, `parseNombreFrancais`, `cleanCsv`, `cleanXmlValue`, `getXmlTag`, `estIlDedans`, `enleverEspaceDoubleBase`, `champNull`, `remplacerUnderscore`, `isStringNumeric`… | 3-5 j |
| **P0** | `utilitaire/ConstanteEtat.java` | Constantes état (1, 11, 0, 9, 10) | 0.5 j |
| **P0** | `bean/ClassMAPTable.java` | Base de TOUTE entité : réflexion, PK, `insertToTableWithHisto`, `updateToTableWithHisto`, `deleteToTableWithHisto`, `getById`, `makePK`, `preparePk`, `getMotCles`, `getTuppleID`, `getAttributIDName` | 5-7 j |
| **P0** | `bean/CGenUtil.java` | `rechercher`, `makeWhere`, `getValeurFieldByMethod`, `setValChamp`, `getValeurInsert`, `rechercherPageMax` | 5-7 j |
| **P0** | `bean/ListeColonneTable.java` | Lecture des champs par réflexion (`getFieldListeHeritage`, `getFromListe`) | 1-2 j |
| **P0** | `bean/ResultatEtSomme.java` | Container `{ résultat[], sommes[] }` | 0.5 j |
| **P0** | `bean/Champ.java` (bean) | Métadonnées colonne (nom, type Java, type SQL) | 0.5 j |

**Total Tier 0 : ~18-24 jours.**

---

## Tier 1 — Hiérarchie d'entités + entités CINEMA

### 1.A — Hiérarchie framework

| Priorité | Fichier Java | Rôle | Effort |
|---|---|---|---|
| **P0** | `bean/ClassEtat.java` | Workflow (`etat`, `validerObject`, `updateObject` bloqué si validé) | 2-3 j |
| **P0** | `bean/ClassUser.java` | Entités avec `iduser`, `datesaisie` | 1 j |
| **P0** | `bean/ClassMere.java` | Entités mères (`ClassFille[]`, `setFille`, `getFille`, `createObject` en cascade) | 2-3 j |
| **P0** | `bean/ClassFille.java` | Entités filles (`liaisonMere`, `setValChamp(liaisonMere, …)`) | 1-2 j |
| **P1** | `bean/TypeObjet.java` | Source de dropdown (extends ClassMAPTable) | 0.5 j |
| **P2** | `bean/LibelleAffichage.java` | Petit wrapper | 0.25 j |
| **P1** | `bean/AdminGen.java` | `calculSommeDouble`, `getDataChartAvecNombreToString`, `fromExcel` (porter juste ce qui est utilisé) | 1-2 j |

### 1.B — Entités CINEMA

| Priorité | Fichier Java | Effort |
|---|---|---|
| **P0** | `ConstanteCinema.java` (utilisé partout) | 0.5 j |
| **P0** | `CinemaReservation.java` | 1-2 j |
| **P0** | `CinemaDetailReservation.java` | 1 j |
| **P0** | `CinemaDetailReservationCpl.java` | 0.5 j |
| **P0** | `CinemaPlace.java` | 1 j |
| **P0** | `CinemaPlaceLib.java` | 0.5 j |
| **P0** | `CinemaProgramme.java` | 1-2 j |
| **P0** | `CinemaDetailProgramme.java` | 0.5 j |
| **P0** | `CinemaDetailProgrammeLib.java` | 0.5 j |
| **P0** | `CinemaFilm.java` | 1 j |
| **P0** | `CinemaSalle.java` | 0.5 j |
| **P0** | `CinemaRange.java` | 0.5 j |
| **P0** | `CinemaCategorieRange.java` | 0.5 j |
| **P0** | `CinemaCategorie.java` | 0.5 j |
| **P0** | `CinemaHistoriqueStatutReservation.java` | 0.5 j |
| **P0** | `CinemaClient.java` | 0.5 j |
| **P1** | `CinemaClassification.java` | 0.5 j |
| **P1** | `CinemaHistPrixCatRange.java` | 0.5 j |
| **P1** | `CinemaHistoriquePrixProgramme.java` | 0.5 j |
| **P1** | `CinemaStatutReservation.java` | 0.5 j |
| **P1** | `CinemaRemise.java` | 1 j |
| **P1** | `CinemaPaiement.java` | 0.5 j |
| **P1** | `FactureClient.java` (cinéma) | 0.5 j |
| **P1** | `FactureClientDetails.java` (cinéma) | 0.5 j |

### 1.C — Entités Akoho utilisées par le cinéma

| Priorité | Fichier Java | Effort |
|---|---|---|
| **P0** | `Client.java` (Akoho) | 0.5 j |
| **P0** | `ClientLib.java` (Akoho) | 0.5 j |
| **P1** | `Modepaiement.java` (Akoho) | 0.5 j |
| **P1** | `FactureClient.java` (Akoho) | 1 j |
| **P1** | `FactureClientDetails.java` (Akoho) | 0.5 j |

**Total Tier 1 : ~18-22 jours** (beaucoup de petites classes, effort cumulé important).

---

## Tier 2 — Service CRUD (`UserEJB`)

> C'est le pont entre l'affichage et l'ORM. **Sans lui, PageInsert ne peut pas sauvegarder.**

| Priorité | Fichier Java | Rôle | Effort |
|---|---|---|---|
| **P0** | `user/UserEJB.java` (interface) | `createObject`, `updateObject`, `deleteObject`, `validerObject`, `cloturerObject`, `annulerObject`, `dupliquerObject`, `createObjectMultiple`, `updateObjectMultiple`, `deleteObjectMultiple`, `getData`, `getDataPage`, `getUser`, `getTraduction` | 1 j |
| **P0** | `user/UserEJBBean.java` (implémentation) | Implémentation | 5-7 j |
| **P0** | `user/MapUtilisateur.java` | Login, rôles, direction | 1 j |
| **P1** | `utilisateur/ActionRole.java` | Vérification permissions (`estAutorise`) | 1-2 j |
| **P0** | `historique/MapHistorique.java` | Entité d'audit | 1 j |
| **P0** | `historique/HistoriqueBean.java` | Service d'écriture d'historique | 1-2 j |
| **P2** | `historique/HistoriqueLocal/Remote.java` | Interfaces (fusionnables en C#) | 0.25 j |

**Total Tier 2 : ~10-15 jours.**

---

## Tier 3 — Composants formulaire (nécessaires à PageInsert & PageRecherche)

| Priorité | Fichier Java | Rôle | Effort |
|---|---|---|---|
| **P0** | `affichage/Champ.java` | Champ de formulaire (libellé, valeur, type, visible, readonly, autocomplete) | 3-4 j |
| **P1** | `affichage/ChampDate.java` | Champ date avec calendrier | 1 j |
| **P2** | `affichage/ChampCalcul.java` | Champ calculé (pour filles vides) | 0.5 j |
| **P0** | `affichage/Liste.java` | Dropdown (source = TypeObjet, colAffiche, colValeur, dépendances, autocomplete) | 3-4 j |
| **P0** | `affichage/Formulaire.java` | Conteneur : `setListeChamp`, `getHtmlInsert`, `getHtmlEnsemble`, `changerEnChamp`, `getChamp`, `getChampMulitple`, `makeHtmlInsertTabIndex`, `makeHtmlInsertTableauIndex`, `setAnotherButton`, `preparerDataFormu` | 7-10 j |

**Total Tier 3 : ~15-20 jours.** `Formulaire` est le plus gros morceau de cette couche.

---

## Tier 4 — Pages CRUD (cœur du framework)

| Priorité | Fichier Java | Rôle | Effort |
|---|---|---|---|
| **P0** | `affichage/Page.java` | Socle : `setLien`, `setApres`, `setUtilisateur`, `setTitre`, `getParamSansNull`, `getObjectAvecValeur`, `getObjectAvecValeurTableau`, `getModalHtml` | 3-4 j |
| **P0** | `affichage/PageInsert.java` | Formulaire de saisie (insert/update/dupliquer auto-détecté) | 4-5 j |
| **P0** | `affichage/PageRecherche.java` | Page liste (formulaire filtre + tableau + pagination + recap + tri) | 7-10 j |
| **P0** | `affichage/PageUpdate.java` | Modification (hérite PageInsert) | 1-2 j |
| **P0** | `affichage/PageConsulte.java` | Fiche détail (champs, boutons, onglets) | 5-7 j |
| **P0** | `affichage/PageInsertMultiple.java` | Mère + filles (pour `reservation-saisie.jsp`) | 8-10 j |
| **P1** | `affichage/PageUpdateMultiple.java` | Idem en update | 4-5 j |
| **P2** | `affichage/PageUpdateTableau.java` | Tableau éditable | 2-3 j |
| **P2** | `affichage/PageUpload.java` | Upload multipart | 2-3 j |
| **P3** | `affichage/PageRechercheGroupe.java` | Pivot (pas utilisé par cinéma actuellement) | 5-7 j |

**Total Tier 4 : ~30-40 jours.** `PageInsertMultiple` est **le plus douloureux** (gère `champ_0`, `champ_1`… et `getHtmlTableauInsert()`).

---

## Tier 5 — Rendu de tableau

| Priorité | Fichier Java | Rôle | Effort |
|---|---|---|---|
| **P0** | `affichage/TableauRecherche.java` | **ÉNORME** (~2000 lignes). Génère le HTML de la table + filtre colonne JS + CSV + XML + recap. Le plus gros fichier du framework. | 10-15 j |
| **P3** | `affichage/TableauRechercheGroupe.java` | Pivot (déféré) | 5-7 j |

**Total Tier 5 : ~10-15 jours.** Porter morceau par morceau en testant visuellement : `makeHtmlTemplate`, `makeHtml`, `makeHtmlAvecOrdre`, `makeHtmlRecap`, `getJsDataTableApj`.

---

## Tier 6 — Contrôleur + Menu + Authentification

| Priorité | Élément Java/JSP | Rôle | Effort |
|---|---|---|---|
| **P0** | `web/index.jsp` (login) | Écran de login → `LoginController.cs` + `Login.cshtml` | 2 j |
| **P0** | `web/module.jsp` | Layout principal (header, menu, footer, `<div id="butjsp">` + routing) → `_Layout.cshtml` + `HomeController` + middleware de session | 3-4 j |
| **P0** | `web/apresTarif.jsp` | Handler générique CRUD simple (acte=insert/update/delete/valider/custom) | 2 j |
| **P0** | `web/apresMultiple.jsp` | Handler générique mère-fille | 2-3 j |
| **P1** | `web/apresTarifMultiple.jsp` | Handler M:N (attacher/détacher) | 1-2 j |
| **P0** | Tables `MENUDYNAMIQUE`, `USERMENU` | Lecture de l'arbre de menu depuis la base + filtrage par `REFUSER` | 2-3 j |
| **P0** | Gestion de session | Remplacement de `session.getValue("u")` par `HttpContext.Session` + cookie | 1-2 j |

**Total Tier 6 : ~10-13 jours.**

---

## Tier 7 — Widgets et composants avancés (DIFFÉRABLE)

> À porter **seulement si les pages cinéma en ont besoin**.

| Priorité | Fichier Java | Rôle | Effort |
|---|---|---|---|
| **P0** | `affichage/Button.java` | Bouton | 0.5 j |
| **P0** | `affichage/OngletOP.java` | Onglet | 0.5 j |
| **P0** | `affichage/Alert.java` | Modale Bootstrap | 0.5 j |
| **P0** | `affichage/Ac_object.java` | Paire (valeur, affiche) | 0.25 j |
| **P1** | `affichage/ApjSplitView.java` | Split view liste/fiche | 3-5 j |
| **P3** | `affichage/Calendrier.java` / `PageCalendrier.java` / `CalendrierElement.java` | Calendrier | 5-7 j |
| **P3** | `affichage/DashboardGraph.java` / `DashboardGraphOpt.java` / `DashboardApjOpt.java` / `DashboardPeriod.java` / `DashboardGraphType.java` | Dashboards Chart.js | 8-12 j |

**Total Tier 7 minimal (cinéma) : ~2-3 jours.**

---

## Ce qui peut rester en Java ou être supprimé

| Fichier / Méthode | Raison |
|---|---|
| `Page.getHtmlWithEvaluation` / `ChatBot.callGenerativeAI` | Composant IA — non nécessaire cinéma |
| `Page.getHtmlClavierVisuel` | Clavier visuel — cinéma n'en a pas besoin |
| `Servlet1.java`, `ServletInline.java` | Placeholders (à supprimer) |
| `DashboardGraph*` | Si pas de dashboards cinéma |
| `PageCalendrier` / `Calendrier` | Si pas de calendrier cinéma |
| `PageRechercheGroupe` / `TableauRechercheGroupe` | Si pas de pivot |

---

## Estimation globale

| Tier | Effort |
|---|---|
| Tier 0 — Fondation | 18-24 j |
| Tier 1 — Entités (framework + cinéma) | 18-22 j |
| Tier 2 — Service CRUD | 10-15 j |
| Tier 3 — Composants formulaire | 15-20 j |
| Tier 4 — Pages CRUD | 30-40 j |
| Tier 5 — TableauRecherche | 10-15 j |
| Tier 6 — Contrôleur + Menu | 10-13 j |
| Tier 7 — Widgets minimum | 2-3 j |
| **Total framework seul** | **~113-152 j** |
| + Migration des ~20 JSP cinéma en `.cshtml` | 10-15 j |
| + Tests + intégration Oracle | 10-15 j |
| **TOTAL cinéma** | **~133-182 j** |

Soit :
- **4 à 6 mois** pour un dev senior à temps plein sur le périmètre complet.
- **~4 mois** si on ne porte que le P0 (chemin critique).

---

## Découpage recommandé en 3 lots

### Lot 1 — PoC vertical sur `CinemaFilm` (2-3 semaines)

**Objectif** : prouver que la stack C# peut reproduire un CRUD complet.

**Périmètre** :
- Tier 0 minimum (`ClassMAPTable`, `CGenUtil`, `UtilDB`, `Utilitaire` partiel, `ListeColonneTable`).
- Tier 1 minimum (`ClassEtat`, `ClassMere`, `ClassFille`, `CinemaFilm`).
- Tier 2 partiel (`UserEJB` simplifié, sans permissions fines).
- Tier 3 complet (`Champ`, `Liste`, `Formulaire`).
- Tier 4 : **uniquement** `PageRecherche` + `PageInsert` + `PageConsulte`.
- Tier 5 : `TableauRecherche` basique (sans filtre JS).
- Tier 6 : login + layout + 1 handler save.
- **3 pages `.cshtml`** : `FilmListe`, `FilmSaisie`, `FilmFiche`.

**Livrable** : module Film qui fonctionne bout en bout.

### Lot 2 — Extension aux pages réservation (mois 2)

**Périmètre** :
- `PageInsertMultiple` + `PageUpdateMultiple`.
- `TableauRecherche` complet.
- `PageUpdate`.
- Entités cinéma restantes.
- Pages `reservation-liste`, `reservation-saisie`, `reservation-fiche`, `reservation-det`.

### Lot 3 — Finitions (mois 3)

**Périmètre** :
- Widgets avancés (`ApjSplitView`, `Alert` évolué).
- Paiement, remises, factures.
- Nettoyage, tests de non-régression, documentation.

**Si le PoC (Lot 1) échoue** (perf, sécurité, temps) → **abandon** ou retour à la solution API.

---

## Résumé ultra-court

| Question | Réponse |
|---|---|
| Combien de fichiers à porter ? | **~50-60 fichiers** (20 framework + 25 entités + 15-20 `.cshtml`) |
| Effort réel cinéma | **4-6 mois** pour un dev senior à temps plein |
| Tier bloquant | **Tier 0** (`ClassMAPTable`, `CGenUtil`, `UtilDB`, `Utilitaire`) = 18-24 j |
| Plus gros morceau | **TableauRecherche** (~15 j) et **PageInsertMultiple** (~10 j) |
| Ce qu'on peut zapper | Dashboards, Calendrier, PageUpload, PageRechercheGroupe, IA |
| Fichier le plus piège | `Utilitaire.java` (~3000 lignes) — n'en porter que 40-60 méthodes |
| Étape 0 obligatoire | **PoC sur 1 entité, 2-3 semaines, avant tout engagement** |