using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net;
using System.Text;
using ApjCore.Bean;

namespace ApjCore.Affichage
{
    public class Formulaire
    {
        private Champ[] listeChamp = new Champ[0];
        private ClassMAPTable objet;
        private int nbLigne;
        private string anotherButton = string.Empty;
        private bool estFille;
        private bool afficherActionsInsert;

        public Champ[] getListeChamp() { return listeChamp; }
        public void setListeChamp(Champ[] value) { listeChamp = value ?? new Champ[0]; }
        public ClassMAPTable getObjet() { return objet; }
        public void setObjet(ClassMAPTable value) { objet = value; }
        public int getNbLigne() { return nbLigne; }
        public void setNbLigne(int value) { nbLigne = value; }
        public string getAnotherButton() { return anotherButton; }
        public void setAnotherButton(string value) { anotherButton = value ?? string.Empty; }
        public void setEstFille(bool value) { estFille = value; }
        public bool getEstFille() { return estFille; }

        public Champ getChamp(string nomChamp)
        {
            foreach (Champ champ in listeChamp)
                if (champ != null && string.Equals(champ.getNom(), nomChamp, StringComparison.OrdinalIgnoreCase)) return champ;
            return null;
        }

        public void changerEnChamp(Liste[] listes)
        {
            if (listes == null) return;
            foreach (Liste liste in listes)
            {
                for (int i = 0; i < listeChamp.Length; i++)
                {
                    string fieldName = listeChamp[i].getNom();
                    string baseName = liste.getNom();
                    if (!string.Equals(fieldName, baseName, StringComparison.OrdinalIgnoreCase)
                        && !fieldName.StartsWith(baseName + "_", StringComparison.OrdinalIgnoreCase)) continue;
                    Liste replacement = new Liste(fieldName, liste.getSingleton(), liste.getColAffiche(), liste.getColValeur());
                    replacement.setLibelle(listeChamp[i].getLibelle());
                    replacement.setValeur(listeChamp[i].getValeur());
                    replacement.setVisible(listeChamp[i].getVisible());
                    listeChamp[i] = replacement;
                }
            }
        }

        public ListeChamp getChampMulitple(string nom)
        {
            List<Champ> fields = new List<Champ>();
            foreach (Champ champ in listeChamp)
            {
                string fieldName = champ == null ? null : champ.getNom();
                int separator = fieldName == null ? -1 : fieldName.LastIndexOf('_');
                if (separator <= 0 || !int.TryParse(fieldName.Substring(separator + 1), out _)) continue;
                if (string.Equals(fieldName.Substring(0, separator), nom, StringComparison.OrdinalIgnoreCase)) fields.Add(champ);
            }
            return new ListeChamp(this, fields);
        }

        public void setColOrdre(string[] ordre)
        {
            if (ordre == null || ordre.Length == 0) return;
            List<Champ> remaining = new List<Champ>(listeChamp);
            List<Champ> sorted = new List<Champ>();
            foreach (string column in ordre)
            {
                for (int i = 0; i < remaining.Count;)
                {
                    string name = remaining[i].getNom();
                    if (string.Equals(name, column, StringComparison.OrdinalIgnoreCase)
                        || name.StartsWith(column + "_", StringComparison.OrdinalIgnoreCase))
                    {
                        sorted.Add(remaining[i]);
                        remaining.RemoveAt(i);
                    }
                    else i++;
                }
            }
            sorted.AddRange(remaining);
            listeChamp = sorted.ToArray();
        }

        public void getAllData(DbConnection connection)
        {
            foreach (Champ champ in listeChamp)
                if (champ is Liste liste) liste.findData(connection);
        }

        public void getAllDataFille(DbConnection connection) { getAllData(connection); }

        public string getHtmlInsert()
        {
            StringBuilder html = new StringBuilder();
            foreach (Champ champ in listeChamp) html.Append(champ.getHtmlInsert());
            html.Append(anotherButton);
            if (afficherActionsInsert)
            {
                html.Append("<div class='box-footer'><button type='submit' name='Submit2' class='btn btn-primary'>Ajouter</button>")
                    .Append("<button type='reset' class='btn btn-secondary'>Réinitialiser</button></div>");
            }
            return html.ToString();
        }

        public string getHtmlEnsemble()
        {
            return "<div class='apj-search-fields'>" + getHtmlInsert()
                + "<div class='form-actions'><button type='submit' name='afficher' value='Rechercher' class='btn btn-primary'>Rechercher</button>"
                + "<button type='reset' class='btn btn-secondary'>Réinitialiser</button></div></div>";
        }

        public string getHtmlTableauInsert()
        {
            SortedSet<int> indices = new SortedSet<int>();
            foreach (Champ champ in listeChamp)
            {
                int separator = champ.getNom() == null ? -1 : champ.getNom().LastIndexOf('_');
                if (separator >= 0 && int.TryParse(champ.getNom().Substring(separator + 1), out int index)) indices.Add(index);
            }
            if (indices.Count == 0) return getHtmlInsert();
            StringBuilder html = new StringBuilder("<div class='table-responsive'><table class='table'><thead><tr>");
            int firstIndex = -1;
            foreach (Champ field in listeChamp)
            {
                int separator = field.getNom() == null ? -1 : field.getNom().LastIndexOf('_');
                if (separator >= 0 && int.TryParse(field.getNom().Substring(separator + 1), out int index))
                {
                    firstIndex = index;
                    break;
                }
            }
            foreach (Champ field in listeChamp)
            {
                if (!field.getVisible() || firstIndex < 0 || !field.getNom().EndsWith("_" + firstIndex, StringComparison.Ordinal)) continue;
                html.Append("<th>").Append(WebUtility.HtmlEncode(field.getLibelle() ?? field.getNom())).Append("</th>");
            }
            html.Append("</tr></thead><tbody>");
            foreach (int index in indices)
            {
                html.Append("<tr>");
                foreach (Champ champ in listeChamp)
                {
                    if (champ.getNom() == null || !champ.getNom().EndsWith("_" + index, StringComparison.Ordinal)) continue;
                    if (champ.getVisible()) html.Append("<td>").Append(champ.getHtmlTableauInsert(index)).Append("</td>");
                    else html.Append(champ.getHtmlTableauInsert(index));
                }
                html.Append("</tr>");
            }
            return html.Append("</tbody></table></div>").ToString();
        }

        public void makeHtmlInsertTabIndex() { afficherActionsInsert = true; }
        public void makeHtmlInsertTableauIndex() { }
    }
}