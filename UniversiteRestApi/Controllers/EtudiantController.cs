using Microsoft.AspNetCore.Mvc;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Dtos;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;
using UniversiteDomain.UseCases.EtudiantUseCases.Get;

namespace UniversiteRestApi.Controllers;

/// <summary>
/// Contrôleur Rest des étudiants : il reçoit les requêtes HTTP sur /api/Etudiant.
/// Il ne contient AUCUNE règle métier : il appelle simplement le bon use case
/// et convertit les données (DTO <-> entité). C'est juste une façade.
///
/// La factory des repositories est reçue par injection de dépendances (configurée dans Program.cs).
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class EtudiantController(IRepositoryFactory repositoryFactory) : ControllerBase
{
    /// <summary>
    /// Renvoie un étudiant à partir de son Id.
    /// GET api/Etudiant/5
    /// Réponses : 200 (trouvé), 404 (n'existe pas), 400 (Id incorrect)
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<EtudiantDto>> GetUnEtudiant(long id)
    {
        GetEtudiantByIdUseCase uc = new GetEtudiantByIdUseCase(repositoryFactory);
        Etudiant? etudiant;
        try
        {
            etudiant = await uc.ExecuteAsync(id);
        }
        catch (Exception e)
        {
            // Erreur (ex : Id négatif) : on renvoie le code 400 avec le message
            ModelState.AddModelError(nameof(e), e.Message);
            return ValidationProblem();
        }

        // L'étudiant n'existe pas : code 404
        if (etudiant == null)
        {
            return NotFound();
        }

        // On renvoie uniquement les données du DTO (code 200)
        return new EtudiantDto().ToDto(etudiant);
    }

    /// <summary>
    /// Crée un nouvel étudiant (sans parcours).
    /// POST api/Etudiant
    /// Réponses : 201 (créé), 400 (une règle métier n'est pas respectée)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<EtudiantDto>> PostAsync([FromBody] EtudiantDto etudiantDto)
    {
        CreateEtudiantUseCase createEtudiantUc = new CreateEtudiantUseCase(repositoryFactory);

        // Conversion du DTO reçu en entité
        Etudiant etudiant = etudiantDto.ToEntity();
        try
        {
            etudiant = await createEtudiantUc.ExecuteAsync(etudiant);
        }
        catch (Exception e)
        {
            // On récupère ici les exceptions personnalisées de la couche Domain
            // (numéro déjà utilisé, email invalide...) et on les renvoie avec le code 400
            ModelState.AddModelError(nameof(e), e.Message);
            return ValidationProblem();
        }

        // Conversion de l'étudiant créé (avec son nouvel Id) en DTO
        EtudiantDto dto = new EtudiantDto().ToDto(etudiant);

        // Code 201 + l'adresse pour relire cet étudiant (GET api/Etudiant/{id})
        return CreatedAtAction(nameof(GetUnEtudiant), new { id = dto.Id }, dto);
    }
}
