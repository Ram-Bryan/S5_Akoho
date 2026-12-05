namespace Akoho.Cinema.Ejb.Models;

public sealed record CinemaField(
    string Name,
    string Label,
    string Type = "text",
    bool Required = false,
    string? Reference = null,
    string? DefaultValue = null,
    bool Visible = true,
    bool Editable = true);

public sealed record CinemaEntityDefinition(
    string Key,
    string Title,
    string Table,
    string SequenceFunction,
    string Prefix,
    IReadOnlyList<CinemaField> Fields,
    bool ReadOnly = false)
{
    public CinemaField? FindField(string name) => Fields.FirstOrDefault(field =>
        string.Equals(field.Name, name, StringComparison.OrdinalIgnoreCase));
}

public sealed record CinemaRow(IReadOnlyDictionary<string, object?> Values)
{
    public string Id => Convert.ToString(Values.GetValueOrDefault("ID"), System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
}

public sealed record CinemaOption(string Id, string Label);

public sealed record CinemaReservationInput(
    string ClientId,
    string DetailProgrammeId,
    DateTime ReservationDate,
    IReadOnlyList<string> PlaceIds);

public static class CinemaCatalog
{
    private static readonly IReadOnlyDictionary<string, CinemaEntityDefinition> Definitions =
        new Dictionary<string, CinemaEntityDefinition>(StringComparer.OrdinalIgnoreCase)
        {
            ["categories"] = new("categories", "Catégories", "cinema_categorie", "getseq_cinema_categorie", "CCAT",
                [new("libelle", "Libellé", Required: true)]),
            ["classifications"] = new("classifications", "Classifications", "cinema_classification", "getseq_cinema_classification", "CCLF",
                [new("limite", "Âge minimum", "number", Required: true), new("libelle", "Libellé", Required: true)]),
            ["films"] = new("films", "Films", "cinema_film", "getseq_cinema_film", "CFIL",
                [new("titre", "Titre", Required: true), new("description", "Description", "textarea"),
                 new("duree", "Durée (min.)", "number", Required: true), new("realisateur", "Réalisateur", Required: true),
                 new("idclassification", "Classification", "select", Reference: "classifications")]),
            ["salles"] = new("salles", "Salles", "cinema_salle", "getseq_cinema_salle", "CSAL",
                [new("libelle", "Libellé", Required: true)]),
            ["categories-range"] = new("categories-range", "Catégories de places", "cinema_categorie_range", "getseq_cinema_categorie_range", "CCRG",
                [new("libelle", "Libellé", Required: true), new("prix", "Supplément (Ar)", "number", Required: true, DefaultValue: "0")]),
            ["ranges"] = new("ranges", "Ranges", "cinema_range", "getseq_cinema_range", "CRNG",
                [new("libelle", "Libellé", Required: true), new("idsalle", "Salle", "select", Required: true, Reference: "salles"),
                 new("idcategorierange", "Catégorie", "select", Required: true, Reference: "categories-range"),
                 new("etat", "État", "number", DefaultValue: "1", Visible: false), new("iduser", "Utilisateur", DefaultValue: "0", Visible: false)]),
            ["places"] = new("places", "Places", "cinema_place", "getseq_cinema_place", "CPLA",
                [new("libelle", "Place", Required: true), new("idrange", "Range", "select", Required: true, Reference: "ranges"),
                 new("etat", "État", "number", DefaultValue: "1", Visible: false), new("iduser", "Utilisateur", DefaultValue: "0", Visible: false)]),
            ["clients"] = new("clients", "Clients", "cinema_client", "getseq_cinema_client", "CCLI",
                [new("nom", "Nom", Required: true)]),
            ["programmes"] = new("programmes", "Programmes", "cinema_programme", "getseq_cinema_programme", "CPRG",
                [new("idsalle", "Salle", "select", Required: true, Reference: "salles"),
                 new("datedebut", "Date de début", "date", Required: true), new("heuredebut", "Heure", "time", Required: true),
                 new("prix", "Prix de base (Ar)", "number", Required: true, DefaultValue: "0"),
                 new("etat", "État", "number", DefaultValue: "1", Visible: false), new("iduser", "Utilisateur", DefaultValue: "0", Visible: false)]),
            ["films-programmes"] = new("films-programmes", "Films programmés", "cinema_detail_programme", "getseq_cinema_detail_programme", "CDPR",
                [new("idprogramme", "Programme", "select", Required: true, Reference: "programmes"),
                 new("idfilm", "Film", "select", Required: true, Reference: "films"), new("rang", "Rang", "number", Required: true, DefaultValue: "1"),
                 new("etat", "État", "number", DefaultValue: "1", Visible: false), new("iduser", "Utilisateur", DefaultValue: "0", Visible: false)]),
            ["prix-programme"] = new("prix-programme", "Historique des prix programme", "cinema_hist_prix_programme", "getseq_cin_hist_prix_prog", "CHPP",
                [new("idprogramme", "Programme", "select", Required: true, Reference: "programmes"),
                 new("prix", "Prix (Ar)", "number", Required: true), new("datedebut", "Valide à partir du", "date", Required: true)]),
            ["prix-categorie"] = new("prix-categorie", "Historique des suppléments", "cinema_hist_prix_cat_range", "getseq_cin_hist_prix_cat_rng", "CHPR",
                [new("idcategorierange", "Catégorie", "select", Required: true, Reference: "categories-range"),
                 new("prixsupplement", "Supplément (Ar)", "number", Required: true), new("datedebut", "Valide à partir du", "date", Required: true)]),
            ["remises"] = new("remises", "Règles de remise", "cinema_remise", "getseq_cinema_remise", "CREM",
                [new("idcategorie", "Catégorie source", "select", Required: true, Reference: "categories-range"),
                 new("seuilplace", "Seuil de places", "number", Required: true), new("pourcentage", "Remise (%)", "number", Required: true),
                 new("idcategorietarget", "Catégorie bénéficiaire", "select", Required: true, Reference: "categories-range"),
                 new("datydebut", "Date début", "date", Required: true), new("datyfin", "Date fin", "date")]),
            ["statuts"] = new("statuts", "Statuts réservation", "cinema_statut_reservation", "getseq_cinema_statut_reserv", "CSTR",
                [new("libelle", "Libellé", Required: true)]),
            ["reservations"] = new("reservations", "Réservations", "cinema_reservation", "getseq_cinema_reservation", "CRES", [], ReadOnly: true),
            ["factures"] = new("factures", "Factures cinéma", "cinema_facture_client", "getseq_cinema_facture_client", "CFCT", [], ReadOnly: true),
            ["paiements"] = new("paiements", "Paiements", "cinema_paiement", "getseq_cinema_paiement", "CPAI", [], ReadOnly: true)
        };

    public static IReadOnlyCollection<CinemaEntityDefinition> All => Definitions.Values.ToArray();

    public static bool TryGet(string key, out CinemaEntityDefinition definition) => Definitions.TryGetValue(key, out definition!);

    public static CinemaEntityDefinition Get(string key) =>
        Definitions.TryGetValue(key, out CinemaEntityDefinition? definition)
            ? definition
            : throw new KeyNotFoundException($"Entité Cinema inconnue: {key}");
}