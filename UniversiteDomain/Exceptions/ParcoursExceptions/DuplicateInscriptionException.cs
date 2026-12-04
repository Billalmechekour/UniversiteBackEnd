namespace UniversiteDomain.Exceptions.ParcoursExceptions;

/// <summary>
/// Exception levée quand l'étudiant est déjà inscrit dans le parcours.
/// </summary>
[Serializable]
public class DuplicateInscriptionException : Exception
{
    public DuplicateInscriptionException() : base() { }
    public DuplicateInscriptionException(string message) : base(message) { }
    public DuplicateInscriptionException(string message, Exception inner) : base(message, inner) { }
}
