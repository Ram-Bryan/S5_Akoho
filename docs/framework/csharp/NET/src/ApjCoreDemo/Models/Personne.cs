using System.Data.Common;
using ApjCore.Bean;

namespace ApjCoreDemo.Models;

public class Personne : ClassMere
{
    public string id { get; set; }
    public string nom { get; set; }

    public Personne()
    {
        setNomTable("personne");
        setLiaisonFille("id_personne");
        preparePk("P", "seq_personne.nextval");
    }

    public override string getAttributIDName() { return "id"; }
    public override string getTuppleID() { return id; }

    public override void construirePK(DbConnection c)
    {
        setId(makePK(c));
    }

    public void setId(string value) { id = value; }

    public override ClassMAPTable createObject(string u, DbConnection c)
    {
        controler(c);
        if (string.IsNullOrEmpty(id)) construirePK(c);

        using DbCommand command = c.CreateCommand();
        if (ApjCore.Utilitaire.TransactionContext.Current != null)
            command.Transaction = ApjCore.Utilitaire.TransactionContext.Current;
        command.CommandText = "INSERT INTO personne (id, nom) VALUES (:id, :nom)";
        AddParameter(command, "id", id);
        AddParameter(command, "nom", nom);
        command.ExecuteNonQuery();
        return this;
    }

    public override int updateObject(string u, DbConnection c)
    {
        using DbCommand command = c.CreateCommand();
        if (ApjCore.Utilitaire.TransactionContext.Current != null)
            command.Transaction = ApjCore.Utilitaire.TransactionContext.Current;
        command.CommandText = "UPDATE personne SET nom = :nom WHERE id = :id";
        AddParameter(command, "nom", nom);
        AddParameter(command, "id", id);
        return command.ExecuteNonQuery();
    }

    public int deleteObject(string u, DbConnection c)
    {
        using DbCommand command = c.CreateCommand();
        if (ApjCore.Utilitaire.TransactionContext.Current != null)
            command.Transaction = ApjCore.Utilitaire.TransactionContext.Current;
        command.CommandText = "DELETE FROM personne WHERE id = :id";
        AddParameter(command, "id", id);
        return command.ExecuteNonQuery();
    }

    public static void AddParameter(DbCommand command, string name, object value)
    {
        DbParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}
