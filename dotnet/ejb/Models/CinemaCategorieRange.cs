namespace cinema;

public sealed class CinemaCategorieRange : CinemaMapTable
{
    public CinemaCategorieRange() : base("cinema_categorie_range") { }
    protected override string pkPrefix => "CCR";
    protected override string sequenceFunction => "getseq_cinema_categorie_range";
    public string libelle { get; set; }
    public double prix { get; set; }
    public override string[] getMotCles() => new[] { "libelle", "prix" };
    public override string[] getValMotCles() => new[] { "libelle", "prix" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
    public double getPrix() => prix;
    public void setPrix(double prix) => this.prix = prix;
}