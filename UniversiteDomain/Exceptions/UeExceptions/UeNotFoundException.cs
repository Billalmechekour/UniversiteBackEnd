namespace UniversiteDomain.Exceptions.UeExceptions;

/// <summary>
/// Exception levée quand l'UE recherchée n'existe pas.
/// </summary>
[Serializable]
public class UeNotFoundException : Exception
{
    public UeNotFoundException() : base() { }
    public UeNotFoundException(string message) : base(message) { }
    public UeNotFoundException(string message, Exception inner) : base(message, inner) { }
}
