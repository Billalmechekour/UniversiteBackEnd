using UniversiteDomain.Entities;

namespace UniversiteDomain.DataAdapters;

/// <summary>
/// Accès aux données des parcours.
/// Il hérite de toutes les méthodes CRUD de IRepository (avec T = Parcours)
/// et ajoute les méthodes spécifiques au lien entre un parcours et ses étudiants.
/// </summary>
public interface IParcoursRepository : IRepository<Parcours>
{
    // Ajoute un étudiant dans un parcours (à partir des objets)
    Task<Parcours> AddEtudiantAsync(Parcours parcours, Etudiant etudiant);

    // Ajoute un étudiant dans un parcours (à partir des Id)
    Task<Parcours> AddEtudiantAsync(long idParcours, long idEtudiant);

    // Ajoute plusieurs étudiants dans un parcours (à partir des objets)
    Task<Parcours> AddEtudiantAsync(Parcours parcours, List<Etudiant> etudiants);

    // Ajoute plusieurs étudiants dans un parcours (à partir des Id)
    Task<Parcours> AddEtudiantAsync(long idParcours, long[] idEtudiants);
}
