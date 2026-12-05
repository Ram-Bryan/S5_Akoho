using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net;
using System.Reflection;
using System.Text;
using ApjCore.Abstractions;
using ApjCore.Bean;
using ApjCore.Utilitaire;

namespace ApjCore.Affichage
{
    public class PageConsulte : Page
    {
        private ClassMAPTable critere;
        private Champ[] listeChamp = new Champ[0];

        public PageConsulte() { }

        public PageConsulte(ClassMAPTable objet, IDictionary<string, string> request, IUserEjb utilisateur)
            : base(objet, request)
        {
            critere = objet;
            setUtilisateur(utilisateur);
            string id = getParamSansNull(objet.getAttributIDName());
            if (string.IsNullOrEmpty(id)) throw new InvalidOperationException("Pas d'identifiant");
            CGenUtil.setValChamp(critere, critere.getFieldByName(critere.getAttributIDName()), id);
            using (DbConnection connection = new UtilDB().GetConn())
            {
                object[] values = CGenUtil.rechercher(critere, null, null, connection, string.Empty);
                if (values == null || values.Length == 0) throw new InvalidOperationException("Aucun résultat pour cette fiche");
                setBase((ClassMAPTable)values[0]);
            }
            makeChamp();
        }

        public ClassMAPTable getCritere() { return critere; }
        public Champ[] getListeChamp() { return listeChamp; }
        public void setListeChamp(Champ[] value) { listeChamp = value ?? new Champ[0]; }

        public Champ getChampByName(string nom)
        {
            foreach (Champ champ in listeChamp)
                if (string.Equals(champ.getNom(), nom, StringComparison.OrdinalIgnoreCase)) return champ;
            return null;
        }

        public Champ getChamp(string nom) { return getChampByName(nom); }

        public void makeChamp()
        {
            List<Champ> fields = new List<Champ>();
            foreach (PropertyInfo property in ListeColonneTable.getFieldListeHeritage(getBase()))
            {
                if (!property.CanRead) continue;
                object value = property.GetValue(getBase());
                string label = property.GetCustomAttribute<LibelleAffichageAttribute>()?.Value ?? property.Name;
                Champ champ = new Champ(property.Name, label);
                champ.setValeur(FormatValue(value));
                fields.Add(champ);
            }
            listeChamp = fields.ToArray();
        }

        public string getHtml()
        {
            StringBuilder html = new StringBuilder("<div class='table-responsive'><table class='table table-bordered'>");
            foreach (Champ champ in listeChamp)
            {
                if (!champ.getVisible()) continue;
                html.Append("<tr><th>").Append(WebUtility.HtmlEncode(champ.getLibelle() ?? champ.getNom())).Append("</th><td>");
                if (string.Equals(champ.getNom(), "etat", StringComparison.OrdinalIgnoreCase) && getBase() is ClassEtat etat)
                    html.Append(etat.chaineEtat(etat.getEtat()));
                else
                    html.Append(WebUtility.HtmlEncode(champ.getValeur()));
                html.Append("</td></tr>");
            }
            return html.Append("</table></div>").ToString();
        }

        private static string FormatValue(object value)
        {
            if (value == null) return string.Empty;
            if (value is DateTime date) return date.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.GetCultureInfo("fr-FR"));
            if (value is double || value is decimal || value is float)
                return Convert.ToDouble(value).ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("fr-FR"));
            return Convert.ToString(value, System.Globalization.CultureInfo.CurrentCulture);
        }
    }
}