using System.Net;
using ApjCore.Utilitaire;
using cinema;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;

var builder = WebApplication.CreateBuilder(args);

// Les JSP Java n'utilisent pas de jeton anti-CSRF : les formulaires sont de
// simples <form> HTML. On désactive donc la validation anti-forgery des pages
// pour que les POST des formulaires Cinema soient acceptés comme en Java.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.ConfigureFilter(new IgnoreAntiforgeryTokenAttribute());
});
string oracleConnection = Environment.GetEnvironmentVariable("CINEMA_ORACLE_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("CinemaOracle")
    ?? string.Empty;
if (string.IsNullOrWhiteSpace(oracleConnection)
    || oracleConnection.Contains("CHANGE_ME", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "Oracle non configuré. Définissez CINEMA_ORACLE_CONNECTION_STRING ou ConnectionStrings:CinemaOracle.");
}
UtilDB.ConnectionFactory = () => new OracleConnection(oracleConnection);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync("Erreur interne de l'application Cinema.");
    }));
}
app.UseStaticFiles();

// Compatibilité avec les liens des JSP Java : ?but=cinema/.../page.jsp&id=...
// est réécrit vers la route Razor correspondante, sans redirection (le corps
// des formulaires POST est donc conservé).
app.Use(async (context, next) =>
{
    string bute = context.Request.Query["but"].ToString();
    if (!string.IsNullOrWhiteSpace(bute))
    {
        string target = bute;
        string extra = null;
        int separator = bute.IndexOf('&');
        if (separator >= 0)
        {
            target = bute.Substring(0, separator);
            extra = bute.Substring(separator + 1);
        }

        List<string> query = new List<string>();
        foreach (KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues> item in context.Request.Query)
        {
            if (string.Equals(item.Key, "but", StringComparison.OrdinalIgnoreCase)) continue;
            foreach (string value in item.Value)
                query.Add(WebUtility.UrlEncode(item.Key) + "=" + WebUtility.UrlEncode(value ?? string.Empty));
        }

        if (!string.IsNullOrWhiteSpace(extra))
        {
            foreach (string pair in extra.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                int equals = pair.IndexOf('=');
                string name = equals >= 0 ? pair.Substring(0, equals) : pair;
                string value = equals >= 0 ? pair.Substring(equals + 1) : string.Empty;
                name = Uri.UnescapeDataString(name);
                value = Uri.UnescapeDataString(value);
                query.Add(WebUtility.UrlEncode(name) + "=" + WebUtility.UrlEncode(value));
            }
        }

        context.Request.Path = CinemaRequest.JavaRoute(target);
        context.Request.QueryString = query.Count == 0 ? QueryString.Empty : new QueryString("?" + string.Join("&", query));
    }

    await next();
});

app.UseRouting();
app.MapRazorPages();

app.Run();
