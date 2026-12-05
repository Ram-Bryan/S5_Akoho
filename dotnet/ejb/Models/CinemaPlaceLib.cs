namespace cinema;

public sealed class CinemaPlaceLib : CinemaPlace
{
    public CinemaPlaceLib() { setNomTable("cinema_place_lib"); }
    public string rangelib { get; set; }
    public string sallelib { get; set; }
    public string categorierangelib { get; set; }
    public string idsalle { get; set; }

    public string getRangelib() => rangelib;
    public void setRangelib(string value) => rangelib = value;
    public string getSallelib() => sallelib;
    public void setSallelib(string value) => sallelib = value;
    public string getCategorierangelib() => categorierangelib;
    public void setCategorierangelib(string value) => categorierangelib = value;
    public string getIdsalle() => idsalle;
    public void setIdsalle(string value) => idsalle = value;
}