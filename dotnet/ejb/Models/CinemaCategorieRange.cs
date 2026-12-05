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
    public override string[] getMotCles() => new[] { "libelle" };
    public override string[] getValMotCles() => new[] { "libelle" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
    public double getPrix() => prix;
    public void setPrix(double prix) => this.prix = prix;

    public double getPrixEnVigueur(DateTime dateRef, DbConnection connection)
        => CinemaHistoriquePrixCategorieRange.getPrixEnVigueur(id, dateRef, connection);

    public double getPrixActuel(DbConnection connection)
        => CinemaHistoriquePrixCategorieRange.getPrixActuel(id, connection);

    public override ClassMAPTable createObject(string refUser, DbConnection connection)
    {
        ClassMAPTable result = base.createObject(refUser, connection);
        if (prix >= 0)
        {
            CinemaHistoriquePrixCategorieRange history = new CinemaHistoriquePrixCategorieRange();
            history.setIdcategorierange(id);
            history.setPrixsupplement(prix);
            history.setDatedebut(ApjCore.Utilitaire.Utilitaire.dateDuJourSql());
            history.construirePK(connection);
            history.insertToTableWithHisto(refUser, connection);
        }
        return result;
    }

    public override int updateObject(string refUser, DbConnection connection)
    {
        CinemaCategorieRange beforeModel = new CinemaCategorieRange();
        beforeModel.setId(id);
        CinemaCategorieRange[] before = (CinemaCategorieRange[])CGenUtil.rechercher(beforeModel, null, null, connection, "");
        double previousPrice = before != null && before.Length > 0 ? before[0].getPrix() : 0.0;
        int result = base.updateObject(refUser, connection);
        if (Math.Abs(prix - previousPrice) > 0.001)
        {
            CinemaHistoriquePrixCategorieRange history = new CinemaHistoriquePrixCategorieRange();
            history.setIdcategorierange(id);
            history.setPrixsupplement(prix);
            history.setDatedebut(ApjCore.Utilitaire.Utilitaire.dateDuJourSql());
            history.construirePK(connection);
            history.insertToTableWithHisto(refUser, connection);
        }
        return result;
    }
}