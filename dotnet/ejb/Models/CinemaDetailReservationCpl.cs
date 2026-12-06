using ApjCore.Bean;

namespace cinema;

public sealed class CinemaDetailReservationCpl : CinemaDetailReservation
{
    public CinemaDetailReservationCpl() { setNomTable("cinema_detail_reservation_cpl"); }
    public string placelib { get; set; }
    public string rangelib { get; set; }
    public string sallelib { get; set; }
    public double prix { get; set; }

    public string getPlacelib() => placelib;
    public void setPlacelib(string placelib) => this.placelib = placelib;
    public string getRangelib() => rangelib;
    public void setRangelib(string rangelib) => this.rangelib = rangelib;
    public string getSallelib() => sallelib;
    public void setSallelib(string sallelib) => this.sallelib = sallelib;
    public double getPrix() => prix;
    public void setPrix(double prix) => this.prix = prix;

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
}