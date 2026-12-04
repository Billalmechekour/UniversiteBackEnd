using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.NoteExceptions;
using UniversiteDomain.UseCases.NoteUseCases.Create;

namespace UniversiteDomainUnitTests;

/// <summary>
/// Tests unitaires des use cases de la note.
/// </summary>
public class NoteUnitTest
{
    // Données communes à tous les tests (recréées avant chaque test dans Setup)
    private long idEtudiant;
    private long idUe;
    private Ue ue = null!;
    private Parcours parcours = null!;
    private Etudiant etudiant = null!;

    // Faux repositories et fausse factory
    private Mock<IEtudiantRepository> mockEtudiant = null!;
    private Mock<IUeRepository> mockUe = null!;
    private Mock<INoteRepository> mockNote = null!;
    private Mock<IRepositoryFactory> mockFactory = null!;

    /// <summary>
    /// Exécuté avant chaque test : on prépare un étudiant inscrit dans un parcours qui contient l'UE.
    /// </summary>
    [SetUp]
    public void Setup()
    {
        idEtudiant = 1;
        idUe = 2;
        ue = new Ue { Id = idUe, NumeroUe = "INFO_04", Intitule = "Architecture des SI" };
        parcours = new Parcours { Id = 3, NomParcours = "MIAGE", AnneeFormation = 1 };
        parcours.UesEnseignees.Add(ue);
        etudiant = new Etudiant { Id = idEtudiant, NumEtud = "et1", Nom = "Durant", Prenom = "Jean", Email = "jean.durant@etud.u-picardie.fr", ParcoursSuivi = parcours };

        mockEtudiant = new Mock<IEtudiantRepository>();
        mockUe = new Mock<IUeRepository>();
        mockNote = new Mock<INoteRepository>();

        // La fausse factory renvoie les faux repositories
        mockFactory = new Mock<IRepositoryFactory>();
        mockFactory.Setup(facto => facto.EtudiantRepository()).Returns(mockEtudiant.Object);
        mockFactory.Setup(facto => facto.UeRepository()).Returns(mockUe.Object);
        mockFactory.Setup(facto => facto.NoteRepository()).Returns(mockNote.Object);
    }

    /// <summary>
    /// Cas normal : toutes les règles sont respectées, la note est créée.
    /// </summary>
    [Test]
    public async Task CreateNoteUseCase()
    {
        float valeur = 15.5f;

        // Toutes les recherches d'étudiant renvoient l'étudiant :
        // il existe ET son parcours contient l'UE
        mockEtudiant.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(new List<Etudiant> { etudiant });

        // L'UE existe
        mockUe.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue> { ue });

        // L'étudiant n'a pas encore de note dans cette UE (liste vide)
        mockNote.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Note, bool>>>()))
            .ReturnsAsync(new List<Note>());

        // L'ajout renvoie la note créée
        Note noteFinale = new Note { EtudiantId = idEtudiant, UeId = idUe, Valeur = valeur };
        mockNote.Setup(repo => repo.CreateAsync(It.IsAny<Note>())).ReturnsAsync(noteFinale);

        // Création et appel du use case
        CreateNoteUseCase useCase = new CreateNoteUseCase(mockFactory.Object);
        var noteTestee = await useCase.ExecuteAsync(idEtudiant, idUe, valeur);

        // Vérification du résultat
        Assert.That(noteTestee.EtudiantId, Is.EqualTo(idEtudiant));
        Assert.That(noteTestee.UeId, Is.EqualTo(idUe));
        Assert.That(noteTestee.Valeur, Is.EqualTo(valeur));
    }

    /// <summary>
    /// Cas d'erreur : une note supérieure à 20 doit lever une InvalidValeurNoteException.
    /// </summary>
    [Test]
    public void CreateNoteUseCase_NoteInvalide()
    {
        CreateNoteUseCase useCase = new CreateNoteUseCase(mockFactory.Object);

        Assert.ThrowsAsync<InvalidValeurNoteException>(async () => await useCase.ExecuteAsync(idEtudiant, idUe, 25));
    }

    /// <summary>
    /// Cas d'erreur : l'étudiant a déjà une note dans l'UE,
    /// le use case doit lever une DuplicateNoteException.
    /// </summary>
    [Test]
    public void CreateNoteUseCase_NoteDejaExistante()
    {
        // L'étudiant existe et son parcours contient l'UE
        mockEtudiant.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(new List<Etudiant> { etudiant });

        // L'UE existe
        mockUe.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue> { ue });

        // L'étudiant a DÉJÀ une note dans cette UE
        mockNote.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Note, bool>>>()))
            .ReturnsAsync(new List<Note> { new Note { EtudiantId = idEtudiant, UeId = idUe, Valeur = 12 } });

        CreateNoteUseCase useCase = new CreateNoteUseCase(mockFactory.Object);

        Assert.ThrowsAsync<DuplicateNoteException>(async () => await useCase.ExecuteAsync(idEtudiant, idUe, 14));
    }

    /// <summary>
    /// Cas d'erreur : l'UE ne fait pas partie du parcours de l'étudiant,
    /// le use case doit lever une UeNotInParcoursException.
    /// </summary>
    [Test]
    public void CreateNoteUseCase_UeHorsParcours()
    {
        // Le use case fait 2 recherches d'étudiant, dans cet ordre :
        //  - 1er appel : "l'étudiant existe-t-il ?"                     -> oui, on renvoie l'étudiant
        //  - 2e appel  : "l'étudiant dont le parcours contient l'UE ?" -> non, on renvoie une liste vide
        mockEtudiant.SetupSequence(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(new List<Etudiant> { etudiant })
            .ReturnsAsync(new List<Etudiant>());

        // L'UE existe
        mockUe.Setup(repo => repo.FindByConditionAsync(It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(new List<Ue> { ue });

        CreateNoteUseCase useCase = new CreateNoteUseCase(mockFactory.Object);

        Assert.ThrowsAsync<UeNotInParcoursException>(async () => await useCase.ExecuteAsync(idEtudiant, idUe, 14));
    }
}
