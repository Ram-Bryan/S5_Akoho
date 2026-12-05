namespace cinema;

public sealed class CinemaCategorie : CinemaMapTable
{
    public CinemaCategorie() : base("cinema_categorie") { }
    protected override string pkPrefix => "CCAT";
    protected override string sequenceFunction => "getseq_cinema_categorie";
    public string libelle { get; set; }

    public override string[] getMotCles() => new[] { "libelle" };
    public override string[] getValMotCles() => new[] { "libelle" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
}