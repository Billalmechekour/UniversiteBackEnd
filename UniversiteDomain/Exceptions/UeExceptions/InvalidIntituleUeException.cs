namespace UniversiteDomain.Exceptions.UeExceptions;

/// <summary>
/// Exception levée quand l'intitulé de l'UE est trop court.
/// </summary>
[Serializable]
public class InvalidIntituleUeException : Exception
{
    public InvalidIntituleUeException() : base() { }
    public InvalidIntituleUeException(string message) : base(message) { }
    public InvalidIntituleUeException(string message, Exception inner) : base(message, inner) { }
}
