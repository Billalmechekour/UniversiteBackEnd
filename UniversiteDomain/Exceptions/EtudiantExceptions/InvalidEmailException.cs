namespace UniversiteDomain.Exceptions.EtudiantExceptions;

/// <summary>
/// Exception levée quand l'email de l'étudiant est mal formé.
/// </summary>
[Serializable]
public class InvalidEmailException : Exception
{
    public InvalidEmailException() : base() { }
    public InvalidEmailException(string message) : base(message) { }
    public InvalidEmailException(string message, Exception inner) : base(message, inner) { }
}
