using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using TallerMecanico.Domain.Enums;

namespace TallerMecanico.Services.Csv;

/// <summary>
/// Funciones de limpieza y conversión de los campos del CSV.
/// Cada método es puro (sin efectos secundarios) para poder probarlo de forma aislada.
/// </summary>
public static partial class CsvSanitizer
{
    /// <summary>
    /// Limpia un campo de texto: quita BOM, caracteres de control, espacios de ancho cero,
    /// convierte espacios duros en normales, colapsa espacios repetidos y recorta.
    /// </summary>
    /// <param name="raw">Valor original.</param>
    /// <returns>Texto limpio.</returns>
    public static string CleanText(string? raw)
    {
        if (string.IsNullOrEmpty(raw))
        {
            return string.Empty;
        }

        StringBuilder builder = new(raw.Length);
        foreach (char c in raw)
        {
            switch (c)
            {
                case '﻿': // BOM
                case '​': // espacio de ancho cero
                case '‌':
                case '‍':
                    continue;
                case ' ': // espacio duro
                case '\t':
                    builder.Append(' ');
                    continue;
                default:
                    if (!char.IsControl(c))
                    {
                        builder.Append(c);
                    }

                    continue;
            }
        }

        return MultipleSpaces().Replace(builder.ToString(), " ").Trim();
    }

    /// <summary>
    /// Normaliza un código: mayúsculas, sin espacios internos.
    /// </summary>
    /// <param name="raw">Valor original.</param>
    /// <returns>Código normalizado.</returns>
    public static string NormalizeCode(string? raw) =>
        CleanText(raw).Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();

    /// <summary>
    /// Valida el formato de un código: 2 a 20 caracteres, letras, dígitos, guion, guion bajo o punto,
    /// iniciando con letra o dígito.
    /// </summary>
    /// <param name="code">Código normalizado.</param>
    /// <returns><c>true</c> si es válido.</returns>
    public static bool IsValidCode(string code) => ValidCode().IsMatch(code);

    /// <summary>
    /// Convierte un precio escrito de muchas formas ("$1,250.50", "1250,50", "1.250,50 MXN") a decimal.
    /// </summary>
    /// <remarks>
    /// Regla del separador decimal: si aparecen coma y punto, el que esté más a la derecha es el decimal;
    /// si solo aparece la coma y le siguen exactamente 1 o 2 dígitos, es decimal; en otro caso es separador de miles.
    /// </remarks>
    /// <param name="raw">Valor original.</param>
    /// <param name="value">Precio convertido.</param>
    /// <returns><c>true</c> si se pudo convertir.</returns>
    public static bool TryParsePrice(string? raw, out decimal value)
    {
        value = 0;

        // Deja solo dígitos, separadores y signo (quita $, MXN, espacios...).
        string text = NonNumeric().Replace(CleanText(raw), string.Empty);
        if (text.Length == 0 || text.Count(c => c == '-') > 1 || (text.Contains('-') && !text.StartsWith('-')))
        {
            return false;
        }

        int lastComma = text.LastIndexOf(',');
        int lastDot = text.LastIndexOf('.');

        if (lastComma >= 0 && lastDot >= 0)
        {
            // Ambos separadores: el último es el decimal.
            text = lastComma > lastDot
                ? text.Replace(".", string.Empty, StringComparison.Ordinal).Replace(',', '.')
                : text.Replace(",", string.Empty, StringComparison.Ordinal);
        }
        else if (lastComma >= 0)
        {
            // Solo hay comas: una sola coma seguida de 1 o 2 dígitos es decimal ("1250,5");
            // en otro caso son separadores de miles ("1,250" o "1,250,000").
            int decimals = text.Length - lastComma - 1;
            bool isDecimalComma = text.Count(c => c == ',') == 1 && decimals is 1 or 2;
            text = isDecimalComma ? text.Replace(',', '.') : text.Replace(",", string.Empty, StringComparison.Ordinal);
        }

        return decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out value);
    }

    /// <summary>
    /// Convierte la existencia a entero. Acepta "12" y "12.0"; rechaza fracciones reales.
    /// </summary>
    /// <param name="raw">Valor original.</param>
    /// <param name="value">Existencia convertida.</param>
    /// <returns><c>true</c> si se pudo convertir.</returns>
    public static bool TryParseStock(string? raw, out int value)
    {
        value = 0;
        if (!TryParsePrice(raw, out decimal number) || number != decimal.Truncate(number) || number > int.MaxValue)
        {
            return false;
        }

        value = (int)number;
        return true;
    }

    /// <summary>
    /// Interpreta el tipo de elemento en español o inglés, con o sin acentos.
    /// </summary>
    /// <param name="raw">Valor original.</param>
    /// <param name="itemType">Tipo convertido.</param>
    /// <returns><c>true</c> si se reconoció.</returns>
    public static bool TryParseItemType(string? raw, out CatalogItemType itemType)
    {
        string normalized = RemoveDiacritics(CleanText(raw)).ToUpperInvariant();
        switch (normalized)
        {
            case "1":
            case "MO":
            case "SERVICIO":
            case "SERVICE":
            case "LABOR":
            case "MANO DE OBRA":
                itemType = CatalogItemType.Labor;
                return true;
            case "2":
            case "REF":
            case "REFACCION":
            case "INSUMO":
            case "PART":
            case "SPARE PART":
                itemType = CatalogItemType.Part;
                return true;
            default:
                itemType = default;
                return false;
        }
    }

    /// <summary>
    /// Quita acentos y diéresis ("Refacción" → "Refaccion").
    /// </summary>
    /// <param name="text">Texto original.</param>
    /// <returns>Texto sin marcas diacríticas.</returns>
    public static string RemoveDiacritics(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        string decomposed = text.Normalize(NormalizationForm.FormD);
        StringBuilder builder = new(decomposed.Length);
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(c);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Dos o más espacios seguidos.</summary>
    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex MultipleSpaces();

    /// <summary>Cualquier carácter que no sea dígito, coma, punto o signo menos.</summary>
    [GeneratedRegex(@"[^0-9,.\-]")]
    private static partial Regex NonNumeric();

    /// <summary>Código válido: de 2 a 20 caracteres en mayúsculas, dígitos, guion, guion bajo o punto, empezando por letra o dígito.</summary>
    [GeneratedRegex(@"^[A-Z0-9][A-Z0-9\-_.]{1,19}$")]
    private static partial Regex ValidCode();
}
