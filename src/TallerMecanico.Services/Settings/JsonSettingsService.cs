using System.Text.Encodings.Web;
using System.Text.Json;
using TallerMecanico.Domain.Settings;
using TallerMecanico.Domain.Validation;

namespace TallerMecanico.Services.Settings;

/// <summary>
/// Datos del evento que se dispara cuando la configuración se guarda.
/// </summary>
/// <param name="settings">Configuración recién guardada.</param>
public sealed class SettingsChangedEventArgs(AppSettings settings) : EventArgs
{
    /// <summary>Configuración vigente.</summary>
    public AppSettings Settings { get; } = settings;
}

/// <summary>
/// Contrato del servicio de configuración (permite sustituirlo en pruebas).
/// </summary>
public interface ISettingsService
{
    /// <summary>Configuración vigente en memoria.</summary>
    AppSettings Current { get; }

    /// <summary>Se dispara cada vez que la configuración se guarda con éxito.</summary>
    event EventHandler<SettingsChangedEventArgs>? SettingsChanged;

    /// <summary>Guarda la configuración y la convierte en la vigente.</summary>
    /// <param name="settings">Configuración a guardar.</param>
    void Save(AppSettings settings);
}

/// <summary>
/// Lee y escribe los parámetros del negocio en <c>appsettings.json</c> usando System.Text.Json.
/// </summary>
public sealed class JsonSettingsService : ISettingsService
{
    /// <summary>Nombre del archivo de configuración.</summary>
    public const string DefaultFileName = "appsettings.json";

    /// <summary>Opciones de lectura y escritura del archivo JSON.</summary>
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        PropertyNameCaseInsensitive = true,
        // Conserva acentos y "ñ" legibles en el archivo en lugar de secuencias á.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>
    /// Crea el servicio apuntando a un archivo.
    /// </summary>
    /// <param name="filePath">Ruta completa de <c>appsettings.json</c>.</param>
    public JsonSettingsService(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        FilePath = filePath;
    }

    /// <inheritdoc />
    public event EventHandler<SettingsChangedEventArgs>? SettingsChanged;

    /// <summary>Ruta del archivo de configuración.</summary>
    public string FilePath { get; }

    /// <inheritdoc />
    public AppSettings Current { get; private set; } = new();

    /// <summary>
    /// Mensaje del último problema de carga (archivo corrupto o inválido); <c>null</c> si cargó bien.
    /// </summary>
    public string? LastLoadError { get; private set; }

    /// <summary>
    /// Carga la configuración. Si el archivo no existe lo crea con valores predeterminados;
    /// si está corrupto lo respalda como <c>.bak</c> y usa valores predeterminados.
    /// </summary>
    /// <returns>La configuración vigente.</returns>
    public AppSettings Load()
    {
        LastLoadError = null;

        if (!File.Exists(FilePath))
        {
            Current = new AppSettings();
            WriteFile(Current);
            return Current;
        }

        try
        {
            using FileStream stream = File.OpenRead(FilePath);
            AppSettings? loaded = JsonSerializer.Deserialize<AppSettings>(stream, _jsonOptions);
            ValidationResult validation = SettingsValidator.Validate(loaded ?? new AppSettings());
            if (loaded is null || !validation.IsValid)
            {
                LastLoadError = string.Join(", ", validation.Errors.Select(e => e.Field));
                Current = new AppSettings();
            }
            else
            {
                Current = loaded;
            }
        }
        catch (JsonException ex)
        {
            // El archivo está dañado: lo conservamos para revisión y continuamos con valores seguros.
            LastLoadError = ex.Message;
            File.Copy(FilePath, FilePath + ".bak", overwrite: true);
            Current = new AppSettings();
        }

        return Current;
    }

    /// <inheritdoc />
    /// <exception cref="BusinessValidationException">Si algún parámetro es inválido.</exception>
    public void Save(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ValidationResult validation = SettingsValidator.Validate(settings);
        if (!validation.IsValid)
        {
            throw new BusinessValidationException(validation);
        }

        WriteFile(settings);
        Current = settings.Clone();
        OnSettingsChanged(new SettingsChangedEventArgs(Current));
    }

    /// <summary>
    /// Dispara el evento <see cref="SettingsChanged"/>.
    /// </summary>
    /// <param name="e">Datos del evento.</param>
    private void OnSettingsChanged(SettingsChangedEventArgs e) => SettingsChanged?.Invoke(this, e);

    /// <summary>
    /// Escribe primero en un archivo temporal y después lo reemplaza: si la escritura falla
    /// a la mitad, el archivo original no queda corrupto.
    /// </summary>
    /// <param name="settings">Configuración a escribir.</param>
    private void WriteFile(AppSettings settings)
    {
        string? directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string tempPath = FilePath + ".tmp";
        using (FileStream stream = File.Create(tempPath))
        {
            JsonSerializer.Serialize(stream, settings, _jsonOptions);
        }

        File.Move(tempPath, FilePath, overwrite: true);
    }
}
