using System;
using System.Data.Common;
using ApjCore.Abstractions;
using ApjCore.Constante;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.ClassEtat.
    /// Les dépendances métier (UserEJB / Utilisateur) sont remplacées par IUserEjb / ICurrentUser.
    /// </summary>
    public abstract class ClassEtat : ClassUser
    {
        protected ClassEtat()
        {
            etat = ConstanteEtat.getEtatCreer();
        }

        public int etat { get; set; }

        public int getEtat() { return etat; }
        public void setEtat(int etat) { this.etat = etat; }

        public string getEtatText(int value)
        {
            return chaineEtat(value);
        }

        public virtual string chaineEtat(int value)
        {
            if (value == ConstanteEtat.getEtatCreer())
            {
                return "<b style='color:lightskyblue'>CR&Eacute;&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatValider())
            {
                return "<b style='color:green'>VIS&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatAnnuler())
            {
                return "<b style='color:orange'>ANNUL&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatCloture())
            {
                return "<b style='color:orange'>CLOTUR&Eacute;(E)</b>";
            }
            return "";
        }

        public virtual string getDroit(string action, string user)
        {
            return getDroit(action, user, null);
        }

        public virtual string getDroit(string action, string user, DbConnection c)
        {
            string resultat = "ok";
            int e = etat;
            if (e == ConstanteEtat.getEtatCreer() && "viser".Equals(action, StringComparison.OrdinalIgnoreCase))
            {
                return "ok";
            }
            if (e == ConstanteEtat.getEtatValider() && "viser".Equals(action, StringComparison.OrdinalIgnoreCase))
            {
                return "Cette pièce est déjà visée";
            }
            if (e == ConstanteEtat.getEtatAnnuler() && !"modifier".Equals(action, StringComparison.OrdinalIgnoreCase))
            {
                return "Cette pièce est annulée";
            }
            if ("supprimer".Equals(action, StringComparison.OrdinalIgnoreCase)
                && e != ConstanteEtat.getEtatCreer())
            {
                return "Cette pièce n'est plus supprimable";
            }
            if ("viser".Equals(action, StringComparison.OrdinalIgnoreCase))
            {
                resultat = getDroitViser(user, c);
            }
            return resultat;
        }

        protected virtual string getDroitViser(string user, DbConnection c)
        {
            return "ok";
        }

        /// <summary>
        /// Portage de viser(ClassMAPTable o, UserEJB user). La couche métier fournit
        /// l'utilisateur courant via IUserEjb ; la vérification des droits est déléguée
        /// à ICurrentUser.
        /// </summary>
        public virtual ClassMAPTable viser(ClassMAPTable o, IUserEjb user, DbConnection c)
        {
            string droit = getDroit("viser", user == null ? null : user.getTuppleID(), c);
            if (!"ok".Equals(droit, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(droit);
            }
            DateTime? daty = Utilitaire.Utilitaire.dateDuJourSql();
            string heure = Utilitaire.Utilitaire.heureCourante();
            string refUser = user == null ? null : user.getTuppleID();

            o.setValChamp("idverif", refUser);
            o.setValChamp("dateverif", daty);
            o.setValChamp("etat", ConstanteEtat.getEtatValider());
            o.updateToTableWithHisto(refUser, c);
            return o;
        }

        public virtual ClassMAPTable viser(ClassMAPTable o, IUserEjb user)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return viser(o, user, c);
            }
        }

        /// <summary>
        /// Portage de annulerVisa(ClassMAPTable o, UserEJB user).
        /// </summary>
        public virtual ClassMAPTable annulerVisa(ClassMAPTable o, IUserEjb user, DbConnection c)
        {
            string refUser = user == null ? null : user.getTuppleID();
            o.setValChamp("idverif", null);
            o.setValChamp("dateverif", null);
            o.setValChamp("etat", ConstanteEtat.getEtatCreer());
            o.updateToTableWithHisto(refUser, c);
            return o;
        }

        public virtual ClassMAPTable annulerVisa(ClassMAPTable o, IUserEjb user)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return annulerVisa(o, user, c);
            }
        }
    }
}
