using ApjCore.Bean;
using System.Data.Common;

namespace cinema;

public sealed class CinemaHistoriquePrixCategorieRange : ClassMAPTable
{
    public CinemaHistoriquePrixCategorieRange() { setNomTable("cinema_hist_prix_cat_range"); }
    public string id { get; set; }
    public string idcategorierange { get; set; }
    public double prixsupplement { get; set; }
    public DateTime? datedebut { get; set; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CHPR", "getseq_cin_hist_prix_cat_rng");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "idcategorierange", "datedebut" };
    public override string[] getValMotCles() => new[] { "idcategorierange", "datedebut" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdcategorierange() => idcategorierange;
    public void setIdcategorierange(string idcategorierange) => this.idcategorierange = idcategorierange;
    public double getPrixsupplement() => prixsupplement;
    public void setPrixsupplement(double prixsupplement) => this.prixsupplement = prixsupplement;
    public DateTime? getDatedebut() => datedebut;
    public void setDatedebut(DateTime? datedebut) => this.datedebut = datedebut;

    public new int updateToTableWithHisto(string refUser, DbConnection c)
    {
        setId(null);
        construirePK(c);
        insertToTableWithHisto(refUser, c);
        return 1;
    }

    public static CinemaHistoriquePrixCategorieRange getLigneEnVigueur(string idcategorierange, DateTime dateRef, DbConnection c)
    {
        if (string.IsNullOrEmpty(idcategorierange)) throw new Exception("idcategorierange requis");
        if (dateRef == default) throw new Exception("dateRef requis");
        string date = dateRef.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        string where = " AND idcategorierange = '" + idcategorierange + "' "
            + " AND TRUNC(datedebut) <= TO_DATE('" + date + "', 'YYYY-MM-DD') ORDER BY datedebut DESC";
        CinemaHistoriquePrixCategorieRange[] result = (CinemaHistoriquePrixCategorieRange[])CGenUtil.rechercher(new CinemaHistoriquePrixCategorieRange(), null, null, c, where);
        return result == null || result.Length == 0 ? null : result[0];
    }

    public static double getPrixEnVigueur(string idcategorierange, DateTime dateRef, DbConnection c)
    {
        CinemaHistoriquePrixCategorieRange ligne = getLigneEnVigueur(idcategorierange, dateRef, c);
        return ligne == null ? 0.0 : ligne.getPrixsupplement();
    }

    public static double getPrixActuel(string idcategorierange, DbConnection c)
    {
        if (string.IsNullOrEmpty(idcategorierange)) throw new Exception("idcategorierange requis");
        string where = " AND idcategorierange = '" + idcategorierange + "' AND TRUNC(datedebut) <= TRUNC(SYSDATE) ORDER BY datedebut DESC";
        CinemaHistoriquePrixCategorieRange[] result = (CinemaHistoriquePrixCategorieRange[])CGenUtil.rechercher(new CinemaHistoriquePrixCategorieRange(), null, null, c, where);
        return result == null || result.Length == 0 ? 0.0 : result[0].getPrixsupplement();
    }
}