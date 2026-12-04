namespace UniversiteDomain.Exceptions.EtudiantExceptions;

/// <summary>
/// Exception levée quand le numéro étudiant est déjà utilisé par un autre étudiant.
/// </summary>
[Serializable]
public class DuplicateNumEtudException : Exception
{
    public DuplicateNumEtudException() : base() { }
    public DuplicateNumEtudException(string message) : base(message) { }
    public DuplicateNumEtudException(string message, Exception inner) : base(message, inner) { }
}
