using System.Data.Common;
using System.Threading;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Transaction ambiante utilisée par les opérations « multiple » de
    /// <see cref="ApjCore.Bean.ClassMere"/> (mère + filles).
    ///
    /// Le portage Java ouvrait une transaction JDBC globale au thread ; en
    /// ADO.NET la transaction doit être rattachée explicitement à chaque
    /// commande. <see cref="UtilDB.CreateCommand"/> consulte donc ce contexte
    /// (stocké par flux logique via <see cref="AsyncLocal{T}"/>) pour rattacher
    /// automatiquement la transaction courante aux commandes qui partagent la
    /// même connexion.
    /// </summary>
    public static class TransactionContext
    {
        private static readonly AsyncLocal<DbTransaction> current = new AsyncLocal<DbTransaction>();

        /// <summary>Transaction courante du flux logique, ou <c>null</c>.</summary>
        public static DbTransaction Current
        {
            get => current.Value;
            set => current.Value = value;
        }
    }
}
