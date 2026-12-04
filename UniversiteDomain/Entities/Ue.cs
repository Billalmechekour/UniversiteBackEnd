namespace UniversiteDomain.Entities;

/// <summary>
/// Entité Ue : une Unité d'Enseignement (une matière), par exemple "ASI".
/// </summary>
public class Ue
{
    // Identifiant unique de l'UE
    public long Id { get; set; }

    // Numéro de l'UE (ex : "INFO_04")
    public string NumeroUe { get; set; } = string.Empty;

    // Intitulé de l'UE (ex : "Architecture des SI")
    public string Intitule { get; set; } = string.Empty;

    // ManyToMany : une UE est enseignée dans plusieurs parcours.
    // On crée une liste vide (et pas null) pour éviter les erreurs.
    public List<Parcours> EnseigneeDans { get; set; } = new();

    // Les notes données dans cette UE (une note maximum par étudiant)
    public List<Note> Notes { get; set; } = new();

    /// <summary>
    /// Affiche l'UE sous forme de texte (utile pour le débogage).
    /// </summary>
    public override string ToString()
    {
        return "ID " + Id + " : " + NumeroUe + " - " + Intitule;
    }
}
