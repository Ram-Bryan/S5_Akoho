OUi pour B
Tu peux modifeir les html du frameowkr.
MAintenant fait les modifs
Objective
Make the Akoho Cinema C# Razor port match the Java JSP/EJB application: mirror Java architecture (UserEJB/UserEJBBean, module.jsp dispatcher), remove C#-only helpers, align HTML/CSS, implement autocomplete, and keep DB/validation behavior identical.
Requirements
"Dans le projet je ne veux rien d'autre que les classes existantes java mais traduis en C#"; remove CinemaRequest, JavaRoute, TranslateJavaReturnUrl; no new helpers in ApjCore for the 54-page refactor.
Add a UserEJB/UserEJBBean layer; result must be "comme le java sans truc extra".
Convert all 54/56 pages so Module.cshtml truly includes the target page; remove hidden ?but= middleware from Program.cs.
Rewrite pages to use Request.Query/Request.Form directly, not CinemaRequest.
Keep validation methods in the framework.
Preserve Java ?but=<path>.jsp URLs and blue sidebar/"colpr"/MenuDynamique.
User approved: UserEJB option B (cinema subset + ActionRole, CreateObject, ValiderObject) and modifying framework HTML (ApjCore.Affichage).
Implement autocomplete.
Decisions
Remove TransactionContext.cs; keep createObjectMultiple (exists in Java) but remove internal BeginTransaction; transaction stays in commitOFF/valider/annuler.
Remove C#-only ClassMere.updateObjectMultiple/deleteObjectMultiple (unused, not in Java ClassMere).
Module.cshtml becomes the real dispatcher (but → partial), route /module.jsp to preserve Java URLs; pages become partials + optional thin wrappers.
Port UserEJB/UserEJBBean cinema subset + ActionRole, CreateObject, UpdateObject, ValiderObject.
Align ApjCore.Affichage (Champ.cs, Formulaire.cs, Page*.cs) with Java HTML; copy Java CSS/JS into dotnet/war/wwwroot.
Use a default MapUtilisateur (id "0", rang ≥ 6/9) since no login exists, preserving current behavior.
CinemaRequest to be replaced with direct Request.Query/Request.Form and a small dictionary built inline for Page/PageInsert/PageConsulte constructors.
Autocomplete: port champautocomplete.js + AJAX endpoint + ClientLib (CLIENTLIB).
Work State
Completed
Step 1 done and build green:
Deleted docs/framework/csharp/NET/src/ApjCore/Utilities/TransactionContext.cs.
Removed TransactionContext usage from UtilDB.CreateCommand.
Reworked ClassMere.createObjectMultiple to match Java; added createObjectFilleMultiple; removed updateObjectMultiple/deleteObjectMultiple.
Prior commit f108eb0 aligned reservation mother/child insert, validation, delete FK behavior; cleaned test rows; server was on :5180.
Investigated Java/C# architecture and confirmed:
Cinema JSPs are fragments (0/53 contain <html>), so partial conversion is correct.
Request.Path rewrite is a forward, not a jsp:include.
Java UserEJBBean is 4153 lines with non-cinema deps; cinema-used methods identified.
Active
Step 2: port UserEJB subset, ActionRole, CreateObject, UpdateObject, ValiderObject into dotnet/ejb/User/.
Planned method set: getUser, createObject (+connection), updateObject (+connection), updateObjectSimple, validerObject (+connection), validerObjectMultiple, validerObjectTous, rejeterObject, cloturerObject, payerObject, deleteObject (+connection), deleteObjectMultiple, deleteObjetFille, createObjectMultiple variants, updateObjectMultiple variants, createObjectFilleMultiple, annulerObject, annulerVisa, finaliser, insertMereLierFilles, dupliquerObject, changeState, createTypeObjetMultiple, createTypeObjet.
Blocked
UserEJBBean dependencies HistoriqueEJBClient, CNAPSUser, utilisateur.UserMenu, Configuration are absent; createUtilisateurs/ajouterMenuUtilisateur cannot be faithfully ported without them (skip; not used by C# handlers).
ClassMere lacks Java deleteFille/dupliquer; implement logic inside UserEJBBean or add minimal ports.
apresTarif.jsp/apresMultiple.jsp have Java cases not yet in C# (e.g. dupliquer, insertMereLierFille, insertMenu, insertUser, insertTypeObjet, rejeter, validerTous, updateMvt, validerMvt).
Next Move
Create dotnet/ejb/User/ActionRole.cs, CreateObject.cs, UpdateObject.cs, ValiderObject.cs, UserEJB.cs, UserEJBBean.cs using existing C# ClassMAPTable/ClassEtat/CGenUtil APIs.
Build and fix; then rewrite apresTarif.cshtml/apresMultiple.cshtml to call u.* and use /module.jsp?but=... return URLs.
Convert 56 pages: remove @page, add Module.cshtml resolver for but → Pages/Cinema/*.cshtml; replace all CinemaRequest usages.
Align ApjCore.Affichage HTML, copy Java CSS/JS into wwwroot, update layout.
Implement autocomplete (champautocomplete.js, AJAX endpoint, ClientLib).
Build, deploy, test DB flows (reservation, validation, delete, facture/paiement).
Relevant Files
dotnet/ejb/User/: new UserEJB/UserEJBBean/ActionRole/CreateObject/UpdateObject/ValiderObject to create.
dotnet/war/Pages/Cinema/: 56 pages to convert to partials; apresTarif.cshtml, apresMultiple.cshtml first.
dotnet/war/Program.cs: remove ?but= middleware; keep Oracle/antiforgery bootstrap.
dotnet/war/CinemaRequest.cs: delete after page rewrites.
dotnet/war/Pages/Module.cshtml: new dispatcher equivalent of module.jsp.
dotnet/war/Pages/_Layout.cshtml: reuse/adapt skeleton, CSS/JS links.
docs/framework/csharp/NET/src/ApjCore/Entities/ClassMere.cs: already updated to Java behavior.
docs/framework/csharp/NET/src/ApjCore/Utilities/UtilDB.cs: already cleaned of TransactionContext.
docs/framework/csharp/NET/src/ApjCore/Affichage/Champ.cs, Formulaire.cs, Page.cs, PageInsert.cs, PageConsulte.cs: HTML alignment.
arbiochem-war/web/pages/module.jsp: authoritative dispatcher (<jsp:include page="<%=but%>"/>).
arbiochem-ejb/src/java/user/UserEJBBean.java: source for subset port (4153 lines).
arbiochem-ejb/src/java/user/CreateObject.java, UpdateObject.java, ValiderObject.java: direct ports.
docs/framework/apj-core2/utilisateur/ActionRole.java: port for authorization.
arbiochem-war/web/apjplugins/champautocomplete.js: autocomplete JS to port.
arbiochem-war/web/pages/elements/css.jsp: Java CSS include list.
Important Context
ClassMere.createObjectMultiple now faithfully calls base.createObject + createObjectFilleMultiple; build succeeds.
ActiveTransactions in UtilDB remains the transaction mechanism; commitOFF/valider/annuler mimic JDBC.
OraclePlaceholderCommand converts ? → :0 and must stay.
C# ClassEtat has validerObject, cloturerObject, payerObject, annulerObject, annulerVisa; lacks Java viser, annuler, annulerValidation.
C# ClassMAPTable has getById, dupliquer, setValChamp, getValInsert, deleteToTableWithHisto, insertToTableWithHisto, updateToTableWithHisto.
C# MapUtilisateur has refuser, rang, loginuser, idrole, adruser, getTuppleID(); no MapUtilisateurServiceDirection.
Java CreateObject sets etat=1/iduser for ClassEtat, then o.createObject; ValiderObject checks ActionRole.estAutorise and validates.
Java cinema pages don't set isHierarchique/roleValidation, so simple validation path matches.
Java module.jsp sets lien = "module.jsp"; links use module.jsp?but=....
Java CSS is project-level (bootstrap, dist/css, assets/css), not framework.
apresTarif.jsp uses JS document.location.replace("<lien>?but=<bute>..."); C# currently uses Response.Redirect.
Build: dotnet build dotnet/Akoho.Cinema.sln -v q; deploy: nohup ./deploy.sh deploy > /tmp/opencode/cinema-deploy.log 2>&1 &; server :5180 (pid may have changed).
Oracle: localhost:1521, service EE.oracle.docker, user akoho/Akoho123; probe /tmp/opencode/oraprobe.
Git branch dotnet, HEAD f108eb0; current framework edits uncommitted; dotnet/publish/* modified.
Live DB has CRES_CLIENT_AKOHO_FK; cinema_paiement/FACTURECLIENT/FACTURECLIENTDETAILS exist via migr1.sql but absent from dotnet/sql/data/ddl.sql.
I'll continue with Step 2: porting the UserEJB layer. Let me first verify the current state.

































REste a faire:



Le build complet actuel passe. Le principal reste maintenant la validation fonctionnelle et les écarts de parité du dispatcher, de l’autocomplete et des assets; je te résume l’état sans toucher aux fichiers.

Voici ce qu’il reste à faire, sans modification de fichiers.

Déjà en place

CinemaRequest n’est plus référencé et le middleware ?but= a été retiré de Program.cs.
Module.cshtml existe et inclut les vues Razor selon but.
La couche UserEJB et ses helpers sont présents; les handlers apresTarif et apresMultiple délèguent l’essentiel du CRUD au service.
Le build complet réussit. Il reste 19 avertissements, mais aucune erreur.
Reste à faire

Terminer le dispatcher : apresSalleVisuelle.cshtml conserve encore @page, contrairement aux fragments prévus. Il faut vérifier que toutes les routes JSP, y compris les sous-vues, sont correctement incluses via Module.cshtml.
Tester les opérations avec Oracle : le build ne confirme pas que création, mise à jour, suppression, validation et relation mère-fille fonctionnent à l’exécution. CinemaTest.cshtml teste actuellement directement les modèles, pas le parcours UserEJB.
Implémenter l’autocomplete Java : le port C# de ClientLib est absent et il n’y a ni script champautocomplete.js ni endpoint AJAX, alors que certaines pages configurent setPageAppelComplete.
Aligner le rendu avec Java : _Layout.cshtml et site.css utilisent encore un layout/CSS C# spécifique; les scripts et styles Java ne sont pas portés. Le site.js actuel est essentiellement vide.
Comparer les pages une à une : il y a 53 JSP de cinéma et 56 fichiers Razor, dont les handlers et CinemaTest. Le compte est cohérent, mais il reste à vérifier le mapping exact des URLs et le contenu de chaque fragment.
Donc, le service EJB et la compilation sont en place, mais la parité complète n’est pas encore vérifiée : l’autocomplete, le rendu Java et les tests Oracle de bout en bout restent à faire.
