using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public class CinemaDetailReservation : ClassFille
{
    public CinemaDetailReservation()
    {
        setNomTable("cinema_detail_reservation");
        setNomClasseMere(typeof(CinemaReservation).FullName);
        setLiaisonMere("idreservation");
    }
    public string id { get; set; }
    public string idreservation { get; set; }
    public string idplace { get; set; }
    public double prixunitaire { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CDR", "getseq_cinema_det_reserv");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "idreservation", "idplace" };
    public override string[] getValMotCles() => new[] { "idreservation", "idplace" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdreservation() => idreservation;
    public void setIdreservation(string idreservation) => this.idreservation = idreservation;
    public string getIdplace() => idplace;
    public void setIdplace(string idplace) => this.idplace = idplace;
    public double getPrixunitaire() => prixunitaire;
    public void setPrixunitaire(double prixunitaire) => this.prixunitaire = prixunitaire;

    public static double getPrixUnitaire(string iddetailprogramme, string idplace, DateTime dateRef,
        System.Data.Common.DbConnection c)
    {
        if (string.IsNullOrWhiteSpace(iddetailprogramme)) throw new Exception("iddetailprogramme requis");
        if (string.IsNullOrWhiteSpace(idplace)) throw new Exception("idplace requis");
        if (dateRef == default) throw new Exception("dateRef requis");

        CinemaDetailProgramme dp = new CinemaDetailProgramme(); dp.setId(iddetailprogramme);
        CinemaDetailProgramme[] dps = (CinemaDetailProgramme[])CGenUtil.rechercher(dp, null, null, c, "");
        if (dps == null || dps.Length == 0) throw new Exception("Détail programme introuvable : " + iddetailprogramme);
        string idprogramme = dps[0].getIdprogramme();

        CinemaProgramme prog = (CinemaProgramme)new CinemaProgramme().getById(idprogramme, "cinema_programme", c);
        if (prog == null) throw new Exception("Programme introuvable");

        CinemaPlace pl = new CinemaPlace(); pl.setId(idplace);
        CinemaPlace[] places = (CinemaPlace[])CGenUtil.rechercher(pl, null, null, c, "");
        if (places == null || places.Length == 0) throw new Exception("Place introuvable : " + idplace);

        CinemaRange rng = new CinemaRange(); rng.setId(places[0].getIdrange());
        CinemaRange[] ranges = (CinemaRange[])CGenUtil.rechercher(rng, null, null, c, "");
        if (ranges == null || ranges.Length == 0) throw new Exception("Range introuvable : " + places[0].getIdrange());

        double prixProgramme = CinemaHistoriquePrixProgramme.getPrixEnVigueur(idprogramme, dateRef, c);
        double supplement = CinemaHistoriquePrixCategorieRange.getPrixEnVigueur(ranges[0].getIdcategorierange(), dateRef, c);
        return prixProgramme + supplement;
    }

    public static string getCategorieDeLaPlace(string idplace, System.Data.Common.DbConnection c)
    {
        CinemaPlace pl = new CinemaPlace(); pl.setId(idplace);
        CinemaPlace[] places = (CinemaPlace[])CGenUtil.rechercher(pl, null, null, c, "");
        if (places == null || places.Length == 0) return null;

        CinemaRange rng = new CinemaRange(); rng.setId(places[0].getIdrange());
        CinemaRange[] ranges = (CinemaRange[])CGenUtil.rechercher(rng, null, null, c, "");
        return ranges == null || ranges.Length == 0 ? null : ranges[0].getIdcategorierange();
    }
}