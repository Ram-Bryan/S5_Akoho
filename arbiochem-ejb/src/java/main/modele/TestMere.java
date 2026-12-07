package main.modele;

import bean.ClassMere;
import java.sql.Connection;

public class TestMere extends ClassMere {
    private String id;
    private String libelle;

    public TestMere() throws Exception {
        this.setNomTable("TEST_MERE");
        this.setNomClasseFille("main.modele.TestFille");
        this.setLiaisonFille("idmere");
    }

    @Override
    public void construirePK(Connection c) throws Exception {
        this.preparePk("TM", "getseq_test_mere");
        this.setId(makePK(c));
    }

    @Override public String getTuppleID()       { return id; }
    @Override public String getAttributIDName() { return "id"; }
    @Override public String[] getMotCles()      { return new String[]{"libelle"}; }
    @Override public String[] getValMotCles()   { return new String[]{"libelle"}; }

    public String getId()              { return id; }
    public void   setId(String id)     { this.id = id; }
    public String getLibelle()         { return libelle; }
    public void   setLibelle(String l) { this.libelle = l; }
}