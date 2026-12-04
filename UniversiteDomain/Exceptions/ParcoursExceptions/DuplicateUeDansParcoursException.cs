namespace UniversiteDomain.Exceptions.ParcoursExceptions;

/// <summary>
/// Exception levée quand l'UE est déjà présente dans le parcours.
/// </summary>
[Serializable]
public class DuplicateUeDansParcoursException : Exception
{
    public DuplicateUeDansParcoursException() : base() { }
    public DuplicateUeDansParcoursException(string message) : base(message) { }
    public DuplicateUeDansParcoursException(string message, Exception inner) : base(message, inner) { }
}
