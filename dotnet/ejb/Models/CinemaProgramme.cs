using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class CinemaProgramme : ClassMere
{
    public CinemaProgramme()
    {
        setNomTable("cinema_programme");
        setNomClasseFille(typeof(CinemaDetailProgramme).FullName);
        setLiaisonFille("idprogramme");
    }
    public string id { get; set; }
    public string idsalle { get; set; }
    public DateTime? datedebut { get; set; }
    public string heuredebut { get; set; }
    public double prix { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CPRG", "getseq_cinema_programme");
        id = makePK(connection);
    }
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

    public DateTime? getDateFin(DbConnection connection)
    {
        if (datedebut == null || heuredebut == null) return null;
        long endMillis = toMillis(datedebut, heuredebut) + (long)getDureeTotal(connection) * 60_000L;
        return DateTimeOffset.FromUnixTimeMilliseconds(endMillis).LocalDateTime;
    }

    public string getHeureFin(DbConnection connection)
    {
        if (heuredebut == null) return null;
        int duration = getDureeTotal(connection);
        string[] parts = heuredebut.Split(':');
        int totalMinutes = (int.Parse(parts[0]) * 60) + int.Parse(parts[1]) + duration;
        totalMinutes %= 24 * 60;
        return $"{totalMinutes / 60:00}:{totalMinutes % 60:00}";
    }

    public static long toMillis(DateTime? date, string heure)
    {
        if (date == null || heure == null) throw new Exception("date et heure requis pour calculer les bornes");
        string[] parts = heure.Split(':');
        if (parts.Length != 2) throw new Exception("Format heure invalide : " + heure);
        DateTime localDateTime = date.Value.Date.AddHours(long.Parse(parts[0])).AddMinutes(long.Parse(parts[1]));
        return new DateTimeOffset(localDateTime).ToUnixTimeMilliseconds();
    }

    public override void controler(DbConnection connection)
    {
        if (string.IsNullOrWhiteSpace(idsalle)) throw new Exception("Salle obligatoire");
        if (datedebut == null) throw new Exception("Date de début obligatoire");
        if (heuredebut == null || !System.Text.RegularExpressions.Regex.IsMatch(heuredebut, "^([01][0-9]|2[0-3]):[0-5][0-9]$"))
            throw new Exception("Heure de début invalide (format HH:mm attendu)");

        int duration = getDureeTotal(connection);
        if (duration <= 0) return;
        long startMillis = toMillis(datedebut, heuredebut);
        long endMillis = startMillis + (long)duration * 60_000L;
        CinemaProgramme criteria = new CinemaProgramme();
        criteria.setIdsalle(idsalle);
        string where = " AND etat <> 0 ";
        if (id != null) where += " AND id <> '" + id.Replace("'", "''") + "' ";
        CinemaProgramme[] others = (CinemaProgramme[])CGenUtil.rechercher(criteria, null, null, connection, where);
        if (others == null) return;
        foreach (CinemaProgramme other in others)
        {
            int otherDuration = other.getDureeTotal(connection);
            if (otherDuration <= 0) continue;
            long otherStart = toMillis(other.datedebut, other.heuredebut);
            long otherEnd = otherStart + (long)otherDuration * 60_000L;
            if (startMillis < otherEnd && endMillis > otherStart)
                throw new Exception("Chevauchement avec le programme " + other.getId()
                    + " (début " + other.getHeuredebut() + ", durée " + otherDuration + " min)"
                    + " dans la salle " + idsalle);
        }
    }
}