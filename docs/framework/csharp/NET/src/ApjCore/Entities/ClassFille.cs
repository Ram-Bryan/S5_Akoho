using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.ClassFille : entité fille rattachée à une mère par 'mere'.</summary>
    public abstract class ClassFille : ClassUser
    {
        private ClassMere mere;
        protected string idfille;

        public ClassFille()
        {
            setNombreChamp(10);
        }

        public virtual string getNomTableMere() { return null; }

        public ClassMere getMere() { return mere; }
        public void setMere(ClassMere mere) { this.mere = mere; }

        public void setMere(string idmere)
        {
            setValChamp("mere", idmere);
        }

        public string getIdfille() { return idfille; }
        public void setIdfille(string idfille) { this.idfille = idfille; }

        public virtual void findMere(string nomTable, DbConnection c)
        {
            if (string.IsNullOrEmpty(nomTable))
            {
                return;
            }
            try
            {
                object mereValue = CGenUtil.getValeurFieldByMethod(this, "mere");
                if (mereValue == null)
                {
                    return;
                }
                ClassMere modele = (ClassMere)Activator.CreateInstance(getTypeMere());
                modele.setNomTable(nomTable);
                CGenUtil.setValChamp(modele, modele.getFieldByName(modele.getAttributIDName()), mereValue.ToString());
                object[] res = CGenUtil.rechercher(modele, null, null, c, "");
                if (res.Length > 0)
                {
                    mere = (ClassMere)res[0];
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
            }
        }

        protected virtual Type getTypeMere()
        {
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

        public override ClassMAPTable[] createObject(DbConnection c)
        {
            try
            {
                if (mere != null)
                {
                    setValChamp("mere", mere.getTuppleID());
                }
                return base.createObject(c);
            }
            catch (Exception e)
            {
                throw new Exception("Erreur création objet fils : " + e.Message, e);
            }
        }

        public override ClassMAPTable[] createObjectBatch(DbConnection c)
        {
            try
            {
                if (mere != null)
                {
                    setValChamp("mere", mere.getTuppleID());
                }
                return base.createObjectBatch(c);
            }
            catch (Exception e)
            {
                throw new Exception("Erreur création objet fils (batch) : " + e.Message, e);
            }
        }
    }

    /// <summary>Mère générique utilisée lorsque la classe mère concrète n'est pas connue.</summary>
    public class ClassMereImplementation : ClassMere
    {
        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return getValColLibelle(); }
    }
}
