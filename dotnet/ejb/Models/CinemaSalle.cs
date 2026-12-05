namespace cinema;

public sealed class CinemaSalle : CinemaMapTable
{
    public CinemaSalle() : base("cinema_salle") { }
    protected override string pkPrefix => "CSAL";
    protected override string sequenceFunction => "getseq_cinema_salle";
    public string libelle { get; set; }
    public override string[] getMotCles() => new[] { "libelle" };
    public override string[] getValMotCles() => new[] { "libelle" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
}