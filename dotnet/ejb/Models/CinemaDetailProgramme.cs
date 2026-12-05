using ApjCore.Bean;

namespace cinema;

public sealed class CinemaDetailProgramme : CinemaMapFille
{
    public CinemaDetailProgramme() : base("cinema_detail_programme")
    {
        setNomClasseMere(typeof(CinemaProgramme).FullName);
        setLiaisonMere("idprogramme");
    }
    protected override string pkPrefix => "CDPR";
    protected override string sequenceFunction => "getseq_cinema_detail_programme";
    public string idprogramme { get; set; }
    public string idfilm { get; set; }
    public int rang { get; set; } = 1;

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