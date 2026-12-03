using System.Data.Common;
using ApjCore.Utilitaire;
using Oracle.ManagedDataAccess.Client;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

var configuration = builder.Configuration;
var connectionString = configuration["Oracle:ConnectionString"];

UtilDB.ConnectionFactory = () =>
{
    var connection = new OracleConnection(connectionString);
    connection.Open();
    return connection;
};

builder.Services.AddSingleton<Func<DbConnection>>(() =>
{
    var connection = new OracleConnection(connectionString);
    connection.Open();
    return connection;
});

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
