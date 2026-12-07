package main;

import bean.AdminGen;
import bean.CGenUtil;
import bean.ClassFille;
import cinema.CinemaDetailProgramme;
import cinema.CinemaDetailReservation;
import cinema.CinemaFilm;
import cinema.CinemaPaiement;
import cinema.CinemaProgramme;
import cinema.CinemaReservation;
import cinema.ConstanteCinema;
import cinema.FactureClient;
import cinema.FactureClientDetails;
import utilitaire.ConstanteEtat;
import utilitaire.Utilitaire;

public class Main2 {

    public static void main(String[] args) throws Exception {
        System.out.println("=== LABORATOIRE CINEMA - FRAMEWORK APJ SANS DB ===\n");

        CinemaFilm[] films = creerFilms();
        CinemaProgramme[] programmes = creerProgrammes(films);
        CinemaReservation[] reservations = creerReservations();
        CinemaPaiement[] paiements = creerPaiements();
        FactureClient[] factures = creerFactures();

        analyserFilms(films);
        analyserProgrammes(programmes);
        analyserReservations(reservations);
        analyserPaiements(paiements);
        analyserFactures(factures);

        System.out.println("=== FIN DU SCENARIO CINEMA ===");
    }

    private static CinemaFilm[] creerFilms() throws Exception {
        CinemaFilm[] films = new CinemaFilm[4];
        String[] titres = { "Avatar", "Inception", "Interstellar", "Le Roi Lion" };
        int[] durees = { 162, 148, 169, 118 };

        for (int i = 0; i < films.length; i++) {
            films[i] = new CinemaFilm();
            films[i].setId("CFIL" + (i + 1));
            films[i].setTitre(titres[i]);
            films[i].setRealisateur(i == 0 ? "James Cameron" : "Christopher Nolan");
            films[i].setDuree(durees[i]);
        }
        return films;
    }

    private static CinemaProgramme[] creerProgrammes(CinemaFilm[] films) throws Exception {
        CinemaProgramme[] programmes = new CinemaProgramme[3];
        double[] prix = { 25000, 30000, 22000 };

        for (int i = 0; i < programmes.length; i++) {
            programmes[i] = new CinemaProgramme();
            programmes[i].setId("CPRG" + (i + 1));
            programmes[i].setIdsalle("CSAL" + (i + 1));
            programmes[i].setHeuredebut(i == 0 ? "14:30" : i == 1 ? "18:00" : "20:30");
            programmes[i].setPrix(prix[i]);

            CinemaDetailProgramme[] details = new CinemaDetailProgramme[2];
            for (int j = 0; j < details.length; j++) {
                details[j] = new CinemaDetailProgramme();
                details[j].setId("CDPR" + i + j);
                details[j].setIdprogramme(programmes[i].getId());
                details[j].setIdfilm(films[(i + j) % films.length].getId());
                details[j].setRang(j + 1);
            }
            programmes[i].setFille(details);
        }
        return programmes;
    }

    private static CinemaReservation[] creerReservations() throws Exception {
        CinemaReservation[] reservations = new CinemaReservation[4];
        double[] prixPlaces = { 30000, 27000, 30000, 24000 };

        for (int i = 0; i < reservations.length; i++) {
            reservations[i] = new CinemaReservation();
            reservations[i].setId("CRES" + (i + 1));
            reservations[i].setIdclient("CCLI" + (i + 1));
            reservations[i].setIddetailprogramme("CDPG" + (i % 3 + 1));
            reservations[i].setDatereservation(Utilitaire.dateDuJourSql());
            reservations[i].setIdstatutreservation(i == 3
                    ? ConstanteCinema.STATUTANNULE
                    : i == 2 ? ConstanteCinema.STATUTPAYE : ConstanteCinema.STATUTRESERVE);

            CinemaDetailReservation detail = new CinemaDetailReservation();
            detail.setId("CDR" + (i + 1));
            detail.setIdreservation(reservations[i].getId());
            detail.setIdplace("CPLA" + (i + 1));
            detail.setPrixunitaire(prixPlaces[i]);
            reservations[i].setFille(new CinemaDetailReservation[] { detail });
        }
        return reservations;
    }

    private static CinemaPaiement[] creerPaiements() throws Exception {
        CinemaPaiement[] paiements = new CinemaPaiement[4];
        double[] montants = { 30000, 27000, 54000, 24000 };

        for (int i = 0; i < paiements.length; i++) {
            paiements[i] = new CinemaPaiement();
            paiements[i].setId("CPAY" + (i + 1));
            paiements[i].setIdfacture("FC" + (i + 1));
            paiements[i].setMontant(montants[i]);
            paiements[i].setDaty(Utilitaire.dateDuJourSql());
            paiements[i].setIdmodepaiement(i % 2 == 0 ? "ESPECE" : "CARTE");
        }
        return paiements;
    }

    private static FactureClient[] creerFactures() throws Exception {
        FactureClient[] factures = new FactureClient[3];

        for (int i = 0; i < factures.length; i++) {
            factures[i] = new FactureClient();
            factures[i].setId("FC" + (i + 1));
            factures[i].setIdclient("CCLI" + (i + 1));
            factures[i].setDaty(Utilitaire.dateDuJourSql());
            factures[i].setDesignation("Facture cinema " + (i + 1));
            factures[i].setEtat(ConstanteEtat.getEtatValider());

            FactureClientDetails detail1 = new FactureClientDetails();
            detail1.setId("FCD" + i + "1");
            detail1.setIdfactureclient(factures[i].getId());
            detail1.setQte(1);
            detail1.setPu(25000 + i * 2000);

            FactureClientDetails detail2 = new FactureClientDetails();
            detail2.setId("FCD" + i + "2");
            detail2.setIdfactureclient(factures[i].getId());
            detail2.setQte(i == 0 ? 2 : 1);
            detail2.setPu(30000);

            factures[i].setFille(new FactureClientDetails[] { detail1, detail2 });
        }
        return factures;
    }

