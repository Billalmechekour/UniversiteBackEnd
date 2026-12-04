namespace UniversiteDomain.Exceptions.ParcoursExceptions;

/// <summary>
/// Exception levée quand le parcours recherché n'existe pas.
/// </summary>
[Serializable]
public class ParcoursNotFoundException : Exception
{
    public ParcoursNotFoundException() : base() { }
    public ParcoursNotFoundException(string message) : base(message) { }
    public ParcoursNotFoundException(string message, Exception inner) : base(message, inner) { }
}
