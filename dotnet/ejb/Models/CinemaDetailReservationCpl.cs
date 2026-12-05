using ApjCore.Bean;

namespace cinema;

public sealed class CinemaDetailReservationCpl : ClassMAPTable
{
    public CinemaDetailReservationCpl() { setNomTable("cinema_detail_reservation_cpl"); }
    public string id { get; set; }
    public string idreservation { get; set; }
    public string idplace { get; set; }
    public string placelib { get; set; }
    public string rangelib { get; set; }
    public string sallelib { get; set; }
    public double prix { get; set; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
}