namespace cinema;

public sealed class CinemaClient : CinemaMapTable
{
    public CinemaClient() : base("cinema_client") { }
    protected override string pkPrefix => "CCLI";
    protected override string sequenceFunction => "getseq_cinema_client";
    public string nom { get; set; }
    public override string[] getMotCles() => new[] { "nom" };
    public override string[] getValMotCles() => new[] { "nom" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getNom() => nom;
    public void setNom(string nom) => this.nom = nom;
}