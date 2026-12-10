using ApjCore.Bean;
using System.Data.Common;

namespace cinema;

public sealed class CinemaReservation : ClassMere
{
    public CinemaReservation()
    {
        setNomTable("cinema_reservation");
        setNomClasseFille(typeof(CinemaDetailReservation).FullName);
        setLiaisonFille("idreservation");
    }
    public string id { get; set; }
    public string idclient { get; set; }
    public string iddetailprogramme { get; set; }
    public DateTime? datereservation { get; set; }
    public string idstatutreservation { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CRES", "getseq_cinema_reservation");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "idclient", "iddetailprogramme", "datereservation" };
    public override string[] getValMotCles() => new[] { "idclient", "iddetailprogramme", "datereservation" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdclient() => idclient;
    public void setIdclient(string idclient) => this.idclient = idclient;
    public string getIddetailprogramme() => iddetailprogramme;
    public void setIddetailprogramme(string iddetailprogramme) => this.iddetailprogramme = iddetailprogramme;
    public string getIdDetailProgramme() => iddetailprogramme;
    public void setIdDetailProgramme(string iddetailprogramme) => this.iddetailprogramme = iddetailprogramme;
    public DateTime? getDatereservation() => datereservation;
    public void setDatereservation(DateTime? datereservation) => this.datereservation = datereservation;
    public string getIdstatutreservation() => idstatutreservation;
    public void setIdstatutreservation(string idstatutreservation) => this.idstatutreservation = idstatutreservation;

    public override ClassMAPTable createObject(string refUser, DbConnection c)
    {
        // La date est utilisée avant le controler() de ClassMere : sans ce garde-fou
        // une date absente provoquerait « Nullable object must have a value ».
        if (getDatereservation() == null) throw new Exception("Date de réservation obligatoire");
        if (string.IsNullOrWhiteSpace(getIdstatutreservation())) setIdstatutreservation(ConstanteCinema.STATUTRESERVE);
        ClassFille[] filles = getFille();
        if (filles != null)
        {
            foreach (CinemaDetailReservation d in filles.Cast<CinemaDetailReservation>())
            {
                if (string.IsNullOrWhiteSpace(d.getIdplace())) continue;
                if (!CinemaPlace.estDisponible(d.getIdplace(), getIddetailprogramme(), getId(), c))
                    throw new Exception("La place " + d.getIdplace() + " n'est plus disponible pour ce film programmé");
                d.setPrixunitaire(CinemaDetailReservation.getPrixUnitaire(getIddetailprogramme(), d.getIdplace(), getDatereservation().Value, c));
            }
        }

        calculerRemise(c);
        ClassMAPTable result = base.createObject(refUser, c);

        CinemaHistoriqueStatutReservation hist = new CinemaHistoriqueStatutReservation();
        hist.setIdreservation(getId());
        hist.setIdstatutreservation(getIdstatutreservation());
        hist.setDatehist(ApjCore.Utilitaire.Utilitaire.dateDuJourSql());
        hist.construirePK(c);
        hist.insertToTableWithHisto(refUser, c);
        return result;
    }

    public void changerStatut(string nouvelIdStatut, string refUser, DbConnection c)
    {
        if (string.IsNullOrWhiteSpace(nouvelIdStatut)) throw new Exception("Nouveau statut requis");
        string ancienIdStatut = getIdstatutreservation();
        if (nouvelIdStatut == ancienIdStatut) return;
        if (ConstanteCinema.STATUTANNULE == ancienIdStatut || ConstanteCinema.STATUTEXPIRE == ancienIdStatut)
            throw new Exception("Impossible de changer le statut d'une réservation déjà " + ancienIdStatut);
        if (!ConstanteCinema.STATUTRESERVE.Equals(ancienIdStatut, StringComparison.Ordinal))
            throw new Exception("Transition non autorisée depuis " + ancienIdStatut + " vers " + nouvelIdStatut);

        setIdstatutreservation(nouvelIdStatut);
        updateToTableWithHisto(refUser, c);

        CinemaHistoriqueStatutReservation hist = new CinemaHistoriqueStatutReservation();
        hist.setIdreservation(getId());
        hist.setIdstatutreservation(nouvelIdStatut);
        hist.setDatehist(ApjCore.Utilitaire.Utilitaire.dateDuJourSql());
        hist.construirePK(c);
        hist.insertToTableWithHisto(refUser, c);
    }

    public override void controlerDelete(DbConnection c)
    {
        if (!string.IsNullOrEmpty(getIdstatutreservation())
            && !ConstanteCinema.STATUTRESERVE.Equals(getIdstatutreservation(), StringComparison.Ordinal))
            throw new Exception("Impossible de supprimer une réservation dont le statut n'est plus 'reserve'. Annulez-la à la place.");
    }

    public override void controler(DbConnection c)
    {
        if (string.IsNullOrWhiteSpace(getIdclient())) throw new Exception("Client obligatoire");
        if (string.IsNullOrWhiteSpace(getIddetailprogramme())) throw new Exception("Film programmé obligatoire");
        if (getDatereservation() == null) throw new Exception("Date de réservation obligatoire");
    }

    public void calculerRemise(DbConnection c)
    {
        ClassFille[] filles = getFille();
        if (filles == null || filles.Length == 0) return;
        string[] cats = new string[filles.Length];
        for (int i = 0; i < filles.Length; i++)
        {
            string idPlace = ((CinemaDetailReservation)filles[i]).getIdplace();
            cats[i] = string.IsNullOrWhiteSpace(idPlace) ? null : CinemaDetailReservation.getCategorieDeLaPlace(idPlace, c);
        }

        CinemaRemise[] regles = CinemaRemise.findDeclenchees(cats, getDatereservation().Value, c);
        double[] pct = new double[filles.Length];
        foreach (CinemaRemise r in regles)
        {
            for (int i = 0; i < filles.Length; i++)
                if (r.getIdcategorietarget() == cats[i]) pct[i] += r.getPourcentage();
        }
        for (int i = 0; i < filles.Length; i++)
        {
            if (pct[i] <= 0) continue;
            CinemaDetailReservation d = (CinemaDetailReservation)filles[i];
            double p = Math.Min(100, pct[i]);
            d.setPrixunitaire(Math.Round(d.getPrixunitaire() * (100 - p) / 100.0 * 100) / 100.0);
        }
    }

    public double getMontantTotal(DbConnection c)
    {
        if (string.IsNullOrEmpty(getId())) throw new Exception("Montant disponible seulement après création de la réservation");
        CinemaDetailReservation crit = new CinemaDetailReservation();
        CinemaDetailReservation[] details = (CinemaDetailReservation[])CGenUtil.rechercher(crit, null, null, c,
            " AND idreservation = '" + getId() + "' AND etat <> 0");
        return details == null ? 0.0 : details.Sum(d => d.getPrixunitaire());
    }

    public override void changeState(string action, string refUser, DbConnection connection)
    {
        if (string.Equals(action, "payer", StringComparison.OrdinalIgnoreCase))
        {
            if (!ConstanteCinema.STATUTRESERVE.Equals(idstatutreservation, StringComparison.Ordinal))
                throw new Exception("Seule une réservation au statut 'reserve' peut être payée.");
            changerStatut(ConstanteCinema.STATUTPAYE, refUser, connection);
            creerFacture(refUser, connection);
            return;
        }
        base.changeState(action, refUser, connection);
    }

    public void creerFacture(string refUser, DbConnection connection)
    {
        FactureClient existingCriteria = new FactureClient();
        FactureClient[] existing = (FactureClient[])CGenUtil.rechercher(existingCriteria, null, null, connection,
            " AND IDRESERVATIONCINEMA = '" + id + "' ");
        if (existing != null && existing.Length > 0)
            throw new Exception("Une facture existe déjà pour cette réservation.");

        FactureClient invoice = new FactureClient();
        invoice.setIdreservationcinema(id);
        invoice.setIdclient(idclient);
        invoice.setDaty(ApjCore.Utilitaire.Utilitaire.dateDuJourSql());
        invoice.setDesignation("Facture Cinéma - Réservation " + id);
        invoice.setEtat(11);
        invoice.setTva(0);

        CinemaDetailReservation detailCriteria = new CinemaDetailReservation();
        CinemaDetailReservation[] details = (CinemaDetailReservation[])CGenUtil.rechercher(detailCriteria, null, null,
            connection, " AND idreservation = '" + id + "' ");
        if (details == null || details.Length == 0)
            throw new Exception("Impossible de créer la facture : aucune place trouvée pour cette réservation.");

        FactureClientDetails[] invoiceDetails = new FactureClientDetails[details.Length];
        double total = 0;
        for (int i = 0; i < details.Length; i++)
        {
            invoiceDetails[i] = new FactureClientDetails();
            invoiceDetails[i].setIddetailreservationcinema(details[i].getId());
            invoiceDetails[i].setQte(1);
            invoiceDetails[i].setPu(details[i].getPrixunitaire());
            invoiceDetails[i].setTva(0);
            invoiceDetails[i].setRemises(0);
            total += details[i].getPrixunitaire();
        }

        invoice.setFille(invoiceDetails);
        invoice.createObject(refUser, connection);

        CinemaPaiement payment = new CinemaPaiement();
        payment.setIdfacture(invoice.getId());
        payment.setDaty(ApjCore.Utilitaire.Utilitaire.dateDuJourSql());
        payment.setMontant(total);
        payment.setIduser(refUser ?? "0");
        payment.createObject(refUser, connection);
    }
}