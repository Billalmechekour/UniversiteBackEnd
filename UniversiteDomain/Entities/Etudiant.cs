namespace UniversiteDomain.Entities;

/// <summary>
/// Entité Etudiant : la structure de données d'un étudiant.
/// C'est une classe simple, sans aucune référence à une base de données ou à un framework
/// (règle de la clean architecture : le Domain ne dépend de rien).
/// </summary>
public class Etudiant
{
    // Identifiant unique de l'étudiant
    public long Id { get; set; }

    // Numéro étudiant (ex : "et1")
    public string NumEtud { get; set; } = string.Empty;

    // Nom de famille
    public string Nom { get; set; } = string.Empty;

    // Prénom
    public string Prenom { get; set; } = string.Empty;

    // Adresse email
    public string Email { get; set; } = string.Empty;

    // ManyToOne : l'étudiant est inscrit dans un parcours.
    // Il vaut null tant que l'étudiant n'est inscrit dans aucun parcours.
    public Parcours? ParcoursSuivi { get; set; } = null;

    // Les notes obtenues par l'étudiant (une note maximum par UE)
    public List<Note> NotesObtenues { get; set; } = new();

    /// <summary>
    /// Affiche l'étudiant sous forme de texte (utile pour le débogage).
    /// </summary>
    public override string ToString()
    {
        if (ParcoursSuivi == null)
        {
            return $"ID {Id} : {NumEtud} - {Nom} {Prenom} (inscrit dans aucun parcours)";
        }
        return $"ID {Id} : {NumEtud} - {Nom} {Prenom} inscrit en {ParcoursSuivi}";
    }
}
