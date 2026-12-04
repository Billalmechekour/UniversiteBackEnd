namespace UniversiteDomain.Exceptions.NoteExceptions;

/// <summary>
/// Exception levée quand la note n'est pas comprise entre 0 et 20.
/// </summary>
[Serializable]
public class InvalidValeurNoteException : Exception
{
    public InvalidValeurNoteException() : base() { }
    public InvalidValeurNoteException(string message) : base(message) { }
    public InvalidValeurNoteException(string message, Exception inner) : base(message, inner) { }
}
