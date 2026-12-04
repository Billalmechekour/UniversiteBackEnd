using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;
using UniversiteDomain.UseCases.ParcoursUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;
using UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;

namespace UniversiteDomainUnitTests;

/// <summary>
/// Tests unitaires des use cases du parcours.
/// </summary>
public class ParcoursUnitTest
{
    [SetUp]
    public void Setup()
    {
    }

    /// <summary>
    /// Cas normal : le parcours n'existe pas encore, il doit être créé.
    /// </summary>
    [Test]
    public async Task CreateParcoursUseCase()
    {
        long idParcours = 1;
        string nomParcours = "MIAGE";
        int anneeFormation = 2;

        // Le parcours que l'on veut ajouter (il n'a pas encore d'Id)
        Parcours parcoursAvant = new Parcours { NomParcours = nomParcours, AnneeFormation = anneeFormation };

        // Faux repository des parcours
        var mockParcours = new Mock<IParcoursRepository>();

        // Simulation de FindByConditionAsync : aucun parcours identique n'existe (liste vide)
        mockParcours.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(new List<Parcours>());

        // Simulation de CreateAsync : l'ajout renvoie le parcours avec l'Id 1
        Parcours parcoursFinal = new Parcours { Id = idParcours, NomParcours = nomParcours, AnneeFormation = anneeFormation };
        mockParcours.Setup(repo => repo.CreateAsync(parcoursAvant)).ReturnsAsync(parcoursFinal);

        // Fausse factory qui renvoie le faux repository
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.ParcoursRepository()).Returns(mockParcours.Object);

        // Création et appel du use case
        CreateParcoursUseCase useCase = new CreateParcoursUseCase(mockFactory.Object);
        var parcoursTeste = await useCase.ExecuteAsync(parcoursAvant);

