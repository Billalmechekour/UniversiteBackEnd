using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.Repositories;

namespace UniversiteEFDataProvider.RepositoryFactories;

/// <summary>
/// Implémentation EF de la factory des repositories.
/// Chaque repository n'est créé qu'une seule fois, la première fois qu'on le demande,
/// puis il est réutilisé. Tous les repositories partagent le même contexte EF.
/// </summary>
public class RepositoryFactory(UniversiteDbContext context) : IRepositoryFactory
{
    // Les repositories (null tant qu'ils n'ont pas été demandés)
    private IParcoursRepository? _parcours;
    private IEtudiantRepository? _etudiants;
    private IUeRepository? _ues;
    private INoteRepository? _notes;

    /// <summary>
    /// Renvoie le repository des parcours (le crée s'il n'existe pas encore).
    /// </summary>
    public IParcoursRepository ParcoursRepository()
    {
        if (_parcours == null)
        {
            _parcours = new ParcoursRepository(context);
        }
        return _parcours;
    }

    /// <summary>
    /// Renvoie le repository des étudiants (le crée s'il n'existe pas encore).
    /// </summary>
    public IEtudiantRepository EtudiantRepository()
    {
        if (_etudiants == null)
        {
            _etudiants = new EtudiantRepository(context);
        }
        return _etudiants;
    }

    /// <summary>
    /// Renvoie le repository des UEs (le crée s'il n'existe pas encore).
    /// </summary>
    public IUeRepository UeRepository()
    {
        if (_ues == null)
        {
            _ues = new UeRepository(context);
        }
        return _ues;
    }

    /// <summary>
    /// Renvoie le repository des notes (le crée s'il n'existe pas encore).
    /// </summary>
    public INoteRepository NoteRepository()
    {
        if (_notes == null)
        {
            _notes = new NoteRepository(context);
        }
        return _notes;
    }

    /// <summary>
    /// Enregistre en base toutes les modifications en attente.
    /// </summary>
    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Crée la base de données et ses tables si elles n'existent pas.
    /// </summary>
    public async Task EnsureCreatedAsync()
    {
        await context.Database.EnsureCreatedAsync();
    }

    /// <summary>
    /// Supprime la base de données (attention : toutes les données sont perdues).
    /// </summary>
    public async Task EnsureDeletedAsync()
    {
        await context.Database.EnsureDeletedAsync();
    }
}
