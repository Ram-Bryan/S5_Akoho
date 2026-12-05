namespace cinema;

public sealed class CinemaFilmLib : CinemaFilm
{
    public CinemaFilmLib() { setNomTable("cinema_film_lib"); }
    public string classificationlib { get; set; }
    public string getClassificationlib() => classificationlib;
    public void setClassificationlib(string value) => classificationlib = value;
}