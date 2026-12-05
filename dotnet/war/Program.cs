using ApjCore.Utilitaire;
using Oracle.ManagedDataAccess.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
string oracleConnection = Environment.GetEnvironmentVariable("CINEMA_ORACLE_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("CinemaOracle")
    ?? string.Empty;
UtilDB.ConnectionFactory = () => new OracleConnection(oracleConnection);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();


app.Run();
