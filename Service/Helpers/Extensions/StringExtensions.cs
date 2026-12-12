using System.Globalization;

namespace Service.Helpers.Extensions
{
    public static class StringExtensions
    {
        public static string FormatFullName(this string fullName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);

            var culture = CultureInfo.GetCultureInfo("az-Latn-AZ");
            var words = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];
                words[i] = char.ToUpper(word[0], culture) + word[1..].ToLower(culture);
            }

            return string.Join(" ", words);
        }

        public static string ToSentenceCase(this string text)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(text);

            var culture = CultureInfo.GetCultureInfo("az-Latn-AZ");
            var characters = text.ToLower(culture).ToCharArray();

            for (int i = 0; i < characters.Length; i++)
            {
                if (char.IsLetter(characters[i]))
                {
                    characters[i] = char.ToUpper(characters[i], culture);
                    break;
                }
            }

            return new string(characters);
        }
    }
}
