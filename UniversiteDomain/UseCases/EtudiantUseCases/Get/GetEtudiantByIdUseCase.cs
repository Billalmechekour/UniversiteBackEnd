using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Get;

/// <summary>
/// Use case "Récupérer un étudiant à partir de son Id".
/// Renvoie null si l'étudiant n'existe pas.
/// </summary>
public class GetEtudiantByIdUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Renvoie l'étudiant qui a cet Id, ou null s'il n'existe pas.
    /// </summary>
    public async Task<Etudiant?> ExecuteAsync(long idEtudiant)
    {
        // 1. On vérifie les règles de gestion
        CheckBusinessRules(idEtudiant);

        // 2. On recherche l'étudiant dans la source de données
        IEtudiantRepository etudiantRepository = repositoryFactory.EtudiantRepository();
        return await etudiantRepository.FindAsync(idEtudiant);
    }

    /// <summary>
    /// Vérifie les règles de gestion avant la recherche.
    /// </summary>
    private void CheckBusinessRules(long idEtudiant)
    {
        // L'Id doit être strictement positif
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idEtudiant);

        // On vérifie que l'on est bien connecté à la source de données
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(repositoryFactory.EtudiantRepository());
    }
}
