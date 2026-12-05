using ApjCore.Bean;

namespace cinema;

public sealed class CinemaHistoriqueStatutReservation : ClassMAPTable
{
    public CinemaHistoriqueStatutReservation() { setNomTable("cinema_hist_statut_reserv"); }
    public string id { get; set; }
    public string idstatutreservation { get; set; }
    public string idreservation { get; set; }
    public DateTime? datehist { get; set; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(System.Data.Common.DbConnection connection)
    {
        preparePk("CHSR", "getseq_cinema_hist_statut_res");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "idstatutreservation", "idreservation", "datehist" };
    public override string[] getValMotCles() => new[] { "idstatutreservation", "idreservation", "datehist" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdreservation() => idreservation;
    public void setIdreservation(string idreservation) => this.idreservation = idreservation;
    public string getIdstatutreservation() => idstatutreservation;
    public void setIdstatutreservation(string idstatutreservation) => this.idstatutreservation = idstatutreservation;
    public DateTime? getDatehist() => datehist;
    public void setDatehist(DateTime? datehist) => this.datehist = datehist;
}