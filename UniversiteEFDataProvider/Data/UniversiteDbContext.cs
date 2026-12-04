using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UniversiteDomain.Entities;

namespace UniversiteEFDataProvider.Data;

/// <summary>
/// Le contexte Entity Framework : il fait le lien entre nos entités (Domain) et la base de données.
///
/// Remarque : on ne dit nulle part ici que la base est MySQL, ni son nom, ni le login/mot de passe.
/// Ces informations seront données plus tard (dans le programme principal) grâce aux "options"
/// passées au constructeur : c'est de l'injection de dépendances.
/// </summary>
public class UniversiteDbContext : DbContext
{
    // Permet d'afficher dans la console les requêtes SQL envoyées à la base
    public static readonly ILoggerFactory consoleLogger = LoggerFactory.Create(builder => { builder.AddConsole(); });

    /// <summary>
    /// Constructeur utilisé par le programme : les options contiennent le SGBD et la chaîne de connexion.
    /// </summary>
    public UniversiteDbContext(DbContextOptions<UniversiteDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Constructeur sans paramètre (utile pour certains outils).
    /// </summary>
    public UniversiteDbContext() : base()
    {
    }

    /// <summary>
    /// Configuration générale du contexte.
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseLoggerFactory(consoleLogger) // on affiche les requêtes SQL dans la console
            .EnableSensitiveDataLogging()              // on affiche aussi les valeurs des paramètres
            .EnableDetailedErrors();                   // messages d'erreur plus détaillés
    }

    /// <summary>
    /// Description des tables (API Fluent) : clés primaires et relations entre les entités.
    /// Ce sont des informations techniques que l'on n'a pas mises dans la couche Domain.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ----- Table Etudiant -----
        // Clé primaire
        modelBuilder.Entity<Etudiant>()
            .HasKey(e => e.Id);
        // ManyToOne vers Parcours : un étudiant suit un parcours, un parcours a plusieurs inscrits
        modelBuilder.Entity<Etudiant>()
            .HasOne(e => e.ParcoursSuivi)
            .WithMany(p => p.Inscrits);
        // OneToMany vers Note : un étudiant a plusieurs notes
        modelBuilder.Entity<Etudiant>()
            .HasMany(e => e.NotesObtenues)
            .WithOne(n => n.Etudiant);

        // ----- Table Parcours -----
        // Clé primaire
        modelBuilder.Entity<Parcours>()
            .HasKey(p => p.Id);
        // OneToMany vers Etudiant
        modelBuilder.Entity<Parcours>()
            .HasMany(p => p.Inscrits)
            .WithOne(e => e.ParcoursSuivi);
        // ManyToMany vers Ue : EF crée automatiquement une table de liaison
        modelBuilder.Entity<Parcours>()
            .HasMany(p => p.UesEnseignees)
            .WithMany(ue => ue.EnseigneeDans);

        // ----- Table Ue -----
        // Clé primaire
        modelBuilder.Entity<Ue>()
            .HasKey(ue => ue.Id);
        // ManyToMany vers Parcours (c'est le même lien que ci-dessus, vu de l'autre côté)
        modelBuilder.Entity<Ue>()
            .HasMany(ue => ue.EnseigneeDans)
            .WithMany(p => p.UesEnseignees);
        // OneToMany vers Note : une UE a plusieurs notes
        modelBuilder.Entity<Ue>()
            .HasMany(ue => ue.Notes)
            .WithOne(n => n.Ue);

        // ----- Table Note (classe d'association) -----
        // Clé primaire composée : (EtudiantId, UeId) -> un étudiant n'a qu'une note par UE
        modelBuilder.Entity<Note>()
            .HasKey(n => new { n.EtudiantId, n.UeId });
        // ManyToOne vers Etudiant
        modelBuilder.Entity<Note>()
            .HasOne(n => n.Etudiant)
            .WithMany(e => e.NotesObtenues);
        // ManyToOne vers Ue
        modelBuilder.Entity<Note>()
            .HasOne(n => n.Ue)
            .WithMany(ue => ue.Notes);
    }

    // ----- Les DbSets : une collection par table -----
    // Pensez à ajouter un DbSet à chaque nouvelle entité du Domain.
    public DbSet<Parcours>? Parcours { get; set; }
    public DbSet<Etudiant>? Etudiants { get; set; }
    public DbSet<Ue>? Ues { get; set; }
    public DbSet<Note>? Notes { get; set; }
}