    private static void analyserFilms(CinemaFilm[] films) throws Exception {
        System.out.println("[1] Catalogue et durée des films");
        double sommeDurees = AdminGen.calculSommeDouble(films, "duree");
        double moyenneDurees = moyenne(sommeDurees, films.length);

        for (CinemaFilm film : films) {
            String duree = CGenUtil.getValeurFieldByMethod(film, "duree").toString();
            System.out.println("    " + film.getTitre() + " : " + duree + " min");
        }
        System.out.println("    Somme : " + Utilitaire.formaterAr(sommeDurees) + " min");
        System.out.println("    Moyenne : " + Utilitaire.formaterAr(moyenneDurees) + " min\n");
    }

    private static void analyserProgrammes(CinemaProgramme[] programmes) throws Exception {
        System.out.println("[2] Programmes, prix et composition mère-fille");
        double sommePrix = AdminGen.calculSommeDouble(programmes, "prix");
        double moyennePrix = moyenne(sommePrix, programmes.length);

        for (CinemaProgramme programme : programmes) {
            ClassFille[] details = programme.getFille();
            System.out.println("    Programme " + programme.getId()
                    + " | Salle=" + programme.getIdsalle()
                    + " | Heure=" + programme.getHeuredebut()
                    + " | Prix=" + Utilitaire.formaterAr(programme.getPrix())
                    + " | Films=" + (details == null ? 0 : details.length));
        }
        System.out.println("    Somme des prix : " + Utilitaire.formaterAr(sommePrix));
        System.out.println("    Prix moyen : " + Utilitaire.formaterAr(moyennePrix) + "\n");
    }

    private static void analyserReservations(CinemaReservation[] reservations) throws Exception {
        System.out.println("[3] Résultats des réservations");
        double[] montants = new double[reservations.length];

        for (int i = 0; i < reservations.length; i++) {
            CinemaReservation reservation = reservations[i];
            double montant = reservation.getFille() == null
                    ? 0
                    : AdminGen.calculSommeDouble(reservation.getFille(), "prixunitaire");
            montants[i] = montant;

            System.out.println("    " + reservation.getId()
                    + " | Client=" + reservation.getIdclient()
                    + " | Places=" + reservation.getFille().length
                    + " | Montant=" + Utilitaire.formaterAr(montant));
        }

        double somme = 0;
        double maximum = 0;
        for (double montant : montants) {
            somme += montant;
            if (montant > maximum) maximum = montant;
        }

        System.out.println("    CA simulate des reservations : " + Utilitaire.formaterAr(somme));
        System.out.println("    Montant moyen par reservation : " + Utilitaire.formaterAr(moyenne(somme, reservations.length)));
        System.out.println("    Reservation la plus importante : " + Utilitaire.formaterAr(maximum) + "\n");
    }

    private static void analyserPaiements(CinemaPaiement[] paiements) {
        System.out.println("[4] Encaissements");
        CinemaPaiement[][] groupes = groupByMode(paiements);

        double totalEspece = AdminGen.calculSommeDouble(groupes[0], "montant");
        double totalCarte = AdminGen.calculSommeDouble(groupes[1], "montant");
        double total = AdminGen.calculSommeDouble(paiements, "montant");

        System.out.println("    Espece : " + Utilitaire.formaterAr(totalEspece));
        System.out.println("    Carte : " + Utilitaire.formaterAr(totalCarte));
        System.out.println("    Total encaisse : " + Utilitaire.formaterAr(total));
        System.out.println("    Ticket moyen : " + Utilitaire.formaterAr(moyenne(total, paiements.length)) + "\n");
    }

    private static void analyserFactures(FactureClient[] factures) {
        System.out.println("[5] Facturation mère-fille");
        double grandTotal = 0;

        for (FactureClient facture : factures) {
            double totalLignes = AdminGen.calculSommeDouble(facture.getFille(), "pu");
            grandTotal += totalLignes;

            double[] totaux = AdminGen.calculSommeDouble(facture.getFille(),
                    new String[] { "pu", "qte" });

            System.out.println("    " + facture.getId()
                    + " | " + facture.getDesignation()
                    + " | Prix-unitaires=" + Utilitaire.formaterAr(totaux[0])
                    + " | Quantite=" + Utilitaire.formaterAr(totaux[1])
                    + " | Total=" + Utilitaire.formaterAr(totalLignes));
        }

        System.out.println("    Valeur totale des lignes : " + Utilitaire.formaterAr(grandTotal));
        System.out.println("    Panier moyen estime : " + Utilitaire.formaterAr(moyenne(grandTotal, factures.length)));
    }

    private static CinemaPaiement[][] groupByMode(CinemaPaiement[] paiements) {
        java.util.List<CinemaPaiement> espece = new java.util.ArrayList<CinemaPaiement>();
        java.util.List<CinemaPaiement> carte = new java.util.ArrayList<CinemaPaiement>();

        for (CinemaPaiement paiement : paiements) {
            if ("ESPECE".equals(paiement.getIdmodepaiement())) {
                espece.add(paiement);
            } else {
                carte.add(paiement);
            }
        }
        return new CinemaPaiement[][] {
                espece.toArray(new CinemaPaiement[espece.size()]),
                carte.toArray(new CinemaPaiement[carte.size()])
        };
    }

    private static double moyenne(double somme, int nombre) {
        return nombre == 0 ? 0 : Math.round(somme / nombre * 100.0) / 100.0;
    }
}
