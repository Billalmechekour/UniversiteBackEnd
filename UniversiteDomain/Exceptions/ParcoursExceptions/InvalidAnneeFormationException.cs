namespace UniversiteDomain.Exceptions.ParcoursExceptions;

/// <summary>
/// Exception levée quand l'année de formation n'est pas 1 ou 2 (Master 1 ou Master 2).
/// </summary>
[Serializable]
public class InvalidAnneeFormationException : Exception
{
    public InvalidAnneeFormationException() : base() { }
    public InvalidAnneeFormationException(string message) : base(message) { }
    public InvalidAnneeFormationException(string message, Exception inner) : base(message, inner) { }
}
