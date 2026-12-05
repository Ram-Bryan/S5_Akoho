using ApjCore.Bean;
using System.Data.Common;

namespace cinema;

public sealed class CinemaRemise : ClassMAPTable
{
    public CinemaRemise() { setNomTable("cinema_remise"); }
    public string id { get; set; }
    public string idcategorie { get; set; }
    public int seuilplace { get; set; }
    public double pourcentage { get; set; }
    public string idcategorietarget { get; set; }
    public DateTime? datydebut { get; set; }
    public DateTime? datyfin { get; set; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CREM", "getseq_cinema_remise");
        id = makePK(connection);
    }

    public override string[] getMotCles() => new[] { "idcategorie", "idcategorietarget", "seuilplace", "datydebut" };
    public override string[] getValMotCles() => new[] { "idcategorie", "idcategorietarget", "seuilplace", "datydebut" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdcategorie() => idcategorie;
    public void setIdcategorie(string idcategorie) => this.idcategorie = idcategorie;
    public int getSeuilplace() => seuilplace;
    public void setSeuilplace(int seuilplace) => this.seuilplace = seuilplace;
    public double getPourcentage() => pourcentage;
    public void setPourcentage(double pourcentage) => this.pourcentage = pourcentage;
    public string getIdcategorietarget() => idcategorietarget;
    public void setIdcategorietarget(string idcategorietarget) => this.idcategorietarget = idcategorietarget;
    public DateTime? getDatydebut() => datydebut;
    public void setDatydebut(DateTime? datydebut) => this.datydebut = datydebut;
    public DateTime? getDatyfin() => datyfin;
    public void setDatyfin(DateTime? datyfin) => this.datyfin = datyfin;

    public static CinemaRemise[] findActives(DateTime dateRef, DbConnection c)
    {
        string d = dateRef.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        string where = " AND TRUNC(datydebut) <= TO_DATE('" + d + "', 'YYYY-MM-DD') "
                     + " AND (datyfin IS NULL OR TRUNC(datyfin) >= TO_DATE('" + d + "', 'YYYY-MM-DD')) ";
        CinemaRemise[] result = (CinemaRemise[])CGenUtil.rechercher(new CinemaRemise(), null, null, c, where);
        return result ?? Array.Empty<CinemaRemise>();
    }

    public static CinemaRemise[] findDeclenchees(string[] cats, DateTime dateRef, DbConnection c)
    {
        List<CinemaRemise> declenchees = new();
        foreach (CinemaRemise r in findActives(dateRef, c))
            if (Compter(cats, r.getIdcategorie()) >= r.getSeuilplace()) declenchees.Add(r);

        List<CinemaRemise> retenues = new();
        foreach (CinemaRemise r in declenchees)
        {
            bool dominee = declenchees.Any(autre =>
                autre.getIdcategorie() == r.getIdcategorie()
                && autre.getIdcategorietarget() == r.getIdcategorietarget()
                && autre.getSeuilplace() > r.getSeuilplace());
            if (!dominee) retenues.Add(r);
        }
        return retenues.ToArray();
    }

    private static int Compter(string[] cats, string idCat)
    {
        int n = 0;
        foreach (string cat in cats)
            if (string.Equals(idCat, cat, StringComparison.Ordinal)) n++;
        return n;
    }

    public override void controler(DbConnection c)
    {
        string date = datydebut?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        if (date == null) throw new Exception("datydebut requis");
        string where = " AND idcategorie = '" + idcategorie + "' "
                     + " AND idcategorietarget = '" + idcategorietarget + "' "
                     + " AND seuilplace = " + seuilplace + " "
                     + " AND TRUNC(datydebut) = TO_DATE('" + date + "', 'YYYY-MM-DD') ";
        if (!string.IsNullOrEmpty(id)) where += " AND id <> '" + id + "' ";
        CinemaRemise[] existantes = (CinemaRemise[])CGenUtil.rechercher(new CinemaRemise(), null, null, c, where);
        if (existantes != null && existantes.Length > 0)
            throw new Exception("Une règle identique existe déjà pour cette catégorie, cette cible et ce seuil à cette date.");
    }
}