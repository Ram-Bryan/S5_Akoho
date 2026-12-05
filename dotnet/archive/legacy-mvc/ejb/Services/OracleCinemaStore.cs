using System.Data;
using Akoho.Cinema.Ejb.Models;
using Oracle.ManagedDataAccess.Client;

namespace Akoho.Cinema.Ejb.Services;

public sealed class OracleCinemaStore(string connectionString) : ICinemaStore
{
    private const string StatusReserved = "CSTR000001";
    private const string StatusCancelled = "CSTR000002";
    private const string StatusExpired = "CSTR000003";
    private const string StatusPaid = "CSTR000004";
    public async Task<IReadOnlyList<CinemaRow>> ListAsync(string entity, string? search, CancellationToken cancellationToken = default)
    {
        CinemaEntityDefinition definition = CinemaCatalog.Get(entity);
        await using OracleConnection connection = await OpenAsync(cancellationToken);
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;

        string columns = SelectColumns(definition);
        string sql = $"SELECT {columns} FROM {definition.Table}";
        CinemaField[] searchable = definition.Fields.Where(field => field.Type is "text" or "textarea").ToArray();
        if (!string.IsNullOrWhiteSpace(search) && searchable.Length > 0)
        {
            sql += " WHERE " + string.Join(" OR ", searchable.Select((field, index) => $"UPPER({field.Name}) LIKE :q{index}"));
            for (int index = 0; index < searchable.Length; index++)
                command.Parameters.Add(new OracleParameter($"q{index}", $"%{search.Trim().ToUpperInvariant()}%"));
        }
        sql += " ORDER BY ID DESC";
        command.CommandText = sql;

        List<CinemaRow> rows = [];
        await using OracleDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) rows.Add(ReadRow(reader));
        return rows;
    }

    public async Task<CinemaRow?> FindAsync(string entity, string id, CancellationToken cancellationToken = default)
    {
        CinemaEntityDefinition definition = CinemaCatalog.Get(entity);
        await using OracleConnection connection = await OpenAsync(cancellationToken);
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = $"SELECT {SelectColumns(definition)} FROM {definition.Table} WHERE ID = :id";
        command.Parameters.Add(new OracleParameter("id", id));
        await using OracleDataReader reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadRow(reader) : null;
    }

    public async Task<IReadOnlyDictionary<string, IReadOnlyList<CinemaOption>>> LoadReferencesAsync(
        CinemaEntityDefinition definition,
        CancellationToken cancellationToken = default)
    {
        Dictionary<string, IReadOnlyList<CinemaOption>> result = new(StringComparer.OrdinalIgnoreCase);
        await using OracleConnection connection = await OpenAsync(cancellationToken);
        foreach (CinemaField field in definition.Fields.Where(field => field.Reference != null))
        {
            CinemaEntityDefinition reference = CinemaCatalog.Get(field.Reference!);
            string labelColumn = reference.Fields.FirstOrDefault(field => field.Type is "text" or "textarea")?.Name ?? "ID";
            using OracleCommand command = connection.CreateCommand();
            command.CommandText = $"SELECT ID, {labelColumn} FROM {reference.Table} ORDER BY {labelColumn}";
            List<CinemaOption> options = [];
            await using OracleDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                options.Add(new CinemaOption(Convert.ToString(reader.GetValue(0)) ?? string.Empty, Convert.ToString(reader.GetValue(1)) ?? string.Empty));
            result[field.Name] = options;
        }
        return result;
    }

    public async Task<IReadOnlyList<CinemaOption>> LoadOptionsAsync(string entity, CancellationToken cancellationToken = default)
    {
        CinemaEntityDefinition definition = CinemaCatalog.Get(entity);
        await using OracleConnection connection = await OpenAsync(cancellationToken);
        string table = definition.Table;
        string labelColumn = definition.Fields.FirstOrDefault(field => field.Type is "text" or "textarea")?.Name ?? "ID";
        string sql = entity.Equals("films-programmes", StringComparison.OrdinalIgnoreCase)
            ? "SELECT ID, PROGRAMMEFILM FROM cinema_detail_programme_lib ORDER BY PROGRAMMEFILM"
            : $"SELECT ID, {labelColumn} FROM {table} ORDER BY {labelColumn}";
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = sql;
        List<CinemaOption> options = [];
        await using OracleDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            options.Add(new CinemaOption(Convert.ToString(reader.GetValue(0)) ?? string.Empty, Convert.ToString(reader.GetValue(1)) ?? string.Empty));
        return options;
    }

    public async Task<string> SaveAsync(
        string entity,
        string? id,
        IReadOnlyDictionary<string, string?> values,
        CancellationToken cancellationToken = default)
    {
        CinemaEntityDefinition definition = CinemaCatalog.Get(entity);
        if (definition.ReadOnly) throw new InvalidOperationException("Cette entité est en lecture seule.");
        Dictionary<string, object?> data = BuildValues(definition, values, includeDefaults: id == null);
        await using OracleConnection connection = await OpenAsync(cancellationToken);
        await using OracleTransaction transaction = (OracleTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            string savedId = id ?? await NextIdAsync(connection, transaction, definition, cancellationToken);
            if (id == null)
            {
                List<string> columns = ["ID", .. data.Keys];
                string parameters = ":id, " + string.Join(", ", data.Keys.Select((_, index) => $":p{index}"));
                using OracleCommand command = CreateCommand(connection, transaction,
                    $"INSERT INTO {definition.Table} ({string.Join(", ", columns)}) VALUES ({parameters})");
                command.Parameters.Add(new OracleParameter("id", savedId));
                AddParameters(command, data.Values);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }
            else
            {
                if (data.Count == 0) throw new InvalidOperationException("Aucun champ modifiable n’a été transmis.");
                string assignments = string.Join(", ", data.Keys.Select((column, index) => $"{column} = :p{index}"));
                using OracleCommand command = CreateCommand(connection, transaction,
                    $"UPDATE {definition.Table} SET {assignments} WHERE ID = :id");
                AddParameters(command, data.Values);
                command.Parameters.Add(new OracleParameter("id", id));
                if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
                    throw new KeyNotFoundException("L’enregistrement n’existe plus.");
            }
            await transaction.CommitAsync(cancellationToken);
            return savedId;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task DeleteAsync(string entity, string id, CancellationToken cancellationToken = default)
    {
        CinemaEntityDefinition definition = CinemaCatalog.Get(entity);
        if (definition.ReadOnly) throw new InvalidOperationException("Cette entité est en lecture seule.");
        await using OracleConnection connection = await OpenAsync(cancellationToken);
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = $"DELETE FROM {definition.Table} WHERE ID = :id";
        command.Parameters.Add(new OracleParameter("id", id));
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
            throw new KeyNotFoundException("L’enregistrement n’existe plus.");
    }

    public async Task<string> CreateReservationAsync(CinemaReservationInput input, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(input.ClientId)) throw new InvalidOperationException("Le client est obligatoire.");
        if (string.IsNullOrWhiteSpace(input.DetailProgrammeId)) throw new InvalidOperationException("Le programme est obligatoire.");
        if (input.PlaceIds.Count == 0) throw new InvalidOperationException("Sélectionnez au moins une place.");
        if (input.PlaceIds.Distinct(StringComparer.OrdinalIgnoreCase).Count() != input.PlaceIds.Count)
            throw new InvalidOperationException("Une place ne peut être sélectionnée qu’une fois.");

        await using OracleConnection connection = await OpenAsync(cancellationToken);
        await using OracleTransaction transaction = (OracleTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            decimal basePrice = await GetProgrammePriceAsync(connection, transaction, input.DetailProgrammeId, input.ReservationDate, cancellationToken);
            string reservationId = await NextIdAsync(connection, transaction, CinemaCatalog.Get("reservations"), cancellationToken);
            using (OracleCommand command = CreateCommand(connection, transaction,
                "INSERT INTO cinema_reservation (ID, IDCLIENT, IDDETAILPROGRAMME, DATERESERVATION, IDSTATUTRESERVATION, ETAT, IDUSER) VALUES (:id, :client, :programme, :dateReservation, :status, 1, '0')"))
            {
                command.Parameters.Add(new OracleParameter("id", reservationId));
                command.Parameters.Add(new OracleParameter("client", input.ClientId));
                command.Parameters.Add(new OracleParameter("programme", input.DetailProgrammeId));
                command.Parameters.Add(new OracleParameter("dateReservation", OracleDbType.Date) { Value = input.ReservationDate.Date });
                command.Parameters.Add(new OracleParameter("status", StatusReserved));
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            foreach (string placeId in input.PlaceIds)
            {
                await EnsurePlaceMatchesProgrammeAsync(connection, transaction, placeId, input.DetailProgrammeId, cancellationToken);
                await EnsurePlaceAvailableAsync(connection, transaction, placeId, input.DetailProgrammeId, cancellationToken);
            }

            string?[] placeCategories = new string?[input.PlaceIds.Count];
            for (int index = 0; index < input.PlaceIds.Count; index++)
                placeCategories[index] = await GetPlaceCategoryAsync(connection, transaction, input.PlaceIds[index], cancellationToken);
            IReadOnlyList<DiscountRule> discounts = await GetTriggeredDiscountsAsync(connection, transaction, placeCategories,
                input.ReservationDate, cancellationToken);

            for (int index = 0; index < input.PlaceIds.Count; index++)
            {
                string placeId = input.PlaceIds[index];
                decimal price = basePrice + await GetPlaceSupplementAsync(connection, transaction, placeId, input.ReservationDate, cancellationToken);
                decimal percentage = placeCategories[index] == null ? 0 : discounts
                    .Where(rule => string.Equals(rule.TargetCategory, placeCategories[index], StringComparison.OrdinalIgnoreCase))
                    .Sum(rule => rule.Percentage);
                if (percentage > 0) price = decimal.Round(price * (100m - Math.Min(100m, percentage)) / 100m, 2, MidpointRounding.AwayFromZero);
                await InsertReservationDetailAsync(connection, transaction, reservationId, placeId, price, cancellationToken);
            }

            await InsertStatusHistoryAsync(connection, transaction, reservationId, StatusReserved, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return reservationId;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task PayReservationAsync(string reservationId, CancellationToken cancellationToken = default)
    {
        await using OracleConnection connection = await OpenAsync(cancellationToken);
        await using OracleTransaction transaction = (OracleTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            using OracleCommand statusCommand = CreateCommand(connection, transaction,
                "SELECT IDSTATUTRESERVATION FROM cinema_reservation WHERE ID = :id FOR UPDATE");
            statusCommand.Parameters.Add(new OracleParameter("id", reservationId));
            object? status = await statusCommand.ExecuteScalarAsync(cancellationToken);
            if (status == null || status == DBNull.Value) throw new KeyNotFoundException("Réservation introuvable.");
            if (!string.Equals(Convert.ToString(status), StatusReserved, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Seule une réservation au statut réservé peut être payée.");

            string invoiceId = await NextIdAsync(connection, transaction, CinemaCatalog.Get("factures"), cancellationToken);
            decimal total;
            using (OracleCommand totalCommand = CreateCommand(connection, transaction,
                "SELECT NVL(SUM(PRIXUNITAIRE), 0) FROM cinema_detail_reservation WHERE IDRESERVATION = :id AND ETAT <> 0"))
            {
                totalCommand.Parameters.Add(new OracleParameter("id", reservationId));
                total = Convert.ToDecimal(await totalCommand.ExecuteScalarAsync(cancellationToken) ?? 0m);
            }

            using (OracleCommand invoiceCommand = CreateCommand(connection, transaction,
                "INSERT INTO cinema_facture_client (ID, NUMERO, IDRESERVATION, DATEFACTURE, ETAT, IDUSER) VALUES (:id, :number, :reservation, TRUNC(SYSDATE), 11, '0')"))
            {
                invoiceCommand.Parameters.Add(new OracleParameter("id", invoiceId));
                invoiceCommand.Parameters.Add(new OracleParameter("number", "CIN-" + invoiceId));
                invoiceCommand.Parameters.Add(new OracleParameter("reservation", reservationId));
                await invoiceCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            CinemaEntityDefinition paymentDefinition = CinemaCatalog.Get("paiements");
            string paymentId = await NextIdAsync(connection, transaction, paymentDefinition, cancellationToken);
            using (OracleCommand paymentCommand = CreateCommand(connection, transaction,
                "INSERT INTO cinema_paiement (ID, IDFACTURE, DATY, MONTANT, IDUSER) VALUES (:id, :invoice, SYSDATE, :amount, '0')"))
            {
                paymentCommand.Parameters.Add(new OracleParameter("id", paymentId));
                paymentCommand.Parameters.Add(new OracleParameter("invoice", invoiceId));
                paymentCommand.Parameters.Add(new OracleParameter("amount", OracleDbType.Decimal) { Value = total });
                await paymentCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            using (OracleCommand updateCommand = CreateCommand(connection, transaction,
                "UPDATE cinema_reservation SET IDSTATUTRESERVATION = :status WHERE ID = :id"))
            {
                updateCommand.Parameters.Add(new OracleParameter("status", StatusPaid));
                updateCommand.Parameters.Add(new OracleParameter("id", reservationId));
                await updateCommand.ExecuteNonQueryAsync(cancellationToken);
            }
            await InsertStatusHistoryAsync(connection, transaction, reservationId, StatusPaid, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task EnsurePlaceAvailableAsync(OracleConnection connection, OracleTransaction transaction,
        string placeId, string detailProgrammeId, CancellationToken cancellationToken)
    {
        using OracleCommand command = CreateCommand(connection, transaction,
            "SELECT COUNT(*) FROM cinema_detail_reservation detail JOIN cinema_reservation reservation ON reservation.ID = detail.IDRESERVATION " +
            "WHERE detail.IDPLACE = :place AND reservation.IDDETAILPROGRAMME = :programme AND reservation.IDSTATUTRESERVATION NOT IN (:cancelled, :expired)");
        command.Parameters.Add(new OracleParameter("place", placeId));
        command.Parameters.Add(new OracleParameter("programme", detailProgrammeId));
        command.Parameters.Add(new OracleParameter("cancelled", StatusCancelled));
        command.Parameters.Add(new OracleParameter("expired", StatusExpired));
        if (Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0)
            throw new InvalidOperationException($"La place {placeId} n’est plus disponible pour cette séance.");
    }

    private static async Task EnsurePlaceMatchesProgrammeAsync(OracleConnection connection, OracleTransaction transaction,
        string placeId, string detailProgrammeId, CancellationToken cancellationToken)
    {
        using OracleCommand command = CreateCommand(connection, transaction,
            "SELECT COUNT(*) FROM cinema_place pl JOIN cinema_range r ON r.ID = pl.IDRANGE " +
            "JOIN cinema_programme p ON p.ID = (SELECT IDPROGRAMME FROM cinema_detail_programme WHERE ID = :detail) " +
            "WHERE pl.ID = :place AND r.IDSALLE = p.IDSALLE");
        command.Parameters.Add(new OracleParameter("detail", detailProgrammeId));
        command.Parameters.Add(new OracleParameter("place", placeId));
        if (Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) == 0)
            throw new InvalidOperationException($"La place {placeId} n’appartient pas à la salle de cette séance.");
    }

    private static async Task<decimal> GetProgrammePriceAsync(OracleConnection connection, OracleTransaction transaction,
        string detailProgrammeId, DateTime date, CancellationToken cancellationToken)
    {
        using OracleCommand command = CreateCommand(connection, transaction,
            "SELECT NVL((SELECT prix FROM (SELECT h.prix FROM cinema_hist_prix_programme h WHERE h.IDPROGRAMME = p.ID AND TRUNC(h.DATEDEBUT) <= TRUNC(:dateRef) ORDER BY h.DATEDEBUT DESC) WHERE ROWNUM = 1), p.PRIX) " +
            "FROM cinema_detail_programme d JOIN cinema_programme p ON p.ID = d.IDPROGRAMME WHERE d.ID = :detailId");
        command.Parameters.Add(new OracleParameter("dateRef", OracleDbType.Date) { Value = date.Date });
        command.Parameters.Add(new OracleParameter("detailId", detailProgrammeId));
        object? value = await command.ExecuteScalarAsync(cancellationToken);
        if (value == null || value == DBNull.Value) throw new InvalidOperationException("Programme introuvable.");
        return Convert.ToDecimal(value);
    }

    private static async Task<decimal> GetPlaceSupplementAsync(OracleConnection connection, OracleTransaction transaction,
        string placeId, DateTime date, CancellationToken cancellationToken)
    {
        using OracleCommand command = CreateCommand(connection, transaction,
            "SELECT NVL((SELECT prixsupplement FROM (SELECT h.prixsupplement FROM cinema_hist_prix_cat_range h WHERE h.IDCATEGORIERANGE = r.IDCATEGORIERANGE AND TRUNC(h.DATEDEBUT) <= TRUNC(:dateRef) ORDER BY h.DATEDEBUT DESC) WHERE ROWNUM = 1), c.PRIX) " +
            "FROM cinema_place pl JOIN cinema_range r ON r.ID = pl.IDRANGE JOIN cinema_categorie_range c ON c.ID = r.IDCATEGORIERANGE WHERE pl.ID = :placeId");
        command.Parameters.Add(new OracleParameter("dateRef", OracleDbType.Date) { Value = date.Date });
        command.Parameters.Add(new OracleParameter("placeId", placeId));
        object? value = await command.ExecuteScalarAsync(cancellationToken);
        if (value == null || value == DBNull.Value) throw new InvalidOperationException($"Place introuvable: {placeId}");
        return Convert.ToDecimal(value);
    }

    private static async Task<string?> GetPlaceCategoryAsync(OracleConnection connection, OracleTransaction transaction,
        string placeId, CancellationToken cancellationToken)
    {
        using OracleCommand command = CreateCommand(connection, transaction,
            "SELECT r.IDCATEGORIERANGE FROM cinema_place pl JOIN cinema_range r ON r.ID = pl.IDRANGE WHERE pl.ID = :placeId");
        command.Parameters.Add(new OracleParameter("placeId", placeId));
        object? value = await command.ExecuteScalarAsync(cancellationToken);
        return value == null || value == DBNull.Value ? null : Convert.ToString(value);
    }

    private static async Task<IReadOnlyList<DiscountRule>> GetTriggeredDiscountsAsync(OracleConnection connection,
        OracleTransaction transaction, IReadOnlyList<string?> categories, DateTime date, CancellationToken cancellationToken)
    {
        using OracleCommand command = CreateCommand(connection, transaction,
            "SELECT IDCATEGORIE, SEUILPLACE, POURCENTAGE, IDCATEGORIETARGET FROM cinema_remise " +
            "WHERE TRUNC(DATYDEBUT) <= TRUNC(:dateRef) AND (DATYFIN IS NULL OR TRUNC(DATYFIN) >= TRUNC(:dateRef))");
        command.Parameters.Add(new OracleParameter("dateRef", OracleDbType.Date) { Value = date.Date });
        List<DiscountRule> active = [];
        await using OracleDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            string source = Convert.ToString(reader.GetValue(0)) ?? string.Empty;
            int threshold = Convert.ToInt32(reader.GetValue(1));
            int count = categories.Count(category => string.Equals(category, source, StringComparison.OrdinalIgnoreCase));
            if (count < threshold) continue;
            active.Add(new DiscountRule(source, threshold, Convert.ToDecimal(reader.GetValue(2)), Convert.ToString(reader.GetValue(3)) ?? string.Empty));
        }

        return active
            .GroupBy(rule => (rule.SourceCategory, rule.TargetCategory), StringTupleComparer.Instance)
            .Select(group => group.OrderByDescending(rule => rule.Threshold).First())
            .ToArray();
    }

    private async Task InsertReservationDetailAsync(OracleConnection connection, OracleTransaction transaction,
        string reservationId, string placeId, decimal price, CancellationToken cancellationToken)
    {
        string detailId = await NextIdAsync(connection, transaction, new CinemaEntityDefinition(
            "reservation-detail", "Détail réservation", "cinema_detail_reservation", "getseq_cinema_det_reserv", "CDR", []), cancellationToken);
        using OracleCommand command = CreateCommand(connection, transaction,
            "INSERT INTO cinema_detail_reservation (ID, IDRESERVATION, IDPLACE, ETAT, IDUSER, PRIXUNITAIRE) VALUES (:id, :reservation, :place, 1, '0', :price)");
        command.Parameters.Add(new OracleParameter("id", detailId));
        command.Parameters.Add(new OracleParameter("reservation", reservationId));
        command.Parameters.Add(new OracleParameter("place", placeId));
        command.Parameters.Add(new OracleParameter("price", OracleDbType.Decimal) { Value = price });
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task InsertStatusHistoryAsync(OracleConnection connection, OracleTransaction transaction,
        string reservationId, string statusId, CancellationToken cancellationToken)
    {
        CinemaEntityDefinition history = new("reservation-history", "Historique réservation", "cinema_hist_statut_reserv", "getseq_cinema_hist_statut_res", "CHSR", []);
        string historyId = await NextIdAsync(connection, transaction, history, cancellationToken);
        using OracleCommand command = CreateCommand(connection, transaction,
            "INSERT INTO cinema_hist_statut_reserv (ID, IDSTATUTRESERVATION, IDRESERVATION, DATEHIST) VALUES (:id, :status, :reservation, SYSDATE)");
        command.Parameters.Add(new OracleParameter("id", historyId));
        command.Parameters.Add(new OracleParameter("status", statusId));
        command.Parameters.Add(new OracleParameter("reservation", reservationId));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static Dictionary<string, object?> BuildValues(CinemaEntityDefinition definition,
        IReadOnlyDictionary<string, string?> source, bool includeDefaults)
    {
        Dictionary<string, object?> values = new(StringComparer.OrdinalIgnoreCase);
        foreach (CinemaField field in definition.Fields)
        {
            if (!field.Editable)
            {
                if (includeDefaults && field.DefaultValue != null) values[field.Name] = ConvertValue(field, field.DefaultValue);
                continue;
            }
            if (source.TryGetValue(field.Name, out string? text) && !string.IsNullOrWhiteSpace(text))
                values[field.Name] = ConvertValue(field, text);
            else if (includeDefaults && field.DefaultValue != null)
                values[field.Name] = ConvertValue(field, field.DefaultValue);
            else if (field.Required)
                throw new InvalidOperationException($"Le champ « {field.Label} » est obligatoire.");
        }
        return values;
    }

    private static object ConvertValue(CinemaField field, string value) => field.Type switch
    {
        "number" when decimal.TryParse(value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal number) => number,
        "number" => throw new InvalidOperationException($"Valeur numérique invalide pour « {field.Label} ».") ,
        "date" when DateTime.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, out DateTime date) => date.Date,
        _ => value.Trim()
    };

    private async Task<string> NextIdAsync(OracleConnection connection, OracleTransaction transaction,
        CinemaEntityDefinition definition, CancellationToken cancellationToken)
    {
        for (int attempt = 0; attempt < 1000; attempt++)
        {
            using OracleCommand sequence = CreateCommand(connection, transaction, $"SELECT {definition.SequenceFunction} FROM DUAL");
            object? result = await sequence.ExecuteScalarAsync(cancellationToken);
            if (result == null || result == DBNull.Value) throw new InvalidOperationException($"Séquence absente pour {definition.Table}.");
            string candidate = definition.Prefix + Convert.ToInt64(result, System.Globalization.CultureInfo.InvariantCulture)
                .ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
            using OracleCommand exists = CreateCommand(connection, transaction, $"SELECT COUNT(*) FROM {definition.Table} WHERE ID = :id");
            exists.Parameters.Add(new OracleParameter("id", candidate));
            if (Convert.ToInt32(await exists.ExecuteScalarAsync(cancellationToken)) == 0) return candidate;
        }
        throw new InvalidOperationException($"Impossible de générer un identifiant libre pour {definition.Table}.");
    }

    private async Task<OracleConnection> OpenAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configurez ConnectionStrings:CinemaOracle ou CINEMA_ORACLE_CONNECTION_STRING.");
        OracleConnection connection = new(connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private static OracleCommand CreateCommand(OracleConnection connection, OracleTransaction transaction, string sql)
    {
        OracleCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.BindByName = true;
        command.CommandText = sql;
        return command;
    }

    private static void AddParameters(OracleCommand command, IEnumerable<object?> values)
    {
        int index = 0;
        foreach (object? value in values)
            command.Parameters.Add(new OracleParameter($"p{index++}", value ?? DBNull.Value));
    }

    private static string SelectColumns(CinemaEntityDefinition definition) => definition.Fields.Count == 0
        ? "*"
        : "ID, " + string.Join(", ", definition.Fields.Select(field => field.Name));

    private static CinemaRow ReadRow(OracleDataReader reader)
    {
        Dictionary<string, object?> values = new(StringComparer.OrdinalIgnoreCase);
        for (int index = 0; index < reader.FieldCount; index++)
            values[reader.GetName(index)] = reader.IsDBNull(index) ? null : reader.GetValue(index);
        return new CinemaRow(values);
    }

    private sealed record DiscountRule(string SourceCategory, int Threshold, decimal Percentage, string TargetCategory);

    private sealed class StringTupleComparer : IEqualityComparer<(string SourceCategory, string TargetCategory)>
    {
        public static readonly StringTupleComparer Instance = new();
        public bool Equals((string SourceCategory, string TargetCategory) x, (string SourceCategory, string TargetCategory) y) =>
            string.Equals(x.SourceCategory, y.SourceCategory, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.TargetCategory, y.TargetCategory, StringComparison.OrdinalIgnoreCase);
        public int GetHashCode((string SourceCategory, string TargetCategory) value) =>
            HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(value.SourceCategory), StringComparer.OrdinalIgnoreCase.GetHashCode(value.TargetCategory));
    }
}