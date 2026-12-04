using System.Globalization;
using System.Text.RegularExpressions;

namespace UniversiteDomain.Util;

/// <summary>
/// Outil de vérification d'une adresse email.
/// Il n'est pas spécifique aux étudiants : il peut être réutilisé partout.
/// Source : documentation Microsoft
/// https://learn.microsoft.com/fr-fr/dotnet/standard/base-types/how-to-verify-that-strings-are-in-valid-email-format
/// </summary>
public class CheckEmail
{
    /// <summary>
    /// Renvoie true si l'email est bien formé, false sinon.
    /// </summary>
    public static bool IsValidEmail(string email)
    {
        // Un email vide n'est pas valide
        if (string.IsNullOrWhiteSpace(email))
            return false;

        // Étape 1 : on convertit le nom de domaine (la partie après le @)
        // au format standard (ex : les accents sont convertis)
        try
        {
            email = Regex.Replace(email, @"(@)(.+)$", DomainMapper,
                RegexOptions.None, TimeSpan.FromMilliseconds(200));

            // Fonction qui convertit le domaine trouvé par l'expression régulière
            string DomainMapper(Match match)
            {
                var idn = new IdnMapping();
                // Lève une ArgumentException si le domaine n'est pas valide
                string domainName = idn.GetAscii(match.Groups[2].Value);
                return match.Groups[1].Value + domainName;
            }
        }
        catch (RegexMatchTimeoutException)
        {
            // La vérification a pris trop de temps : on considère l'email comme invalide
            return false;
        }
        catch (ArgumentException)
        {
            // Le nom de domaine n'est pas valide
            return false;
        }

        // Étape 2 : on vérifie la forme générale "texte@texte.texte"
        try
        {
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }
}
