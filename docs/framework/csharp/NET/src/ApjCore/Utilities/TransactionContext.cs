using System.Threading;
using System.Data.Common;

namespace ApjCore.Utilitaire;

public static class TransactionContext
{
    private static readonly AsyncLocal<DbTransaction> current = new AsyncLocal<DbTransaction>();

    public static DbTransaction Current
    {
        get { return current.Value; }
        set { current.Value = value; }
    }
}
