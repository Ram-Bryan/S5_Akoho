using ApjCore.Bean;

namespace cinema;

public sealed class CinemaRange : CinemaMapMere
{
    public CinemaRange() : base("cinema_range")
    {
        setNomClasseFille(typeof(CinemaPlace).FullName);
        setLiaisonFille("idrange");
    }
    protected override string pkPrefix => "CRNG";
    protected override string sequenceFunction => "getseq_cinema_range";
    public string libelle { get; set; }
    public string idsalle { get; set; }
    public string idcategorierange { get; set; }

    public override string[] getMotCles() => new[] { "libelle", "idsalle", "idcategorierange" };
    public override string[] getValMotCles() => new[] { "libelle", "idsalle", "idcategorierange" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
    public string getIdsalle() => idsalle;
    public void setIdsalle(string idsalle) => this.idsalle = idsalle;
    public string getIdcategorierange() => idcategorierange;
    public void setIdcategorierange(string idcategorierange) => this.idcategorierange = idcategorierange;
}