using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class CinemaClassification : ClassMAPTable
{
    public CinemaClassification() { setNomTable("cinema_classification"); }
    public string id { get; set; }
    public int limite { get; set; }
    public string libelle { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CCLF", "getseq_cinema_classification");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "limite", "libelle" };
    public override string[] getValMotCles() => new[] { "limite", "libelle" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public int getLimite() => limite;
    public void setLimite(int limite) => this.limite = limite;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
}