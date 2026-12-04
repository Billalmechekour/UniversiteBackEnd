using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

/// <summary>
/// Implémentation EF du repository des UEs.
/// Tout le CRUD est hérité de Repository : il n'y a rien de spécifique pour le moment.
/// </summary>
public class UeRepository(UniversiteDbContext context) : Repository<Ue>(context), IUeRepository
{
}
