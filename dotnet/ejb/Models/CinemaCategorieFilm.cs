using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class CinemaCategorieFilm : ClassMAPTable
{
    public CinemaCategorieFilm() { setNomTable("cinema_categorie_film"); }
    public string id { get; set; }
    public string idcategorie { get; set; }
    public string idfilm { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CCF", "getseq_cinema_categorie_film");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "idcategorie", "idfilm" };
    public override string[] getValMotCles() => new[] { "idcategorie", "idfilm" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdcategorie() => idcategorie;
    public void setIdcategorie(string idcategorie) => this.idcategorie = idcategorie;
    public string getIdfilm() => idfilm;
    public void setIdfilm(string idfilm) => this.idfilm = idfilm;
}