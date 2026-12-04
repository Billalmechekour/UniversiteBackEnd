namespace UniversiteDomain.Exceptions.EtudiantExceptions;

/// <summary>
/// Exception levée quand le nom de l'étudiant est trop court.
/// </summary>
[Serializable]
public class InvalidNomEtudiantException : Exception
{
    public InvalidNomEtudiantException() : base() { }
    public InvalidNomEtudiantException(string message) : base(message) { }
    public InvalidNomEtudiantException(string message, Exception inner) : base(message, inner) { }
}
