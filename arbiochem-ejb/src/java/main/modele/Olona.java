package main.modele;

import bean.ClassMAPTable;
import java.sql.Connection;

public class Olona extends ClassMAPTable {
    private String id;
    private String nom;
    private double vola;

    public Olona() throws Exception {
        this.setNomTable("TEST_PERSONNE");
    }

    @Override
    public void construirePK(Connection c) throws Exception {
        this.preparePk("TS", "getseq_test_simple");
        this.setId(makePK(c));
    }

    @Override public String getTuppleID()       { return id; }
    @Override public String getAttributIDName() { return "id"; }
    @Override public String[] getMotCles()      { return new String[]{"nom"}; }
    @Override public String[] getValMotCles()   { return new String[]{"nom"}; }

    public String getId()              { return id; }
    public void   setId(String id)     { this.id = id; }
    public String getNom()         { return nom; }
    public void   setNom(String l) { this.nom = l; }
    public double getVola()         { return vola; }
    public void   setVola(double m) { this.vola = m; }
}