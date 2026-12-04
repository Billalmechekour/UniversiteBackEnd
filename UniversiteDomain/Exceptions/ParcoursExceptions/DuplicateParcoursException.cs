namespace UniversiteDomain.Exceptions.ParcoursExceptions;

/// <summary>
/// Exception levée quand un parcours avec le même nom et la même année existe déjà.
/// </summary>
[Serializable]
public class DuplicateParcoursException : Exception
{
    public DuplicateParcoursException() : base() { }
    public DuplicateParcoursException(string message) : base(message) { }
    public DuplicateParcoursException(string message, Exception inner) : base(message, inner) { }
}
