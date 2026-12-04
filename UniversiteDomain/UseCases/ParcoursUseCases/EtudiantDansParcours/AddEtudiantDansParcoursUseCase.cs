using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.ParcoursExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;

/// <summary>
/// Use case "Ajouter un ou plusieurs étudiants dans un parcours" (lien OneToMany).
/// Il est rangé dans les use cases du parcours car c'est le parcours qui est modifié.
///
/// Règles de gestion :
///  - l'étudiant existe
///  - le parcours existe
///  - l'étudiant n'est pas déjà inscrit dans ce parcours
///  - pour un ajout en masse, on n'enregistre rien si un seul étudiant ne respecte pas les règles
/// </summary>
public class AddEtudiantDansParcoursUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Ajoute un étudiant dans un parcours (à partir des objets).
    /// </summary>
    public async Task<Parcours> ExecuteAsync(Parcours parcours, Etudiant etudiant)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(etudiant);
        return await ExecuteAsync(parcours.Id, etudiant.Id);
    }

    /// <summary>
    /// Ajoute un étudiant dans un parcours (à partir des Id).
    /// </summary>
    public async Task<Parcours> ExecuteAsync(long idParcours, long idEtudiant)
    {
        // On vérifie les règles puis on demande au repository de faire l'ajout
        await CheckBusinessRules(idParcours, idEtudiant);
        return await repositoryFactory.ParcoursRepository().AddEtudiantAsync(idParcours, idEtudiant);
    }

    /// <summary>
    /// Ajoute plusieurs étudiants dans un parcours (à partir des objets).
    /// </summary>
    public async Task<Parcours> ExecuteAsync(Parcours parcours, List<Etudiant> etudiants)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(etudiants);

        // On récupère uniquement les Id des étudiants
        long[] idEtudiants = etudiants.Select(e => e.Id).ToArray();
        return await ExecuteAsync(parcours.Id, idEtudiants);
    }

    /// <summary>
    /// Ajoute plusieurs étudiants dans un parcours (à partir des Id).
    /// </summary>
    public async Task<Parcours> ExecuteAsync(long idParcours, long[] idEtudiants)
    {
        ArgumentNullException.ThrowIfNull(idEtudiants);

        // On vérifie les règles pour TOUS les étudiants AVANT de modifier les données :
        // si un seul étudiant pose problème, une exception est levée et rien n'est enregistré.
        foreach (long idEtudiant in idEtudiants)
        {
            await CheckBusinessRules(idParcours, idEtudiant);
        }

        return await repositoryFactory.ParcoursRepository().AddEtudiantAsync(idParcours, idEtudiants);
    }

    /// <summary>
    /// Vérifie les règles de gestion avant l'ajout d'un étudiant dans un parcours.
    /// </summary>
    private async Task CheckBusinessRules(long idParcours, long idEtudiant)
    {
        // Les Id doivent être strictement positifs
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idParcours);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idEtudiant);

        // On vérifie que l'on est bien connecté aux sources de données
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        IEtudiantRepository etudiantRepository = repositoryFactory.EtudiantRepository();
        IParcoursRepository parcoursRepository = repositoryFactory.ParcoursRepository();
        ArgumentNullException.ThrowIfNull(etudiantRepository);
        ArgumentNullException.ThrowIfNull(parcoursRepository);

        // Règle 1 : l'étudiant doit exister
        List<Etudiant> etudiants = await etudiantRepository.FindByConditionAsync(e => e.Id.Equals(idEtudiant));
        if (etudiants == null || etudiants.Count == 0)
        {
            throw new EtudiantNotFoundException(idEtudiant.ToString());
        }

        // Règle 2 : le parcours doit exister
        List<Parcours> parcours = await parcoursRepository.FindByConditionAsync(p => p.Id.Equals(idParcours));
        if (parcours == null || parcours.Count == 0)
        {
            throw new ParcoursNotFoundException(idParcours.ToString());
        }

        // Règle 3 : l'étudiant ne doit pas déjà être inscrit dans ce parcours
        List<Etudiant> inscrit = await etudiantRepository.FindByConditionAsync(
            e => e.Id.Equals(idEtudiant) && e.ParcoursSuivi != null && e.ParcoursSuivi.Id.Equals(idParcours));
        if (inscrit != null && inscrit.Count > 0)
        {
            throw new DuplicateInscriptionException(idEtudiant + " est déjà inscrit dans le parcours " + idParcours);
        }
    }
}
