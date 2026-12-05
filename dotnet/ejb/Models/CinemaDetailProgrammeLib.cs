using ApjCore.Bean;

namespace cinema;

public sealed class CinemaDetailProgrammeLib : CinemaDetailProgramme
{
    public CinemaDetailProgrammeLib() { setNomTable("cinema_detail_programme_lib"); }
    public string filmlib { get; set; }
    public int filmeduree { get; set; }
    public string programmefilm { get; set; }
    public string idsalle { get; set; }
}