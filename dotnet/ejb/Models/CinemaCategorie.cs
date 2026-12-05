using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class CinemaCategorie : ClassMAPTable
{
    public CinemaCategorie() { setNomTable("cinema_categorie"); }
    public string id { get; set; }
    public string libelle { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CCAT", "getseq_cinema_categorie");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "libelle" };
    public override string[] getValMotCles() => new[] { "libelle" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
}