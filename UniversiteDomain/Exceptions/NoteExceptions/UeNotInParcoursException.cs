namespace UniversiteDomain.Exceptions.NoteExceptions;

/// <summary>
/// Exception levée quand l'UE ne fait pas partie du parcours dans lequel l'étudiant est inscrit.
/// </summary>
[Serializable]
public class UeNotInParcoursException : Exception
{
    public UeNotInParcoursException() : base() { }
    public UeNotInParcoursException(string message) : base(message) { }
    public UeNotInParcoursException(string message, Exception inner) : base(message, inner) { }
}
