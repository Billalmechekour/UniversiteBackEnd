using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.NoteExceptions;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.NoteUseCases.Create;

/// <summary>
/// Use case "Ajouter une note à un étudiant dans une UE".
///
/// Règles de gestion :
///  - la note est comprise entre 0 et 20
///  - l'étudiant existe
///  - l'UE existe
///  - l'UE fait partie du parcours dans lequel l'étudiant est inscrit
///  - l'étudiant n'a pas déjà une note dans cette UE (une note maximum par UE)
/// </summary>
public class CreateNoteUseCase(IRepositoryFactory repositoryFactory)
{
    /// <summary>
    /// Ajoute une note à partir des objets Etudiant et Ue.
    /// </summary>
    public async Task<Note> ExecuteAsync(Etudiant etudiant, Ue ue, float valeur)
    {
        ArgumentNullException.ThrowIfNull(etudiant);
        ArgumentNullException.ThrowIfNull(ue);
        return await ExecuteAsync(etudiant.Id, ue.Id, valeur);
    }

    /// <summary>
    /// Ajoute une note à partir des Id de l'étudiant et de l'UE.
    /// </summary>
    public async Task<Note> ExecuteAsync(long idEtudiant, long idUe, float valeur)
    {
        // On construit l'objet Note puis on appelle l'autre version de ExecuteAsync
        var note = new Note { EtudiantId = idEtudiant, UeId = idUe, Valeur = valeur };
        return await ExecuteAsync(note);
    }

    /// <summary>
    /// Ajoute une note à partir d'un objet Note.
    /// </summary>
    public async Task<Note> ExecuteAsync(Note note)
    {
        // 1. On vérifie les règles de gestion
        await CheckBusinessRules(note);

        // 2. On ajoute la note dans la source de données
        INoteRepository noteRepository = repositoryFactory.NoteRepository();
        Note noteCreee = await noteRepository.CreateAsync(note);

        // 3. On enregistre les modifications
        await noteRepository.SaveChangesAsync();

        return noteCreee;
    }

    /// <summary>
    /// Vérifie les règles de gestion avant l'ajout d'une note.
    /// </summary>
    private async Task CheckBusinessRules(Note note)
    {
        // Le paramètre ne doit pas être null et les Id doivent être strictement positifs
        ArgumentNullException.ThrowIfNull(note);
        long idEtudiant = note.EtudiantId;
        long idUe = note.UeId;
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idEtudiant);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idUe);

        // On vérifie que l'on est bien connecté aux sources de données
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        IEtudiantRepository etudiantRepository = repositoryFactory.EtudiantRepository();
        IUeRepository ueRepository = repositoryFactory.UeRepository();
        INoteRepository noteRepository = repositoryFactory.NoteRepository();
        ArgumentNullException.ThrowIfNull(etudiantRepository);
        ArgumentNullException.ThrowIfNull(ueRepository);
        ArgumentNullException.ThrowIfNull(noteRepository);

        // Règle 1 : la note doit être comprise entre 0 et 20
        // (on la vérifie en premier car elle ne demande pas d'accès aux données)
        if (note.Valeur < 0 || note.Valeur > 20)
        {
            throw new InvalidValeurNoteException(note.Valeur + " incorrecte - Une note doit être comprise entre 0 et 20");
        }

        // Règle 2 : l'étudiant doit exister
        List<Etudiant> etudiants = await etudiantRepository.FindByConditionAsync(e => e.Id.Equals(idEtudiant));
        if (etudiants == null || etudiants.Count == 0)
        {
            throw new EtudiantNotFoundException(idEtudiant.ToString());
        }

        // Règle 3 : l'UE doit exister
        List<Ue> ues = await ueRepository.FindByConditionAsync(u => u.Id.Equals(idUe));
        if (ues == null || ues.Count == 0)
        {
            throw new UeNotFoundException(idUe.ToString());
        }

        // Règle 4 : l'UE doit faire partie du parcours dans lequel l'étudiant est inscrit.
        // On cherche "l'étudiant idEtudiant, inscrit dans un parcours qui contient l'UE idUe".
        List<Etudiant> etudiantAvecUe = await etudiantRepository.FindByConditionAsync(
            e => e.Id.Equals(idEtudiant)
                 && e.ParcoursSuivi != null
                 && e.ParcoursSuivi.UesEnseignees.Any(u => u.Id.Equals(idUe)));
        if (etudiantAvecUe == null || etudiantAvecUe.Count == 0)
        {
            throw new UeNotInParcoursException("L'UE " + idUe + " ne fait pas partie du parcours de l'étudiant " + idEtudiant);
        }

        // Règle 5 : l'étudiant ne doit pas déjà avoir une note dans cette UE
        List<Note> notesExistantes = await noteRepository.FindByConditionAsync(
            n => n.EtudiantId.Equals(idEtudiant) && n.UeId.Equals(idUe));
        if (notesExistantes != null && notesExistantes.Count > 0)
        {
            throw new DuplicateNoteException("L'étudiant " + idEtudiant + " a déjà une note dans l'UE " + idUe);
        }
    }
}
