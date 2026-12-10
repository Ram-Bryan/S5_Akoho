namespace cinema;

/// <summary>
/// Portage de faturefournisseur.ModePaiement : simple TypeObjet sur la table MODEPAIEMENT.
/// Utilisé par cinema/paiement/paiement-saisie.jsp (liste déroulante val/id).
/// </summary>
public sealed class ModePaiement : ApjCore.Bean.TypeObjet
{
    public ModePaiement()
    {
        setNomTable("MODEPAIEMENT");
    }
}
