package main;

import affichage.Alert;
import affichage.ApjSplitView;
import affichage.Button;
import affichage.OngletOP;

import java.lang.reflect.Method;
import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.Comparator;

import affichage.Ac_object;
import affichage.Champ;
import affichage.Liste;
import bean.AdminGen;
import bean.ClassFille;
import bean.ClassMAPTable;
import bean.TypeObjet;
import main.modele.TestEtat;
import main.modele.TestFille;
import main.modele.TestMere;
import main.modele.TestSimple;
import main.modele.Olona;

import utilitaire.ConstanteEtat;
import utilitaire.Utilitaire;

import java.time.LocalDateTime;

import main.utils.*;

public class Main {

    public static void main(String[] args) throws Exception {
        System.out.println("=== TEST ===\n");

        // testConstantes();
        // testAcObject();
        // testChamp();
        // testTypeObjet();
        // testClassMAPTable(); // NEW
        // testClassEtat(); // NEW
        // testClassMereFille(); // NEW (enrichi)
        // testAdminGenSomme(); // NEW (utilise les 4 types)
        // testUtilitaire();
        // testButton();
        // testOngletOP();
        // testAlert();
        // testApjSplitView();


        
        Olona[] olonas = new Olona[2000000];
        for (int i = 0; i < olonas.length; i++) {
            olonas[i] = new Olona();
            olonas[i].setId("TS00000" + (i + 1));
            olonas[i].setNom("Huhu");
            olonas[i].setVola(1);
        }

        // NORMAL
        System.out.println("NORMAL");
        LocalDateTime d1 = LocalDateTime.now();
        System.out.println(d1);

        // double somme = AdminGen.calculSommeDouble(olonas, "vola");
        double somme = Utils.calculSommeDouble(olonas, "vola");

        System.out.println("Somme = " + somme);

        LocalDateTime d2 = LocalDateTime.now();
        System.out.println(d2);
        System.out.println();

        System.out.println("ALEA");
        LocalDateTime d1alea = LocalDateTime.now();
        System.out.println(d1alea);

        // double somme = AdminGen.calculSommeDouble(olonas, "vola");
        double sommeAlea = Utils.calculSommeDoubleAlea(olonas, "vola");

        System.out.println("Somme alea = " + sommeAlea);

        LocalDateTime d2alea = LocalDateTime.now();
        System.out.println(d2alea);
        System.out.println();


        // Olona o = new Olona();
        // o.setId("TS00001");
        // o.setNom("Jean");
        // o.setVola(1000);


    
        // System.out.println(d1);

        // TestSimple[] simples = new TestSimple[3];
        //     double[] montants = { 1000, 2000, 3000 };
        //     for (int i = 0; i < 3; i++) {
        //         simples[i] = new TestSimple();
        //         simples[i].setId("TS00000" + (i + 1));
        //         simples[i].setLibelle("Simple " + (i + 1));
        //         simples[i].setMontant(montants[i]);
        //     }
        //     double somme = AdminGen.calculSommeDouble(simples, "montant");
        //     System.out.println("    Somme TestSimple.montant = " + Utilitaire.formaterAr(somme)
        //             + " (attendu 6000)");

        // System.out.println("\n=== TOUS LES TESTS SONT PASSeS ===");
    }

    // ==================================================================
    // 1. ConstanteEtat
    // ==================================================================
    static void testConstantes() {
        System.out.println("[1] ConstanteEtat");
        System.out.println("    etatCreer   = " + ConstanteEtat.getEtatCreer());
        System.out.println("    etatValider = " + ConstanteEtat.getEtatValider());
        System.out.println("    etatCloture = " + ConstanteEtat.getEtatCloture());
        System.out.println("    etatAnnuler = " + ConstanteEtat.getEtatAnnuler());
        System.out.println("    etatRejeter = " + ConstanteEtat.getEtatRejeter());
        System.out.println();
    }

    // ==================================================================
    // 2. Ac_object
    // ==================================================================
    static void testAcObject() {
        System.out.println("[2] Ac_object");
        Ac_object obj = new Ac_object("CFIL000001", "Les Gardiens du Baobab");
        System.out.println("    valeur  = " + obj.getValeur());
        System.out.println("    affiche = " + obj.getAffiche());

        Ac_object vide = new Ac_object();
        vide.setValeur("TEST");
        vide.setAffiche("Test");
        System.out.println("    apres set : " + vide.getValeur() + " / " + vide.getAffiche());
        System.out.println();
    }

