using System.Linq.Expressions;

namespace UniversiteDomain.DataAdapters;

/// <summary>
/// Interface générique qui regroupe les opérations CRUD (créer, lire, modifier, supprimer)
/// communes à toutes les entités.
/// T représente le type de l'entité (Etudiant, Parcours, Ue...).
/// On ne dit pas ici COMMENT les données sont stockées (base MySQL, fichier...) :
/// ce sera le travail de la couche DataProviders.
/// </summary>
public interface IRepository<T> where T : class
{
    // Ajoute une entité et la renvoie (avec son Id)
    Task<T> CreateAsync(T entity);

    // Modifie une entité existante
    Task UpdateAsync(T entity);

    // Supprime une entité à partir de son Id
    Task DeleteAsync(long id);

    // Supprime une entité
    Task DeleteAsync(T entity);

    // Recherche une entité par son Id (renvoie null si elle n'existe pas)
    Task<T?> FindAsync(long id);

    // Recherche une entité par sa clé (utile si la clé contient plusieurs valeurs)
    Task<T?> FindAsync(params object[] keyValues);

    // Renvoie la liste des entités qui respectent une condition
    // Exemple : FindByConditionAsync(e => e.NumEtud == "et1")
    Task<List<T>> FindByConditionAsync(Expression<Func<T, bool>> condition);

    // Renvoie toutes les entités
    Task<List<T>> FindAllAsync();

    // Enregistre les modifications dans la source de données
    Task SaveChangesAsync();
}
