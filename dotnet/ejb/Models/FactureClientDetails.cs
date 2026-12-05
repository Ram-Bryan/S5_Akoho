using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class FactureClientDetails : ClassFille
{
    public FactureClientDetails()
    {
        setNomTable("FACTURECLIENTDETAILS");
        setNomClasseMere(typeof(FactureClient).FullName);
        setLiaisonMere("idfactureclient");
    }

    public string id { get; set; }
    public string idfactureclient { get; set; }
    public double qte { get; set; }
    public double pu { get; set; }
    public double remises { get; set; }
    public double tva { get; set; }
    public string iddetailreservationcinema { get; set; }

    public override void construirePK(DbConnection connection)
    {
        preparePk("FCD", "GET_SEQ_FACTURECLIENTDETAILS");
        id = makePK(connection);
    }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdfactureclient() => idfactureclient;
    public void setIdfactureclient(string value) => idfactureclient = value;
    public double getQte() => qte;
    public void setQte(double value) => qte = value;
    public double getPu() => pu;
    public void setPu(double value) => pu = value;
    public double getRemises() => remises;
    public void setRemises(double value) => remises = value;
    public double getTva() => tva;
    public void setTva(double value) => tva = value;
    public string getIddetailreservationcinema() => iddetailreservationcinema;
    public void setIddetailreservationcinema(string value) => iddetailreservationcinema = value;
}