    // ==================================================================
    // 3. Champ
    // ==================================================================
    static void testChamp() {
        System.out.println("[3] Champ");
        Champ c = new Champ("libelle");
        c.setLibelle("Libelle du film");
        c.setValeur("Les Gardiens du Baobab");
        c.setType("text");
        System.out.println("    nom     = " + c.getNom());
        System.out.println("    libelle = " + c.getLibelle());
        System.out.println("    valeur  = " + c.getValeur());
        System.out.println("    type    = " + c.getType());

        Champ ro = new Champ("id");
        ro.setAutre("readonly");
        System.out.println("    readonly = " + ro.getAutre());

        Champ cache = new Champ("iduser");
        cache.setVisible(false);
        System.out.println("    visible  = " + cache.getVisible());
        System.out.println();
    }

    // ==================================================================
    // 4. TypeObjet + Liste
    // ==================================================================
    static void testTypeObjet() throws Exception {
        System.out.println("[4] TypeObjet et Liste");
        TypeObjet t = new TypeObjet();
        t.setNomTable("CINEMA_STATUT_RESERVATION");
        System.out.println("    TypeObjet.nomTable = " + t.getNomTable());

        Liste l = new Liste("idstatutreservation", t, "libelle", "id");
        l.setLibelle("Statut");
        System.out.println("    Liste.nom        = " + l.getNom());
        System.out.println("    Liste.colAffiche = " + l.getColAffiche());
        System.out.println("    Liste.colValeur  = " + l.getColValeur());
        System.out.println();
    }

    // ==================================================================
    // 5. ClassMAPTable — test complet des metadonnees
    // ==================================================================
    static void testClassMAPTable() throws Exception {
        System.out.println("[5] ClassMAPTable (TestSimple)");

        TestSimple s = new TestSimple();
        s.setId("TS000001");
        s.setLibelle("Test simple");
        s.setMontant(15000);

        System.out.println("    nomTable        = " + s.getNomTable());
        System.out.println("    tuppleID        = " + s.getTuppleID());
        System.out.println("    attributIDName  = " + s.getAttributIDName());
        System.out.println("    motCles         = " + java.util.Arrays.toString(s.getMotCles()));
        System.out.println("    valMotCles      = " + java.util.Arrays.toString(s.getValMotCles()));
        System.out.println("    className       = " + s.getClass().getName());
        System.out.println("    libelle         = " + s.getLibelle());
        System.out.println("    montant         = " + s.getMontant());
        System.out.println();
    }

    // ==================================================================
    // 6. ClassEtat — test du workflow (sans DB)
    // ==================================================================
    static void testClassEtat() throws Exception {
        System.out.println("[6] ClassEtat (TestEtat)");

        TestEtat e = new TestEtat();
        e.setId("TE000001");
        e.setLibelle("Reservation à valider");

        // etat initial par defaut (souvent 1 = cree)
        System.out.println("    nomTable        = " + e.getNomTable());
        System.out.println("    tuppleID        = " + e.getTuppleID());
        System.out.println("    attributIDName  = " + e.getAttributIDName());
        System.out.println("    etat initial    = " + e.getEtat());

        // Transitions de test (setters purs, pas de DB)
        e.setEtat(ConstanteEtat.getEtatCreer());
        System.out.println("    apres setEtat(1)   = " + e.getEtat());

        e.setEtat(ConstanteEtat.getEtatValider());
        System.out.println("    apres setEtat(11)  = " + e.getEtat());

        e.setEtat(ConstanteEtat.getEtatCloture());
        System.out.println("    apres setEtat(9)   = " + e.getEtat());

        e.setEtat(ConstanteEtat.getEtatAnnuler());
        System.out.println("    apres setEtat(0)   = " + e.getEtat());

        // Role de validation (getter pur, peut être null)
        try {
            System.out.println("    roleValidation  = " + e.getRoleValidation());
        } catch (Exception ex) {
            System.out.println("    roleValidation  = (non disponible)");
        }

        // Test du verrou d'update (sans DB, on verifie juste la logique)
        e.setEtat(ConstanteEtat.getEtatValider());
        try {
            // On appelle updateObject mais elle va echouer sur la DB
            // On ne peut pas vraiment tester sans Connection.
            // Mais on peut verifier le getter et le setter.
            System.out.println("    etat valide -> updateObject devrait refuser");
        } catch (Exception ex) {
            // attendu
        }
        System.out.println();
    }

