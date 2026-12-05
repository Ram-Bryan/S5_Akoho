using Akoho.Cinema.Ejb.Models;

namespace Akoho.Cinema.Ejb.Services;

public interface ICinemaStore
{
    Task<IReadOnlyList<CinemaRow>> ListAsync(string entity, string? search, CancellationToken cancellationToken = default);
    Task<CinemaRow?> FindAsync(string entity, string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<string, IReadOnlyList<CinemaOption>>> LoadReferencesAsync(CinemaEntityDefinition definition, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CinemaOption>> LoadOptionsAsync(string entity, CancellationToken cancellationToken = default);
    Task<string> SaveAsync(string entity, string? id, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken = default);
    Task DeleteAsync(string entity, string id, CancellationToken cancellationToken = default);
    Task<string> CreateReservationAsync(CinemaReservationInput input, CancellationToken cancellationToken = default);
    Task PayReservationAsync(string reservationId, CancellationToken cancellationToken = default);
}