        // Vérification du résultat
        Assert.That(parcoursTeste.Id, Is.EqualTo(parcoursFinal.Id));
        Assert.That(parcoursTeste.NomParcours, Is.EqualTo(parcoursFinal.NomParcours));
        Assert.That(parcoursTeste.AnneeFormation, Is.EqualTo(parcoursFinal.AnneeFormation));
    }

    /// <summary>
    /// Cas d'erreur : une année de formation différente de 1 ou 2 doit lever une InvalidAnneeFormationException.
    /// </summary>
    [Test]
    public void CreateParcoursUseCase_AnneeInvalide()
    {
        // Année 5 : n'existe pas en Master
        Parcours parcours = new Parcours { NomParcours = "MIAGE", AnneeFormation = 5 };

        var mockParcours = new Mock<IParcoursRepository>();
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.ParcoursRepository()).Returns(mockParcours.Object);

        CreateParcoursUseCase useCase = new CreateParcoursUseCase(mockFactory.Object);

        Assert.ThrowsAsync<InvalidAnneeFormationException>(async () => await useCase.ExecuteAsync(parcours));
    }

    /// <summary>
    /// Cas d'erreur : un nom de parcours d'un seul caractère doit lever une InvalidNomParcoursException.
    /// </summary>
    [Test]
    public void CreateParcoursUseCase_NomTropCourt()
    {
        // "M" : 1 seul caractère (il en faut au moins 2, comme "M1")
        Parcours parcours = new Parcours { NomParcours = "M", AnneeFormation = 1 };

        var mockParcours = new Mock<IParcoursRepository>();
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.ParcoursRepository()).Returns(mockParcours.Object);

        CreateParcoursUseCase useCase = new CreateParcoursUseCase(mockFactory.Object);

        Assert.ThrowsAsync<InvalidNomParcoursException>(async () => await useCase.ExecuteAsync(parcours));
    }

    /// <summary>
    /// Cas normal : l'étudiant et le parcours existent, l'étudiant n'est pas encore inscrit.
    /// </summary>
    [Test]
    public async Task AddEtudiantDansParcoursUseCase()
    {
        long idEtudiant = 1;
        long idParcours = 3;
        Etudiant etudiant = new Etudiant { Id = idEtudiant, NumEtud = "1", Nom = "nom1", Prenom = "prenom1", Email = "1" };
        Parcours parcours = new Parcours { Id = idParcours, NomParcours = "MIAGE", AnneeFormation = 1 };

        // Faux repositories
        var mockEtudiant = new Mock<IEtudiantRepository>();
        var mockParcours = new Mock<IParcoursRepository>();

        // Quand le use case cherche l'étudiant par son Id, on le trouve.
        // Remarque : Moq compare la condition écrite ici avec celle écrite dans le use case.
        // La recherche "l'étudiant est-il déjà inscrit ?" n'est pas simulée : Moq renvoie alors null,
        // ce qui veut dire "pas encore inscrit".
        mockEtudiant
            .Setup(repo => repo.FindByConditionAsync(e => e.Id.Equals(idEtudiant)))
            .ReturnsAsync(new List<Etudiant> { etudiant });

        // Quand le use case cherche le parcours par son Id, on le trouve
        mockParcours
            .Setup(repo => repo.FindByConditionAsync(p => p.Id.Equals(idParcours)))
            .ReturnsAsync(new List<Parcours> { parcours });

        // Le parcours renvoyé après l'ajout contient l'étudiant
        Parcours parcoursFinal = new Parcours { Id = idParcours, NomParcours = "MIAGE", AnneeFormation = 1 };
        parcoursFinal.Inscrits.Add(etudiant);
        mockParcours
            .Setup(repo => repo.AddEtudiantAsync(idParcours, idEtudiant))
            .ReturnsAsync(parcoursFinal);

        // Fausse factory qui contient les faux repositories
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.EtudiantRepository()).Returns(mockEtudiant.Object);
        mockFactory.Setup(facto => facto.ParcoursRepository()).Returns(mockParcours.Object);

        // Création et appel du use case
        AddEtudiantDansParcoursUseCase useCase = new AddEtudiantDansParcoursUseCase(mockFactory.Object);
        var parcoursTest = await useCase.ExecuteAsync(idParcours, idEtudiant);

        // Vérification du résultat
        Assert.That(parcoursTest.Id, Is.EqualTo(parcoursFinal.Id));
        Assert.That(parcoursTest.Inscrits, Is.Not.Null);
        Assert.That(parcoursTest.Inscrits.Count, Is.EqualTo(1));
        Assert.That(parcoursTest.Inscrits[0].Id, Is.EqualTo(idEtudiant));
    }

    /// <summary>
    /// Cas d'erreur : l'étudiant est déjà inscrit dans le parcours,
    /// le use case doit lever une DuplicateInscriptionException.
    /// </summary>
    [Test]
    public void AddEtudiantDansParcoursUseCase_DejaInscrit()
    {
        long idEtudiant = 1;
        long idParcours = 3;
        Parcours parcours = new Parcours { Id = idParcours, NomParcours = "MIAGE", AnneeFormation = 1 };
        Etudiant etudiant = new Etudiant { Id = idEtudiant, NumEtud = "1", Nom = "nom1", Prenom = "prenom1", Email = "1", ParcoursSuivi = parcours };

        // Toutes les recherches d'étudiant renvoient l'étudiant :
        // il existe ET il est déjà inscrit dans le parcours
        var mockEtudiant = new Mock<IEtudiantRepository>();
        mockEtudiant.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(new List<Etudiant> { etudiant });

        // Le parcours existe
        var mockParcours = new Mock<IParcoursRepository>();
        mockParcours.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(new List<Parcours> { parcours });

        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.EtudiantRepository()).Returns(mockEtudiant.Object);
        mockFactory.Setup(facto => facto.ParcoursRepository()).Returns(mockParcours.Object);

        AddEtudiantDansParcoursUseCase useCase = new AddEtudiantDansParcoursUseCase(mockFactory.Object);

        Assert.ThrowsAsync<DuplicateInscriptionException>(async () => await useCase.ExecuteAsync(idParcours, idEtudiant));
    }

    /// <summary>
    /// Cas normal : l'UE et le parcours existent, l'UE n'est pas encore dans le parcours.
    /// </summary>
    [Test]
    public async Task AddUeDansParcoursUseCase()
    {
        long idUe = 2;
        long idParcours = 3;
        Ue ue = new Ue { Id = idUe, NumeroUe = "INFO_04", Intitule = "Architecture des SI" };
        Parcours parcours = new Parcours { Id = idParcours, NomParcours = "MIAGE", AnneeFormation = 1 };

        // Faux repositories
        var mockUe = new Mock<IUeRepository>();
        var mockParcours = new Mock<IParcoursRepository>();

        // Quand le use case cherche l'UE par son Id, on la trouve
        mockUe
            .Setup(repo => repo.FindByConditionAsync(u => u.Id.Equals(idUe)))
            .ReturnsAsync(new List<Ue> { ue });

        // Quand le use case cherche le parcours par son Id, on le trouve.
        // La recherche "l'UE est-elle déjà dans le parcours ?" n'est pas simulée :
        // Moq renvoie alors null, ce qui veut dire "pas encore présente".
        mockParcours
            .Setup(repo => repo.FindByConditionAsync(p => p.Id.Equals(idParcours)))
            .ReturnsAsync(new List<Parcours> { parcours });

        // Le parcours renvoyé après l'ajout contient l'UE
        Parcours parcoursFinal = new Parcours { Id = idParcours, NomParcours = "MIAGE", AnneeFormation = 1 };
        parcoursFinal.UesEnseignees.Add(ue);
        mockParcours
            .Setup(repo => repo.AddUeAsync(idParcours, idUe))
            .ReturnsAsync(parcoursFinal);

        // Fausse factory qui contient les faux repositories
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.UeRepository()).Returns(mockUe.Object);
        mockFactory.Setup(facto => facto.ParcoursRepository()).Returns(mockParcours.Object);

        // Création et appel du use case
        AddUeDansParcoursUseCase useCase = new AddUeDansParcoursUseCase(mockFactory.Object);
        var parcoursTest = await useCase.ExecuteAsync(idParcours, idUe);

        // Vérification du résultat
        Assert.That(parcoursTest.Id, Is.EqualTo(parcoursFinal.Id));
        Assert.That(parcoursTest.UesEnseignees, Is.Not.Null);
        Assert.That(parcoursTest.UesEnseignees.Count, Is.EqualTo(1));
        Assert.That(parcoursTest.UesEnseignees[0].Id, Is.EqualTo(idUe));
    }

    /// <summary>
    /// Cas d'erreur : l'UE est déjà dans le parcours,
    /// le use case doit lever une DuplicateUeDansParcoursException.
    /// </summary>
    [Test]
    public void AddUeDansParcoursUseCase_DejaPresente()
    {
        long idUe = 2;
        long idParcours = 3;
        Ue ue = new Ue { Id = idUe, NumeroUe = "INFO_04", Intitule = "Architecture des SI" };
        Parcours parcours = new Parcours { Id = idParcours, NomParcours = "MIAGE", AnneeFormation = 1 };
        parcours.UesEnseignees.Add(ue);

        // L'UE existe
        var mockUe = new Mock<IUeRepository>();
        mockUe.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue> { ue });

        // Toutes les recherches de parcours renvoient le parcours :
        // il existe ET il contient déjà l'UE
        var mockParcours = new Mock<IParcoursRepository>();
        mockParcours.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(new List<Parcours> { parcours });

        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.UeRepository()).Returns(mockUe.Object);
        mockFactory.Setup(facto => facto.ParcoursRepository()).Returns(mockParcours.Object);

        AddUeDansParcoursUseCase useCase = new AddUeDansParcoursUseCase(mockFactory.Object);

        Assert.ThrowsAsync<DuplicateUeDansParcoursException>(async () => await useCase.ExecuteAsync(idParcours, idUe));
    }
}