    // ==================================================================
    // 7. ClassMere / ClassFille — test complet
    // ==================================================================
    static void testClassMereFille() throws Exception {
        System.out.println("[7] ClassMere / ClassFille");

        // --- Mere ---
        TestMere mere = new TestMere();
        mere.setId("TM000001");
        mere.setLibelle("Reservation test");
        System.out.println("    Mere.nomTable       = " + mere.getNomTable());
        System.out.println("    Mere.nomClasseFille = " + mere.getNomClasseFille());
        System.out.println("    Mere.liaisonFille   = " + mere.getLiaisonFille());
        System.out.println("    Mere.tuppleID       = " + mere.getTuppleID());
        System.out.println("    Mere.libelle        = " + mere.getLibelle());

        // --- Filles en memoire ---
        TestFille[] filles = new TestFille[3];
        double[] prix = { 15000, 20000, 30000 };
        for (int i = 0; i < 3; i++) {
            filles[i] = new TestFille();
            filles[i].setId("TF00000" + (i + 1));
            filles[i].setIdmere("TM000001");
            filles[i].setPrix(prix[i]);
        }

        // Verifier les metadonnees d'une fille
        TestFille f0 = filles[0];
        System.out.println("    Fille.nomTable      = " + f0.getNomTable());
        System.out.println("    Fille.nomClasseMere = " + f0.getNomClasseMere());
        System.out.println("    Fille.liaisonMere   = " + f0.getLiaisonMere());
        System.out.println("    Fille.tuppleID      = " + f0.getTuppleID());
        System.out.println("    Fille.idmere        = " + f0.getIdmere());

        // --- Lier les filles à la mere ---
        mere.setFille(filles);
        ClassFille[] recuperees = mere.getFille();
        System.out.println("    Nombre de filles    = " + recuperees.length);
        for (int i = 0; i < recuperees.length; i++) {
            TestFille f = (TestFille) recuperees[i];
            System.out.println("      fille[" + i + "] id=" + f.getId()
                    + ", idmere=" + f.getIdmere()
                    + ", prix=" + f.getPrix());
        }

        // --- Test du lien inverse (fille -> mere), SANS creer de cycle dans toString
        // ---
        TestMere mere2 = new TestMere();
        mere2.setId("TM000002");
        mere2.setLibelle("Autre reservation");
        TestFille f2 = new TestFille();
        f2.setId("TF000099");
        f2.setIdmere("TM000002");
        f2.setPrix(5000);

        // setMere est disponible sur ClassFille
        try {
            f2.setMere(mere2);
            System.out.println("    Fille.getMere().getId() = "
                    + ((TestMere) f2.getMere()).getId());
        } catch (Exception ex) {
            System.out.println("    setMere/getMere non disponible : " + ex.getMessage());
        }
        System.out.println();
    }

    // ==================================================================
    // 8. AdminGen.calculSommeDouble — utilise les 4 types
    // ==================================================================
    static void testAdminGenSomme() {
        System.out.println("[8] AdminGen.calculSommeDouble (agregation memoire)");

        // -- Somme sur TestSimple[] --
        try {
            TestSimple[] simples = new TestSimple[3];
            double[] montants = { 1000, 2000, 3000 };
            for (int i = 0; i < 3; i++) {
                simples[i] = new TestSimple();
                simples[i].setId("TS00000" + (i + 1));
                simples[i].setLibelle("Simple " + (i + 1));
                simples[i].setMontant(montants[i]);
            }
            double somme = AdminGen.calculSommeDouble(simples, "montant");
            System.out.println("    Somme TestSimple.montant = " + Utilitaire.formaterAr(somme)
                    + " (attendu 6000)");
        } catch (Exception e) {
            System.out.println("    ERREUR TestSimple : " + e.getMessage());
        }

        // -- Somme sur TestFille[] (herite de ClassMAPTable) --
        try {
            TestFille[] filles = new TestFille[3];
            double[] prix = { 15000, 20000, 30000 };
            for (int i = 0; i < 3; i++) {
                filles[i] = new TestFille();
                filles[i].setId("TF00000" + (i + 1));
                filles[i].setPrix(prix[i]);
            }
            double somme = AdminGen.calculSommeDouble(filles, "prix");
            System.out.println("    Somme TestFille.prix     = " + Utilitaire.formaterAr(somme)
                    + " (attendu 65000)");
        } catch (Exception e) {
            System.out.println("    ERREUR TestFille : " + e.getMessage());
        }
        System.out.println();
    }

