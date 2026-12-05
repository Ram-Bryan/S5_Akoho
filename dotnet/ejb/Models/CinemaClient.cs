using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class CinemaClient : ClassMAPTable
{
    public CinemaClient() { setNomTable("cinema_client"); }
    public string id { get; set; }
    public string nom { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CCLI", "getseq_cinema_client");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "nom" };
    public override string[] getValMotCles() => new[] { "nom" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getNom() => nom;
    public void setNom(string nom) => this.nom = nom;
}