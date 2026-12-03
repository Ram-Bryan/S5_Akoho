using System.Data.Common;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ApjCore.Utilitaire;
using ApjCoreDemo.Models;

namespace ApjCoreDemo.Pages;

public class DemoModel : PageModel
{
    public string Resultat { get; private set; } = "Aucune opération exécutée.";

    public void OnGet()
    {
        try
        {
            using DbConnection c = new UtilDB().GetConn();
            if (c == null) throw new Exception("Connexion Oracle indisponible.");

            Personne personne = new Personne { nom = "Alice" };
            Adresse adresse1 = new Adresse { adresse = "Antananarivo" };
            Adresse adresse2 = new Adresse { adresse = "Mahajanga" };
            personne.setFille(new Adresse[]
            {
                adresse1,
                adresse2
            });

            personne.createObject(c);
            string personneId = personne.getTuppleID();

            personne.nom = "Alice modifiée";
            adresse1.adresse = "Antananarivo modifiée";
            personne.updateObjectMultiple("DEMO", c);

            personne.deleteObjectMultiple("DEMO", c);

            Resultat = $"INSERT/UPDATE/DELETE exécutés pour personne={personneId}, adresse={adresse1.id}, adresse={adresse2.id}";
        }
        catch (Exception ex)
        {
            Resultat = "Erreur : " + ex.Message;
        }
    }
}
