using System.Text;

namespace TallerMecanico.Services.Csv;

/// <summary>
/// Divide una línea CSV en campos respetando comillas dobles (RFC 4180):
/// <c>"Filtro, aceite"</c> es un solo campo y <c>""</c> dentro de comillas representa una comilla literal.
/// </summary>
public static class CsvLineParser
{
    /// <summary>
    /// Detecta el delimitador más probable (coma o punto y coma) contando fuera de comillas.
    /// Excel en configuración regional de español suele exportar con punto y coma.
    /// </summary>
    /// <param name="headerLine">Primera línea del archivo.</param>
    /// <returns>El delimitador detectado.</returns>
    public static char DetectDelimiter(string headerLine)
    {
        ArgumentNullException.ThrowIfNull(headerLine);
        int commas = 0;
        int semicolons = 0;
        bool inQuotes = false;

        // Los delimitadores dentro de comillas son parte del texto ("Filtro, aceite"),
        // así que solo se cuentan los que aparecen fuera de ellas.
        foreach (char c in headerLine)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (!inQuotes && c == ',')
            {
                commas++;
            }
            else if (!inQuotes && c == ';')
            {
                semicolons++;
            }
        }

        return semicolons > commas ? ';' : ',';
    }

    /// <summary>
    /// Separa la línea en campos.
    /// </summary>
    /// <param name="line">Línea de texto.</param>
    /// <param name="delimiter">Delimitador de campos.</param>
    /// <param name="hasUnclosedQuote">Se establece en <c>true</c> si la línea termina con comillas sin cerrar.</param>
    /// <returns>Lista de campos sin las comillas envolventes.</returns>
    public static List<string> Split(string line, char delimiter, out bool hasUnclosedQuote)
    {
        ArgumentNullException.ThrowIfNull(line);
        List<string> fields = [];
        StringBuilder current = new();
        bool inQuotes = false;

        // Máquina de estados de un solo recorrido, O(n):
        //  - Fuera de comillas: el delimitador cierra el campo y una comilla abre un campo entre comillas.
        //  - Dentro de comillas: todo es texto, incluido el delimitador, hasta la comilla de cierre.
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    // "" dentro de comillas = comilla literal; una sola comilla cierra el campo.
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == delimiter)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        // El último campo no termina en delimitador; se agrega al salir del ciclo.
        // Si el ciclo terminó dentro de comillas, la fila está mal formada y la auditoría lo registra.
        fields.Add(current.ToString());
        hasUnclosedQuote = inQuotes;
        return fields;
    }
}
