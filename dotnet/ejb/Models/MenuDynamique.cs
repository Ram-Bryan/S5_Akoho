using System.Data.Common;
using ApjCore.Bean;

namespace cinema;

public sealed class MenuDynamique : ClassMAPTable
{
    public MenuDynamique() { setNomTable("MENUDYNAMIQUE"); }

    public string id { get; set; }
    public string libelle { get; set; }
    public string icone { get; set; }
    public string href { get; set; }
    public int rang { get; set; }
    public int niveau { get; set; }
    public string id_pere { get; set; }
    public string description { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        setNomTable("MENUDYNAMIQUE");
        preparePk("MENU", "getSeqmenud");
        id = makePK(connection);
    }

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getLibelle() => libelle;
    public void setLibelle(string value) => libelle = value;
    public string getIcone() => icone;
    public void setIcone(string value) => icone = value;
    public string getHref() => href;
    public void setHref(string value) => href = value;
    public int getRang() => rang;
    public void setRang(int value) => rang = value;
    public int getNiveau() => niveau;
    public void setNiveau(int value) => niveau = value;
    public string getId_pere() => id_pere;
    public void setId_pere(string value) => id_pere = value;
    public string getDescription() => description;
    public void setDescription(string value) => description = value;

    public bool estFeuille()
    {
        return href != null || href == string.Empty;
    }

    public static MenuDynamique[] getElementMenu(DbConnection connection)
    {
        const string query = "SELECT MENUDYNAMIQUE.* FROM MENUDYNAMIQUE "
            + "INNER JOIN USERMENU ON USERMENU.IDMENU = MENUDYNAMIQUE.ID "
            + "WHERE (USERMENU.REFUSER = '*' OR USERMENU.REFUSER IS NULL) "
            + "AND (USERMENU.INTERDIT = 0 OR USERMENU.INTERDIT IS NULL) "
            + "AND MENUDYNAMIQUE.ID LIKE 'MNDNCINEMA%' "
            + "ORDER BY MENUDYNAMIQUE.NIVEAU, MENUDYNAMIQUE.RANG ASC";
        return (MenuDynamique[])CGenUtil.rechercher(new MenuDynamique(), query, connection);
    }
}