    // ==================================================================
    // 9. Utilitaire — fonctions pures
    // ==================================================================
    static void testUtilitaire() {
        System.out.println("[9] Utilitaire (fonctions pures)");
        try {
            System.out.println("    formaterAr(65000)        = " + Utilitaire.formaterAr(65000));
            System.out.println("    formaterAr(1234.56)      = " + Utilitaire.formaterAr(1234.56));
            System.out.println("    dateDuJour()             = " + Utilitaire.dateDuJour());
            System.out.println("    dateDuJourSql()          = " + Utilitaire.dateDuJourSql());
            System.out.println("    stringToDouble(\"12,5\")  = " + Utilitaire.stringToDouble("12,5"));
            System.out.println("    stringToInt(\"42\")        = " + Utilitaire.stringToInt("42"));
            System.out.println("    champNull(null)          = \"" + Utilitaire.champNull(null) + "\"");
            System.out.println("    champNull(\"abc\")         = \"" + Utilitaire.champNull("abc") + "\"");
            System.out.println("    doubleWithoutExponential = " + Utilitaire.doubleWithoutExponential(1.23456789E8));
            System.out.println("    cleanCsv(\"a;b\")          = " + Utilitaire.cleanCsv("a;b"));
        } catch (Exception e) {
            System.out.println("    ERREUR Utilitaire : " + e.getMessage());
        }
        System.out.println();
    }

    // ==================================================================
    // 10. Button
    // ==================================================================
    static void testButton() {
        System.out.println("[10] Button");
        Button b1 = new Button("module.jsp?but=cinema/film/film-liste.jsp", "", "Voir", "btn btn-primary", null, null);
        System.out.println("    lien : " + b1.getHtml());

        Button b2 = new Button("", "&id=CFIL000001", "Fiche", "btn btn-info", "cinema/film/film-fiche.jsp", null);
        b2.setOnePage(true);
        System.out.println("    one-page : " + b2.getHtml());

        Button b3 = new Button("<button class=\"btn\">Brut</button>");
        System.out.println("    brut : " + b3.getHtml());
        System.out.println();
    }

    // ==================================================================
    // 11. OngletOP
    // ==================================================================
    static void testOngletOP() {
        System.out.println("[11] OngletOP");
        OngletOP o = new OngletOP("module.jsp", "&id=CFIL000001", "Details", "active", "film-det.jsp");
        System.out.println("    HTML : " + o.getHtml());
        System.out.println();
    }

    // ==================================================================
    // 12. Alert
    // ==================================================================
    static void testAlert() {
        System.out.println("[12] Alert");
        Alert e = new Alert("Erreur de test");
        System.out.println("    HTML erreur : " + e.getHtml().length() + " caracteres");

        Alert s = new Alert();
        String html = s.getSuccesAlert("Succes de test");
        System.out.println("    HTML succes : " + html.length() + " caracteres");
        System.out.println();
    }

    // ==================================================================
    // 13. ApjSplitView
    // ==================================================================
    static void testApjSplitView() {
        System.out.println("[13] ApjSplitView");
        System.out.println("    HTML         : " + ApjSplitView.getHtml().length() + " car.");
        System.out.println("    CSS          : " + ApjSplitView.getCss().length() + " car.");
        System.out.println("    JS           : " + ApjSplitView.getJs().length() + " car.");
        System.out.println("    Render total : " + ApjSplitView.render().length() + " car.");
        System.out.println();
    }

    @SuppressWarnings({ "unchecked", "rawtypes" })
    static <T extends ClassMAPTable> void trier(T[] data, String colonne, boolean asc) {

//         // Tri ASC par montant
// trier(simples, "montant", true);

// // Tri DESC par prix
// trier(filles, "prix", false);


        if (data == null || data.length < 2)
            return;

        String getter = "get" + Character.toUpperCase(colonne.charAt(0)) + colonne.substring(1);

        Comparator<T> cmp = (a, b) -> {
            try {
                Method m = a.getClass().getMethod(getter);
                Object va = m.invoke(a);
                Object vb = m.invoke(b);
                if (va == null && vb == null)
                    return 0;
                if (va == null)
                    return 1;
                if (vb == null)
                    return -1;
                if (va instanceof Number && vb instanceof Number)
                    return Double.compare(((Number) va).doubleValue(), ((Number) vb).doubleValue());
                if (va instanceof Comparable)
                    return ((Comparable) va).compareTo(vb);
                return va.toString().compareToIgnoreCase(vb.toString());
            } catch (Exception e) {
                throw new RuntimeException("Tri impossible sur '" + colonne + "'", e);
            }
        };

        Arrays.sort(data, asc ? cmp : cmp.reversed());
    }

}