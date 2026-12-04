using UniversiteDomain.Entities;

namespace UniversiteDomain.DataAdapters;

/// <summary>
/// Accès aux données des parcours.
/// Il hérite de toutes les méthodes CRUD de IRepository (avec T = Parcours)
/// et ajoute les méthodes spécifiques aux liens du parcours (ses étudiants et ses UEs).
/// </summary>
public interface IParcoursRepository : IRepository<Parcours>
{
    // ----- Lien OneToMany : les étudiants inscrits dans le parcours -----

    // Ajoute un étudiant dans un parcours (à partir des objets)
    Task<Parcours> AddEtudiantAsync(Parcours parcours, Etudiant etudiant);

    // Ajoute un étudiant dans un parcours (à partir des Id)
    Task<Parcours> AddEtudiantAsync(long idParcours, long idEtudiant);

    // Ajoute plusieurs étudiants dans un parcours (à partir des objets)
    Task<Parcours> AddEtudiantAsync(Parcours parcours, List<Etudiant> etudiants);

    // Ajoute plusieurs étudiants dans un parcours (à partir des Id)
    Task<Parcours> AddEtudiantAsync(long idParcours, long[] idEtudiants);

    // ----- Lien ManyToMany : les UEs enseignées dans le parcours -----

    // Ajoute une UE dans un parcours (à partir des objets)
    Task<Parcours> AddUeAsync(Parcours parcours, Ue ue);

    // Ajoute une UE dans un parcours (à partir des Id)
    Task<Parcours> AddUeAsync(long idParcours, long idUe);

    // Ajoute plusieurs UEs dans un parcours (à partir des objets)
    Task<Parcours> AddUeAsync(Parcours parcours, List<Ue> ues);

    // Ajoute plusieurs UEs dans un parcours (à partir des Id)
    Task<Parcours> AddUeAsync(long idParcours, long[] idUes);
}
