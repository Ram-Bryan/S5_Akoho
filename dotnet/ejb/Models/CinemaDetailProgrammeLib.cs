using ApjCore.Bean;

namespace cinema;

public sealed class CinemaDetailProgrammeLib : ClassMAPTable
{
    public CinemaDetailProgrammeLib() { setNomTable("cinema_detail_programme_lib"); }
    public string id { get; set; }
    public string idprogramme { get; set; }
    public string idfilm { get; set; }
    public string filmlib { get; set; }
    public string programmefilm { get; set; }
    public string idsalle { get; set; }
    public int rang { get; set; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
}