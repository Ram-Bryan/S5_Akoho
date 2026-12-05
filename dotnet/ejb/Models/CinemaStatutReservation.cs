namespace cinema;

public sealed class CinemaStatutReservation : CinemaMapTable
{
    public CinemaStatutReservation() : base("cinema_statut_reservation") { }
    protected override string pkPrefix => "CSR";
    protected override string sequenceFunction => "getseq_cin_statut_reserv";
    public string libelle { get; set; }
    public override string[] getMotCles() => new[] { "libelle" };
    public override string[] getValMotCles() => new[] { "libelle" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
}