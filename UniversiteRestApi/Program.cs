using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.JeuxDeDonnees;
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

// ----- Initialisation de la base de données avec un jeu de données -----
// ATTENTION : la base est supprimée puis recréée et remplie à chaque lancement !
// Commentez ce bloc si vous voulez garder vos données d'un lancement à l'autre.
ILogger logger = app.Services.GetRequiredService<ILogger<BdBuilder>>();
logger.LogInformation("Chargement des données de test");
using (var scope = app.Services.CreateScope())
{
    // On récupère la factory des repositories (stockée dans les services)
    IRepositoryFactory repositoryFactory = scope.ServiceProvider.GetRequiredService<IRepositoryFactory>();

    // C'est ici que l'on choisit le jeu de données (par exemple un autre pour démarrer sur une base vide)
    BdBuilder seedBd = new BasicBdBuilder(repositoryFactory);
    await seedBd.BuildUniversiteBdAsync();
}

// Lancement de l'application (le serveur attend les requêtes HTTP)
app.Run();
