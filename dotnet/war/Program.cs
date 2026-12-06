using System.Net;
using ApjCore.Utilitaire;
using cinema;
using Oracle.ManagedDataAccess.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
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

app.UseRouting();
app.MapRazorPages();

app.Run();
