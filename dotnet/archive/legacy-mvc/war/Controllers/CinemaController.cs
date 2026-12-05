using Akoho.Cinema.Ejb.Models;
using Akoho.Cinema.Ejb.Services;
using Akoho.Cinema.War.Models;
using Microsoft.AspNetCore.Mvc;

namespace Akoho.Cinema.War.Controllers;

[Route("cinema")]
public sealed class CinemaController(ICinemaStore store, ILogger<CinemaController> logger) : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View(CinemaCatalog.All.OrderBy(entity => entity.Title).ToArray());

    [HttpGet("{entity}")]
    public async Task<IActionResult> List(string entity, string? q, CancellationToken cancellationToken)
    {
        if (!CinemaCatalog.TryGet(entity, out CinemaEntityDefinition definition)) return NotFound();
        try
        {
            IReadOnlyList<CinemaRow> rows = await store.ListAsync(entity, q, cancellationToken);
            return View("List", new CinemaListViewModel(definition, rows, q, TempData["Notice"] as string));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to read Cinema entity {Entity}", entity);
            return View("List", new CinemaListViewModel(definition, [], q, Error: "Connexion Oracle impossible. Vérifiez la configuration et le schéma Cinema."));
        }
    }

    [HttpGet("{entity}/create")]
    public async Task<IActionResult> Create(string entity, CancellationToken cancellationToken)
    {
        if (!CinemaCatalog.TryGet(entity, out CinemaEntityDefinition definition)) return NotFound();
        if (definition.ReadOnly) return BadRequest();
        return View("Form", await NewFormAsync(definition, cancellationToken));
    }

    [HttpPost("{entity}/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string entity, CinemaEditViewModel posted, CancellationToken cancellationToken)
    {
        if (!CinemaCatalog.TryGet(entity, out CinemaEntityDefinition definition)) return NotFound();
        try
        {
            string id = await store.SaveAsync(entity, null, posted.Values, cancellationToken);
            TempData["Notice"] = $"{definition.Title.TrimEnd('s')} créé(e) : {id}";
            return RedirectToAction(nameof(List), new { entity });
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Unable to create Cinema entity {Entity}", entity);
            return View("Form", await NewFormAsync(definition, cancellationToken, posted.Values,
                "Enregistrement impossible. Vérifiez les champs et les contraintes Oracle."));
        }
    }

    [HttpGet("{entity}/edit/{id}")]
    public async Task<IActionResult> Edit(string entity, string id, CancellationToken cancellationToken)
    {
        if (!CinemaCatalog.TryGet(entity, out CinemaEntityDefinition definition)) return NotFound();
        CinemaRow? row = await store.FindAsync(entity, id, cancellationToken);
        if (row == null) return NotFound();
        Dictionary<string, string?> values = definition.Fields.ToDictionary(
            field => field.Name,
            field => FormatValue(row.Values.GetValueOrDefault(field.Name)),
            StringComparer.OrdinalIgnoreCase);
        return View("Form", await NewFormAsync(definition, cancellationToken, values, id: id));
    }

    [HttpPost("{entity}/edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string entity, string id, CinemaEditViewModel posted, CancellationToken cancellationToken)
    {
        if (!CinemaCatalog.TryGet(entity, out CinemaEntityDefinition definition)) return NotFound();
        try
        {
            await store.SaveAsync(entity, id, posted.Values, cancellationToken);
            TempData["Notice"] = "Modifications enregistrées.";
            return RedirectToAction(nameof(List), new { entity });
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Unable to update Cinema entity {Entity} {Id}", entity, id);
            return View("Form", await NewFormAsync(definition, cancellationToken, posted.Values,
                "Modification impossible. Vérifiez les champs et les contraintes Oracle.", id));
        }
    }

    [HttpPost("{entity}/delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string entity, string id, CancellationToken cancellationToken)
    {
        if (!CinemaCatalog.TryGet(entity, out _)) return NotFound();
        try
        {
            await store.DeleteAsync(entity, id, cancellationToken);
            TempData["Notice"] = "Enregistrement supprimé.";
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Unable to delete Cinema entity {Entity} {Id}", entity, id);
            TempData["Error"] = "Suppression impossible : cet enregistrement est probablement utilisé par une autre donnée.";
        }
        return RedirectToAction(nameof(List), new { entity });
    }

    [HttpGet("reservations/create")]
    public async Task<IActionResult> Reservation(CancellationToken cancellationToken) =>
        View("Reservation", await NewReservationAsync(cancellationToken));

    [HttpPost("reservations/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reservation(CinemaReservationViewModel posted, CancellationToken cancellationToken)
    {
        try
        {
            string id = await store.CreateReservationAsync(new CinemaReservationInput(
                posted.ClientId, posted.DetailProgrammeId, posted.ReservationDate, posted.PlaceIds), cancellationToken);
            TempData["Notice"] = $"Réservation créée : {id}";
            return RedirectToAction(nameof(List), new { entity = "reservations" });
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Unable to create Cinema reservation");
            CinemaReservationViewModel model = await NewReservationAsync(cancellationToken);
            model.ClientId = posted.ClientId;
            model.DetailProgrammeId = posted.DetailProgrammeId;
            model.ReservationDate = posted.ReservationDate;
            model.PlaceIds = posted.PlaceIds;
            return View("Reservation", CopyWithError(model, "Réservation non créée. Vérifiez la séance, le client et les places."));
        }
    }

    [HttpPost("reservations/{id}/pay")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(string id, CancellationToken cancellationToken)
    {
        try
        {
            await store.PayReservationAsync(id, cancellationToken);
            TempData["Notice"] = "Réservation payée et facture créée.";
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Unable to pay Cinema reservation {Id}", id);
            TempData["Error"] = "Paiement impossible. Vérifiez le statut et les tables de facturation.";
        }
        return RedirectToAction(nameof(List), new { entity = "reservations" });
    }

    private async Task<CinemaEditViewModel> NewFormAsync(CinemaEntityDefinition definition, CancellationToken cancellationToken,
        Dictionary<string, string?>? values = null, string? error = null, string? id = null)
    {
        IReadOnlyDictionary<string, IReadOnlyList<CinemaOption>> references =
            await store.LoadReferencesAsync(definition, cancellationToken);
        Dictionary<string, string?> formValues = values ?? definition.Fields
            .Where(field => field.DefaultValue != null)
            .ToDictionary(field => field.Name, field => field.DefaultValue, StringComparer.OrdinalIgnoreCase);
        return new CinemaEditViewModel { Definition = definition, Id = id, Values = formValues, References = references, Error = error };
    }

    private async Task<CinemaReservationViewModel> NewReservationAsync(CancellationToken cancellationToken)
    {
        return new CinemaReservationViewModel
        {
            Clients = await store.LoadOptionsAsync("clients", cancellationToken),
            Programmes = await store.LoadOptionsAsync("films-programmes", cancellationToken),
            Places = await store.LoadOptionsAsync("places", cancellationToken)
        };
    }

    private static CinemaReservationViewModel CopyWithError(CinemaReservationViewModel source, string error) => new()
    {
        Clients = source.Clients,
        Programmes = source.Programmes,
        Places = source.Places,
        ClientId = source.ClientId,
        DetailProgrammeId = source.DetailProgrammeId,
        ReservationDate = source.ReservationDate,
        PlaceIds = source.PlaceIds,
        Error = error
    };

    private static string? FormatValue(object? value) => value switch
    {
        null or DBNull => null,
        DateTime date => date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
        decimal amount => amount.ToString(System.Globalization.CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture)
    };
}