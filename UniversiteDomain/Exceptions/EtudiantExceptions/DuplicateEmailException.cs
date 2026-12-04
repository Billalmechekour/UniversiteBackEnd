namespace UniversiteDomain.Exceptions.EtudiantExceptions;

/// <summary>
/// Exception levée quand l'email est déjà utilisé par un autre étudiant.
/// </summary>
[Serializable]
public class DuplicateEmailException : Exception
{
    public DuplicateEmailException() : base() { }
    public DuplicateEmailException(string message) : base(message) { }
    public DuplicateEmailException(string message, Exception inner) : base(message, inner) { }
}
