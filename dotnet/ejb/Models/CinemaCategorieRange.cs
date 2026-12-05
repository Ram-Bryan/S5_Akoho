using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class CinemaCategorieRange : ClassMAPTable
{
    public CinemaCategorieRange() { setNomTable("cinema_categorie_range"); }
    public string id { get; set; }
    public string libelle { get; set; }
    public double prix { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CCR", "getseq_cinema_categorie_range");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "libelle", "prix" };
    public override string[] getValMotCles() => new[] { "libelle", "prix" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
    public double getPrix() => prix;
    public void setPrix(double prix) => this.prix = prix;
}