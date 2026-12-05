namespace cinema;

public sealed class CinemaClassification : CinemaMapTable
{
    public CinemaClassification() : base("cinema_classification") { }
    protected override string pkPrefix => "CCLF";
    protected override string sequenceFunction => "getseq_cinema_classification";
    public int limite { get; set; }
    public string libelle { get; set; }
    public override string[] getMotCles() => new[] { "limite", "libelle" };
    public override string[] getValMotCles() => new[] { "limite", "libelle" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public int getLimite() => limite;
    public void setLimite(int limite) => this.limite = limite;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
}