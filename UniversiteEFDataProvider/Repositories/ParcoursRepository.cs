using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.ParcoursExceptions;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

/// <summary>
/// Implémentation EF du repository des parcours.
/// Le CRUD est hérité de Repository ; on ajoute ici les liens du parcours avec ses étudiants et ses UEs.
/// </summary>
public class ParcoursRepository(UniversiteDbContext context) : Repository<Parcours>(context), IParcoursRepository
{
    // =====================================================================
    // Lien OneToMany : les étudiants inscrits dans le parcours
    // =====================================================================

    /// <summary>
    /// Ajoute un étudiant dans un parcours (à partir des Id).
    /// </summary>
    public async Task<Parcours> AddEtudiantAsync(long idParcours, long idEtudiant)
    {
        // On réutilise la version "plusieurs étudiants" avec un tableau d'un seul Id
        return await AddEtudiantAsync(idParcours, new long[] { idEtudiant });
    }

    /// <summary>
    /// Ajoute plusieurs étudiants dans un parcours (à partir des Id).
    /// </summary>
    public async Task<Parcours> AddEtudiantAsync(long idParcours, long[] idEtudiants)
    {
        ArgumentNullException.ThrowIfNull(Context.Etudiants);

        // On récupère le parcours avec ses étudiants déjà inscrits
        Parcours parcours = await ChargerParcoursAsync(idParcours);

        // On ajoute chaque étudiant dans la liste des inscrits
        foreach (long idEtudiant in idEtudiants)
        {
            Etudiant? etudiant = await Context.Etudiants.FindAsync(idEtudiant);
            if (etudiant == null)
            {
                throw new EtudiantNotFoundException(idEtudiant.ToString());
            }
            parcours.Inscrits.Add(etudiant);
        }

        // Un seul enregistrement pour tous les étudiants
        await Context.SaveChangesAsync();
        return parcours;
    }

    /// <summary>
    /// Ajoute un étudiant dans un parcours (à partir des objets).
    /// </summary>
    public async Task<Parcours> AddEtudiantAsync(Parcours parcours, Etudiant etudiant)
    {
        return await AddEtudiantAsync(parcours.Id, etudiant.Id);
    }

    /// <summary>
    /// Ajoute plusieurs étudiants dans un parcours (à partir des objets).
    /// </summary>
    public async Task<Parcours> AddEtudiantAsync(Parcours parcours, List<Etudiant> etudiants)
    {
        long[] idEtudiants = etudiants.Select(e => e.Id).ToArray();
        return await AddEtudiantAsync(parcours.Id, idEtudiants);
    }

    // =====================================================================
    // Lien ManyToMany : les UEs enseignées dans le parcours
    // =====================================================================

    /// <summary>
    /// Ajoute une UE dans un parcours (à partir des Id).
    /// </summary>
    public async Task<Parcours> AddUeAsync(long idParcours, long idUe)
    {
        // On réutilise la version "plusieurs UEs" avec un tableau d'un seul Id
        return await AddUeAsync(idParcours, new long[] { idUe });
    }

    /// <summary>
    /// Ajoute plusieurs UEs dans un parcours (à partir des Id).
    /// </summary>
    public async Task<Parcours> AddUeAsync(long idParcours, long[] idUes)
    {
        ArgumentNullException.ThrowIfNull(Context.Ues);

        // On récupère le parcours avec ses UEs déjà présentes
        Parcours parcours = await ChargerParcoursAsync(idParcours);

        // On ajoute chaque UE dans la liste des UEs du parcours
        foreach (long idUe in idUes)
        {
            Ue? ue = await Context.Ues.FindAsync(idUe);
            if (ue == null)
            {
                throw new UeNotFoundException(idUe.ToString());
            }
            parcours.UesEnseignees.Add(ue);
        }

        // Un seul enregistrement pour toutes les UEs
        await Context.SaveChangesAsync();
        return parcours;
    }

    /// <summary>
    /// Ajoute une UE dans un parcours (à partir des objets).
    /// </summary>
    public async Task<Parcours> AddUeAsync(Parcours parcours, Ue ue)
    {
        return await AddUeAsync(parcours.Id, ue.Id);
    }

    /// <summary>
    /// Ajoute plusieurs UEs dans un parcours (à partir des objets).
    /// </summary>
    public async Task<Parcours> AddUeAsync(Parcours parcours, List<Ue> ues)
    {
        long[] idUes = ues.Select(u => u.Id).ToArray();
        return await AddUeAsync(parcours.Id, idUes);
    }

    // =====================================================================
    // Méthode utilitaire
    // =====================================================================

    /// <summary>
    /// Récupère un parcours en base AVEC ses étudiants inscrits et ses UEs (grâce à Include).
    /// Sans Include, EF ne charge pas les listes liées et elles resteraient vides.
    /// </summary>
    private async Task<Parcours> ChargerParcoursAsync(long idParcours)
    {
        ArgumentNullException.ThrowIfNull(Context.Parcours);

        Parcours? parcours = await Context.Parcours
            .Include(p => p.Inscrits)
            .Include(p => p.UesEnseignees)
            .FirstOrDefaultAsync(p => p.Id == idParcours);

        if (parcours == null)
        {
            throw new ParcoursNotFoundException(idParcours.ToString());
        }
        return parcours;
    }
}
