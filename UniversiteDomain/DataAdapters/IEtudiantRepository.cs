using UniversiteDomain.Entities;

namespace UniversiteDomain.DataAdapters;

/// <summary>
/// Accès aux données des étudiants.
/// Il hérite de toutes les méthodes CRUD de IRepository (avec T = Etudiant).
/// On ajoutera ici plus tard les méthodes spécifiques aux étudiants.
/// </summary>
public interface IEtudiantRepository : IRepository<Etudiant>
{
}
