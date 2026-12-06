using ApjCore.Bean;
using System.Data.Common;

namespace cinema;

public sealed class CinemaHistoriquePrixProgramme : ClassMAPTable
{
    public CinemaHistoriquePrixProgramme() { setNomTable("cinema_hist_prix_programme"); }
    public string id { get; set; }
    public string idprogramme { get; set; }
    public double prix { get; set; }
    public DateTime? datedebut { get; set; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CHPP", "getseq_cin_hist_prix_prog");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "idprogramme", "datedebut" };
    public override string[] getValMotCles() => new[] { "idprogramme", "datedebut" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdprogramme() => idprogramme;
    public void setIdprogramme(string idprogramme) => this.idprogramme = idprogramme;
    public double getPrix() => prix;
    public void setPrix(double prix) => this.prix = prix;
    public DateTime? getDatedebut() => datedebut;
    public void setDatedebut(DateTime? datedebut) => this.datedebut = datedebut;

    public new int updateToTableWithHisto(string refUser, DbConnection c)
    {
        setId(null);
        construirePK(c);
        insertToTableWithHisto(refUser, c);
        return 1;
    }

    public static CinemaHistoriquePrixProgramme getLigneEnVigueur(string idprogramme, DateTime dateRef, DbConnection c)
    {
        if (string.IsNullOrEmpty(idprogramme)) throw new Exception("idprogramme requis");
        if (dateRef == default) throw new Exception("dateRef requis");
        string date = dateRef.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        string where = " AND idprogramme = '" + idprogramme + "' "
            + " AND TRUNC(datedebut) <= TO_DATE('" + date + "', 'YYYY-MM-DD') ORDER BY datedebut DESC";
        CinemaHistoriquePrixProgramme[] result = (CinemaHistoriquePrixProgramme[])CGenUtil.rechercher(new CinemaHistoriquePrixProgramme(), null, null, c, where);
        return result == null || result.Length == 0 ? null : result[0];
    }

    public static double getPrixEnVigueur(string idprogramme, DateTime dateRef, DbConnection c)
    {
        CinemaHistoriquePrixProgramme ligne = getLigneEnVigueur(idprogramme, dateRef, c);
        if (ligne == null) throw new Exception("Aucun prix en vigueur pour le programme " + idprogramme + " à la date " + dateRef.ToString("yyyy-MM-dd"));
        return ligne.getPrix();
    }

    public static double getPrixActuel(string idprogramme, DbConnection c)
    {
        if (string.IsNullOrEmpty(idprogramme)) throw new Exception("idprogramme requis");
        string where = " AND idprogramme = '" + idprogramme + "' AND TRUNC(datedebut) <= TRUNC(SYSDATE) ORDER BY datedebut DESC";
        CinemaHistoriquePrixProgramme[] result = (CinemaHistoriquePrixProgramme[])CGenUtil.rechercher(new CinemaHistoriquePrixProgramme(), null, null, c, where);
        if (result == null || result.Length == 0) throw new Exception("Aucun prix en vigueur pour le programme " + idprogramme);
        return result[0].getPrix();
    }
}