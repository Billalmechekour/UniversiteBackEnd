using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.UeUseCases.Create;

/// <summary>
/// Use case "Créer une UE".
/// Il vérifie les règles de gestion puis demande au repository d'enregistrer l'UE.
/// </summary>
public class CreateUeUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Crée une UE à partir de son numéro et de son intitulé.
    /// </summary>
    public async Task<Ue> ExecuteAsync(string numeroUe, string intitule)
    {
        // On construit l'objet Ue puis on appelle l'autre version de ExecuteAsync
        var ue = new Ue { NumeroUe = numeroUe, Intitule = intitule };
        return await ExecuteAsync(ue);
    }

    /// <summary>
    /// Crée une UE à partir d'un objet Ue.
    /// </summary>
    public async Task<Ue> ExecuteAsync(Ue ue)
    {
        // 1. On vérifie les règles de gestion
        await CheckBusinessRules(ue);

        // 2. On ajoute l'UE dans la source de données
        IUeRepository ueRepository = repositoryFactory.UeRepository();
        Ue ueCreee = await ueRepository.CreateAsync(ue);

        // 3. On enregistre les modifications
        await ueRepository.SaveChangesAsync();

        return ueCreee;
    }

    /// <summary>
    /// Vérifie les règles de gestion avant la création d'une UE.
    /// </summary>
    private async Task CheckBusinessRules(Ue ue)
    {
        // Les paramètres et la source de données ne doivent pas être null
        ArgumentNullException.ThrowIfNull(ue);
        ArgumentNullException.ThrowIfNull(ue.NumeroUe);
        ArgumentNullException.ThrowIfNull(ue.Intitule);
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        IUeRepository ueRepository = repositoryFactory.UeRepository();
        ArgumentNullException.ThrowIfNull(ueRepository);

        // Règle 1 : l'intitulé doit contenir plus de 3 caractères
        if (ue.Intitule.Length <= 3)
        {
            throw new InvalidIntituleUeException(ue.Intitule + " incorrect - L'intitulé d'une UE doit contenir plus de 3 caractères");
        }

        // Règle 2 : deux UEs ne peuvent pas avoir le même numéro
        List<Ue> existe = await ueRepository.FindByConditionAsync(u => u.NumeroUe.Equals(ue.NumeroUe));
        if (existe != null && existe.Count > 0)
        {
            throw new DuplicateNumeroUeException(ue.NumeroUe + " - ce numéro d'UE est déjà utilisé");
        }
    }
}
