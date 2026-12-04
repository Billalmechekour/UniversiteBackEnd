namespace UniversiteDomain.Entities;

/// <summary>
/// Entité Note : c'est une classe d'association entre Etudiant et Ue.
/// Elle n'a pas d'Id propre : une note est identifiée par le couple (EtudiantId, UeId).
/// Cela garantit qu'un étudiant n'a qu'une seule note par UE.
/// On ne gère que la moyenne finale de l'UE (pas les notes de contrôle continu).
/// </summary>
public class Note
{
    // Valeur de la note, comprise entre 0 et 20
    public float Valeur { get; set; }

    // L'étudiant qui a obtenu la note
    public long EtudiantId { get; set; }
    public Etudiant? Etudiant { get; set; } = null;

    // L'UE dans laquelle la note a été obtenue
    public long UeId { get; set; }
    public Ue? Ue { get; set; } = null;

    /// <summary>
    /// Affiche la note sous forme de texte (utile pour le débogage).
    /// </summary>
    public override string ToString()
    {
        return "Etudiant " + EtudiantId + " - UE " + UeId + " : " + Valeur + "/20";
    }
}
