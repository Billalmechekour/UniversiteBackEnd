using UniversiteDomain.Entities;

namespace UniversiteDomain.DataAdapters;

/// <summary>
/// Accès aux données des notes.
/// Il hérite de toutes les méthodes CRUD de IRepository (avec T = Note).
/// Remarque : une note n'a pas d'Id simple, on la retrouve avec FindAsync(idEtudiant, idUe)
/// ou avec FindByConditionAsync.
/// </summary>
public interface INoteRepository : IRepository<Note>
{
}
