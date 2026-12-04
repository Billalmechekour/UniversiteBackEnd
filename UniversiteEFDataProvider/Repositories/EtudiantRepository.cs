using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.ParcoursExceptions;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

/// <summary>
/// Implémentation EF du repository des étudiants.
/// Le CRUD est hérité de Repository ; on ajoute ici les méthodes spécifiques aux étudiants.
/// </summary>
public class EtudiantRepository(UniversiteDbContext context) : Repository<Etudiant>(context), IEtudiantRepository
{
    /// <summary>
    /// Inscrit un étudiant dans un parcours (à partir des Id).
    /// </summary>
    public async Task AffecterParcoursAsync(long idEtudiant, long idParcours)
    {
        ArgumentNullException.ThrowIfNull(Context.Etudiants);
        ArgumentNullException.ThrowIfNull(Context.Parcours);

        // On récupère l'étudiant et le parcours en base
        Etudiant? etudiant = await Context.Etudiants.FindAsync(idEtudiant);
        if (etudiant == null)
        {
            throw new EtudiantNotFoundException(idEtudiant.ToString());
        }
        Parcours? parcours = await Context.Parcours.FindAsync(idParcours);
        if (parcours == null)
        {
            throw new ParcoursNotFoundException(idParcours.ToString());
        }

        // On fait le lien puis on enregistre
        etudiant.ParcoursSuivi = parcours;
        await Context.SaveChangesAsync();
    }

    /// <summary>
    /// Inscrit un étudiant dans un parcours (à partir des objets).
    /// </summary>
    public async Task AffecterParcoursAsync(Etudiant etudiant, Parcours parcours)
    {
        await AffecterParcoursAsync(etudiant.Id, parcours.Id);
    }
}
