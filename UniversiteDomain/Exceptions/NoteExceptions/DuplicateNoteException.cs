namespace UniversiteDomain.Exceptions.NoteExceptions;

/// <summary>
/// Exception levée quand l'étudiant a déjà une note dans cette UE.
/// </summary>
[Serializable]
public class DuplicateNoteException : Exception
{
    public DuplicateNoteException() : base() { }
    public DuplicateNoteException(string message) : base(message) { }
    public DuplicateNoteException(string message, Exception inner) : base(message, inner) { }
}
