using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public class CinemaPlace : ClassFille
{
    public CinemaPlace()
    {
        setNomTable("cinema_place");
        setNomClasseMere(typeof(CinemaRange).FullName);
        setLiaisonMere("idrange");
    }
    public string id { get; set; }
    public string libelle { get; set; }
    public string idrange { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CPLA", "getseq_cinema_place");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "libelle", "idrange" };
    public override string[] getValMotCles() => new[] { "libelle", "idrange" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
    public string getIdrange() => idrange;
    public void setIdrange(string idrange) => this.idrange = idrange;

    public static bool estDisponible(string idplace, string iddetailprogramme, System.Data.Common.DbConnection c)
        => estDisponible(idplace, iddetailprogramme, null, c);

    public static bool estDisponible(string idplace, string iddetailprogramme, string idreservationAExclure,
        System.Data.Common.DbConnection c)
    {
        if (string.IsNullOrWhiteSpace(idplace)) throw new Exception("idplace requis");
        if (string.IsNullOrWhiteSpace(iddetailprogramme)) throw new Exception("iddetailprogramme requis");

        CinemaDetailReservation crit = new CinemaDetailReservation();
        string where = " AND idplace = '" + idplace.Replace("'", "''") + "' "
            + " AND idreservation IN ("
            + " SELECT id FROM cinema_reservation"
            + " WHERE iddetailprogramme = '" + iddetailprogramme.Replace("'", "''") + "'"
            + " AND idstatutreservation NOT IN ('" + ConstanteCinema.STATUTANNULE + "','" + ConstanteCinema.STATUTEXPIRE + "') ";
        if (!string.IsNullOrWhiteSpace(idreservationAExclure))
            where += " AND id <> '" + idreservationAExclure.Replace("'", "''") + "' ";
        where += ")";

        CinemaDetailReservation[] hits = CGenUtil.rechercher(crit, null, null, c, where) as CinemaDetailReservation[];
        return hits == null || hits.Length == 0;
    }
}