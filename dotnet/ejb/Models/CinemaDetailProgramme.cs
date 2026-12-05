using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public class CinemaDetailProgramme : ClassFille
{
    public CinemaDetailProgramme()
    {
        setNomTable("cinema_detail_programme");
        setNomClasseMere(typeof(CinemaProgramme).FullName);
        setLiaisonMere("idprogramme");
    }
    public string id { get; set; }
    public string idprogramme { get; set; }
    public string idfilm { get; set; }
    public int rang { get; set; } = 1;

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CDPR", "getseq_cinema_detail_programme");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "idprogramme", "idfilm" };
    public override string[] getValMotCles() => new[] { "idprogramme", "idfilm" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdprogramme() => idprogramme;
    public void setIdprogramme(string idprogramme) => this.idprogramme = idprogramme;
    public string getIdfilm() => idfilm;
    public void setIdfilm(string idfilm) => this.idfilm = idfilm;
    public int getRang() => rang;
    public void setRang(int rang) => this.rang = rang;
}