using UniversiteDomain.DataAdapters.DataAdaptersFactory;

namespace UniversiteDomain.JeuxDeDonnees;

/// <summary>
/// Classe de base de tous les jeux de données (design pattern Builder, en anglais on parle de "seeding").
///
/// Elle décrit les étapes pour remplir la base de données, dans le bon ordre.
/// Ce n'est pas une interface car elle contient une méthode concrète (BuildUniversiteBdAsync)
/// en plus des méthodes abstraites.
///
/// Chaque jeu de données est une classe fille qui dit COMMENT réaliser chaque étape
/// (avec quelles données). On choisit le jeu de données à utiliser au démarrage, dans Program.cs.
/// </summary>
public abstract class BdBuilder(IRepositoryFactory repositoryFactory)
{
    // La factory est gardée ici pour que les classes filles puissent l'utiliser
    protected readonly IRepositoryFactory RepositoryFactory = repositoryFactory;

    /// <summary>
    /// Remplit la base de données en appelant les étapes dans l'ordre.
    /// L'ordre est important : il faut par exemple créer les parcours et les UEs
    /// avant de pouvoir mettre une UE dans un parcours.
    /// </summary>
    public async Task BuildUniversiteBdAsync()
    {
        // Suppression puis recréation de la base
        Console.WriteLine("Suppression et recréation de la BD");
        await RegenererBdAsync();

        Console.WriteLine("BuildParcours");
        await BuildParcoursAsync();
        Console.WriteLine("BuildEtudiants");
        await BuildEtudiantsAsync();
        Console.WriteLine("BuildUes");
        await BuildUesAsync();
        Console.WriteLine("BuildMaquette");
        await BuildMaquetteAsync();
        Console.WriteLine("InscrireEtudiants");
        await InscrireEtudiantsAsync();
        Console.WriteLine("Noter");
        await NoterAsync();

        // Gestion de la sécurité
        /* A décommenter quand on aura rajouté la sécurité (chapitre 7)
        // Création des rôles
        Console.WriteLine("BuildRoles");
        await BuildRolesAsync();
        // Création des utilisateurs
        Console.WriteLine("BuildUsers");
        await BuildUsersAsync();
        */
    }

    // Les étapes : chaque jeu de données doit les écrire (méthodes abstraites)
    protected abstract Task RegenererBdAsync();
    protected abstract Task BuildRolesAsync();
    protected abstract Task BuildUsersAsync();
    protected abstract Task BuildParcoursAsync();
    protected abstract Task BuildEtudiantsAsync();
    protected abstract Task BuildUesAsync();
    protected abstract Task InscrireEtudiantsAsync();
    protected abstract Task BuildMaquetteAsync();
    protected abstract Task NoterAsync();
}
