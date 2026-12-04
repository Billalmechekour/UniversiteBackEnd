using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;
using UniversiteDomain.UseCases.NoteUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;
using UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;
using UniversiteDomain.UseCases.UeUseCases.Create;

namespace UniversiteDomain.JeuxDeDonnees;

/// <summary>
/// Jeu de données par défaut : des étudiants, des parcours, des UEs et des notes
/// pour avoir une base remplie dès le démarrage de l'application.
///
/// Les données sont ajoutées en passant par les use cases :
/// toutes les règles de gestion sont donc vérifiées, comme si on les ajoutait à la main.
/// </summary>
public class BasicBdBuilder(IRepositoryFactory repositoryFactory) : BdBuilder(repositoryFactory)
{
    // ----- Les données -----

    private readonly Etudiant[] _etudiants =
    [
        new Etudiant { Id = 1, NumEtud = "03BDKZ65", Nom = "Dupont", Prenom = "Antoine", Email = "antoine.dupont@etud.u-picardie.fr" },
        new Etudiant { Id = 2, NumEtud = "JEIZ03JZ", Nom = "Ntamak", Prenom = "Romain", Email = "roman.ntamak@etud.u-picardie.fr" },
        new Etudiant { Id = 3, NumEtud = "62830483", Nom = "Barassi", Prenom = "Pierre-Louis", Email = "pierre-louis.barassi@etud.u-picardie.fr" },
        new Etudiant { Id = 4, NumEtud = "J6HZK922", Nom = "Jelong", Prenom = "Antony", Email = "antony.jelong@etud.u-picardie.fr" },
        new Etudiant { Id = 5, NumEtud = "PAD89345", Nom = "Akki", Prenom = "Pita", Email = "pita.akki@etud.u-picardie.fr" },
        new Etudiant { Id = 6, NumEtud = "RG8647FF", Nom = "Mauvaka", Prenom = "Peato", Email = "peato.mauvaka@etud.u-picardie.fr" }
    ];

    private readonly Parcours[] _parcours =
    [
        new Parcours { Id = 1, NomParcours = "M1", AnneeFormation = 1 },
        new Parcours { Id = 2, NomParcours = "OSIE", AnneeFormation = 2 },
        new Parcours { Id = 3, NomParcours = "ITD", AnneeFormation = 2 },
        new Parcours { Id = 4, NomParcours = "IDD", AnneeFormation = 2 }
    ];

    private readonly Ue[] _ues =
    [
        new Ue { Id = 1, NumeroUe = "ISI_01", Intitule = "Architecture des SI 1" },
        new Ue { Id = 2, NumeroUe = "ISI_02", Intitule = "Conduite de projet" },
        new Ue { Id = 3, NumeroUe = "GEO_05", Intitule = "Marketing" },
        new Ue { Id = 4, NumeroUe = "INFO_18", Intitule = "Architecture des SI 2" }
    ];

    // Une inscription = un étudiant dans un parcours
    private struct Inscription
    {
        public long EtudiantId;
        public long ParcoursId;
    }

    private readonly Inscription[] _inscriptions =
    [
        // EtudiantId, ParcoursId
        new Inscription { EtudiantId = 1, ParcoursId = 2 },
        new Inscription { EtudiantId = 2, ParcoursId = 1 },
        new Inscription { EtudiantId = 3, ParcoursId = 1 },
        new Inscription { EtudiantId = 4, ParcoursId = 1 },
        new Inscription { EtudiantId = 5, ParcoursId = 3 },
        new Inscription { EtudiantId = 6, ParcoursId = 4 }
    ];

    // La maquette = la liste des UEs enseignées dans chaque parcours
    private struct UeDansParcours
    {
        public long UeId;
        public long ParcoursId;
    }

    private readonly UeDansParcours[] _maquette =
    [
        new UeDansParcours { UeId = 1, ParcoursId = 1 },
        new UeDansParcours { UeId = 2, ParcoursId = 1 },
        new UeDansParcours { UeId = 3, ParcoursId = 1 },
        new UeDansParcours { UeId = 4, ParcoursId = 2 },
        new UeDansParcours { UeId = 4, ParcoursId = 3 },
        new UeDansParcours { UeId = 4, ParcoursId = 4 }
    ];

    // Une note d'un étudiant dans une UE.
    // (Nommée NoteEtudiant et pas Note pour ne pas la confondre avec l'entité Note)
    private struct NoteEtudiant
    {
        public long EtudiantId;
        public long UeId;
        public float Valeur;
    }

    private readonly NoteEtudiant[] _notes =
    [
        new NoteEtudiant { UeId = 1, EtudiantId = 2, Valeur = 12 },
        new NoteEtudiant { UeId = 1, EtudiantId = 3, Valeur = 8.5f },
        new NoteEtudiant { UeId = 1, EtudiantId = 4, Valeur = 16 },
        new NoteEtudiant { UeId = 2, EtudiantId = 2, Valeur = 14 },
        new NoteEtudiant { UeId = 2, EtudiantId = 3, Valeur = 6 },
        new NoteEtudiant { UeId = 3, EtudiantId = 4, Valeur = 11.5f },
        new NoteEtudiant { UeId = 4, EtudiantId = 1, Valeur = 10 },
        new NoteEtudiant { UeId = 4, EtudiantId = 5, Valeur = 18.3f },
        new NoteEtudiant { UeId = 4, EtudiantId = 6, Valeur = 12 }
    ];

    // ----- Les étapes -----

    protected override async Task RegenererBdAsync()
    {
        // Ici on décide de supprimer puis de recréer la base à chaque démarrage
        await RepositoryFactory.EnsureDeletedAsync();
        await RepositoryFactory.EnsureCreatedAsync();
    }

    protected override async Task BuildParcoursAsync()
    {
        foreach (Parcours parcours in _parcours)
        {
            await new CreateParcoursUseCase(RepositoryFactory).ExecuteAsync(parcours);
        }
    }

    protected override async Task BuildEtudiantsAsync()
    {
        foreach (Etudiant etudiant in _etudiants)
        {
            await new CreateEtudiantUseCase(RepositoryFactory).ExecuteAsync(etudiant);
        }
    }

    protected override async Task BuildUesAsync()
    {
        foreach (Ue ue in _ues)
        {
            await new CreateUeUseCase(RepositoryFactory).ExecuteAsync(ue);
        }
    }

    protected override async Task BuildMaquetteAsync()
    {
        foreach (UeDansParcours u in _maquette)
        {
            await new AddUeDansParcoursUseCase(RepositoryFactory).ExecuteAsync(u.ParcoursId, u.UeId);
        }
    }

    protected override async Task InscrireEtudiantsAsync()
    {
        foreach (Inscription i in _inscriptions)
        {
            await new AddEtudiantDansParcoursUseCase(RepositoryFactory).ExecuteAsync(i.ParcoursId, i.EtudiantId);
        }
    }

    protected override async Task NoterAsync()
    {
        foreach (NoteEtudiant note in _notes)
        {
            await new CreateNoteUseCase(RepositoryFactory).ExecuteAsync(note.EtudiantId, note.UeId, note.Valeur);
        }
    }

    // ----- Sécurité : sera complété au chapitre 7 (rôles et utilisateurs) -----

    protected override Task BuildRolesAsync()
    {
        // Rien pour l'instant : les rôles seront ajoutés au chapitre 7
        return Task.CompletedTask;
    }

    protected override Task BuildUsersAsync()
    {
        // Rien pour l'instant : les utilisateurs seront ajoutés au chapitre 7
        return Task.CompletedTask;
    }
}
