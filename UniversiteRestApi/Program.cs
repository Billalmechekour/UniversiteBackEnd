using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.RepositoryFactories;

// Point d'entrée de l'application : c'est ici que l'on fait les choix techniques
// (MySQL, Swagger...) et que l'on crée les objets qui seront injectés dans les autres couches.

var builder = WebApplication.CreateBuilder(args);

// ----- Services de l'application -----

// Les contrôleurs de l'API Rest
builder.Services.AddControllers();

// Annuaire des routes de l'API + Swagger (documentation et page de test de l'API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Les logs s'affichent dans la console
builder.Services.AddLogging(options =>
{
    options.ClearProviders();
    options.AddConsole();
});

// Lecture de la chaîne de connexion à MySQL dans le fichier appsettings.json
string connectionString = builder.Configuration.GetConnectionString("MySqlConnection")
                          ?? throw new InvalidOperationException("Connection string 'MySqlConnection' not found.");

// Création du contexte EF avec la connexion MySQL.
// Il est ajouté aux services : il sera fourni automatiquement (injection de dépendances) à ceux qui en ont besoin.
builder.Services.AddDbContext<UniversiteDbContext>(options => options.UseMySQL(connectionString));

// La factory des repositories est ajoutée aux services.
// Quand un contrôleur demande un IRepositoryFactory, .NET lui donne un RepositoryFactory
// (un nouveau par requête HTTP grâce à AddScoped).
builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();

// Création de l'application avec tous les services déclarés ci-dessus
var app = builder.Build();

// ----- Configuration du serveur web -----
app.UseHttpsRedirection();
app.MapControllers();

// Swagger : page de test accessible sur http://localhost:5000/swagger
// Commentez les deux lignes ci-dessous pour désactiver Swagger (en production par exemple)
app.UseSwagger();
app.UseSwaggerUI();

// ----- Initialisation de la base de données -----
// ATTENTION : la base est vidée à chaque lancement !
// Commentez ce bloc si vous voulez garder vos données d'un lancement à l'autre.
using (var scope = app.Services.CreateScope())
{
    // On récupère le logger pour afficher des messages dans la console
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<UniversiteDbContext>>();
    // On récupère le contexte de la base de données (stocké dans les services)
    DbContext context = scope.ServiceProvider.GetRequiredService<UniversiteDbContext>();

    logger.LogInformation("Initialisation de la base de données");
    // Suppression de la base si elle existe
    logger.LogInformation("Suppression de la BD si elle existe");
    await context.Database.EnsureDeletedAsync();
    // Création de la base et des tables à partir des entités
    logger.LogInformation("Création de la BD et des tables à partir des entities");
    await context.Database.EnsureCreatedAsync();
}

// Lancement de l'application (le serveur attend les requêtes HTTP)
app.Run();
