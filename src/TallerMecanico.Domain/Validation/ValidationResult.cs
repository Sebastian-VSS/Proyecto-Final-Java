namespace TallerMecanico.Domain.Validation;

/// <summary>
/// Error de validación expresado con una clave de recurso para poder traducirlo
/// al idioma activo en la capa de presentación.
/// </summary>
/// <param name="Field">Nombre de la propiedad inválida (para resaltar el control).</param>
/// <param name="MessageKey">Clave de recurso del mensaje.</param>
/// <param name="Args">Argumentos para formatear el mensaje.</param>
public sealed record ValidationError(string Field, string MessageKey, params object[] Args);

/// <summary>
/// Acumula errores de validación de una operación.
/// </summary>
public sealed class ValidationResult
{
    /// <summary>Errores acumulados por la validación.</summary>
    private readonly List<ValidationError> _errors = [];

    /// <summary>Errores encontrados.</summary>
    public IReadOnlyList<ValidationError> Errors => _errors;

    /// <summary><c>true</c> si no hay errores.</summary>
    public bool IsValid => _errors.Count == 0;

    /// <summary>
    /// Registra un error.
    /// </summary>
    /// <param name="field">Propiedad inválida.</param>
    /// <param name="messageKey">Clave de recurso.</param>
    /// <param name="args">Argumentos del mensaje.</param>
    /// <returns>La misma instancia (interfaz fluida).</returns>
    public ValidationResult Add(string field, string messageKey, params object[] args)
    {
        _errors.Add(new ValidationError(field, messageKey, args));
        return this;
    }

    /// <summary>
    /// Registra un error solo si la condición se cumple.
    /// </summary>
    /// <param name="condition">Condición de error.</param>
    /// <param name="field">Propiedad inválida.</param>
    /// <param name="messageKey">Clave de recurso.</param>
    /// <param name="args">Argumentos del mensaje.</param>
    /// <returns>La misma instancia (interfaz fluida).</returns>
    public ValidationResult AddIf(bool condition, string field, string messageKey, params object[] args) =>
        condition ? Add(field, messageKey, args) : this;

    /// <summary>
    /// Resultado válido sin errores.
    /// </summary>
    public static ValidationResult Success => new();
}

/// <summary>
/// Excepción de negocio que transporta los errores de validación hasta la UI.
/// </summary>
public sealed class BusinessValidationException : Exception
{
    /// <summary>
    /// Crea la excepción con el resultado de validación.
    /// </summary>
    /// <param name="result">Resultado con al menos un error.</param>
    public BusinessValidationException(ValidationResult result)
        : base(string.Join("; ", result.Errors.Select(e => e.MessageKey)))
    {
        Result = result;
    }

    /// <summary>Errores de validación.</summary>
    public ValidationResult Result { get; }
}
