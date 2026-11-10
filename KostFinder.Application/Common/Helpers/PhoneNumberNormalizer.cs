namespace KostFinder.Application.Common.Helpers;

/// <summary>
/// Normalizes Indonesian phone/WhatsApp numbers into international digits-only format (62...).
/// </summary>
public static class PhoneNumberNormalizer
{
    /// <summary>
    /// Strips common phone formatting characters and converts leading '+' or '0' prefixes to '62'.
    /// </summary>
    public static string NormalizeToIndonesianWhatsApp(string? rawPhoneNumber)
    {
        if (string.IsNullOrWhiteSpace(rawPhoneNumber))
        {
            return string.Empty;
        }

        var cleaned = rawPhoneNumber
            .Trim()
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty)
            .Replace("(", string.Empty)
            .Replace(")", string.Empty)
            .Replace(".", string.Empty);

        if (cleaned.StartsWith('+'))
        {
            cleaned = cleaned[1..];
        }

        if (cleaned.StartsWith('0'))
        {
            cleaned = string.Concat("62", cleaned.AsSpan(1));
        }

        return cleaned;
    }
}
