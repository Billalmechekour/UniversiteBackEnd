using UniversiteDomain.Entities;

namespace UniversiteDomain.Dtos;

/// <summary>
/// DTO (Data Transfer Object) d'un étudiant : uniquement les données à échanger avec le client HTTP.
/// Contrairement à l'entité Etudiant, il ne contient ni le parcours ni les notes :
/// on n'envoie que ce qui est utile, et rien de confidentiel.
/// </summary>
public class EtudiantDto
{
    public long Id { get; set; }
    public string NumEtud { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Remplit le DTO à partir d'une entité Etudiant (entité -> DTO).
    /// </summary>
    public EtudiantDto ToDto(Etudiant etudiant)
    {
        Id = etudiant.Id;
        NumEtud = etudiant.NumEtud;
        Nom = etudiant.Nom;
        Prenom = etudiant.Prenom;
        Email = etudiant.Email;
        return this;
    }

    /// <summary>
    /// Crée une entité Etudiant à partir du DTO (DTO -> entité).
    /// </summary>
    public Etudiant ToEntity()
    {
        return new Etudiant { Id = this.Id, NumEtud = this.NumEtud, Nom = this.Nom, Prenom = this.Prenom, Email = this.Email };
    }
}
