package main.modele;

import bean.ClassMAPTable;
import java.sql.Connection;

public class TestSimple extends ClassMAPTable {
    private String id;
    private String libelle;
    private double montant;

    public TestSimple() throws Exception {
        this.setNomTable("TEST_SIMPLE");
    }

    @Override
    public void construirePK(Connection c) throws Exception {
        this.preparePk("TS", "getseq_test_simple");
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
    public double getMontant()         { return montant; }
    public void   setMontant(double m) { this.montant = m; }
}