namespace UniversiteDomain.DataAdapters.DataAdaptersFactory;

/// <summary>
/// Factory (fabrique) qui regroupe tous les repositories.
/// Au lieu de passer un repository par paramètre à chaque use case,
/// on passe uniquement cette factory : un seul paramètre, quel que soit le nombre de tables utilisées.
/// Pensez à ajouter ici chaque nouveau repository créé.
/// </summary>
public interface IRepositoryFactory
{
    // Renvoie le repository des parcours
    IParcoursRepository ParcoursRepository();

    // Renvoie le repository des étudiants
    IEtudiantRepository EtudiantRepository();

    // Renvoie le repository des UEs
    IUeRepository UeRepository();

    // Renvoie le repository des notes
    INoteRepository NoteRepository();

    // Méthodes qui agissent sur toute la source de données :
    // tout supprimer, tout créer, enregistrer les modifications
    Task EnsureDeletedAsync();
    Task EnsureCreatedAsync();
    Task SaveChangesAsync();
}
