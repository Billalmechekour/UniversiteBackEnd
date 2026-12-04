using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;
using UniversiteDomain.UseCases.EtudiantUseCases.Get;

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
        var mockEtudiant = new Mock<IEtudiantRepository>();

        // Simulation de FindByConditionAsync :
        // quelle que soit la condition, on renvoie une liste vide (l'étudiant n'existe pas déjà)
        mockEtudiant.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(new List<Etudiant>());

        // Simulation de CreateAsync : l'ajout renvoie l'étudiant avec l'Id 1
        Etudiant etudiantCree = new Etudiant { Id = id, NumEtud = numEtud, Nom = nom, Prenom = prenom, Email = email };
        mockEtudiant.Setup(repo => repo.CreateAsync(etudiantSansId)).ReturnsAsync(etudiantCree);

        // Création d'une fausse factory qui renvoie le faux repository
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.EtudiantRepository()).Returns(mockEtudiant.Object);

        // Création du use case en lui injectant la fausse factory
        CreateEtudiantUseCase useCase = new CreateEtudiantUseCase(mockFactory.Object);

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
        var mockEtudiant = new Mock<IEtudiantRepository>();
        mockEtudiant.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(new List<Etudiant>());

        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.EtudiantRepository()).Returns(mockEtudiant.Object);

        CreateEtudiantUseCase useCase = new CreateEtudiantUseCase(mockFactory.Object);

        // On vérifie que le use case lève bien l'exception attendue
        Assert.ThrowsAsync<InvalidEmailException>(async () => await useCase.ExecuteAsync(etudiant));
    }

    /// <summary>
    /// Cas normal : l'étudiant existe, il est renvoyé.
    /// </summary>
    [Test]
    public async Task GetEtudiantByIdUseCase()
    {
        long id = 1;
        Etudiant etudiant = new Etudiant { Id = id, NumEtud = "et1", Nom = "Durant", Prenom = "Jean", Email = "jean.durant@etud.u-picardie.fr" };

        // Le faux repository renvoie l'étudiant quand on cherche l'Id 1
        var mockEtudiant = new Mock<IEtudiantRepository>();
        mockEtudiant.Setup(repo => repo.FindAsync(id)).ReturnsAsync(etudiant);

        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.EtudiantRepository()).Returns(mockEtudiant.Object);

        GetEtudiantByIdUseCase useCase = new GetEtudiantByIdUseCase(mockFactory.Object);
        Etudiant? etudiantTeste = await useCase.ExecuteAsync(id);

        Assert.That(etudiantTeste, Is.Not.Null);
        Assert.That(etudiantTeste!.Id, Is.EqualTo(id));
        Assert.That(etudiantTeste.NumEtud, Is.EqualTo("et1"));
    }

    /// <summary>
    /// Cas "introuvable" : l'étudiant n'existe pas, le use case renvoie null.
    /// </summary>
    [Test]
    public async Task GetEtudiantByIdUseCase_Introuvable()
    {
        // Le faux repository ne trouve rien (renvoie null)
        var mockEtudiant = new Mock<IEtudiantRepository>();
        mockEtudiant.Setup(repo => repo.FindAsync(99L)).ReturnsAsync((Etudiant?)null);

        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.EtudiantRepository()).Returns(mockEtudiant.Object);

        GetEtudiantByIdUseCase useCase = new GetEtudiantByIdUseCase(mockFactory.Object);

        Assert.That(await useCase.ExecuteAsync(99), Is.Null);
    }
}
