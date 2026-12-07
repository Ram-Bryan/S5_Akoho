package main.modele;

import bean.ClassFille;
import java.sql.Connection;

public class TestFille extends ClassFille {
    private String id;
    private String idmere;
    private double prix;

    public TestFille() throws Exception {
        this.setNomTable("TEST_FILLE");
        this.setNomClasseMere("main.modele.TestMere");
        this.setLiaisonMere("idmere");
    }

    @Override
    public void construirePK(Connection c) throws Exception {
        this.preparePk("TF", "getseq_test_fille");
        this.setId(makePK(c));
    }

    @Override public String getTuppleID()       { return id; }
    @Override public String getAttributIDName() { return "id"; }
    @Override public String[] getMotCles()      { return new String[]{"idmere"}; }
    @Override public String[] getValMotCles()   { return new String[]{"idmere"}; }

    public String getId()              { return id; }
    public void   setId(String id)     { this.id = id; }
    public String getIdmere()          { return idmere; }
    public void   setIdmere(String m)  { this.idmere = m; }
    public double getPrix()            { return prix; }
    public void   setPrix(double p)    { this.prix = p; }
}