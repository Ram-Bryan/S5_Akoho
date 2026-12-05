using Akoho.Cinema.Ejb.Models;

namespace Akoho.Cinema.War.Models;

public sealed record CinemaListViewModel(
    CinemaEntityDefinition Definition,
    IReadOnlyList<CinemaRow> Rows,
    string? Search,
    string? Notice = null,
    string? Error = null);

public sealed class CinemaEditViewModel
{
    public required CinemaEntityDefinition Definition { get; init; }
    public string? Id { get; init; }
    public Dictionary<string, string?> Values { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyDictionary<string, IReadOnlyList<CinemaOption>> References { get; init; } =
        new Dictionary<string, IReadOnlyList<CinemaOption>>(StringComparer.OrdinalIgnoreCase);
    public string? Error { get; init; }
    public bool IsEdit => !string.IsNullOrEmpty(Id);
}

public sealed class CinemaReservationViewModel
{
    public IReadOnlyList<CinemaOption> Clients { get; init; } = [];
    public IReadOnlyList<CinemaOption> Programmes { get; init; } = [];
    public IReadOnlyList<CinemaOption> Places { get; init; } = [];
    public string ClientId { get; set; } = string.Empty;
    public string DetailProgrammeId { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; } = DateTime.Today;
    public List<string> PlaceIds { get; set; } = [];
    public string? Error { get; init; }
}