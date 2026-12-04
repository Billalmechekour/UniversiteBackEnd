namespace UniversiteDomain.Entities;

/// <summary>
/// Entité Parcours : une formation suivie par des étudiants (ex : "MIAGE", Master 1).
/// </summary>
public class Parcours
{
    // Identifiant unique du parcours
    public long Id { get; set; }

    // Nom du parcours (ex : "MIAGE")
    public string NomParcours { get; set; } = string.Empty;

    // Année de formation : 1 pour Master 1, 2 pour Master 2
    public int AnneeFormation { get; set; } = 1;

    // OneToMany : un parcours contient plusieurs étudiants.
    // On crée une liste vide (et pas null) pour éviter les erreurs quand aucun étudiant n'est inscrit.
    public List<Etudiant> Inscrits { get; set; } = new();

    // ManyToMany : un parcours contient plusieurs UEs (et une UE peut être dans plusieurs parcours)
    public List<Ue> UesEnseignees { get; set; } = new();

    /// <summary>
    /// Affiche le parcours sous forme de texte (utile pour le débogage).
    /// </summary>
    public override string ToString()
    {
        return "ID " + Id + " : " + NomParcours + " - Master " + AnneeFormation;
    }
}
