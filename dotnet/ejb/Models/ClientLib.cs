using System.Data.Common;
using ApjCore.Bean;

namespace client;

/// <summary>
/// Portage de client.ClientLib (client/ClientLib.java).
/// La classe mère Java étend Client, elle-même fille de Tiers.
/// Le sous-ensemble Cinema ne conserve que les colonnes utiles à l'autocomplétion.
/// </summary>
public sealed class ClientLib : ClassMAPTable
{
    public ClientLib() { setNomTable("CLIENTLIB"); }

    public string id { get; set; }
    public string nom { get; set; }
    public string codeclient { get; set; }
    public string telephone { get; set; }
    public string mail { get; set; }
    public string adresse { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";
    public override string[] getMotCles() => new[] { "id", "nom", "codeclient" };
    public override string[] getValMotCles() => new[] { "id", "nom", "codeclient" };

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public string getCodeclient() => codeclient;
    public void setCodeclient(string value) => codeclient = value;
    public string getTelephone() => telephone;
    public void setTelephone(string value) => telephone = value;
    public string getMail() => mail;
    public void setMail(string value) => mail = value;
    public string getAdresse() => adresse;
    public void setAdresse(string value) => adresse = value;
}
