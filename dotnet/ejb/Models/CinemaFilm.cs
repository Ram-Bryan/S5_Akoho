using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public class CinemaFilm : ClassMAPTable
{
    public CinemaFilm() { setNomTable("cinema_film"); }
    public string id { get; set; }
    public string titre { get; set; }
    public string description { get; set; }
    public int duree { get; set; }
    public string realisateur { get; set; }
    public string idclassification { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CFIL", "getseq_cinema_film");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "titre", "description" };
    public override string[] getValMotCles() => new[] { "titre", "description" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getTitre() => titre;
    public void setTitre(string titre) => this.titre = titre;
    public string getDescription() => description;
    public void setDescription(string description) => this.description = description;
    public int getDuree() => duree;
    public void setDuree(int duree) => this.duree = duree;
    public string getRealisateur() => realisateur;
    public void setRealisateur(string realisateur) => this.realisateur = realisateur;
    public string getIdclassification() => idclassification;
    public void setIdclassification(string idclassification) => this.idclassification = idclassification;

    public CinemaClassification getClassification(DbConnection connection)
    {
        try
        {
            return (CinemaClassification)new CinemaClassification().getById(idclassification, "cinema_classification", connection);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.StackTrace);
            return new CinemaClassification();
        }
    }
}