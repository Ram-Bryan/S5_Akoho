namespace cinema;

public sealed class CinemaCategorieFilm : CinemaMapTable
{
    public CinemaCategorieFilm() : base("cinema_categorie_film") { }
    protected override string pkPrefix => "CCF";
    protected override string sequenceFunction => "getseq_cinema_categorie_film";
    public string idcategorie { get; set; }
    public string idfilm { get; set; }
    public override string[] getMotCles() => new[] { "idcategorie", "idfilm" };
    public override string[] getValMotCles() => new[] { "idcategorie", "idfilm" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdcategorie() => idcategorie;
    public void setIdcategorie(string idcategorie) => this.idcategorie = idcategorie;
    public string getIdfilm() => idfilm;
    public void setIdfilm(string idfilm) => this.idfilm = idfilm;
}