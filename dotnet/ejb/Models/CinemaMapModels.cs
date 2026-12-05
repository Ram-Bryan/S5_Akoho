using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public abstract class CinemaMapTable : ClassMAPTable
{
    protected CinemaMapTable(string table) { setNomTable(table); }
    public string id { get; set; }
    protected abstract string pkPrefix { get; }
    protected abstract string sequenceFunction { get; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk(pkPrefix, sequenceFunction);
        id = makePK(connection);
    }
}

public abstract class CinemaMapEtat : ClassEtat
{
    protected CinemaMapEtat(string table) { setNomTable(table); }
    public string id { get; set; }
    protected abstract string pkPrefix { get; }
    protected abstract string sequenceFunction { get; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk(pkPrefix, sequenceFunction);
        id = makePK(connection);
    }
}

public abstract class CinemaMapMere : ClassMere
{
    protected CinemaMapMere(string table) { setNomTable(table); }
    public string id { get; set; }
    protected abstract string pkPrefix { get; }
    protected abstract string sequenceFunction { get; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk(pkPrefix, sequenceFunction);
        id = makePK(connection);
    }
}

public abstract class CinemaMapFille : ClassFille
{
    protected CinemaMapFille(string table) { setNomTable(table); }
    public string id { get; set; }
    protected abstract string pkPrefix { get; }
    protected abstract string sequenceFunction { get; }
    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override void construirePK(DbConnection connection)
    {
        preparePk(pkPrefix, sequenceFunction);
        id = makePK(connection);
    }
}