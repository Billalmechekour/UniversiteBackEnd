using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

/// <summary>
/// Implémentation EF du repository des notes.
/// Tout le CRUD est hérité de Repository : il n'y a rien de spécifique pour le moment.
/// Remarque : la clé d'une note est composée (EtudiantId, UeId),
/// on la retrouve donc avec FindAsync(idEtudiant, idUe).
/// </summary>
public class NoteRepository(UniversiteDbContext context) : Repository<Note>(context), INoteRepository
{
}
