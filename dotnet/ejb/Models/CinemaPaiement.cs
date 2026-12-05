namespace cinema;

public sealed class CinemaPaiement : CinemaMapTable
{
    public CinemaPaiement() : base("cinema_paiement") { }
    protected override string pkPrefix => "CPAY";
    protected override string sequenceFunction => "getseq_cinema_paiement";
    public string idfacture { get; set; }
    public DateTime? daty { get; set; }
    public double montant { get; set; }
    public string iduser { get; set; }

    public override string[] getMotCles() => new[] { "idfacture", "daty", "montant" };
    public override string[] getValMotCles() => new[] { "idfacture", "daty", "montant" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdfacture() => idfacture;
    public void setIdfacture(string idfacture) => this.idfacture = idfacture;
    public DateTime? getDaty() => daty;
    public void setDaty(DateTime? daty) => this.daty = daty;
    public double getMontant() => montant;
    public void setMontant(double montant) => this.montant = montant;
}