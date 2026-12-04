namespace UniversiteDomain.Exceptions.EtudiantExceptions;

/// <summary>
/// Exception levée quand l'étudiant recherché n'existe pas.
/// </summary>
[Serializable]
public class EtudiantNotFoundException : Exception
{
    public EtudiantNotFoundException() : base() { }
    public EtudiantNotFoundException(string message) : base(message) { }
    public EtudiantNotFoundException(string message, Exception inner) : base(message, inner) { }
}
