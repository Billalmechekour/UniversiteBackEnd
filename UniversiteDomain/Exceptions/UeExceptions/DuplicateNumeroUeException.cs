namespace UniversiteDomain.Exceptions.UeExceptions;

/// <summary>
/// Exception levée quand le numéro de l'UE est déjà utilisé par une autre UE.
/// </summary>
[Serializable]
public class DuplicateNumeroUeException : Exception
{
    public DuplicateNumeroUeException() : base() { }
    public DuplicateNumeroUeException(string message) : base(message) { }
    public DuplicateNumeroUeException(string message, Exception inner) : base(message, inner) { }
}
