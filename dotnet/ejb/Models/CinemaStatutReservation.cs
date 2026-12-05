using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class CinemaStatutReservation : ClassMAPTable
{
    public CinemaStatutReservation() { setNomTable("cinema_statut_reservation"); }
    public string id { get; set; }
    public string libelle { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CSR", "getseq_cinema_statut_reserv");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "libelle" };
    public override string[] getValMotCles() => new[] { "libelle" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
}