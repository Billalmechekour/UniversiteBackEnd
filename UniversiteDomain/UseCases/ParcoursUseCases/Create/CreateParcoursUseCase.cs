using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.Create;

/// <summary>
/// Use case "Créer un parcours".
/// Il vérifie les règles de gestion puis demande au repository d'enregistrer le parcours.
/// </summary>
public class CreateParcoursUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Crée un parcours à partir de son nom et de son année de formation.
    /// </summary>
    public async Task<Parcours> ExecuteAsync(string nomParcours, int anneeFormation)
    {
        // On construit l'objet Parcours puis on appelle l'autre version de ExecuteAsync
        var parcours = new Parcours { NomParcours = nomParcours, AnneeFormation = anneeFormation };
        return await ExecuteAsync(parcours);
    }

    /// <summary>
    /// Crée un parcours à partir d'un objet Parcours.
    /// </summary>
    public async Task<Parcours> ExecuteAsync(Parcours parcours)
    {
        // 1. On vérifie les règles de gestion
        await CheckBusinessRules(parcours);

        // 2. On ajoute le parcours dans la source de données
        IParcoursRepository parcoursRepository = repositoryFactory.ParcoursRepository();
        Parcours parcoursCree = await parcoursRepository.CreateAsync(parcours);

        // 3. On enregistre les modifications
        await parcoursRepository.SaveChangesAsync();

        return parcoursCree;
    }

    /// <summary>
    /// Vérifie les règles de gestion avant la création d'un parcours.
    /// </summary>
    private async Task CheckBusinessRules(Parcours parcours)
    {
        // Les paramètres et la source de données ne doivent pas être null
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(parcours.NomParcours);
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        IParcoursRepository parcoursRepository = repositoryFactory.ParcoursRepository();
        ArgumentNullException.ThrowIfNull(parcoursRepository);

        // Règle 1 : le nom du parcours doit contenir au moins 2 caractères (ex : "M1")
        if (parcours.NomParcours.Length < 2)
        {
            throw new InvalidNomParcoursException(parcours.NomParcours + " incorrect - Le nom d'un parcours doit contenir au moins 2 caractères");
        }

        // Règle 2 : l'année de formation doit être 1 (Master 1) ou 2 (Master 2)
        if (parcours.AnneeFormation != 1 && parcours.AnneeFormation != 2)
        {
            throw new InvalidAnneeFormationException(parcours.AnneeFormation + " incorrecte - L'année de formation doit être 1 ou 2");
        }

        // Règle 3 : il ne doit pas déjà exister un parcours avec le même nom pour la même année
        List<Parcours> existe = await parcoursRepository.FindByConditionAsync(
            p => p.NomParcours.Equals(parcours.NomParcours) && p.AnneeFormation == parcours.AnneeFormation);
        if (existe != null && existe.Count > 0)
        {
            throw new DuplicateParcoursException(parcours.NomParcours + " - Master " + parcours.AnneeFormation + " existe déjà");
        }
    }
}
