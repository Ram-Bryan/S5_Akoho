using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class CinemaPaiement : ClassMAPTable
{
    public CinemaPaiement() { setNomTable("cinema_paiement"); }
    public string id { get; set; }
    public string idfacture { get; set; }
    public DateTime? daty { get; set; }
    public double montant { get; set; }
    public string idmodepaiement { get; set; }
    public string iduser { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CPAY", "getseq_cinema_paiement");
        id = makePK(connection);
    }
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdfacture() => idfacture;
    public void setIdfacture(string idfacture) => this.idfacture = idfacture;
    public DateTime? getDaty() => daty;
    public void setDaty(DateTime? daty) => this.daty = daty;
    public double getMontant() => montant;
    public void setMontant(double montant) => this.montant = montant;
    public string getIdmodepaiement() => idmodepaiement;
    public void setIdmodepaiement(string idmodepaiement) => this.idmodepaiement = idmodepaiement;
    public string getIduser() => iduser;
    public void setIduser(string iduser) => this.iduser = iduser;
}