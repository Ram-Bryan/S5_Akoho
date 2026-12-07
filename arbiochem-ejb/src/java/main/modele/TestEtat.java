package main.modele;

import bean.ClassEtat;
import java.sql.Connection;

public class TestEtat extends ClassEtat {
    private String id;
    private String libelle;

    public TestEtat() throws Exception {
        this.setNomTable("TEST_ETAT");
    }

    @Override
    public void construirePK(Connection c) throws Exception {
        this.preparePk("TE", "getseq_test_etat");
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