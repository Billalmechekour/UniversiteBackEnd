using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;

/// <summary>
/// Use case "Ajouter une ou plusieurs UEs dans un parcours" (lien ManyToMany).
///
/// Règles de gestion :
///  - l'UE existe
///  - le parcours existe
///  - l'UE n'est pas déjà présente dans le parcours (pas de doublon)
///  - pour un ajout en masse, on n'enregistre rien si une seule UE ne respecte pas les règles
/// </summary>
public class AddUeDansParcoursUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Ajoute une UE dans un parcours (à partir des objets).
    /// </summary>
    public async Task<Parcours> ExecuteAsync(Parcours parcours, Ue ue)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(ue);
        return await ExecuteAsync(parcours.Id, ue.Id);
    }

    /// <summary>
    /// Ajoute une UE dans un parcours (à partir des Id).
    /// </summary>
    public async Task<Parcours> ExecuteAsync(long idParcours, long idUe)
    {
        // On vérifie les règles puis on demande au repository de faire l'ajout
        await CheckBusinessRules(idParcours, idUe);
        return await repositoryFactory.ParcoursRepository().AddUeAsync(idParcours, idUe);
    }

    /// <summary>
    /// Ajoute plusieurs UEs dans un parcours (à partir des objets).
    /// </summary>
    public async Task<Parcours> ExecuteAsync(Parcours parcours, List<Ue> ues)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(ues);

        // On récupère uniquement les Id des UEs
        long[] idUes = ues.Select(u => u.Id).ToArray();
        return await ExecuteAsync(parcours.Id, idUes);
    }

    /// <summary>
    /// Ajoute plusieurs UEs dans un parcours (à partir des Id).
    /// </summary>
    public async Task<Parcours> ExecuteAsync(long idParcours, long[] idUes)
    {
        ArgumentNullException.ThrowIfNull(idUes);

        // Comme demandé par le client, on vérifie les règles pour TOUTES les UEs
        // AVANT de modifier les données : si une seule UE pose problème, rien n'est enregistré.
        foreach (long idUe in idUes)
        {
            await CheckBusinessRules(idParcours, idUe);
        }

        return await repositoryFactory.ParcoursRepository().AddUeAsync(idParcours, idUes);
    }

    /// <summary>
    /// Vérifie les règles de gestion avant l'ajout d'une UE dans un parcours.
    /// </summary>
    private async Task CheckBusinessRules(long idParcours, long idUe)
    {
        // Les Id doivent être strictement positifs
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idParcours);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idUe);

        // On vérifie que l'on est bien connecté aux sources de données
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        IUeRepository ueRepository = repositoryFactory.UeRepository();
        IParcoursRepository parcoursRepository = repositoryFactory.ParcoursRepository();
        ArgumentNullException.ThrowIfNull(ueRepository);
        ArgumentNullException.ThrowIfNull(parcoursRepository);

        // Règle 1 : l'UE doit exister
        List<Ue> ues = await ueRepository.FindByConditionAsync(u => u.Id.Equals(idUe));
        if (ues == null || ues.Count == 0)
        {
            throw new UeNotFoundException(idUe.ToString());
        }

        // Règle 2 : le parcours doit exister
        List<Parcours> parcours = await parcoursRepository.FindByConditionAsync(p => p.Id.Equals(idParcours));
        if (parcours == null || parcours.Count == 0)
        {
            throw new ParcoursNotFoundException(idParcours.ToString());
        }

        // Règle 3 : l'UE ne doit pas déjà être présente dans le parcours.
        // On cherche "le parcours idParcours qui contient déjà une UE avec l'Id idUe".
        List<Parcours> dejaPresente = await parcoursRepository.FindByConditionAsync(
            p => p.Id.Equals(idParcours) && p.UesEnseignees.Any(u => u.Id.Equals(idUe)));
        if (dejaPresente != null && dejaPresente.Count > 0)
        {
            throw new DuplicateUeDansParcoursException(idUe + " est déjà présente dans le parcours " + idParcours);
        }
    }
}
