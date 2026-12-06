using ApjCore.Bean;

namespace cinema;

public sealed class CinemaDetailProgrammeLib : CinemaDetailProgramme
{
    public CinemaDetailProgrammeLib() { setNomTable("cinema_detail_programme_lib"); }
    public string filmlib { get; set; }
    public int filmeduree { get; set; }
    public string programmefilm { get; set; }
    public string idsalle { get; set; }

    public string getFilmlib() => filmlib;
    public void setFilmlib(string filmlib) => this.filmlib = filmlib;
    public int getFilmeduree() => filmeduree;
    public void setFilmeduree(int filmeduree) => this.filmeduree = filmeduree;
    public string getProgrammefilm() => programmefilm;
    public void setProgrammefilm(string programmefilm) => this.programmefilm = programmefilm;
    public string getIdsalle() => idsalle;
    public void setIdsalle(string idsalle) => this.idsalle = idsalle;
}