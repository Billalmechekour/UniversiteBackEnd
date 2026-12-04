using UniversiteDomain.Entities;

namespace UniversiteDomain.DataAdapters;

/// <summary>
/// Accès aux données des étudiants.
/// Il hérite de toutes les méthodes CRUD de IRepository (avec T = Etudiant)
/// et ajoute les méthodes spécifiques aux étudiants.
/// </summary>
public interface IEtudiantRepository : IRepository<Etudiant>
{
    // Inscrit un étudiant dans un parcours (à partir des Id)
    Task AffecterParcoursAsync(long idEtudiant, long idParcours);

    // Inscrit un étudiant dans un parcours (à partir des objets)
    Task AffecterParcoursAsync(Etudiant etudiant, Parcours parcours);
}
