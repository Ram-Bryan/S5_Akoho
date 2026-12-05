using ApjCore.Bean;

namespace cinema;

public sealed class CinemaFilm : CinemaMapTable
{
    public CinemaFilm() : base("cinema_film") { }
    protected override string pkPrefix => "CFIL";
    protected override string sequenceFunction => "getseq_cinema_film";
    public string titre { get; set; }
    public string description { get; set; }
    public int duree { get; set; }
    public string realisateur { get; set; }
    public string idclassification { get; set; }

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
}