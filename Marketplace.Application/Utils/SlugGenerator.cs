using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Marketplace.Application.Utils;

public static class SlugGenerator
{
    private static readonly Dictionary<char, string> UkrainianToLatinMap = new()
    {
        {'а', "a"}, {'б', "b"}, {'в', "v"}, {'г', "h"}, {'ґ', "g"}, {'д', "d"}, {'е', "e"}, {'є', "ye"},
        {'ж', "zh"}, {'з', "z"}, {'и', "y"}, {'і', "i"}, {'ї', "yi"}, {'й', "y"}, {'к', "k"}, {'л', "l"},
        {'м', "m"}, {'н', "n"}, {'о', "o"}, {'п', "p"}, {'р', "r"}, {'с', "s"}, {'т', "t"}, {'у', "u"},
        {'ф', "f"}, {'х', "kh"}, {'ц', "ts"}, {'ч', "ch"}, {'ш', "sh"}, {'щ', "shch"}, {'ь', ""}, {'ю', "yu"},
        {'я', "ya"}, {'А', "a"}, {'Б', "b"}, {'В', "v"}, {'Г', "h"}, {'Ґ', "g"}, {'Д', "d"}, {'Е', "e"},
        {'Є', "ye"}, {'Ж', "zh"}, {'З', "z"}, {'И', "y"}, {'І', "i"}, {'Ї', "yi"}, {'Й', "y"}, {'К', "k"},
        {'Л', "l"}, {'М', "m"}, {'Н', "n"}, {'О', "o"}, {'П', "p"}, {'Р', "r"}, {'С', "s"}, {'Т', "t"},
        {'У', "u"}, {'Ф', "f"}, {'Х', "kh"}, {'Ц', "ts"}, {'Ч', "ch"}, {'Ш', "sh"}, {'Щ', "shch"}, {'Ь', ""},
        {'Ю', "yu"}, {'Я', "ya"}
    };

    /// <summary>
    /// Генерує валідний слаг з українського або латинського тексту
    /// </summary>
    /// <param name="input">Вхідний текст</param>
    /// <param name="maxLength">Максимальна довжина слагу (за замовчуванням 80)</param>
    /// <returns>Валідний слаг</returns>
    public static string GenerateSlug(string input, int maxLength = 80)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "default-slug";

        var result = new StringBuilder();

        // Транслітерація українських символів
        foreach (char c in input)
        {
            if (UkrainianToLatinMap.TryGetValue(c, out string? transliterated))
            {
                result.Append(transliterated);
            }
            else if (char.IsLetterOrDigit(c))
            {
                result.Append(char.ToLowerInvariant(c));
            }
            else if (char.IsWhiteSpace(c) || c == '-' || c == '_')
            {
                result.Append('-');
            }
            // Інші символи ігноруємо
        }

        string slug = result.ToString();

        // Видаляємо зайві дефіси
        slug = Regex.Replace(slug, @"-+", "-"); // Замінюємо множинні дефіси на один
        slug = slug.Trim('-'); // Видаляємо дефіси на початку та в кінці

        // Обрізаємо до максимальної довжини
        if (slug.Length > maxLength)
        {
            slug = slug.Substring(0, maxLength).TrimEnd('-');
        }

        // Якщо слаг порожній або містить тільки дефіси, повертаємо дефолтний
        if (string.IsNullOrWhiteSpace(slug) || slug.All(c => c == '-'))
        {
            return "default-slug";
        }

        return slug;
    }

    /// <summary>
    /// Генерує унікальний слаг, додаючи номер в кінці якщо потрібно
    /// </summary>
    /// <param name="input">Вхідний текст</param>
    /// <param name="existingSlugs">Список існуючих слагів для перевірки унікальності</param>
    /// <param name="maxLength">Максимальна довжина слагу</param>
    /// <returns>Унікальний слаг</returns>
    public static string GenerateUniqueSlug(string input, IEnumerable<string> existingSlugs, int maxLength = 80)
    {
        var baseSlug = GenerateSlug(input, maxLength - 10); // Залишаємо місце для номера
        var existingSet = new HashSet<string>(existingSlugs, StringComparer.OrdinalIgnoreCase);

        if (!existingSet.Contains(baseSlug))
            return baseSlug;

        // Додаємо номер до слагу
        for (int i = 1; i <= 999; i++)
        {
            var numberedSlug = $"{baseSlug}-{i}";
            if (numberedSlug.Length <= maxLength && !existingSet.Contains(numberedSlug))
                return numberedSlug;
        }

        // Якщо не вдалося створити унікальний слаг, генеруємо випадковий
        return $"{baseSlug}-{Guid.NewGuid().ToString("N")[..8]}";
    }
}
