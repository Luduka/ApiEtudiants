using ApiEtudiants.Repositories;
using ApiEtudiants.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Singleton : une seule instance, pour que les données restent en mémoire
builder.Services.AddSingleton<FiliereRepository>();
builder.Services.AddSingleton<FiliereService>();

var app = builder.Build();
app.MapControllers();
app.Run();
