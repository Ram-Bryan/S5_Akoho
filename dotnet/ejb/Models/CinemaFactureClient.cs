using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class CinemaFactureClient : ClassEtat
{
    public CinemaFactureClient() { setNomTable("cinema_facture_client"); }
    public string id { get; set; }
    public string numero { get; set; }
    public string idreservation { get; set; }
    public DateTime? datefacture { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk("CFAC", "getseq_cinema_facture_client");
        id = makePK(connection);
    }
    public override string[] getMotCles() => new[] { "numero", "idreservation" };
    public override string[] getValMotCles() => new[] { "numero", "idreservation" };
    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getNumero() => numero;
    public void setNumero(string numero) => this.numero = numero;
    public string getIdreservation() => idreservation;
    public void setIdreservation(string idreservation) => this.idreservation = idreservation;
    public DateTime? getDatefacture() => datefacture;
    public void setDatefacture(DateTime? datefacture) => this.datefacture = datefacture;

    public static string genererNumero(DbConnection connection)
    {
        string prefix = "FC" + DateTime.Now.Year;
        using DbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT NVL(MAX(numero), '" + prefix + "000000') "
            + "FROM cinema_facture_client WHERE numero LIKE '" + prefix + "%'";
        object value = command.ExecuteScalar();
        string max = value == null || value == DBNull.Value ? prefix + "000000" : Convert.ToString(value);
        long sequence = long.Parse(max.Substring(prefix.Length), System.Globalization.CultureInfo.InvariantCulture) + 1;
        return prefix + sequence.ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
    }

    public override void controler(DbConnection connection)
    {
        if (string.IsNullOrWhiteSpace(numero)) throw new Exception("Numéro de facture obligatoire");
        if (string.IsNullOrWhiteSpace(idreservation)) throw new Exception("Réservation obligatoire");
        if (datefacture == null) datefacture = ApjCore.Utilitaire.Utilitaire.dateDuJourSql();

        string whereNumero = " AND numero = '" + numero.Replace("'", "''") + "' ";
        if (id != null) whereNumero += " AND id <> '" + id.Replace("'", "''") + "' ";
        CinemaFactureClient[] matchingNumbers = (CinemaFactureClient[])CGenUtil.rechercher(
            new CinemaFactureClient(), null, null, connection, whereNumero);
        if (matchingNumbers != null && matchingNumbers.Length > 0)
            throw new Exception("Le numéro " + numero + " existe déjà");

        string whereReservation = " AND idreservation = '" + idreservation.Replace("'", "''") + "' ";
        if (id != null) whereReservation += " AND id <> '" + id.Replace("'", "''") + "' ";
        CinemaFactureClient[] matchingReservations = (CinemaFactureClient[])CGenUtil.rechercher(
            new CinemaFactureClient(), null, null, connection, whereReservation);
        if (matchingReservations != null && matchingReservations.Length > 0)
            throw new Exception("Une facture existe déjà pour la réservation " + idreservation);
    }

    public double getMontantTotal(DbConnection connection)
    {
        if (idreservation == null) return 0.0;
        CinemaReservation reservation = new CinemaReservation();
        reservation.setId(idreservation);
        CinemaReservation[] reservations = (CinemaReservation[])CGenUtil.rechercher(
            reservation, null, null, connection, "");
        return reservations == null || reservations.Length == 0 ? 0.0 : reservations[0].getMontantTotal(connection);
    }
}