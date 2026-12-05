using ApjCore.Bean;

namespace cinema;

public sealed class CinemaProgramme : CinemaMapMere
{
    public CinemaProgramme() : base("cinema_programme")
    {
        setNomClasseFille(typeof(CinemaDetailProgramme).FullName);
        setLiaisonFille("idprogramme");
    }
    protected override string pkPrefix => "CPRG";
    protected override string sequenceFunction => "getseq_cinema_programme";
    public string idsalle { get; set; }
    public DateTime? datedebut { get; set; }
    public string heuredebut { get; set; }
    public double prix { get; set; }

    public override string[] getMotCles() => new[] { "idsalle", "datedebut", "heuredebut" };
    public override string[] getValMotCles() => new[] { "idsalle", "datedebut", "heuredebut" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getIdsalle() => idsalle;
    public void setIdsalle(string idsalle) => this.idsalle = idsalle;
    public DateTime? getDatedebut() => datedebut;
    public void setDatedebut(DateTime? datedebut) => this.datedebut = datedebut;
    public string getHeuredebut() => heuredebut;
    public void setHeuredebut(string heuredebut) => this.heuredebut = heuredebut;
    public double getPrix() => prix;
    public void setPrix(double prix) => this.prix = prix;

    public override ClassMAPTable createObject(string refUser, System.Data.Common.DbConnection c)
    {
        ClassMAPTable result = base.createObject(refUser, c);
        if (getPrix() >= 0)
        {
            CinemaHistoriquePrixProgramme hist = new CinemaHistoriquePrixProgramme();
            hist.setIdprogramme(getId());
            hist.setPrix(getPrix());
            hist.setDatedebut(ApjCore.Utilitaire.Utilitaire.dateDuJourSql());
            hist.construirePK(c);
            hist.insertToTableWithHisto(refUser, c);
        }
        return result;
    }

    public override int updateObject(string refUser, System.Data.Common.DbConnection c)
    {
        CinemaProgramme avant = new CinemaProgramme(); avant.setId(getId());
        CinemaProgramme[] before = (CinemaProgramme[])CGenUtil.rechercher(avant, null, null, c, "");
        double prixAvant = before != null && before.Length > 0 ? before[0].getPrix() : 0.0;

        int result = base.updateObject(refUser, c);
        if (Math.Abs(getPrix() - prixAvant) > 0.001)
        {
            CinemaHistoriquePrixProgramme hist = new CinemaHistoriquePrixProgramme();
            hist.setIdprogramme(getId());
            hist.setPrix(getPrix());
            hist.setDatedebut(ApjCore.Utilitaire.Utilitaire.dateDuJourSql());
            hist.construirePK(c);
            hist.insertToTableWithHisto(refUser, c);
        }
        return result;
    }

    public int getDureeTotal(System.Data.Common.DbConnection c)
    {
        ClassFille[] filles = getFille();
        if (filles != null && filles.Length > 0)
        {
            int total = 0;
            foreach (CinemaDetailProgramme detail in filles.Cast<CinemaDetailProgramme>())
            {
                if (string.IsNullOrWhiteSpace(detail.getIdfilm())) continue;
                CinemaFilm film = new CinemaFilm(); film.setId(detail.getIdfilm());
                CinemaFilm[] films = (CinemaFilm[])CGenUtil.rechercher(film, null, null, c, "");
                if (films != null && films.Length > 0) total += films[0].duree;
            }
            return total;
        }
        if (string.IsNullOrEmpty(getId())) return 0;

        using System.Data.Common.DbCommand command = c.CreateCommand();
        command.CommandText = "SELECT NVL(SUM(f.duree),0) FROM cinema_film f "
            + "JOIN cinema_detail_programme d ON d.idfilm = f.id "
            + "WHERE d.idprogramme = '" + getId().Replace("'", "''") + "' AND d.etat <> 0";
        object value = command.ExecuteScalar();
        return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
    }
}