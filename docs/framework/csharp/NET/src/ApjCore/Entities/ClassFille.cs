using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Constante;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.ClassFille : entité fille rattachée à une mère par 'mere'.</summary>
    public abstract class ClassFille : ClassEtat
    {
        private ClassMere mere;
        private string liaisonMere;
        private string nomClasseMere;
        protected string idfille;

        public ClassFille()
        {
            setNombreChamp(10);
        }

        public virtual string getNomTableMere() { return null; }

        public ClassMere getMere() { return mere; }
        public void setMere(ClassMere mere) { this.mere = mere; }
        public string getLiaisonMere() { return liaisonMere; }
        public void setLiaisonMere(string liaisonMere) { this.liaisonMere = liaisonMere; }
        public string getNomClasseMere() { return nomClasseMere; }
        public void setNomClasseMere(string nomClasseMere) { this.nomClasseMere = nomClasseMere; }

        public void setMere(string idmere)
        {
            setValChamp(string.IsNullOrEmpty(liaisonMere) ? "mere" : liaisonMere, idmere);
        }

        public string getIdfille() { return idfille; }
        public void setIdfille(string idfille) { this.idfille = idfille; }

        public virtual ClassMere findMere(string nomTable, DbConnection c)
        {
            ClassMere modele = (ClassMere)Activator.CreateInstance(getTypeMere());
            if (!string.IsNullOrEmpty(nomTable)) modele.setNomTable(nomTable);
            object mereValue = CGenUtil.getValeurFieldByMethod(this, liaisonMere);
            if (mereValue == null) return null;

            try
            {
                CGenUtil.setValChamp(modele, modele.getFieldByName(modele.getAttributIDName()), mereValue.ToString());
                object[] res = CGenUtil.rechercher(modele, null, null, c, "");
                if (res.Length > 0)
                {
                    mere = (ClassMere)res[0];
                    return mere;
                }
                return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message, e);
            }
        }

        protected virtual Type getTypeMere()
        {
            if (!string.IsNullOrEmpty(nomClasseMere))
            {
                Type type = Type.GetType(nomClasseMere, false);
                if (type != null && typeof(ClassMere).IsAssignableFrom(type)) return type;
                foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    type = assembly.GetType(nomClasseMere, false);
                    if (type != null && typeof(ClassMere).IsAssignableFrom(type)) return type;
                }
            }
            return typeof(ClassMereImplementation);
        }

        public Champ[] getChamps()
        {
            List<Champ> result = new List<Champ>();
            Champ[] propres = ListeColonneTable.getFromListe(this, null);
            if (propres != null)
            {
                result.AddRange(propres);
            }
            return result.ToArray();
        }

        public override ClassMAPTable createObject(string u, DbConnection c)
        {
            try
            {
                if (mere != null)
                {
                    setMere(mere.getTuppleID());
                }
                return base.createObject(u, c);
            }
            catch (Exception e)
            {
                throw new Exception("Erreur création objet fils : " + e.Message, e);
            }
        }

        public override ClassMAPTable[] createObject(DbConnection c)
        {
            return new ClassMAPTable[] { createObject((string)null, c) };
        }

        public override ClassMAPTable[] createObjectBatch(DbConnection c)
        {
            return createObject(c);
        }

        public override void controlerDelete(DbConnection c) { controlerUpdate(c); }

        public override void controlerUpdate(DbConnection c)
        {
            ClassMere m = findMere(null, c);
            if (m != null && m.getEtat() >= ConstanteEtat.getEtatValider())
                throw new Exception("Objet mere deja valide");
        }
    }

    /// <summary>Mère générique utilisée lorsque la classe mère concrète n'est pas connue.</summary>
    public class ClassMereImplementation : ClassMere
    {
        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return getValColLibelle(); }
    }
}
