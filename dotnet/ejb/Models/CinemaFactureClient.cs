namespace cinema;

public sealed class CinemaFactureClient : CinemaMapEtat
{
    public CinemaFactureClient() : base("cinema_facture_client") { }
    protected override string pkPrefix => "CFAC";
    protected override string sequenceFunction => "getseq_cinema_facture_client";
    public string numero { get; set; }
    public string idreservation { get; set; }
    public DateTime? datefacture { get; set; }

    public override string[] getMotCles() => new[] { "numero", "idreservation", "datefacture" };
    public override string[] getValMotCles() => new[] { "numero", "idreservation", "datefacture" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getNumero() => numero;
    public void setNumero(string numero) => this.numero = numero;
    public string getIdreservation() => idreservation;
    public void setIdreservation(string idreservation) => this.idreservation = idreservation;
    public DateTime? getDatefacture() => datefacture;
    public void setDatefacture(DateTime? datefacture) => this.datefacture = datefacture;
}