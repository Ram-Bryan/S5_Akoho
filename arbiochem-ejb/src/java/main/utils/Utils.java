package main.utils;

import java.lang.reflect.Method;

import bean.CGenUtil;
import bean.ClassMAPTable;
import utilitaire.Utilitaire;

public class Utils {

    public static double calculSommeDouble(ClassMAPTable[] c, String nomCol) {
        double somme = 0.0;
        try {
            for (int i = 0; i < c.length; ++i) {
                Object o = CGenUtil.getValeurFieldByMethod(c[i], nomCol);
                if (o instanceof Integer) {
                    somme += ((Integer) o).doubleValue();
                    continue;
                }
                somme += Double.parseDouble(String.valueOf(o));
            }
            return (double) Math.round(somme * 100.0) / 100.0;
        } catch (Exception ex) {
            ex.printStackTrace();
            return 0.0;
        }
    }

    public static double calculSommeDoubleAlea(ClassMAPTable[] c, String nomCol) {
        double somme = 0.0;
        try {
            String nomMethode = "get" + Utilitaire.convertDebutMajuscule(nomCol);
            Method m = c[0].getClass().getMethod(nomMethode, null);
            Method[] list = c[0].getClass().getMethods();


            for (int i = 0; i < c.length; ++i) {
                // Object o = CGenUtil.getValeurFieldByMethod(c[i], nomCol);

                Object ret = null;
                try {
                    ret = m.invoke(c[i], null);
                    if (ret instanceof Integer) {
                        somme += ((Integer)ret).doubleValue();
                        continue;
                    }
                } finally {

                }
                somme += Double.parseDouble(String.valueOf(ret));

                // if (o instanceof Integer) {
                //     somme += ((Integer)o).doubleValue();
                //     continue;
                // }
            }
            return (double)Math.round(somme * 100.0) / 100.0;
        }
        catch (Exception ex) {
            ex.printStackTrace();
            return 0.0;
        }
    }

    // public static double calculSommeDoubleAlea(ClassMAPTable[] c, String nomCol) {
    //     double somme = 0.0;
    //     try {
    //         String nomMethode = "get" + Utilitaire.convertDebutMajuscule(nomCol);
            

    //         for (int i = 0; i < c.length; ++i) {
    //             // Object o = CGenUtil.getValeurFieldByMethod(c[i], nomCol);

    //             Object ret = null;
    //             try {
    //                 ret = c[i].getClass().getMethod(nomMethode, null).invoke(c[i], null);
    //                 if (ret instanceof Integer) {
    //                     somme += ((Integer)ret).doubleValue();
    //                     continue;
    //                 }
    //             } finally {

    //             }
    //             somme += Double.parseDouble(String.valueOf(ret));

    //             // if (o instanceof Integer) {
    //             //     somme += ((Integer)o).doubleValue();
    //             //     continue;
    //             // }
    //         }
    //         return (double)Math.round(somme * 100.0) / 100.0;
    //     }
    //     catch (Exception ex) {
    //         ex.printStackTrace();
    //         return 0.0;
    //     }
    // }

}
