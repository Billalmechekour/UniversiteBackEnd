using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Util;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Create;

/// <summary>
/// Use case "Créer un étudiant".
/// Il vérifie les règles de gestion puis demande au repository d'enregistrer l'étudiant.
///
/// La factory des repositories est reçue par injection de dépendances grâce au constructeur primaire
/// (le paramètre repositoryFactory est utilisable dans toute la classe).
/// </summary>
public class CreateEtudiantUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Crée un étudiant à partir de ses informations.
    /// </summary>
    public async Task<Etudiant> ExecuteAsync(string numEtud, string nom, string prenom, string email)
    {
        // On construit l'objet Etudiant puis on appelle l'autre version de ExecuteAsync
        var etudiant = new Etudiant { NumEtud = numEtud, Nom = nom, Prenom = prenom, Email = email };
        return await ExecuteAsync(etudiant);
    }

    /// <summary>
    /// Crée un étudiant à partir d'un objet Etudiant.
    /// </summary>
    public async Task<Etudiant> ExecuteAsync(Etudiant etudiant)
    {
        // 1. On vérifie les règles de gestion (une exception est levée si une règle n'est pas respectée)
        await CheckBusinessRules(etudiant);

        // 2. On ajoute l'étudiant dans la source de données
        IEtudiantRepository etudiantRepository = repositoryFactory.EtudiantRepository();
        Etudiant etudiantCree = await etudiantRepository.CreateAsync(etudiant);

        // 3. On enregistre les modifications
        await etudiantRepository.SaveChangesAsync();

        return etudiantCree;
    }

    /// <summary>
    /// Vérifie les règles de gestion avant la création d'un étudiant.
    /// </summary>
    private async Task CheckBusinessRules(Etudiant etudiant)
    {
        // Les paramètres et la source de données ne doivent pas être null
        ArgumentNullException.ThrowIfNull(etudiant);
        ArgumentNullException.ThrowIfNull(etudiant.NumEtud);
        ArgumentNullException.ThrowIfNull(etudiant.Email);
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        IEtudiantRepository etudiantRepository = repositoryFactory.EtudiantRepository();
        ArgumentNullException.ThrowIfNull(etudiantRepository);

        // Règle 1 : le numéro étudiant ne doit pas déjà exister
        List<Etudiant> existe = await etudiantRepository.FindByConditionAsync(e => e.NumEtud.Equals(etudiant.NumEtud));
        if (existe != null && existe.Count > 0)
        {
            throw new DuplicateNumEtudException(etudiant.NumEtud + " - ce numéro d'étudiant est déjà affecté à un étudiant");
        }

        // Règle 2 : l'email doit être bien formé
        if (!CheckEmail.IsValidEmail(etudiant.Email))
        {
            throw new InvalidEmailException(etudiant.Email + " - Email mal formé");
        }

        // Règle 3 : l'email ne doit pas déjà être utilisé
        existe = await etudiantRepository.FindByConditionAsync(e => e.Email.Equals(etudiant.Email));
        if (existe != null && existe.Count > 0)
        {
            throw new DuplicateEmailException(etudiant.Email + " est déjà affecté à un étudiant");
        }

        // Règle 4 : le nom doit contenir au moins 3 caractères
        if (etudiant.Nom.Length < 3)
        {
            throw new InvalidNomEtudiantException(etudiant.Nom + " incorrect - Le nom d'un étudiant doit contenir au moins 3 caractères");
        }
    }
}
