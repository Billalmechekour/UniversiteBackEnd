using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;

namespace UniversiteDomainUnitTests;

/// <summary>
/// Tests unitaires des use cases de l'étudiant.
/// On n'a pas encore de base de données : on la simule avec Moq (un "mock").
/// </summary>
public class EtudiantUnitTest
{
    [SetUp]
    public void Setup()
    {
    }

    /// <summary>
    /// Cas normal : l'étudiant n'existe pas encore, il doit être créé.
    /// </summary>
    [Test]
    public async Task CreateEtudiantUseCase()
    {
        long id = 1;
        string numEtud = "et1";
        string nom = "Durant";
        string prenom = "Jean";
        string email = "jean.durant@etud.u-picardie.fr";

        // L'étudiant que l'on veut ajouter (il n'a pas encore d'Id)
        Etudiant etudiantSansId = new Etudiant { NumEtud = numEtud, Nom = nom, Prenom = prenom, Email = email };

        // Création d'un faux repository (mock) qui simule IEtudiantRepository
        var mock = new Mock<IEtudiantRepository>();

        // Simulation de FindByConditionAsync :
        // quelle que soit la condition, on renvoie une liste vide (l'étudiant n'existe pas déjà)
        var reponseFindByCondition = new List<Etudiant>();
        mock.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(reponseFindByCondition);

        // Simulation de CreateAsync : l'ajout renvoie l'étudiant avec l'Id 1
        Etudiant etudiantCree = new Etudiant { Id = id, NumEtud = numEtud, Nom = nom, Prenom = prenom, Email = email };
        mock.Setup(repo => repo.CreateAsync(etudiantSansId)).ReturnsAsync(etudiantCree);

        // Le faux repository est prêt à être utilisé
        var fauxEtudiantRepository = mock.Object;

        // Création du use case en lui injectant le faux repository
        CreateEtudiantUseCase useCase = new CreateEtudiantUseCase(fauxEtudiantRepository);

        // Appel du use case
        var etudiantTeste = await useCase.ExecuteAsync(etudiantSansId);

        // Vérification du résultat
        Assert.That(etudiantTeste.Id, Is.EqualTo(etudiantCree.Id));
        Assert.That(etudiantTeste.NumEtud, Is.EqualTo(etudiantCree.NumEtud));
        Assert.That(etudiantTeste.Nom, Is.EqualTo(etudiantCree.Nom));
        Assert.That(etudiantTeste.Prenom, Is.EqualTo(etudiantCree.Prenom));
        Assert.That(etudiantTeste.Email, Is.EqualTo(etudiantCree.Email));
    }

    /// <summary>
    /// Cas d'erreur : un email mal formé doit lever une InvalidEmailException.
    /// </summary>
    [Test]
    public void CreateEtudiantUseCase_EmailInvalide()
    {
        // L'email n'a pas de @ : il est mal formé
        Etudiant etudiant = new Etudiant { NumEtud = "et2", Nom = "Martin", Prenom = "Paul", Email = "pas-un-email" };

        // Le faux repository dit que l'étudiant n'existe pas déjà
        var mock = new Mock<IEtudiantRepository>();
        mock.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(new List<Etudiant>());

        CreateEtudiantUseCase useCase = new CreateEtudiantUseCase(mock.Object);

        // On vérifie que le use case lève bien l'exception attendue
        Assert.ThrowsAsync<InvalidEmailException>(async () => await useCase.ExecuteAsync(etudiant));
    }
}
