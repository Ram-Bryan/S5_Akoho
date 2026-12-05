using ApjCore.Bean;

namespace cinema;

public sealed class CinemaPlaceLib : ClassMAPTable
{
    public CinemaPlaceLib() { setNomTable("cinema_place_lib"); }
    public string id { get; set; }
    public string libelle { get; set; }
    public string idrange { get; set; }
    public string rangelib { get; set; }
    public string idsalle { get; set; }
    public string sallelib { get; set; }
    public string idcategorierange { get; set; }
    public string categorierangelib { get; set; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
}