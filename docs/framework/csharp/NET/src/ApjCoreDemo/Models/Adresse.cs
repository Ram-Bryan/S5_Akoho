using System.Data.Common;
using ApjCore.Bean;

namespace ApjCoreDemo.Models;

public class Adresse : ClassFille
{
    public string id { get; set; }
    public string id_personne { get; set; }
    public string adresse { get; set; }

    public Adresse()
    {
        setNomTable("adresse");
        setLiaisonMere("id_personne");
        preparePk("A", "seq_adresse.nextval");
    }

    public override string getAttributIDName() { return "id"; }
    public override string getTuppleID() { return id; }

    public override void construirePK(DbConnection c)
    {
        id = makePK(c);
    }

    public override ClassMAPTable createObject(string u, DbConnection c)
    {
        if (string.IsNullOrEmpty(id)) construirePK(c);

        using DbCommand command = c.CreateCommand();
        if (ApjCore.Utilitaire.TransactionContext.Current != null)
            command.Transaction = ApjCore.Utilitaire.TransactionContext.Current;
        command.CommandText = "INSERT INTO adresse (id, id_personne, adresse) VALUES (:id, :id_personne, :adresse)";
        Personne.AddParameter(command, "id", id);
        Personne.AddParameter(command, "id_personne", id_personne);
        Personne.AddParameter(command, "adresse", adresse);
        command.ExecuteNonQuery();
        return this;
    }

    public override int updateObject(string u, DbConnection c)
    {
        using DbCommand command = c.CreateCommand();
        if (ApjCore.Utilitaire.TransactionContext.Current != null)
            command.Transaction = ApjCore.Utilitaire.TransactionContext.Current;
        command.CommandText = "UPDATE adresse SET id_personne = :id_personne, adresse = :adresse WHERE id = :id";
        Personne.AddParameter(command, "id_personne", id_personne);
        Personne.AddParameter(command, "adresse", adresse);
        Personne.AddParameter(command, "id", id);
        return command.ExecuteNonQuery();
    }

    public override int deleteObject(string u, DbConnection c)
    {
        using DbCommand command = c.CreateCommand();
        if (ApjCore.Utilitaire.TransactionContext.Current != null)
            command.Transaction = ApjCore.Utilitaire.TransactionContext.Current;
        command.CommandText = "DELETE FROM adresse WHERE id = :id";
        Personne.AddParameter(command, "id", id);
        return command.ExecuteNonQuery();
    }
}
