using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class FactureClient : ClassMere
{
    public FactureClient()
    {
        setNomTable("FACTURECLIENT");
        setNomClasseFille(typeof(FactureClientDetails).FullName);
        setLiaisonFille("idfactureclient");
    }

    public string id { get; set; }
    public string idclient { get; set; }
    public DateTime? daty { get; set; }
    public string designation { get; set; }
    public new int etat { get; set; }
    public double tva { get; set; }
    public string idreservationcinema { get; set; }

    public override void construirePK(DbConnection connection)
    {
        preparePk("FC", "GET_SEQ_FACTURECLIENT");
        id = makePK(connection);
    }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdclient() => idclient;
    public void setIdclient(string value) => idclient = value;
    public DateTime? getDaty() => daty;
    public void setDaty(DateTime? value) => daty = value;
    public string getDesignation() => designation;
    public void setDesignation(string value) => designation = value;
    public new int getEtat() => etat;
    public new void setEtat(int value) => etat = value;
    public double getTva() => tva;
    public void setTva(double value) => tva = value;
    public string getIdreservationcinema() => idreservationcinema;
    public void setIdreservationcinema(string value) => idreservationcinema = value;
}