namespace TallerMecanico.UI.Infrastructure;

/// <summary>
/// Elemento genérico para combos: guarda el valor real y muestra un texto traducido.
/// </summary>
/// <typeparam name="T">Tipo del valor.</typeparam>
/// <param name="Value">Valor real.</param>
/// <param name="Text">Texto visible.</param>
public sealed record ListItem<T>(T Value, string Text)
{
    /// <summary>Texto que muestra el combo.</summary>
    /// <returns>El texto visible.</returns>
    public override string ToString() => Text;

    /// <summary>
    /// Llena un combo con valores (las enumeraciones se traducen) conservando la selección actual.
    /// Se vuelve a llamar al cambiar el idioma.
    /// </summary>
    /// <param name="comboBox">Combo destino.</param>
    /// <param name="values">Valores a mostrar.</param>
    public static void Fill(ComboBox comboBox, IEnumerable<T> values)
    {
        ArgumentNullException.ThrowIfNull(comboBox);
        ArgumentNullException.ThrowIfNull(values);
        bool hadSelection = comboBox.SelectedItem is ListItem<T>;
        T current = hadSelection ? ((ListItem<T>)comboBox.SelectedItem!).Value : default!;

        comboBox.BeginUpdate();
        comboBox.Items.Clear();
        foreach (T value in values)
        {
            string text = value is Enum e ? Localizer.EnumText(e) : value?.ToString() ?? string.Empty;
            comboBox.Items.Add(new ListItem<T>(value, text));
        }

        comboBox.EndUpdate();

        if (hadSelection)
        {
            Select(comboBox, current);
        }
        else if (comboBox.Items.Count > 0)
        {
            comboBox.SelectedIndex = 0;
        }
    }

    /// <summary>
    /// Selecciona el elemento cuyo valor coincide.
    /// </summary>
    /// <param name="comboBox">Combo.</param>
    /// <param name="value">Valor a seleccionar.</param>
    public static void Select(ComboBox comboBox, T value)
    {
        ArgumentNullException.ThrowIfNull(comboBox);
        comboBox.SelectedItem = comboBox.Items.OfType<ListItem<T>>().FirstOrDefault(i => EqualityComparer<T>.Default.Equals(i.Value, value));
    }

    /// <summary>
    /// Devuelve el valor seleccionado del combo.
    /// </summary>
    /// <param name="comboBox">Combo.</param>
    /// <param name="fallback">Valor si no hay selección.</param>
    /// <returns>Valor seleccionado o <paramref name="fallback"/>.</returns>
    public static T SelectedValue(ComboBox comboBox, T fallback) =>
        comboBox?.SelectedItem is ListItem<T> item ? item.Value : fallback;
}
