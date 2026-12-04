using UniversiteDomain.Entities;

namespace UniversiteDomain.DataAdapters;

/// <summary>
/// Accès aux données des UEs.
/// Il hérite de toutes les méthodes CRUD de IRepository (avec T = Ue).
/// </summary>
public interface IUeRepository : IRepository<Ue>
{
}
