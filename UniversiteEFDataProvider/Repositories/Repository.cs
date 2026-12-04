using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

/// <summary>
/// Implémentation générique de IRepository avec Entity Framework : le CRUD commun à toutes les entités.
/// La classe est abstraite : on ne l'utilise qu'à travers ses classes filles
/// (EtudiantRepository, ParcoursRepository, UeRepository, NoteRepository).
/// </summary>
public abstract class Repository<T>(UniversiteDbContext context) : IRepository<T>
    where T : class
{
    // Le contexte EF, accessible dans les classes filles
    protected readonly UniversiteDbContext Context = context;

    /// <summary>
    /// Ajoute une entité en base et la renvoie (EF remplit automatiquement son Id).
    /// </summary>
    public async Task<T> CreateAsync(T entity)
    {
        var res = Context.Add(entity);
        await Context.SaveChangesAsync();
        return res.Entity;
    }

    /// <summary>
    /// Modifie une entité existante.
    /// </summary>
    public async Task UpdateAsync(T entity)
    {
        Context.Set<T>().Update(entity);
        await Context.SaveChangesAsync();
    }

    /// <summary>
    /// Supprime une entité à partir de son Id (ne fait rien si elle n'existe pas).
    /// </summary>
    public async Task DeleteAsync(long id)
    {
        var entity = await FindAsync(id);
        if (entity != null)
        {
            Context.Remove(entity);
            await Context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Supprime une entité.
    /// </summary>
    public async Task DeleteAsync(T entity)
    {
        Context.Remove(entity);
        await Context.SaveChangesAsync();
    }

    /// <summary>
    /// Recherche une entité par son Id (clé primaire simple).
    /// </summary>
    public async Task<T?> FindAsync(long id)
    {
        return await Context.Set<T>().FindAsync(id);
    }

    /// <summary>
    /// Recherche une entité par sa clé (clé primaire composée, ex : une Note avec idEtudiant et idUe).
    /// </summary>
    public async Task<T?> FindAsync(params object[] keyValues)
    {
        return await Context.Set<T>().FindAsync(keyValues);
    }

    /// <summary>
    /// Renvoie les entités qui respectent la condition (EF la traduit en requête SQL "WHERE").
    /// </summary>
    public async Task<List<T>> FindByConditionAsync(Expression<Func<T, bool>> condition)
    {
        return await Context.Set<T>().Where(condition).ToListAsync();
    }

    /// <summary>
    /// Renvoie toutes les entités de la table.
    /// </summary>
    public async Task<List<T>> FindAllAsync()
    {
        return await Context.Set<T>().ToListAsync();
    }

    /// <summary>
    /// Enregistre en base toutes les modifications en attente.
    /// </summary>
    public async Task SaveChangesAsync()
    {
        await Context.SaveChangesAsync();
    }
}
