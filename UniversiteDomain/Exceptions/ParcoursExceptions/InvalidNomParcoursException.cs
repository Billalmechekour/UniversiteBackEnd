namespace UniversiteDomain.Exceptions.ParcoursExceptions;

/// <summary>
/// Exception levée quand le nom du parcours est trop court.
/// </summary>
[Serializable]
public class InvalidNomParcoursException : Exception
{
    public InvalidNomParcoursException() : base() { }
    public InvalidNomParcoursException(string message) : base(message) { }
    public InvalidNomParcoursException(string message, Exception inner) : base(message, inner) { }
}
