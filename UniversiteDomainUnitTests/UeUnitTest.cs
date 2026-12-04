using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.UseCases.UeUseCases.Create;

namespace UniversiteDomainUnitTests;

/// <summary>
/// Tests unitaires des use cases de l'UE.
/// </summary>
public class UeUnitTest
{
    [SetUp]
    public void Setup()
    {
    }

    /// <summary>
    /// Cas normal : l'UE n'existe pas encore, elle doit être créée.
    /// </summary>
    [Test]
    public async Task CreateUeUseCase()
    {
        long idUe = 1;
        string numeroUe = "INFO_04";
        string intitule = "Architecture des SI";

        // L'UE que l'on veut ajouter (elle n'a pas encore d'Id)
        Ue ueAvant = new Ue { NumeroUe = numeroUe, Intitule = intitule };

        // Faux repository des UEs
        var mockUe = new Mock<IUeRepository>();

        // Simulation de FindByConditionAsync : aucune UE avec ce numéro n'existe (liste vide)
        mockUe.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue>());

        // Simulation de CreateAsync : l'ajout renvoie l'UE avec l'Id 1
        Ue ueFinale = new Ue { Id = idUe, NumeroUe = numeroUe, Intitule = intitule };
        mockUe.Setup(repo => repo.CreateAsync(ueAvant)).ReturnsAsync(ueFinale);

        // Fausse factory qui renvoie le faux repository
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.UeRepository()).Returns(mockUe.Object);

        // Création et appel du use case
        CreateUeUseCase useCase = new CreateUeUseCase(mockFactory.Object);
        var ueTestee = await useCase.ExecuteAsync(ueAvant);

        // Vérification du résultat
        Assert.That(ueTestee.Id, Is.EqualTo(ueFinale.Id));
        Assert.That(ueTestee.NumeroUe, Is.EqualTo(ueFinale.NumeroUe));
        Assert.That(ueTestee.Intitule, Is.EqualTo(ueFinale.Intitule));
    }

    /// <summary>
    /// Cas d'erreur : une UE avec le même numéro existe déjà,
    /// le use case doit lever une DuplicateNumeroUeException.
    /// </summary>
    [Test]
    public void CreateUeUseCase_NumeroDejaUtilise()
    {
        Ue ue = new Ue { NumeroUe = "INFO_04", Intitule = "Architecture des SI" };

        // Le faux repository trouve déjà une UE avec ce numéro
        var mockUe = new Mock<IUeRepository>();
        mockUe.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue> { new Ue { Id = 7, NumeroUe = "INFO_04", Intitule = "Autre UE" } });

        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.UeRepository()).Returns(mockUe.Object);

        CreateUeUseCase useCase = new CreateUeUseCase(mockFactory.Object);

        Assert.ThrowsAsync<DuplicateNumeroUeException>(async () => await useCase.ExecuteAsync(ue));
    }

    /// <summary>
    /// Cas d'erreur : un intitulé de 3 caractères ou moins doit lever une InvalidIntituleUeException.
    /// </summary>
    [Test]
    public void CreateUeUseCase_IntituleTropCourt()
    {
        Ue ue = new Ue { NumeroUe = "INFO_05", Intitule = "SI" };

        var mockUe = new Mock<IUeRepository>();
        var mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.UeRepository()).Returns(mockUe.Object);

        CreateUeUseCase useCase = new CreateUeUseCase(mockFactory.Object);

        Assert.ThrowsAsync<InvalidIntituleUeException>(async () => await useCase.ExecuteAsync(ue));
    }
}
